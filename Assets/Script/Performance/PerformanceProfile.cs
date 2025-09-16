using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Settings/Performance Profile", fileName = "PerformanceProfile")]
public class PerformanceProfile : ScriptableObject
{
    [Serializable]
    public class Rule
    {
        [Header("Minimum device capabilities (0 = ignore)")]
        public int minSystemMemoryMB;          // e.g., 4096
        public int minGraphicsMemoryMB;        // e.g., 1024
        public int minProcessorCount;          // e.g., 4
        public int minProcessorFrequencyMHz;   // e.g., 2000
        public int minScreenShortSide;         // e.g., 720

        [Header("Substring match (any)")]
        public string[] osContains;            // e.g., {"Android", "iOS"}
        public string[] deviceModelContains;   // e.g., {"iPhone", "Samsung"}

        public bool Matches(DeviceSnapshot s)
        {
            if (minSystemMemoryMB > 0 && s.systemMemoryMB < minSystemMemoryMB) return false;
            if (minGraphicsMemoryMB > 0 && s.graphicsMemoryMB < minGraphicsMemoryMB) return false;
            if (minProcessorCount > 0 && s.processorCount < minProcessorCount) return false;
            if (minProcessorFrequencyMHz > 0 && s.processorFrequencyMHz < minProcessorFrequencyMHz) return false;

            var shortSide = Mathf.Min(s.screenWidth, s.screenHeight);
            if (minScreenShortSide > 0 && shortSide < minScreenShortSide) return false;

            if (osContains != null && osContains.Length > 0)
            {
                bool ok = false;
                foreach (var p in osContains)
                {
                    if (!string.IsNullOrEmpty(p) && s.operatingSystem.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        ok = true; break;
                    }
                }
                if (!ok) return false;
            }

            if (deviceModelContains != null && deviceModelContains.Length > 0)
            {
                bool ok = false;
                foreach (var p in deviceModelContains)
                {
                    if (!string.IsNullOrEmpty(p) && s.deviceModel.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        ok = true; break;
                    }
                }
                if (!ok) return false;
            }

            return true;
        }
    }

    [Serializable]
    public class Settings
    {
        [Tooltip("Unity QualitySettings level index (0..n-1). Will be clamped at runtime.")]
        public int qualityLevel = 0;

        [Tooltip("VSync count (0 = off, 1 = every V-Blank, 2 = every second V-Blank)")]
        public int vSyncCount = 0;

        [Tooltip("Application.targetFrameRate. 0 keeps platform default.")]
        public int targetFrameRate = 60;

        [Header("Timing")]
        public bool overrideFixedDeltaTime = false;
        public float fixedDeltaTime = 0.02f; // 50 Hz

        [Header("Resolution Scaling")]
        public bool useDynamicResolution = false;
        [Range(0.5f, 1.5f)] public float renderScale = 1.0f; // ScalableBufferManager scale
    }

    [Serializable]
    public class Profile
    {
        public string name = "Profile";
        [Tooltip("Higher priority is evaluated first.")]
        public int priority = 0;
        public Rule rule = new Rule();
        public Settings settings = new Settings();
    }

    [Tooltip("Ordered by priority descending at runtime. First match applies.")]
    public List<Profile> profiles = new List<Profile>();

    [Tooltip("Fallback settings when no rule matches.")]
    public Settings defaultSettings = new Settings();
}

public struct DeviceSnapshot
{
    public string deviceModel;
    public string operatingSystem;
    public int systemMemoryMB;
    public int graphicsMemoryMB;
    public int processorCount;
    public int processorFrequencyMHz;
    public int screenWidth;
    public int screenHeight;

    public static DeviceSnapshot Capture()
    {
        return new DeviceSnapshot
        {
            deviceModel = SystemInfo.deviceModel ?? string.Empty,
            operatingSystem = SystemInfo.operatingSystem ?? string.Empty,
            systemMemoryMB = SystemInfo.systemMemorySize,
            graphicsMemoryMB = SystemInfo.graphicsMemorySize,
            processorCount = SystemInfo.processorCount,
            processorFrequencyMHz = SystemInfo.processorFrequency,
            screenWidth = Screen.width,
            screenHeight = Screen.height,
        };
    }

    public override string ToString()
    {
        return $"Model={deviceModel}, OS={operatingSystem}, RAM={systemMemoryMB}MB, VRAM={graphicsMemoryMB}MB, CPU={processorCount}x@{processorFrequencyMHz}MHz, Screen={screenWidth}x{screenHeight}";
    }
}
