using System;
using UnityEngine;

public static class RefreshRateBootstrap
{
    public const int TargetFrameRate = 120;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplyFrameRate()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = TargetFrameRate;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyAndroidDisplay()
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            return;
        }

        try
        {
            using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using (AndroidJavaClass rr = new AndroidJavaClass("com.rexetstudio.refresh.RefreshRate"))
                {
                    rr.CallStatic("applyMax", activity);
                }
                Debug.Log("[FPS] screen=" + Screen.currentResolution.width + "x"
                    + Screen.currentResolution.height + "@" + Screen.currentResolution.refreshRate
                    + " target=" + Application.targetFrameRate);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[FPS] RefreshRate failed: " + e);
        }
    }
}
