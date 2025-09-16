using System.Linq;
using UnityEngine;

public static class PerformanceTuner
{
    public static void Apply(PerformanceProfile profile)
    {
        if (profile == null)
        {
            Debug.LogWarning("PerformanceTuner.Apply called with null profile. Skipping.");
            return;
        }

        var snapshot = DeviceSnapshot.Capture();

        // Sort profiles by priority desc, then first match
        var ordered = profile.profiles.OrderByDescending(p => p.priority);
        var chosen = ordered.FirstOrDefault(p => (p?.rule != null) && p.rule.Matches(snapshot));
        var settings = (chosen != null) ? chosen.settings : profile.defaultSettings;

        ApplySettings(settings, snapshot, chosen?.name ?? "Default");
    }

    private static void ApplySettings(PerformanceProfile.Settings s, DeviceSnapshot snapshot, string source)
    {
        // Quality level (clamped)
        int clampedQuality = Mathf.Clamp(s.qualityLevel, 0, QualitySettings.names.Length - 1);
        if (QualitySettings.GetQualityLevel() != clampedQuality)
        {
            QualitySettings.SetQualityLevel(clampedQuality, true);
        }

        // VSync & target FPS
        QualitySettings.vSyncCount = Mathf.Max(0, s.vSyncCount);
        Application.targetFrameRate = s.targetFrameRate;

        // Fixed delta
        if (s.overrideFixedDeltaTime)
        {
            Time.fixedDeltaTime = s.fixedDeltaTime;
        }

        // Dynamic resolution / render scale
        if (s.useDynamicResolution)
        {
            float scale = Mathf.Clamp(s.renderScale, 0.5f, 1.5f);
            try
            {
                var currentW = (int)(snapshot.screenWidth * scale);
                var currentH = (int)(snapshot.screenHeight * scale);
                Screen.SetResolution(currentW, currentH, Screen.fullScreenMode);
            }
            catch { /* Some platforms may not support */ }
        }

        Debug.Log($"[PerformanceTuner] Applied from '{source}'. Device: {snapshot}. Quality={QualitySettings.names[QualitySettings.GetQualityLevel()]}, vSync={QualitySettings.vSyncCount}, targetFPS={Application.targetFrameRate}, fixedDT={(s.overrideFixedDeltaTime ? Time.fixedDeltaTime : -1f)}");
    }
}
