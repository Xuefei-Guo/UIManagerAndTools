using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIRebuildCounter : MonoBehaviour
{
    // Per-GameObject phase rebuild counts within this object's subtree
    private readonly Dictionary<GameObject, PhaseCounts> rebuildCounts = new Dictionary<GameObject, PhaseCounts>();

    // Tracks which Graphics have registered dirty callbacks
    private readonly Dictionary<Graphic, GraphicSubscriptions> subscriptions = new Dictionary<Graphic, GraphicSubscriptions>();

    // Whether to include inactive objects when scanning the subtree
    [SerializeField]
    private bool includeInactive = true;

    [System.Serializable]
    public class GameObjectIntEvent : UnityEvent<GameObject, int> { }

    /// <summary>
    /// Read-only view of counted rebuilds per GameObject in this component's subtree.
    /// </summary>
    public IReadOnlyDictionary<GameObject, PhaseCounts> Counts => rebuildCounts;

    private void OnEnable()
    {
        RescanNow();
    }

    // Run once again on the first frame to ensure children are initialized
    private void Start()
    {
        RescanNow();
    }

    private void OnDisable()
    {
        UnsubscribeAll();
    }

    private void OnDestroy()
    {
        UnsubscribeAll();
    }

    // In the Editor: refresh subscriptions when script/values change to avoid manual rescans
    private void OnValidate()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            RescanNow();
        }
#endif
    }

    // Rescan when hierarchy structure changes
    private void OnTransformChildrenChanged()
    {
        RescanNow();
    }

    private void OnTransformParentChanged()
    {
        RescanNow();
    }

    /// <summary>
    /// Scan the subtree for Graphics and update subscriptions to their dirty callbacks.
    /// - Unsubscribe from missing/destroyed Graphics
    /// - Subscribe to newly found Graphics
    /// </summary>
    public void RescanNow()
    {
        var graphics = GetComponentsInChildren<Graphic>(includeInactive);
        _toRemove.Clear();

        foreach (var kv in subscriptions)
        {
            var g = kv.Key;
            if (g == null) { _toRemove.Add(g); continue; }
            bool stillExists = System.Array.IndexOf(graphics, g) >= 0;
            if (!stillExists) _toRemove.Add(g);
        }

        foreach (var g in _toRemove)
        {
            Unsubscribe(g);
        }
        _toRemove.Clear();

        foreach (var g in graphics)
        {
            TrySubscribe(g);
        }
    }

    /// <summary>
    /// Get the de-duplicated total rebuild count for a specific GameObject in this subtree.
    /// </summary>
    public int GetCount(GameObject go)
    {
        if (go == null) return 0;
        return rebuildCounts.TryGetValue(go, out var c) ? c.Total : 0;
    }

    /// <summary>
    /// Get per-phase de-duplicated and raw counts for a specific GameObject.
    /// </summary>
    public PhaseCounts GetPhaseCounts(GameObject go)
    {
        if (go == null) return default;
        return rebuildCounts.TryGetValue(go, out var c) ? c : default;
    }

    /// <summary>
    /// Get the de-duplicated total count summed across this GameObject and all its descendants.
    /// </summary>
    public int GetTotalCountInSubtree()
    {
        int sum = 0;
        foreach (var kv in rebuildCounts)
        {
            if (kv.Key == null) continue;
            // Only count for this node or its descendants
            if (kv.Key == gameObject || kv.Key.transform.IsChildOf(transform))
            {
                sum += kv.Value.Total;
            }
        }
        return sum;
    }

    /// <summary>
    /// Get the raw (non-deduplicated) total count summed across this GameObject and all its descendants.
    /// </summary>
    public int GetTotalRawCountInSubtree()
    {
        int sum = 0;
        foreach (var kv in rebuildCounts)
        {
            if (kv.Key == null) continue;
            if (kv.Key == gameObject || kv.Key.transform.IsChildOf(transform))
            {
                sum += kv.Value.rawTotal;
            }
        }
        return sum;
    }

    /// <summary>
    /// Clear all collected counts (does not change current subscriptions).
    /// </summary>
    public void ResetCounts()
    {
        rebuildCounts.Clear();
    }

    /// <summary>
    /// Try to subscribe to the dirty callbacks of a Graphic.
    /// </summary>
    /// <param name="g">The Graphic to subscribe to.</param>
    private void TrySubscribe(Graphic g)
    {
        if (g == null || subscriptions.ContainsKey(g)) return;
        var go = g.gameObject;

        UnityAction layoutAction = () => Increment(go, Phase.Layout);
        UnityAction verticesAction = () => Increment(go, Phase.Vertices);
        UnityAction materialAction = () => Increment(go, Phase.Material);

        g.RegisterDirtyLayoutCallback(layoutAction);
        g.RegisterDirtyVerticesCallback(verticesAction);
        g.RegisterDirtyMaterialCallback(materialAction);

        subscriptions[g] = new GraphicSubscriptions(layoutAction, verticesAction, materialAction);
    }

    /// <summary>
    /// Unsubscribe from a Graphic's dirty callbacks.
    /// </summary>
    private void Unsubscribe(Graphic g)
    {
        if (g == null) return;
        if (subscriptions.TryGetValue(g, out var sub))
        {
            // try-catch to be resilient when unregistering during editor domain reloads/destroy
            try { g.UnregisterDirtyLayoutCallback(sub.layoutAction); } catch { }
            try { g.UnregisterDirtyVerticesCallback(sub.verticesAction); } catch { }
            try { g.UnregisterDirtyMaterialCallback(sub.materialAction); } catch { }
            subscriptions.Remove(g);
        }
    }

    /// <summary>
    /// Unsubscribe from all subscribed Graphics.
    /// </summary>
    private void UnsubscribeAll()
    {
        _toRemove.Clear();
        foreach (var g in subscriptions.Keys) _toRemove.Add(g);
        foreach (var g in _toRemove) Unsubscribe(g);
        _toRemove.Clear();
    }

    /// <summary>
    /// Increment the rebuild count for a specific GameObject and phase.
    /// </summary>
    private void Increment(GameObject go, Phase phase)
    {
        if (go == null) return;
        if (!rebuildCounts.TryGetValue(go, out var pc)) pc = PhaseCounts.New();
        pc.Increment(phase, Time.frameCount);
        rebuildCounts[go] = pc;
    }

    private readonly List<Graphic> _toRemove = new List<Graphic>(32);

    private readonly struct GraphicSubscriptions
    {
        public readonly UnityAction layoutAction;
        public readonly UnityAction verticesAction;
        public readonly UnityAction materialAction;
        public GraphicSubscriptions(UnityAction layout, UnityAction vertices, UnityAction material)
        {
            layoutAction = layout;
            verticesAction = vertices;
            materialAction = material;
        }
    }

    public enum Phase
    {
        // Layout changed (dimensions/position/hierarchy/etc.)
        Layout,
        // Vertex data changed (geometry rebuild)
        Vertices,
        // Material properties changed (material rebuild)
        Material,
    }

    [System.Serializable]
    public struct PhaseCounts
    {
        // De-duplicated per-phase counts (at most +1 per frame per phase)
        public int layout;
        public int vertices;
        public int material;
        // De-duplicated total rebuilds (at most +1 per frame overall)
        public int total;

        // Raw (non-deduplicated) counts
        public int rawLayout;
        public int rawVertices;
        public int rawMaterial;

        // non-deduplicated total rebuilds
        public int rawTotal;

        // Last frame a total increment occurred
        private int lastFrame;

        // Last frame a layout increment occurred
        private int lastLayoutFrame;

        // Last frame a vertices increment occurred
        private int lastVerticesFrame;
        
        // Last frame a material increment occurred
        private int lastMaterialFrame;

        public int Total => total;
        public int RawTotal => rawTotal;

        public void Increment(Phase phase, int currentFrame)
        {
            // Raw: count every callback occurrence
            switch (phase)
            {
                case Phase.Layout:   rawLayout++;   break;
                case Phase.Vertices: rawVertices++; break;
                case Phase.Material: rawMaterial++; break;
            }
            rawTotal++;

            // De-duplication by frame
            switch (phase)
            {
                case Phase.Layout:
                    if (lastLayoutFrame != currentFrame) { layout++; lastLayoutFrame = currentFrame; }
                    break;
                case Phase.Vertices:
                    if (lastVerticesFrame != currentFrame) { vertices++; lastVerticesFrame = currentFrame; }
                    break;
                case Phase.Material:
                    if (lastMaterialFrame != currentFrame) { material++; lastMaterialFrame = currentFrame; }
                    break;
            }

            if (lastFrame != currentFrame)
            {
                total++;
                lastFrame = currentFrame;
            }
        }

    // Initialize last* to -1 so frame 0 is properly detected as a new frame
        public static PhaseCounts New()
        {
            return new PhaseCounts
            {
                lastFrame = -1,
                lastLayoutFrame = -1,
                lastVerticesFrame = -1,
                lastMaterialFrame = -1,
            };
        }
    }
}
