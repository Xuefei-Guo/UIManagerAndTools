
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UnityEngine.UI
{
    [AddComponentMenu("UI/EnhancedText", 100)]
    public class EnhancedText : Text
    {
        [SerializeField]
        private bool m_AutoFontSize = true;
        public bool AutoFontSize
        {
            get => m_AutoFontSize;
            set { m_AutoFontSize = value; SetAllDirty(); }
        }

        [SerializeField]
        private List<int> m_FontSizeOptions;
        public List<int> FontSizeOptions
        {
            get => m_FontSizeOptions;
            set { m_FontSizeOptions = value; SetAllDirty(); }
        }

        [SerializeField]
        private bool m_EllipsisEnabled = true;
        public bool EllipsisEnabled
        {
            get => m_EllipsisEnabled;
            set { m_EllipsisEnabled = value; SetAllDirty(); }
        }

        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            if (font == null)
                return;

            // ensure font size options are sorted descending
            if (m_FontSizeOptions != null && m_FontSizeOptions.Count > 1)
                m_FontSizeOptions.Sort((a, b) => b.CompareTo(a));

            Vector2 extents = rectTransform.rect.size;

            // check if original font size and text exceed bounds
            var checkSettings = GetGenerationSettings(extents);
            checkSettings.fontSize = fontSize;
            checkSettings.resizeTextForBestFit = false;
            checkSettings.resizeTextMinSize = fontSize;
            checkSettings.resizeTextMaxSize = fontSize;
            checkSettings.updateBounds = true;

            bool needAdapt = false;
            cachedTextGeneratorForLayout.Populate(text, checkSettings);
            int lineCount = cachedTextGeneratorForLayout.lineCount;
            if (lineCount <= 1)
            {
                // single line: adapt if width or height exceeds
                if (cachedTextGeneratorForLayout.GetPreferredWidth(text, checkSettings) > extents.x + 0.01f ||
                    cachedTextGeneratorForLayout.GetPreferredHeight(text, checkSettings) > extents.y + 0.01f)
                    needAdapt = true;
            }
            else
            {
                // multi-line: only check height
                if (cachedTextGeneratorForLayout.GetPreferredHeight(text, checkSettings) > extents.y + 0.01f)
                    needAdapt = true;
            }

            int bestFontSize = fontSize;
            bool foundFontSize = false;
            if (needAdapt && m_AutoFontSize && m_FontSizeOptions != null && m_FontSizeOptions.Count > 0)
            {
                foreach (var size in m_FontSizeOptions)
                {
                    var settings = GetGenerationSettings(extents);
                    settings.fontSize = size;
                    settings.resizeTextForBestFit = false;
                    settings.resizeTextMinSize = size;
                    settings.resizeTextMaxSize = size;
                    settings.updateBounds = true;
                    settings.richText = supportRichText;
                    cachedTextGeneratorForLayout.Populate(text, settings);
                    bestFontSize = size;
                    if (cachedTextGeneratorForLayout.GetPreferredHeight(text, settings) <= extents.y + 0.01f)
                    {
                        foundFontSize = true;
                        break;
                    }
                }
            }

            var meshSettings = GetGenerationSettings(extents);
            meshSettings.fontSize = bestFontSize;
            meshSettings.resizeTextForBestFit = false;
            meshSettings.resizeTextMinSize = bestFontSize;
            meshSettings.resizeTextMaxSize = bestFontSize;
            meshSettings.updateBounds = false;

            TextGenerator generator = new TextGenerator();
            generator.Populate(text, meshSettings);
            IList<UIVertex> verts = generator.verts;
            float unitsPerPixel = 1 / pixelsPerUnit;
            int vertCount = verts.Count;

            // find the ellipsis quad start index
            int ellipsisQuadStart = -1;
            if (needAdapt && !foundFontSize && m_EllipsisEnabled && !string.IsNullOrEmpty(text))
            {
                var lines = generator.lines;
                if (lines != null && lines.Count > 0)
                {
                    // calculate the number of visible quads in the last line
                    int maxVisibleQuad = vertCount / 4;
                    // reverse iterate over quads to find the last line's visible quads
                    for (int q = vertCount / 4 - 1; q >= 0; --q)
                    {
                        // calculate the bottom y position of the current quad
                        float minY = verts[q * 4].position.y;
                        for (int j = 1; j < 4; ++j)
                        {
                            if (verts[q * 4 + j].position.y < minY)
                                minY = verts[q * 4 + j].position.y;
                        }
                        // if the current quad is below the visible area, we stop
                        if (minY < -extents.y / 2 - 0.01f)
                        {
                            maxVisibleQuad = q;
                            break;
                        }
                    }
                    ellipsisQuadStart = maxVisibleQuad;
                }
            }

            toFill.Clear();
            if (vertCount > 0)
            {
                Vector2 roundingOffset = new Vector2(verts[0].position.x, verts[0].position.y) * unitsPerPixel;
                roundingOffset = PixelAdjustPoint(roundingOffset) - roundingOffset;
                UIVertex[] tempVerts = new UIVertex[4];
                int quadCount = vertCount / 4;

                if (ellipsisQuadStart >= 0)
                {
                    // Generate ellipsis quad
                    var ellipsisChar = '\u2026';
                    var ellipsisGen = new TextGenerator();
                    ellipsisGen.Populate(ellipsisChar.ToString(), meshSettings);
                    var ellipsisVerts = ellipsisGen.verts;
                    // if the rect is too small, ellipsisVerts could be empty
                    if (ellipsisVerts.Count > 0)
                    {
                        float ellipsisWidth = ellipsisVerts[1].position.x - ellipsisVerts[0].position.x;
                        // Find the start index of the quads to replace
                        int replaceStart = GetReplaceStart(verts, ellipsisQuadStart, ellipsisWidth);
                        for (int q = 0; q < replaceStart; ++q)
                        {
                            for (int j = 0; j < 4; ++j)
                            {
                                tempVerts[j] = verts[q * 4 + j];
                                tempVerts[j].position *= unitsPerPixel;
                                tempVerts[j].position.x += roundingOffset.x;
                                tempVerts[j].position.y += roundingOffset.y;
                            }
                            toFill.AddUIVertexQuad(tempVerts);
                        }

                        // Calculate the offset to align the ellipsis
                        Vector3 offset = verts[replaceStart * 4 + 3].position - ellipsisVerts[3].position;
                        for (int j = 0; j < 4; ++j)
                        {
                            tempVerts[j] = ellipsisVerts[j];
                            tempVerts[j].position += offset;
                            tempVerts[j].position *= unitsPerPixel;
                            tempVerts[j].position.x += roundingOffset.x;
                            tempVerts[j].position.y += roundingOffset.y;
                            tempVerts[j].color = color;
                        }
                        toFill.AddUIVertexQuad(tempVerts);
                        return;
                    }
                }

                // Generate quads for the visible characters
                for (int q = 0; q < quadCount; ++q)
                {

                    for (int j = 0; j < 4; ++j)
                    {
                        tempVerts[j] = verts[q * 4 + j];
                        tempVerts[j].position *= unitsPerPixel;
                        tempVerts[j].position.x += roundingOffset.x;
                        tempVerts[j].position.y += roundingOffset.y;
                    }
                    toFill.AddUIVertexQuad(tempVerts);
                }
            }
        }

        /// <summary>
        /// Find the start index of the quads to replace for the ellipsis.
        /// </summary>
        static int GetReplaceStart(IList<UIVertex> verts, int q, float ellipsisWidth)
        {
            float sumWidth = 0f;
            int replaceStart = q;
            bool find = false;
            for (int k = q - 1; k >= 0; --k)
            {
                float left = verts[k * 4 + 0].position.x;
                float right = verts[k * 4 + 1].position.x;
                float w = right - left;
                sumWidth += w;
                if (sumWidth >= ellipsisWidth)
                {
                    replaceStart = k;
                    find = true;
                    break;
                }
            }
            return find ? replaceStart : 0;
        }
    }
}