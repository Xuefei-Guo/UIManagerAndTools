using UnityEngine;
using UnityEngine.UI;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine.U2D;
using Unity.VisualScripting;

[AddComponentMenu("UI/RichImageText")]
public class RichImageText : Text
{
    // Offset applied to the reserved character quad.
    public Vector2 iconOffset = Vector2.zero;

    // Global provider used to resolve static/dynamic sprites by name
    public static RichImageProvider GlobalProvider;

    // List of parsed icons in the current text
    private readonly List<IconInfo> _iconInfos = new List<IconInfo>();

    // Child RichImageIcon objects used to render the icons
    private readonly List<RichImageIcon> _iconObjects = new List<RichImageIcon>();

    // Regex that matches an inline icon tag <icon=...>
    private static readonly Regex IconTagRegex = new Regex("<icon=([a-zA-Z0-9_]+)>", RegexOptions.Compiled);

    private struct IconInfo
    {
        // Name of the icon
        public string name;

        // Whether the icon is dynamic
        public bool isDynamic;

        // Index in the rendered string after parsing
        public int charIdx;

        // size of the icon
        public float size;

        // anchored position (local space) for the icon's RectTransform
        public Vector2 position; // record actual icon position
    }

    // Whether we need to sync icon objects in LateUpdate
    private bool _needSyncIcons = false;

    public override string text
    {
        get => base.text;
        set
        {
            if (base.text == value) return;
            base.text = value;
            SetVerticesDirty();
            _needSyncIcons = true;
        }
    }

    protected override void Awake()
    {
        base.Awake();
#if UNITY_EDITOR
    // In the Editor, try to auto-locate and assign a GlobalProvider for convenience
        InitProvider();
#endif
    // Collect existing child RichImageIcon components to avoid duplicate creation
        _iconObjects.Clear();
        foreach (Transform child in transform)
        {
            var icon = child.GetComponent<RichImageIcon>();
            if (icon != null)
            {
                _iconObjects.Add(icon);
            }
        }
    }

#if UNITY_EDITOR
    private static void InitProvider()
    {
        if (GlobalProvider == null)
        {
            var provider = UnityEditor.AssetDatabase.FindAssets("t:RichImageProvider");
            if (provider != null && provider.Length > 0)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(provider[0]);
                GlobalProvider = UnityEditor.AssetDatabase.LoadAssetAtPath<RichImageProvider>(path);
                GlobalProvider.Init();
            }
        }
    }
#endif

    protected override void OnPopulateMesh(VertexHelper toFill)
    {
        if (font == null || string.IsNullOrEmpty(text))
            return;
#if UNITY_EDITOR
        // In the Editor, try to auto-locate and assign a GlobalProvider
        InitProvider();
#endif
        // Parse raw text for <icon=...> tags
        string parsedText = ParseRichText(text, fontSize);
        toFill.Clear();

        // Use TextGenerator to build geometry for the parsed string
        var settings = GetGenerationSettings(rectTransform.rect.size);
        TextGenerator tg = new TextGenerator();
        tg.Populate(parsedText, settings);

        // Copy generated quads into the provided VertexHelper
        IList<UIVertex> verts = tg.verts;
        for (int i = 0; i < verts.Count - 4; i += 4)
        {
            toFill.AddUIVertexQuad(new UIVertex[] { verts[i], verts[i + 1], verts[i + 2], verts[i + 3] });
        }

        // Compute icon target positions (lower-left corner) from the corresponding character quad
        for (int i = 0; i < _iconInfos.Count; ++i)
        {
            var info = _iconInfos[i];
            int quadIdx = info.charIdx * 4;
            if (quadIdx + 3 < verts.Count)
            {
                // Retrieve the lower-left corner from the 4-vertex quad
                Vector3 bl = verts[quadIdx + 3].position;
                // Determine the position and size.
                Vector2 quadPos = (Vector2)bl + iconOffset;
                float quadHeight = fontSize;
                _iconInfos[i] = new IconInfo
                {
                    name = info.name,
                    isDynamic = info.isDynamic,
                    charIdx = info.charIdx,
                    size = quadHeight,
                    position = quadPos
                };
            }
        }
        _needSyncIcons = true;
    }

    /// <summary>
    /// Parses the input string, replacing <icon=...> tags with a full-width space placeholder
    /// Note: Do not allow Rich Text
    /// </summary>
    private string ParseRichText(string rawText, int fontSize)
    {
        _iconInfos.Clear();
        if (string.IsNullOrEmpty(rawText)) return rawText;

        var sb = new System.Text.StringBuilder();
        int idx = 0;
        int renderCharIdx = 0;
        while (idx < rawText.Length)
        {
            var iconMatch = IconTagRegex.Match(rawText, idx);
            if (iconMatch.Success && iconMatch.Index == idx)
            {
                string iconName = iconMatch.Groups[1].Value;
                if (iconName.Contains("<") || iconName.Contains(">"))
                {
                    sb.Append(iconMatch.Value);
                    idx += iconMatch.Length;
                    continue;
                }
                if (GlobalProvider != null && GlobalProvider.TryGetSprite(iconName, 0, out _, out var isDynamic))
                {
                    float size = fontSize;
                    _iconInfos.Add(new IconInfo
                    {
                        name = iconName,
                        isDynamic = isDynamic,
                        size = size,
                        charIdx = renderCharIdx,
                        position = Vector2.zero
                    });
                    sb.Append('　');
                    renderCharIdx++;
                    idx += iconMatch.Length;
                    continue;
                }
                else
                {
                    sb.Append(iconMatch.Value);
                    idx += iconMatch.Length;
                    renderCharIdx += iconMatch.Length;
                    continue;
                }
            }
            sb.Append(rawText[idx]);
            renderCharIdx++;
            idx++;
        }
        return sb.ToString();
    }

    private void SyncIcons()
    {
        // Ensure child objects match the number of icons and update their transforms.
        int validCount = 0;
        for (int i = 0; i < _iconInfos.Count; ++i)
        {
            var info = _iconInfos[i];
            // Create child if needed.
            if (_iconObjects.Count <= validCount)
            {
                var go = new GameObject("Icon", typeof(RectTransform));
                go.transform.SetParent(this.transform, false);
                var icon = go.AddComponent<RichImageIcon>();
                _iconObjects.Add(icon);
            }
            var iconObj = _iconObjects[validCount];
            iconObj.Setup(info.name, info.isDynamic);
            var rect = iconObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(info.size, info.size);
            rect.pivot = new Vector2(0, 0);
            rect.anchoredPosition = info.position;
            validCount++;
        }
        // Destroy any extra child icons.
        while (_iconObjects.Count > validCount)
        {
            DestroyImmediate(_iconObjects[_iconObjects.Count - 1].gameObject);
            _iconObjects.RemoveAt(_iconObjects.Count - 1);
        }
    }



    void LateUpdate()
    {
        if (_needSyncIcons)
        {
            SyncIcons();
            _needSyncIcons = false;
        }
    }
}
