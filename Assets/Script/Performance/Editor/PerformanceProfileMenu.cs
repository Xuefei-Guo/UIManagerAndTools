using UnityEditor;
using UnityEngine;
using System.IO;

public static class PerformanceProfileMenu
{
    [MenuItem("Tools/Performance/Create or Refresh Default Profile Asset")]
    public static void CreateDefault()
    {
        var resourceDir = Path.Combine("Assets", "Resources");
        if (!Directory.Exists(resourceDir))
        {
            Directory.CreateDirectory(resourceDir);
        }

        var assetPath = Path.Combine(resourceDir, "PerformanceProfile.asset");

        var asset = AssetDatabase.LoadAssetAtPath<PerformanceProfile>(assetPath);
        bool createdNew = false;
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<PerformanceProfile>();
            createdNew = true;
        }

        Undo.RecordObject(asset, "Refresh Performance Profile");
        asset.profiles.Clear();

        // iOS Ultra (120fps)
        asset.profiles.Add(new PerformanceProfile.Profile
        {
            name = "iOS Ultra 120",
            priority = 200,
            rule = new PerformanceProfile.Rule
            {
                osContains = new[] { "iOS" },
                minSystemMemoryMB = 6000,
                minGraphicsMemoryMB = 2000,
                minProcessorCount = 6,
                minProcessorFrequencyMHz = 2200,
                minScreenShortSide = 1080,
            },
            settings = new PerformanceProfile.Settings
            {
                qualityLevel = Mathf.Max(0, QualitySettings.names.Length - 1),
                vSyncCount = 0,
                targetFrameRate = 120,
                overrideFixedDeltaTime = false,
                useDynamicResolution = false,
                renderScale = 1.0f,
            }
        });

        // Android Ultra (120fps)
        asset.profiles.Add(new PerformanceProfile.Profile
        {
            name = "Android Ultra 120",
            priority = 180,
            rule = new PerformanceProfile.Rule
            {
                osContains = new[] { "Android" },
                minSystemMemoryMB = 7000,
                minGraphicsMemoryMB = 3000,
                minProcessorCount = 8,
                minProcessorFrequencyMHz = 2400,
                minScreenShortSide = 1080,
            },
            settings = new PerformanceProfile.Settings
            {
                qualityLevel = Mathf.Max(0, QualitySettings.names.Length - 1),
                vSyncCount = 0,
                targetFrameRate = 120,
                overrideFixedDeltaTime = false,
                useDynamicResolution = false,
                renderScale = 1.0f,
            }
        });

        // High (60fps)
        asset.profiles.Add(new PerformanceProfile.Profile
        {
            name = "High 60",
            priority = 150,
            rule = new PerformanceProfile.Rule
            {
                minSystemMemoryMB = 6000,
                minGraphicsMemoryMB = 2000,
                minProcessorCount = 6,
                minProcessorFrequencyMHz = 2000,
                minScreenShortSide = 1080,
            },
            settings = new PerformanceProfile.Settings
            {
                qualityLevel = Mathf.Clamp(QualitySettings.names.Length - 2, 0, QualitySettings.names.Length - 1),
                vSyncCount = 0,
                targetFrameRate = 60,
                overrideFixedDeltaTime = false,
                useDynamicResolution = false,
                renderScale = 1.0f,
            }
        });

        // Balanced High-Res (60fps, scale 0.9)
        asset.profiles.Add(new PerformanceProfile.Profile
        {
            name = "Balanced HiRes 60 (0.9x)",
            priority = 120,
            rule = new PerformanceProfile.Rule
            {
                minSystemMemoryMB = 3500,
                minGraphicsMemoryMB = 1000,
                minProcessorCount = 4,
                minProcessorFrequencyMHz = 1600,
                minScreenShortSide = 1440,
            },
            settings = new PerformanceProfile.Settings
            {
                qualityLevel = Mathf.Clamp(QualitySettings.names.Length - 3, 0, QualitySettings.names.Length - 1),
                vSyncCount = 0,
                targetFrameRate = 60,
                overrideFixedDeltaTime = false,
                useDynamicResolution = true,
                renderScale = 0.9f,
            }
        });

        // Medium (60fps)
        asset.profiles.Add(new PerformanceProfile.Profile
        {
            name = "Medium 60",
            priority = 100,
            rule = new PerformanceProfile.Rule
            {
                minSystemMemoryMB = 3500,
                minGraphicsMemoryMB = 1000,
                minProcessorCount = 4,
                minProcessorFrequencyMHz = 1600,
                minScreenShortSide = 720,
            },
            settings = new PerformanceProfile.Settings
            {
                qualityLevel = Mathf.Clamp(QualitySettings.names.Length - 3, 0, QualitySettings.names.Length - 1),
                vSyncCount = 0,
                targetFrameRate = 60,
                overrideFixedDeltaTime = false,
                useDynamicResolution = false,
                renderScale = 1.0f,
            }
        });

        // Android Low-End (30fps, 0.85x)
        asset.profiles.Add(new PerformanceProfile.Profile
        {
            name = "Android Low 30 (0.85x)",
            priority = 80,
            rule = new PerformanceProfile.Rule
            {
                osContains = new[] { "Android" },
                minSystemMemoryMB = 2000,
                minGraphicsMemoryMB = 0,
                minProcessorCount = 4,
                minProcessorFrequencyMHz = 0,
                minScreenShortSide = 720,
            },
            settings = new PerformanceProfile.Settings
            {
                qualityLevel = 0,
                vSyncCount = 0,
                targetFrameRate = 30,
                overrideFixedDeltaTime = false,
                useDynamicResolution = true,
                renderScale = 0.85f,
            }
        });

        asset.defaultSettings = new PerformanceProfile.Settings
        {
            qualityLevel = 0,
            vSyncCount = 0,
            targetFrameRate = 30,
            overrideFixedDeltaTime = false,
            useDynamicResolution = false,
            renderScale = 1.0f,
        };

        if (createdNew)
        {
            AssetDatabase.CreateAsset(asset, assetPath);
        }
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
        Debug.Log($"{(createdNew ? "Created" : "Refreshed")} default PerformanceProfile at {assetPath}");
    }
}
