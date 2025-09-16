using UnityEngine;

// Attach this to a bootstrap GameObject or call EnsureApplied() from GameManager
public class PerformanceBootstrap : MonoBehaviour
{
    [Tooltip("Profile to apply. If null, will try Resources.Load<PerformanceProfile>(\"PerformanceProfile\").")]
    public PerformanceProfile profile;

    [Tooltip("Apply on Awake.")]
    public bool applyOnAwake = true;

    public void Awake()
    {
        if (applyOnAwake)
        {
            EnsureApplied();
        }
    }

    public void EnsureApplied()
    {
        if (profile == null)
        {
            profile = Resources.Load<PerformanceProfile>("PerformanceProfile");
        }

        PerformanceTuner.Apply(profile);
    }
}
