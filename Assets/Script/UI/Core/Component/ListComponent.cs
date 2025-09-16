using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

// 数据基类，所有item数据都可继承此类
public class ListWidgetData
{
    // 可扩展通用字段
}

public enum ListLayoutType
{
    Vertical,
    Horizontal
}

// 锚点类型

public enum VerticalAlign
{
    Left,
    Center,
    Right
}

public enum HorizontalAlign
{
    Top,
    Center,
    Bottom
}

//
[RequireComponent(typeof(ScrollRect))]
public class ListComponent : MonoBehaviour
{
#if UNITY_EDITOR
    public int previewItemCount = 10;
    private List<GameObject> previewItems = new List<GameObject>();
#endif

    [HideInInspector]
    public VerticalAlign verticalAlign = VerticalAlign.Left;

    [HideInInspector]
    public HorizontalAlign horizontalAlign = HorizontalAlign.Top;

#if UNITY_EDITOR
    // Preview the list layout in the editor
    public void PreviewListLayout()
    {
        if (Application.isPlaying || itemPrefab == null)
            return;

        if (scrollRect == null)
        {
            scrollRect = GetComponent<ScrollRect>();
            scrollRect.horizontal = layoutType == ListLayoutType.Horizontal;
            scrollRect.vertical = layoutType == ListLayoutType.Vertical;
        }
        // In the editor, automatically find content if it is not initialized
        if (scrollRect != null && content == null)
        {
            content = scrollRect.content;
        }

        if (content == null)
            return;

        ClearPreview();

        // Calculate layout
        int count = Mathf.Max(1, previewItemCount);
        float prefabWidth = itemPrefab.GetComponent<RectTransform>().rect.width;
        float prefabHeight = itemPrefab.GetComponent<RectTransform>().rect.height;
        int rowOrCol = Mathf.Max(1, rowOrColumnCount);
        if (layoutType == ListLayoutType.Vertical)
        {
            int col = rowOrCol;
            int row = Mathf.CeilToInt((float)count / col);
            float contentHeight = padding.y + padding.w + row * prefabHeight + (row - 1) * spacing.y;
            float contentWidth = content.rect.width; // 保持原宽度
            SetContentSizeWithAnchor(content, contentWidth, contentHeight);
            for (int i = 0; i < count; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(itemPrefab);
                go.transform.SetParent(content, false);
                go.hideFlags = HideFlags.DontSave;
                var rt = go.GetComponent<RectTransform>();
                SetItemPosition(rt, i);
                previewItems.Add(go);
            }
        }
        else // Horizontal
        {
            int row = rowOrCol;
            int col = Mathf.CeilToInt((float)count / row);
            float contentWidth = padding.x + padding.z + col * prefabWidth + (col - 1) * spacing.x;
            float contentHeight = content.rect.height; // 保持原高度
            SetContentSizeWithAnchor(content, contentWidth, contentHeight);
            for (int i = 0; i < count; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(itemPrefab);
                go.transform.SetParent(content, false);
                go.hideFlags = HideFlags.DontSave;
                var rt = go.GetComponent<RectTransform>();
                SetItemPosition(rt, i);
                previewItems.Add(go);
            }
        }
    }


    private void ClearPreview()
    {
        foreach (var go in previewItems.Where(g => g != null))
        {
            if (Application.isPlaying)
                Destroy(go);
            else
                DestroyImmediate(go);
        }
        previewItems.Clear();
    }

    private void OnDisable()
    {
        ClearPreview();
    }
#endif

#if UNITY_EDITOR
    [CustomEditor(typeof(ListComponent))]
    public class ListComponentEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var layoutTypeProp = serializedObject.FindProperty("layoutType");
            EditorGUILayout.PropertyField(layoutTypeProp);
            if ((ListLayoutType)layoutTypeProp.enumValueIndex == ListLayoutType.Vertical)
            {
                var verticalAlignProp = serializedObject.FindProperty("verticalAlign");
                EditorGUILayout.PropertyField(verticalAlignProp);
            }
            else
            {
                var horizontalAlignProp = serializedObject.FindProperty("horizontalAlign");
                EditorGUILayout.PropertyField(horizontalAlignProp);
            }
            // 其余字段
            DrawPropertiesExcluding(serializedObject, "verticalAlign", "horizontalAlign", "layoutType", "m_Script");
            serializedObject.ApplyModifiedProperties();
            ListComponent list = (ListComponent)target;
            if (GUILayout.Button("Preview List Layout"))
            {
                list.PreviewListLayout();
            }
        }
    }
#endif

    public GameObject itemPrefab;

    public ListLayoutType layoutType = ListLayoutType.Vertical;

    public int rowOrColumnCount = 1;

    public Vector2 spacing = new Vector2(0, 0);

    public Vector4 padding = new Vector4(0, 0, 0, 0);

    private List<ListWidget> itemPool = new List<ListWidget>();
    private List<ListWidgetData> dataList = new List<ListWidgetData>();
    private RectTransform content;
    private ScrollRect scrollRect;
    private int visibleCount = 0;
    private int totalCount = 0;
    private float itemWidth = 100f;
    private float itemHeight = 100f;

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
        scrollRect.horizontal = layoutType == ListLayoutType.Horizontal;
        scrollRect.vertical = layoutType == ListLayoutType.Vertical;
        content = scrollRect.content;
        scrollRect.onValueChanged.AddListener(OnScroll);
        if (itemPrefab != null)
        {
            var rt = itemPrefab.GetComponent<RectTransform>();
            itemWidth = rt.rect.width;
            itemHeight = rt.rect.height;
        }
    }

    public void SetData(List<ListWidgetData> data)
    {
        dataList = data;
        totalCount = dataList.Count;
        UpdateVisibleCount();
        UpdateItems();
    }

    private void UpdateVisibleCount()
    {
        if (itemPrefab == null || content == null)
            return;

        var viewport = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();
        if (layoutType == ListLayoutType.Vertical)
        {
            int col = rowOrColumnCount > 0 ? rowOrColumnCount : 1;
            int row = Mathf.CeilToInt((float)totalCount / col);
            float contentHeight = padding.y + padding.w + row * itemHeight + (row - 1) * spacing.y;
            float contentWidth = content.rect.width; // 保持原宽度
            SetContentSizeWithAnchor(content, contentWidth, contentHeight);

            int visibleRow = Mathf.CeilToInt(viewport.rect.height / (itemHeight + spacing.y)) + 1;
            visibleCount = visibleRow * col;
        }
        else // Horizontal
        {
            int row = rowOrColumnCount > 0 ? rowOrColumnCount : 1;
            int col = Mathf.CeilToInt((float)totalCount / row);
            float contentWidth = padding.x + padding.z + col * itemWidth + (col - 1) * spacing.x;
            float contentHeight = content.rect.height; // 保持原高度
            SetContentSizeWithAnchor(content, contentWidth, contentHeight);

            int visibleCol = Mathf.CeilToInt(viewport.rect.width / (itemWidth + spacing.x)) + 1;
            visibleCount = visibleCol * row;
        }
        visibleCount = Mathf.Min(visibleCount, totalCount);
    }

    // 设置content尺寸，考虑anchor影响
    private void SetContentSizeWithAnchor(RectTransform rt, float width, float height)
    {
        if (rt == null) return;
        // anchorMin/Max决定sizeDelta的表现，需修正
        float anchorWidth = (rt.anchorMax.x - rt.anchorMin.x) * ((RectTransform)rt.parent).rect.width;
        float anchorHeight = (rt.anchorMax.y - rt.anchorMin.y) * ((RectTransform)rt.parent).rect.height;
        float sizeDeltaX = width - anchorWidth;
        float sizeDeltaY = height - anchorHeight;
        rt.sizeDelta = new Vector2(sizeDeltaX, sizeDeltaY);
    }

    private void UpdateItems()
    {
        if (itemPrefab == null || content == null)
            return;

        // recycle unused items
        while (itemPool.Count > visibleCount)
        {
            var last = itemPool[itemPool.Count - 1];
            if (last != null)
                last.gameObject.SetActive(false);
            itemPool.RemoveAt(itemPool.Count - 1);
        }

        // add new items
        while (itemPool.Count < visibleCount)
        {
            var go = Instantiate(itemPrefab, content);
            go.SetActive(true);
            var widget = go.GetComponent<ListWidget>();
            itemPool.Add(widget);
        }

        // Calculate the first visible item index
        int firstIndex = GetFirstVisibleIndex();
        for (int i = 0; i < itemPool.Count; i++)
        {
            int dataIndex = firstIndex + i;
            if (dataIndex >= 0 && dataIndex < dataList.Count)
            {
                var widget = itemPool[i];
                widget.gameObject.SetActive(true);
                SetItemPosition(widget.transform, dataIndex);
                widget.SetData(dataList[dataIndex]);
            }
            else
            {
                itemPool[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnScroll(Vector2 pos)
    {
        UpdateItems();
    }

    /// <summary>
    /// Gets the index of the first visible item in the list.
    /// </summary>
    /// <returns>The index of the first visible item.</returns>
    private int GetFirstVisibleIndex()
    {
        if (scrollRect == null || content == null)
            return 0;
        var viewport = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();
        Vector2 offset = content.anchoredPosition;
        if (layoutType == ListLayoutType.Vertical)
        {
            int col = rowOrColumnCount > 0 ? rowOrColumnCount : 1;
            float y = offset.y - padding.y;
            int firstRow = Mathf.FloorToInt(y / (itemHeight + spacing.y));
            firstRow = Mathf.Max(0, firstRow);
            return firstRow * col;
        }
        else
        {
            int row = rowOrColumnCount > 0 ? rowOrColumnCount : 1;
            float x = -offset.x - padding.x;
            int firstCol = Mathf.FloorToInt(x / (itemWidth + spacing.x));
            firstCol = Mathf.Max(0, firstCol);
            return firstCol * row;
        }
    }

    /// <summary>
    /// Sets the position of the item.
    /// </summary>
    /// <param name="rt">The RectTransform of the item.</param>
    /// <param name="dataIndex">The index of the item in the data list.</param>
    private void SetItemPosition(RectTransform rt, int dataIndex)
    {
        if (layoutType == ListLayoutType.Vertical)
        {
            int col = rowOrColumnCount > 0 ? rowOrColumnCount : 1;
            int row = dataIndex / col;
            int colIdx = dataIndex % col;
            float x = padding.x + colIdx * (itemWidth + spacing.x);
            float y = -padding.y - row * (itemHeight + spacing.y);

            // Align
            float totalWidth = padding.x + padding.z + col * itemWidth + (col - 1) * spacing.x;
            float viewWidth = scrollRect.viewport != null ? scrollRect.viewport.rect.width : ((RectTransform)scrollRect.transform).rect.width;
            float offsetX = 0f;
            switch (verticalAlign)
            {
                case VerticalAlign.Left:
                    offsetX = 0f;
                    break;
                case VerticalAlign.Center:
                    offsetX = (viewWidth - totalWidth) / 2f;
                    break;
                case VerticalAlign.Right:
                    offsetX = (viewWidth - totalWidth);
                    break;
            }
            x += offsetX;
            float px = rt.pivot.x;
            float py = rt.pivot.y;
            float ax = rt.anchorMin.x; 
            float ay = rt.anchorMin.y;

            float width = rt.rect.width;
            float height = rt.rect.height;

            // Compensate for child pivot and anchor
            float itemOffsetX = (ax * content.rect.width) - (px * width);
            float itemOffsetY = -((1 - ay) * content.rect.height) + ((1 - py) * height);
            rt.anchoredPosition = new Vector2(x - itemOffsetX, y - itemOffsetY);
        }
        else
        {
            int row = rowOrColumnCount > 0 ? rowOrColumnCount : 1;
            int colIdx = dataIndex / row;
            int rowIdx = dataIndex % row;
            float x = padding.x + colIdx * (itemWidth + spacing.x);
            float y = -padding.y - rowIdx * (itemHeight + spacing.y);

            // Align
            float totalHeight = padding.y + padding.w + row * itemHeight + (row - 1) * spacing.y;
            float viewHeight = scrollRect.viewport != null ? scrollRect.viewport.rect.height : ((RectTransform)scrollRect.transform).rect.height;
            float offsetY = 0f;
            switch (horizontalAlign)
            {
                case HorizontalAlign.Top:
                    offsetY = 0f;
                    break;
                case HorizontalAlign.Center:
                    offsetY = (viewHeight - totalHeight) / 2f;
                    break;
                case HorizontalAlign.Bottom:
                    offsetY = viewHeight - totalHeight;
                    break;
            }
            y -= offsetY;
            float px = rt.pivot.x;
            float py = rt.pivot.y;
            float ax = rt.anchorMin.x; 
            float ay = rt.anchorMin.y;

            float width = rt.rect.width;
            float height = rt.rect.height;

            // Compensate for child pivot and anchor
            float itemOffsetX = (ax * content.rect.width) - (px * width);
            float itemOffsetY = -((1 - ay) * content.rect.height) + ((1 - py) * height);
            rt.anchoredPosition = new Vector2(x - itemOffsetX, y - itemOffsetY);
        }
    }
}