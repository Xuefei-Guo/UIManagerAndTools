// Enum for different atlas types
public enum AtlasEnum
{
    Common,
    Setting,
}

// Class to represent a sprite within an atlas
public class AtlasSprite
{
    public AtlasEnum atlasEnum;
    public string spriteName;

    public AtlasSprite(AtlasEnum atlasEnum, string spriteName)
    {
        this.atlasEnum = atlasEnum;
        this.spriteName = spriteName;
    }
}

// Extension methods for AtlasEnum to get resource paths
public static class AtlasEnumExtension
{
    public static string ToPath(this AtlasEnum atlasEnum)
    {
        switch (atlasEnum)
        {
            case AtlasEnum.Common:
                return "UI/Atlas/Common";
            case AtlasEnum.Setting:
                return "UI/Atlas/Setting";
            default:
                return string.Empty;
        }
    }
}