using UnityEngine;
using UnityEngine.U2D;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "UI/RichImageProvider")]
public class RichImageProvider : ScriptableObject
{
    // Sprite atlases containing static icons
    // Used to build a name-to-atlas mapping in the editor for quick lookup
    public List<SpriteAtlas> staticAtlases = new List<SpriteAtlas>();

    /// List of dynamic (animated) images defined by name and a sequence of sprites
    public List<DynamicImage> dynamicImages = new List<DynamicImage>();

    [System.Serializable]
    public class DynamicImage
    {
        // Unique name used in <icon=...> to reference this animation
        public string name;

        // Playback frame rate (frames per second)
        public int frameRate = 10;

        // Ordered list of frames for the animation
        public List<Sprite> sprites;
    }

    // Sprite name to SpriteAtlas mapping
    [System.Serializable]
    public class StaticImageEntry
    {
        // Sprite name
        public string name;
        // Atlas that contains the sprite
        public SpriteAtlas atlas;
    }

    // name to SpriteAtlas mapping
    public List<StaticImageEntry> staticImageEntries = new List<StaticImageEntry>();

    // Cached dictionaries for quick lookup at runtime
    private Dictionary<string, DynamicImage> _dynamicDict;

    // Cached dictionary for static sprite name to atlas mapping
    private Dictionary<string, SpriteAtlas> _staticSpriteAtlasDict;

    public void Init()
    {   
        // Initialize the dynamic image name -> entry mapping
        if (_dynamicDict == null)
        {
            _dynamicDict = new Dictionary<string, DynamicImage>();
            foreach (var entry in dynamicImages)
            {
                if (!string.IsNullOrEmpty(entry.name) && entry.sprites != null && entry.sprites.Count > 0)
                    _dynamicDict[entry.name] = entry;
            }
        }
        // Initialize the static sprite name -> atlas mapping
        if (_staticSpriteAtlasDict == null)
        {
            _staticSpriteAtlasDict = new Dictionary<string, SpriteAtlas>();
            foreach (var entry in staticImageEntries)
            {
                if (!string.IsNullOrEmpty(entry.name) && entry.atlas != null && !_staticSpriteAtlasDict.ContainsKey(entry.name))
                {
                    _staticSpriteAtlasDict[entry.name] = entry.atlas;
                }
            }
        }
    }

    /// <summary>
    /// Try to fetch a sprite by name. Resolves static sprites from atlases or dynamic frames from a sequence.
    /// </summary>
    /// <param name="name">Sprite or animation name</param>
    /// <param name="time">Initialization time for dynamic playback anchoring</param>
    /// <param name="sprite">Resolved sprite if found</param>
    /// <param name="isDynamic">True if the name maps to a dynamic animation</param>
    /// <returns>True if a sprite was found; otherwise false</returns>
    public bool TryGetSprite(string name, float time, out Sprite sprite, out bool isDynamic)
    {
        isDynamic = false;
        sprite = null;
        // Check static mapping first (name -> atlas -> sprite)
        if (_staticSpriteAtlasDict != null && _staticSpriteAtlasDict.TryGetValue(name, out var atlas) && atlas != null)
        {
            sprite = atlas.GetSprite(name);
            return sprite != null;
        }

        // Check dynamic mapping (name -> dynamic entry -> frame)
        if (_dynamicDict != null && _dynamicDict.ContainsKey(name))
        {
            isDynamic = true;
            var entry = _dynamicDict[name];
            if (entry.sprites != null && entry.sprites.Count > 0)
            {

                if (entry.frameRate <= 0)
                {
                    sprite = entry.sprites[0];
                    return true;
                }
                int index = (int)((Time.time - time) * entry.frameRate) % entry.sprites.Count;
                sprite = entry.sprites[index];
                return true;
            }
        }
        return false;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // In the Editor, automatically rebuild staticImageEntries from staticAtlases
        // so each sprite name is mapped to its containing atlas
        var newEntries = new List<StaticImageEntry>();
        var nameSet = new HashSet<string>();
        foreach (var atlas in staticAtlases)
        {
            if (atlas == null) continue;
            int count = atlas.spriteCount;
            if (count > 0)
            {
                var sprites = new Sprite[count];
                atlas.GetSprites(sprites);
                foreach (var sprite in sprites)
                {
                    if (sprite != null && !nameSet.Contains(sprite.name))
                    {
                        newEntries.Add(new StaticImageEntry { name = sprite.name.Replace("(Clone)", ""), atlas = atlas });
                        nameSet.Add(sprite.name);
                    }
                }
            }
        }
        staticImageEntries = newEntries;
    }
#endif
}
