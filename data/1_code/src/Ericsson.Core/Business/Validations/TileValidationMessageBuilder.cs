namespace Ericsson.Core.Business.Validations;

public class TileValidationMessageBuilder
{
    public static string BuildTilePropertyName(int tileNo, string propertyName)
    {
        return $"{propertyName} for tile {tileNo}";
    }
        
    public static string BuildTilePropertyNameForStory(int tileNo, string propertyName)
    {
        return $"{propertyName} for story item {tileNo}";
    }
        
    public static string BuildTilePropertyNameForStoryButtons(int tileNo, string propertyName)
    {
        return $"{propertyName} {tileNo} can have up to 3 buttons only.";
    }
    
    public static string BuildPropertyNameForGalleryImageItemBlock(int tileNo, string propertyName)
    {
        return $"{propertyName} for gallery item {tileNo}";
    }
}