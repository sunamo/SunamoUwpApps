#nullable disable
namespace apps.Controls;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using static SunamoUwpApps._sunamo.CodeUi;

/// <summary>List view which builds the row of every item in code.</summary>
internal sealed partial class SelectorHelperItemsListView : ListView
{
    /// <summary>Fills the container with the row bound to the item.</summary>
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);
        // A template set by the caller replaces the default row
        if (ItemTemplate == null && ItemTemplateSelector == null)
        {
            ((ContentControl)element).Content = CreateRow(item);
        }
    }

    /// <summary>Creates two lines of text followed by the three action buttons.</summary>
    private static Grid CreateRow(object item)
    {
        var grid = new Grid { Name = "gridLvItem", DataContext = item };
        Columns(grid, new GridLength(180), Auto, Auto, Auto);

        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Orientation = Orientation.Vertical };
        var row1 = new TextBlock();
        Bind(row1, TextBlock.TextProperty, "Row1");
        var row2 = new TextBlock();
        Bind(row2, TextBlock.TextProperty, "Row2");
        Add(texts, row1, row2);
        Place(grid, texts, 0);

        Place(grid, CreateButton("btnRunOne", "tbRunOne", Microsoft.UI.Colors.White, "btnRunOneVisibility", "RunOneFa", "SelectorHelperListViewCmds.RunOneCommand"), 0, 1);
        Place(grid, CreateButton("btnSaveToClipboard", "tbSaveToClipboard", Microsoft.UI.Colors.White, "btnSaveToClipboardVisibility", "SaveToClipboardFa", "SelectorHelperListViewCmds.SaveToClipboardCmd"), 0, 2);

        var remove = CreateButton("btnRemoveOne", "tbRemoveOne", Microsoft.UI.Colors.Red, "btnRemoveOneVisibility", "RemoveOneFa", "SelectorHelperListViewCmds.RemoveOneCmd");
        remove.Padding = new Thickness(0);
        var removeText = (TextBlock)remove.Content;
        removeText.Margin = new Thickness(0);
        removeText.Padding = new Thickness(0);
        Place(grid, remove, 0, 3);

        return grid;
    }

    /// <summary>Creates one square icon button bound to the item.</summary>
    private static Button CreateButton(string name, string textName, Windows.UI.Color foreground, string visibilityPath, string iconPath, string commandPath)
    {
        var text = new TextBlock { Name = textName, Foreground = new SolidColorBrush(foreground) };
        Bind(text, TextBlock.FontFamilyProperty, "AwesomeFontFamily");
        Bind(text, TextBlock.TextProperty, iconPath);

        var button = new Button
        {
            Name = name,
            Margin = new Thickness(5, 0, 5, 0),
            HorizontalAlignment = HorizontalAlignment.Center,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            Width = 30,
            Height = 30,
            Content = text
        };
        Bind(button, UIElement.VisibilityProperty, visibilityPath);
        Bind(button, Button.CommandParameterProperty, null);
        Bind(button, Button.CommandProperty, commandPath);
        return button;
    }
}
