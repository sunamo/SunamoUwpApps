#nullable disable
namespace apps.Popups;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class ErrorListing
{
    private bool isContentLoaded;

    /// <summary>Builds the content of the control, only once.</summary>
    public void InitializeComponent()
    {
        if (isContentLoaded)
        {
            return;
        }
        isContentLoaded = true;
        BuildUi();
    }

    private Border border;
    private TextBlock tbTitle;
    private TextBlock tbChybovaZprava;
    private TextBlock tbCollapse;
    private ToolTip ttCollapse;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        tbTitle = new TextBlock { Name = "tbTitle", Margin = new Thickness(10), FontSize = 28, FontWeight = FontWeights.Light, TextWrapping = TextWrapping.Wrap, Text = "" };
        tbChybovaZprava = new TextBlock { Name = "tbChybovaZprava", Margin = new Thickness(10, 0, 10, 0), FontSize = 15, FontWeight = FontWeights.SemiLight, TextWrapping = TextWrapping.Wrap, Text = "" };
        tbCollapse = new TextBlock { Name = "tbCollapse", Margin = new Thickness(10, 10, 10, 0), Text = "...", FontSize = 15, FontWeight = FontWeights.SemiLight };
        ttCollapse = new ToolTip { Name = "ttCollapse", FontSize = 10 };
        ToolTipService.SetToolTip(tbCollapse, ttCollapse);

        var ok = new Button { Content = "OK", Width = 90, Margin = new Thickness(10) };
        ok.Click += OnClickOK;
        var buttons = new StackPanel { Margin = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Left, Orientation = Orientation.Horizontal };
        Add(buttons, ok);

        var panel = new StackPanel { Orientation = Orientation.Vertical };
        Add(panel, tbTitle, tbChybovaZprava, tbCollapse, buttons);

        var inner = new Grid();
        Rows(inner, Auto);
        inner.ColumnDefinitions.Add(new ColumnDefinition { MaxWidth = 512, Width = Auto });
        Place(inner, panel, 0);
        var outer = new Grid();
        Add(outer, inner);

        border = new Border { Name = "border", BorderThickness = new Thickness(2), Background = new SolidColorBrush(Microsoft.UI.Colors.White), Child = outer };
        Content = border;
    }
}
