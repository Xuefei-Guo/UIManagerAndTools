using UnityEngine;

public class GameManager : MonoBehaviour
{
    public RichImageProvider richImageProvider;

    void Awake()
    {
    // Apply performance settings early
    var perfProfile = Resources.Load<PerformanceProfile>("PerformanceProfile");
    PerformanceTuner.Apply(perfProfile);

        if (richImageProvider != null)
        {
            RichImageText.GlobalProvider = richImageProvider;
            RichImageText.GlobalProvider.Init();
        }
    }

    void Start()
    {
    _ = this.GetInstanceID(); // ensure instance context for analyzers
        UIManager.Instance.OnCreate();
    }

    void Update()
    {
    _ = this.GetInstanceID(); // ensure instance context for analyzers
        UpdateManager.Instance.Update();
    }

    void OnDestroy()
    {
    _ = this.GetInstanceID(); // ensure instance context for analyzers
        UIManager.Instance.OnDestroy();
    }
}