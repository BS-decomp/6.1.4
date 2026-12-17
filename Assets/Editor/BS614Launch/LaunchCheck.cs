using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;

public static class BS614LaunchCheck
{
    const string OutDir = "/home/vlal/bs/workmaps-launch/check";
    const string Pending = OutDir + "/pending.txt";
    const string ResultFile = OutDir + "/result.txt";
    const string ErrorsFile = OutDir + "/errors.log";
    const string WarningsFile = OutDir + "/warnings.log";

    static bool hooked;
    static bool finishing;
    static double tStart = -1;
    static double tScene = -1;
    static string lastScene = "";
    static int shotIndex;
    static RenderTexture rt;
    static double pendingShotStart = -1;
    static string pendingShotLabel;
    static Camera[] pendingShotCams;
    static RenderTexture[] pendingShotPrev;
    static readonly HashSet<string> shotKeys = new HashSet<string>();
    static bool quickPlayTried;
    static int gdprStage;
    static double tQuickPlay = -1;
    static int quickPlayStage;
    static int joinAttempts = 0;
    static double lastJoin = -1;
    static bool reachedMenu;
    static bool reachedMap;
    static string mapScene = "";
    static int errorCount = 0;
    static int warningCount = 0;
    static readonly Dictionary<string, int> errCounts = new Dictionary<string, int>();
    static readonly List<string> sceneHistory = new List<string>();

    static void Append(string file, string s)
    {
        lock (typeof(BS614LaunchCheck))
        {
            try { File.AppendAllText(file, s + "\n"); } catch { }
        }
    }

    static void Log(string s)
    {
        string line = string.Format("[{0:F2}] {1}", EditorApplication.timeSinceStartup, s);
        Append(ResultFile, line);
        Debug.Log("[BS614Launch] " + s);
    }

    static void OnLog(string msg, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
        {
            errorCount++;
            string key = type + ": " + msg;
            if (errCounts.ContainsKey(key)) errCounts[key]++; else errCounts[key] = 1;
            if (errorCount <= 400)
                Append(ErrorsFile, string.Format("=== #{0} {1} [{2}]\n{3}\n{4}", errorCount, DateTime.Now.ToString("HH:mm:ss.fff"), type, msg, stack));
            if (errorCount <= 120)
                Log("ERR#" + errorCount + " " + type + ": " + msg.Replace("\n", " | "));
        }
        else if (type == LogType.Warning)
        {
            warningCount++;
            if (warningCount <= 300)
                Append(WarningsFile, string.Format("=== #{0} {1} [{2}]\n{3}", warningCount, DateTime.Now.ToString("HH:mm:ss.fff"), type, msg));
        }
    }

    static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        string roots = "";
        try { roots = string.Join(",", scene.GetRootGameObjects().Select(g => g.name).ToArray()); } catch { }
        sceneHistory.Add(scene.name);
        Log("EVENT sceneLoaded name=" + scene.name + " path=" + scene.path + " mode=" + mode + " roots=" + roots);
        tScene = EditorApplication.timeSinceStartup;
        lastScene = scene.name;
        pendingShotStart = -1;
    }

    static void OnPlayModeChanged(PlayModeStateChange st)
    {
        Log("EVENT playModeStateChanged=" + st + " isPlaying=" + EditorApplication.isPlaying);
    }

    [InitializeOnLoadMethod]
    static void Init()
    {
        if (File.Exists(Pending))
        {
            Hook();
            Log("Init after reload, isPlaying=" + EditorApplication.isPlaying);
        }
    }

    static void Hook()
    {
        if (hooked) return;
        hooked = true;
        Application.logMessageReceived += OnLog;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        EditorApplication.update += Update;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    public static void Run()
    {
        Directory.CreateDirectory(OutDir);
        try
        {
            foreach (var f in Directory.GetFiles(OutDir))
            {
                string n = Path.GetFileName(f);
                if (n == "pending.txt" || n == "result.txt" || n == "errors.log" || n == "warnings.log" || n.EndsWith(".png"))
                    File.Delete(f);
            }
        }
        catch { }
        File.WriteAllText(Pending, "1");
        Hook();
        Log("Run start: opening AwakeScene");
        EditorSceneManager.OpenScene("Assets/Levels/AwakeScene.unity", OpenSceneMode.Single);
        var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        Log("Before play activeScene=" + sc.path + " roots=" + string.Join(",", sc.GetRootGameObjects().Select(g => g.name).ToArray()));
        EditorApplication.isPlaying = true;
    }

    static void TryShot(string scene, double sceneElapsed, double at, string tag)
    {
        if (pendingShotStart >= 0) return;
        string key = scene + "|" + tag + "|" + at.ToString("F1");
        if (shotKeys.Contains(key)) return;
        if (sceneElapsed < at) return;
        shotKeys.Add(key);
        StartShot(scene + "_" + tag);
    }

    static void StartShot(string label)
    {
        try
        {
            var cams = UnityEngine.Object.FindObjectsOfType<Camera>()
                .Where(c => c != null && c.enabled && c.gameObject.activeInHierarchy)
                .OrderBy(c => c.depth).ToArray();
            if (cams.Length == 0)
            {
                Log("SHOT " + label + " skipped: no active cameras");
                return;
            }
            if (rt == null)
            {
                rt = new RenderTexture(1024, 768, 24, RenderTextureFormat.ARGB32);
                rt.antiAliasing = 1;
                rt.Create();
            }
            pendingShotPrev = cams.Select(c => c.targetTexture).ToArray();
            for (int i = 0; i < cams.Length; i++) cams[i].targetTexture = rt;
            pendingShotCams = cams;
            pendingShotLabel = label;
            pendingShotStart = EditorApplication.timeSinceStartup;
        }
        catch (Exception e)
        {
            Log("SHOT setup exception: " + e);
            pendingShotStart = -1;
        }
    }

    static void FinishPendingShotIfReady()
    {
        if (pendingShotStart < 0) return;
        if (EditorApplication.timeSinceStartup - pendingShotStart < 0.25) return;
        string label = pendingShotLabel;
        var cams = pendingShotCams;
        var prev = pendingShotPrev;
        pendingShotStart = -1;
        try
        {
            RenderTexture activePrev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(1024, 768, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, 1024, 768), 0, 0);
            tex.Apply();
            RenderTexture.active = activePrev;
            byte[] png = tex.EncodeToPNG();
            string path = Path.Combine(OutDir, "shot_" + (++shotIndex).ToString("D2") + "_" + label + ".png");
            File.WriteAllBytes(path, png);
            var px = tex.GetPixels32();
            var counts = new Dictionary<int, int>();
            foreach (var p in px)
            {
                int c = (p.r << 16) | (p.g << 8) | p.b;
                if (counts.ContainsKey(c)) counts[c]++; else counts[c] = 1;
            }
            var cp = px[(768 / 2) * 1024 + 1024 / 2];
            string center = string.Format("#{0:X2}{1:X2}{2:X2}", cp.r, cp.g, cp.b);
            Log("SHOT " + path + " bytes=" + png.Length + " uniqueRGB=" + counts.Count + " center=" + center +
                " cams=" + string.Join(",", cams.Where(c => c != null).Select(c => c.name + ":" + c.depth + ":" + c.clearFlags + ":" + c.backgroundColor.ToString("F3")).ToArray()));
            if (counts.Count > 0)
            {
                var top = counts.OrderByDescending(k => k.Value).Take(5).Select(k =>
                {
                    int r = (k.Key >> 16) & 255, g = (k.Key >> 8) & 255, b = k.Key & 255;
                    return string.Format("#{0:X2}{1:X2}{2:X2}={3:F1}%", r, g, b, 100.0 * k.Value / px.Length);
                }).ToArray();
                Log("SHOT " + label + " colors " + string.Join(" ", top));
            }
            UnityEngine.Object.DestroyImmediate(tex);
        }
        catch (Exception e)
        {
            Log("SHOT capture exception: " + e);
        }
        finally
        {
            if (cams != null && prev != null)
            {
                for (int i = 0; i < cams.Length && i < prev.Length; i++)
                    if (cams[i] != null) cams[i].targetTexture = prev[i];
            }
        }
    }

    static void LogSceneInfo(string sceneName)
    {
        try
        {
            var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            Log("SceneInfo " + sceneName + " roots=" + roots.Length + " activeCameras=" +
                UnityEngine.Object.FindObjectsOfType<Camera>().Count(c => c.enabled && c.gameObject.activeInHierarchy) +
                " allCameras=" + UnityEngine.Object.FindObjectsOfType<Camera>().Length);
            foreach (var r in roots.Take(30)) Log("  root " + r.name + " active=" + r.activeInHierarchy);
        }
        catch (Exception e) { Log("SceneInfo exception: " + e); }
    }

    static bool InvokeMethod(GameObject go, string method)
    {
        if (go == null) return false;
        foreach (var mb in go.GetComponents<MonoBehaviour>())
        {
            if (mb == null) continue;
            var m = mb.GetType().GetMethod(method, BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
            if (m != null)
            {
                Log("Invoke " + mb.GetType().Name + "." + method + "()");
                m.Invoke(mb, null);
                return true;
            }
        }
        Log("Method " + method + " not found on " + go.name);
        return false;
    }

    static bool ClickUIButton(string path)
    {
        GameObject go = GameObject.Find(path);
        if (go == null)
        {
            Log("UI button not found: " + path);
            return false;
        }
        foreach (var mb in go.GetComponents<MonoBehaviour>())
        {
            if (mb == null) continue;
            if (mb.GetType().Name == "JIIIIJIIIJJIIJJIIJJJJJIJIJIIIJIIIJIJIIJJIJIJJII")
            {
                var f = mb.GetType().GetField("IIIIIIJJJIJJJIIJJJJJJJIJJJIJJJIIJIJIIIIIIJIJIJI", BindingFlags.Public | BindingFlags.Instance);
                var ev = f != null ? f.GetValue(mb) as UnityEvent : null;
                if (ev != null)
                {
                    Log("UI click " + path + " persistent=" + ev.GetPersistentEventCount());
                    ev.Invoke();
                    return true;
                }
                Log("UI button " + path + " has no UnityEvent");
                return false;
            }
        }
        Log("UI button " + path + " has no click component");
        return false;
    }

    static void TriggerQuickPlay()
    {
        quickPlayTried = true;
        tQuickPlay = EditorApplication.timeSinceStartup;
        quickPlayStage = 0;
        GameObject go = GameObject.Find("UI Root/Camera/Menu/Center/QuickPlay/Background");
        Log("QuickPlay trigger: GO=" + (go != null));
        if (go != null)
        {
            foreach (var mb in go.GetComponents<MonoBehaviour>())
            {
                if (mb == null) continue;
                Log("QuickPlay GO component=" + mb.GetType().Name);
                if (mb.GetType().Name == "JIIIIJIIIJJIIJJIIJJJJJIJIJIIIJIIIJIJIIJJIJIJJII")
                {
                    var f = mb.GetType().GetField("IIIIIIJJJIJJJIIJJJJJJJIJJJIJJJIIJIJIIIIIIJIJIJI", BindingFlags.Public | BindingFlags.Instance);
                    Log("QuickPlay event field=" + (f != null));
                    if (f != null)
                    {
                        var ev = f.GetValue(mb) as UnityEvent;
                        Log("QuickPlay event obj=" + (ev != null) + " persistent=" + (ev != null ? ev.GetPersistentEventCount().ToString() : "?"));
                        if (ev != null)
                        {
                            ev.Invoke();
                            Log("QuickPlay UnityEvent.Invoke() called");
                        }
                    }
                }
            }
        }
        var scripts = GameObject.Find("ScriptsObject");
        if (scripts != null)
            Log("ScriptsObject components=" + string.Join(",", scripts.GetComponents<MonoBehaviour>().Where(c => c != null).Select(c => c.GetType().Name).ToArray()));
        else
            Log("ScriptsObject not found");
    }

    static void CallJoin(string why)
    {
        var scripts = GameObject.Find("ScriptsObject");
        if (scripts == null) { Log("CallJoin(" + why + "): ScriptsObject not found"); return; }
        joinAttempts++;
        lastJoin = EditorApplication.timeSinceStartup;
        Log("CallJoin(" + why + ") attempt=" + joinAttempts + " scene=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        try { InvokeMethod(scripts, "Join"); }
        catch (Exception e) { Log("CallJoin exception: " + e); }
    }

    static void Finish(string reason, int code)
    {
        if (finishing) return;
        finishing = true;
        try
        {
            Log("FINISH reason=" + reason + " code=" + code + " errors=" + errorCount + " warnings=" + warningCount +
                " scenes=" + string.Join(">", sceneHistory.ToArray()) + " reachedMenu=" + reachedMenu + " reachedMap=" + reachedMap + " map=" + mapScene);
            Append(ResultFile, "--- TOP ERRORS ---");
            foreach (var kv in errCounts.OrderByDescending(k => k.Value).Take(30))
                Append(ResultFile, kv.Value + "x " + kv.Key.Replace("\n", " | "));
            Append(ResultFile, "--- END ---");
            Append(ResultFile, "SUMMARY errors=" + errorCount + " warnings=" + warningCount + " scenes=" + string.Join(">", sceneHistory.ToArray()) +
                " reachedMenu=" + reachedMenu + " reachedMap=" + reachedMap + " map=" + mapScene + " reason=" + reason + " code=" + code);
            try { if (File.Exists(Pending)) File.Delete(Pending); } catch { }
        }
        catch { }
        EditorApplication.Exit(code);
    }

    static void Update()
    {
        if (!EditorApplication.isPlaying) return;
        if (finishing) return;
        double now = EditorApplication.timeSinceStartup;
        if (tStart < 0)
        {
            tStart = now;
            tScene = now;
            Log("ENTERED PLAY screen=" + Screen.width + "x" + Screen.height + " frame=" + Time.frameCount + " time=" + Time.time.ToString("F2"));
            try
            {
                var cam = Camera.main;
                Log("MainCamera=" + (cam == null ? "null" : cam.name + " depth=" + cam.depth + " clear=" + cam.clearFlags + " bg=" + cam.backgroundColor.ToString("F3") + " cull=" + cam.cullingMask));
            }
            catch (Exception e) { Log("enter play info exception: " + e); }
        }

        FinishPendingShotIfReady();

        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (sceneName != lastScene)
        {
            Log("UPDATE activeScene -> " + sceneName + " frame=" + Time.frameCount);
            lastScene = sceneName;
            tScene = now;
        }

        double elapsed = now - tStart;
        double sceneElapsed = now - tScene;

        if (sceneName == "AwakeScene")
        {
            TryShot(sceneName, sceneElapsed, 0.10, "start");
            if (sceneElapsed > 6.0 && shotKeys.Count < 3) { if (!shotKeys.Contains("stuckAwake")) { shotKeys.Add("stuckAwake"); Log("STUCK in AwakeScene for >6s"); LogSceneInfo(sceneName); } }
        }
        else if (sceneName == "Logo")
        {
            if (!shotKeys.Contains("infoLogo")) { shotKeys.Add("infoLogo"); LogSceneInfo(sceneName); }
            TryShot(sceneName, sceneElapsed, 0.5, "early");
            TryShot(sceneName, sceneElapsed, 2.5, "mid");
            TryShot(sceneName, sceneElapsed, 6.0, "late");
            if (sceneElapsed > 18.0 && !shotKeys.Contains("stuckLogo")) { shotKeys.Add("stuckLogo"); Log("STUCK in Logo for >18s"); }
        }
        else if (sceneName == "GDPR")
        {
            if (!shotKeys.Contains("infoGDPR")) { shotKeys.Add("infoGDPR"); LogSceneInfo(sceneName); gdprStage = 0; }
            TryShot(sceneName, sceneElapsed, 0.5, "early");
            TryShot(sceneName, sceneElapsed, 2.5, "mid");
            if (gdprStage == 0 && sceneElapsed >= 0.8)
            {
                if (ClickUIButton("UI Root/Camera/Panel/Accept")) gdprStage = 1;
            }
            else if (gdprStage == 1 && sceneElapsed >= 1.8)
            {
                if (ClickUIButton("UI Root/Camera/Panel2/Yes")) gdprStage = 2;
            }
            if (sceneElapsed > 15.0 && !shotKeys.Contains("stuckGDPR")) { shotKeys.Add("stuckGDPR"); Log("STUCK in GDPR for >15s"); }
        }
        else if (sceneName == "Menu")
        {
            if (!reachedMenu)
            {
                reachedMenu = true;
                LogSceneInfo(sceneName);
                Log("REACHED MENU at elapsed=" + elapsed.ToString("F2"));
            }
            TryShot(sceneName, sceneElapsed, 1.0, "early");
            TryShot(sceneName, sceneElapsed, 3.0, "mid");
            TryShot(sceneName, sceneElapsed, 6.0, "late");
            if (!quickPlayTried && sceneElapsed >= 3.0)
            {
                TriggerQuickPlay();
            }
            if (quickPlayTried)
            {
                double since = now - tQuickPlay;
                if (quickPlayStage == 0 && since >= 2.0)
                {
                    quickPlayStage = 1;
                    CallJoin("after QuickPlay+2s");
                }
                else if (quickPlayStage == 1 && now - lastJoin >= 5.0)
                {
                    quickPlayStage = 2;
                    CallJoin("retry after 5s");
                }
                else if (quickPlayStage == 2 && now - lastJoin >= 5.0)
                {
                    quickPlayStage = 3;
                    var scripts = GameObject.Find("ScriptsObject");
                    Log("Trying direct Open on ScriptsObject");
                    try { InvokeMethod(scripts, "Open"); } catch (Exception e) { Log("Open exception: " + e); }
                    CallJoin("after direct Open");
                }
            }
        }
        else
        {
            if (!reachedMap)
            {
                reachedMap = true;
                mapScene = sceneName;
                LogSceneInfo(sceneName);
                Log("REACHED MAP/MATCH scene=" + sceneName + " at elapsed=" + elapsed.ToString("F2"));
            }
            TryShot(sceneName, sceneElapsed, 1.0, "early");
            TryShot(sceneName, sceneElapsed, 4.0, "mid");
            TryShot(sceneName, sceneElapsed, 8.0, "late");
        }

        if (reachedMap && now - tScene >= 12.0)
        {
            Finish("map-loaded-and-observed", 0);
            return;
        }
        if (elapsed > 75.0)
        {
            Finish("timeout-75s", reachedMenu ? 2 : 3);
            return;
        }
    }
}
