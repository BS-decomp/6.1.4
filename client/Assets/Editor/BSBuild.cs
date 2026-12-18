using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class BSBuild
{
    public const string Version = "0.0.1";
    public const string ProductName = "vlalStrike 6.1.4";
    public const string CompanyName = "byvlal";
    public const string BundleIdentifier = "com.byvlal.vlalstrike614";

    const string IconAsset = "Assets/AppIcon.jpg";

    static string RepoRoot
    {
        get
        {
            DirectoryInfo assets = new DirectoryInfo(Application.dataPath);
            DirectoryInfo project = assets.Parent;
            DirectoryInfo repo = project != null ? project.Parent : null;
            return repo != null ? repo.FullName : project.FullName;
        }
    }

    static string BuildRoot { get { return Path.Combine(RepoRoot, "build"); } }

    static string AndroidPlayerRoot
    {
        get { return Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines", "AndroidPlayer"); }
    }

    static string EmbeddedSdk { get { return Path.Combine(AndroidPlayerRoot, "SDK"); } }
    static string EmbeddedNdk { get { return Path.Combine(AndroidPlayerRoot, "NDK"); } }
    static string EmbeddedJdk { get { return Path.Combine(AndroidPlayerRoot, "OpenJDK"); } }

    static void ConfigureAndroidSdk()
    {
        string sdk = Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT");
        if (string.IsNullOrEmpty(sdk))
        {
            sdk = Environment.GetEnvironmentVariable("ANDROID_HOME");
        }
        if (string.IsNullOrEmpty(sdk) || !Directory.Exists(sdk))
        {
            sdk = EmbeddedSdk;
        }

        string ndk = Environment.GetEnvironmentVariable("ANDROID_NDK_ROOT");
        if (string.IsNullOrEmpty(ndk) || !Directory.Exists(ndk))
        {
            ndk = EmbeddedNdk;
        }

        string jdk = Environment.GetEnvironmentVariable("JAVA_HOME");
        if (string.IsNullOrEmpty(jdk) || !Directory.Exists(jdk))
        {
            jdk = EmbeddedJdk;
        }

        if (Directory.Exists(sdk))
        {
            EditorPrefs.SetString("AndroidSdkRoot", sdk);
            EditorPrefs.SetBool("SdkUseEmbedded", string.Equals(sdk, EmbeddedSdk, StringComparison.Ordinal));
        }
        if (Directory.Exists(ndk))
        {
            EditorPrefs.SetString("AndroidNdkRootR21D", ndk);
            EditorPrefs.SetString("AndroidNdkRoot", ndk);
            EditorPrefs.SetBool("NdkUseEmbedded", string.Equals(ndk, EmbeddedNdk, StringComparison.Ordinal));
        }
        if (Directory.Exists(jdk))
        {
            EditorPrefs.SetString("Jdk11Path", jdk);
            EditorPrefs.SetString("JdkPath", jdk);
            EditorPrefs.SetBool("JdkUseEmbedded", string.Equals(jdk, EmbeddedJdk, StringComparison.Ordinal));
        }

        EditorPrefs.SetBool("NdkDisableSettingValidation", true);
        EditorPrefs.SetInt("AndroidJVMMaxHeapSize", 2048);
    }

    static void ApplyIcon()
    {
        AssetDatabase.ImportAsset(IconAsset, ImportAssetOptions.ForceSynchronousImport);
        TextureImporter importer = AssetImporter.GetAtPath(IconAsset) as TextureImporter;
        if (importer == null)
        {
            throw new Exception("Icon not found: " + IconAsset);
        }
        importer.textureType = TextureImporterType.Default;
        importer.textureShape = TextureImporterShape.Texture2D;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = false;
        importer.maxTextureSize = 1024;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();

        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconAsset);
        if (icon == null)
        {
            throw new Exception("Icon failed to load: " + IconAsset);
        }

        int[] sizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Standalone, IconKind.Application);
        Texture2D[] textures = new Texture2D[sizes.Length];
        for (int i = 0; i < textures.Length; i++)
        {
            textures[i] = icon;
        }
        PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Standalone, textures, IconKind.Application);

        PlatformIconKind[] kinds = PlayerSettings.GetSupportedIconKindsForPlatform(BuildTargetGroup.Android);
        for (int k = 0; k < kinds.Length; k++)
        {
            PlatformIconKind kind = kinds[k];
            if (kind.ToString().IndexOf("Legacy", StringComparison.OrdinalIgnoreCase) < 0)
            {
                continue;
            }
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(BuildTargetGroup.Android, kind);
            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i].layerCount < 1)
                {
                    icons[i].layerCount = 1;
                }
                icons[i].SetTexture(icon, 0);
            }
            PlayerSettings.SetPlatformIcons(BuildTargetGroup.Android, kind, icons);
        }

        Debug.Log("BSCONFIG icon=" + icon.width + "x" + icon.height + " standalone=" + textures.Length);
    }

    public static void ConfigureProject()
    {
        ConfigureAndroidSdk();

        PlayerSettings.companyName = CompanyName;
        PlayerSettings.productName = ProductName;
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, BundleIdentifier);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, BundleIdentifier);

        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.useCustomKeystore = false;
        PlayerSettings.Android.androidIsGame = true;
        PlayerSettings.Android.forceInternetPermission = true;
        EditorUserBuildSettings.buildAppBundle = false;

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Disabled);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Standalone, ManagedStrippingLevel.Disabled);
        PlayerSettings.SetArchitecture(BuildTargetGroup.Standalone, 1);

        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new GraphicsDeviceType[] { GraphicsDeviceType.OpenGLES3 });

        ApplyIcon();
        AssetDatabase.SaveAssets();

        Debug.Log("BSCONFIG product=" + PlayerSettings.productName
            + " version=" + PlayerSettings.bundleVersion
            + " android=" + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)
            + " standalone=" + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Standalone)
            + " backend_android=" + PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android)
            + " backend_standalone=" + PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone)
            + " arch=" + PlayerSettings.Android.targetArchitectures);
    }

    public static void Check()
    {
        Debug.Log("BSCHECK android=" + BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android)
            + " win64=" + BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64)
            + " linux64=" + BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneLinux64)
            + " backend_standalone=" + PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone));
        EditorApplication.Exit(0);
    }

    static void Build(BuildTarget target, string output)
    {
        string directory = Path.GetDirectoryName(output);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        Debug.Log("BSBUILD target=" + target + " out=" + output + " scenes=" + scenes.Length);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = target,
            options = BuildOptions.None
        });

        Debug.Log("BSBUILD result=" + report.summary.result
            + " errors=" + report.summary.totalErrors
            + " size=" + report.summary.totalSize
            + " time=" + report.summary.totalTime);

        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }

    public static void BuildAndroid()
    {
        ConfigureProject();
        Build(BuildTarget.Android, Path.Combine(BuildRoot, "vlalStrike-6.1.4-0.0.1.apk"));
        EditorApplication.Exit(0);
    }

    public static void PrepareWindows()
    {
        ConfigureProject();
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
        AssetDatabase.SaveAssets();
        Debug.Log("BSPREP backend_standalone=" + PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone));
        EditorApplication.Exit(0);
    }

    public static void BuildWindows64()
    {
        if (PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone) != ScriptingImplementation.Mono2x)
        {
            Debug.LogError("BSBUILD Windows requires Mono. Run BSBuild.PrepareWindows first.");
            EditorApplication.Exit(2);
            return;
        }

        Build(BuildTarget.StandaloneWindows64, Path.Combine(BuildRoot, "windows64", "vlalStrike.exe"));

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
        AssetDatabase.SaveAssets();
        EditorApplication.Exit(0);
    }

    public static void BuildLinux64()
    {
        if (PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone) != ScriptingImplementation.IL2CPP)
        {
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
            AssetDatabase.SaveAssets();
        }

        Build(BuildTarget.StandaloneLinux64, Path.Combine(BuildRoot, "linux64", "vlalStrike.x86_64"));
        EditorApplication.Exit(0);
    }
}
