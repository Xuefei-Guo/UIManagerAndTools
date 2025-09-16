
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class AtlasManager
{
    // Atlas information
    private class AtlasInfo
    {
        public AtlasInfo(SpriteAtlas atlas)
        {
            atlasAsset = atlas;
            spriteDict = new Dictionary<string, Sprite>();
            refCount = 0;
        }

        // Atlas asset
        public SpriteAtlas atlasAsset;

        // Cached sprites
        public Dictionary<string, Sprite> spriteDict;

        // Reference count
        public int refCount;

        /// <summary>
        /// Try to get a sprite by name, loading it from the atlas if not already cached.
        /// </summary>
        /// <param name="spriteName"> sprite name </param>
        /// <param name="sprite"> sprite object </param>
        /// <returns> success or not </returns>
        public bool TryGetSprite(string spriteName, out Sprite sprite)
        {
            if (spriteDict.TryGetValue(spriteName, out sprite))
            {
                return true;
            }
            if (atlasAsset != null)
            {
                sprite = atlasAsset.GetSprite(spriteName);
                if (sprite != null)
                {
                    spriteDict[spriteName] = sprite;
                    return true;
                }
            }
            return false;
        }
    }

    // Singleton instance
    private static AtlasManager instance;
    public static AtlasManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new AtlasManager();
            }
            return instance;
        }
    }   

    // AtlasEnum -> AtlasInfo
    private readonly Dictionary<AtlasEnum, AtlasInfo> atlasDict = new();

    // Load atlas and get Sprite
    public Sprite GetSprite(AtlasEnum atlasEnum, string spriteName)
    {
        if (!atlasDict.TryGetValue(atlasEnum, out var info))
        {
            var atlas = Resources.Load<SpriteAtlas>(atlasEnum.ToPath());
            if (atlas == null)
            {
                Debug.LogError($"Failed to load atlas at path: {atlasEnum.ToPath()}");
                return null;
            }
                
            info = new AtlasInfo(atlas);
            atlasDict.Add(atlasEnum, info);
        }

        if (!info.TryGetSprite(spriteName, out var sprite))
        {
            Debug.LogError($"Sprite '{spriteName}' not found in atlas '{atlasEnum}'");
            return null;
        }

        info.refCount++;
        return sprite;
    }

    // Release Sprite (decrease reference count)
    public void ReleaseSprite(AtlasEnum atlasEnum, string spriteName)
    {
        if (atlasDict.TryGetValue(atlasEnum, out var info))
        {
            if(info.spriteDict.ContainsKey(spriteName))
            {
                info.refCount--;
                if (info.refCount <= 0)
                {
                    // Unload atlas resource
                    if (info.atlasAsset != null)
                    {
                        Resources.UnloadAsset(info.atlasAsset);
                    }
                    atlasDict.Remove(atlasEnum);
                }
            }
            else
            {
                Debug.LogWarning($"Attempted to release sprite '{spriteName}' which is not loaded in atlas '{atlasEnum}'.");
            }
        }
        else
        {
            Debug.LogWarning($"Attempted to release atlas '{atlasEnum}' which is not loaded.");
        }
    }

    // Clear all atlases
    public void Clear()
    {
        foreach (var kv in atlasDict)
        {
            if (kv.Value.atlasAsset != null)
            {
                Resources.UnloadAsset(kv.Value.atlasAsset);
            }
        }
        atlasDict.Clear();
    }
}
