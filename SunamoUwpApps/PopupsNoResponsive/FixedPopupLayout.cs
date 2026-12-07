#nullable disable
namespace apps.PopupsNoResponsive;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using static SunamoUwpApps._sunamo.CodeUi;

/// <summary>Frame of the popups with fixed size 1024x256.</summary>
internal static class FixedPopupLayout
{
    /// <summary>Wraps the panel into the middle column of the bordered frame.</summary>
    internal static Border Create(StackPanel panel, Windows.UI.Color background)
    {
        var columns = new Grid();
        Rows(columns, Star());
        columns.ColumnDefinitions.Add(CreateSideColumn());
        Columns(columns, new GridLength(512));
        columns.ColumnDefinitions.Add(CreateSideColumn());
        Place(columns, panel, 0, 1);

        var surface = new Grid { Background = new SolidColorBrush(background), Width = 1024, Height = 256 };
        Add(surface, columns);

        return new Border { Name = "border", BorderBrush = new SolidColorBrush(Microsoft.UI.Colors.White), Width = 1024, Height = 256, BorderThickness = new Thickness(2), Child = surface };
    }

    /// <summary>Creates one of the empty side columns.</summary>
    private static ColumnDefinition CreateSideColumn()
    {
        return new ColumnDefinition { Width = new GridLength(256), MinWidth = 256, MaxWidth = 256 };
    }
}
