namespace apps;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

/// <summary>Shared brushes, merge an instance into the resources of the application.</summary>
public partial class CommonStyles : ResourceDictionary
{
    /// <summary>Fills the dictionary with the brushes.</summary>
    public CommonStyles()
    {
        this["GrayBackgroundBrush"] = CreateBrush(0xE5, 0xE5, 0xE5);
        this["GoogleRedBackgroundBrush"] = CreateBrush(0xD3, 0x48, 0x36);
        this["MicrosoftBlueBackgroundBrush"] = CreateBrush(0x3B, 0x59, 0x98);
        this["FacebookBlueBackgroundBrush"] = CreateBrush(0x3B, 0x59, 0x98);
    }

    /// <summary>Creates an opaque brush.</summary>
    private static SolidColorBrush CreateBrush(byte red, byte green, byte blue)
    {
        return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(0xFF, red, green, blue));
    }
}
