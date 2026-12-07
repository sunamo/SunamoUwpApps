#nullable disable
namespace apps.Controls;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class SuMenuItem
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

    private Button btn;
    private Grid gridButtonContent;
    private Border txtIconBorder;
    private TextBlock txtIcon;
    private TextBlock txtText;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        txtIcon = new TextBlock { Name = "txtIcon", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        // The wrapper is needed to center the text block
        txtIconBorder = new Border { Name = "txtIconBorder", BorderBrush = new SolidColorBrush(Microsoft.UI.Colors.Yellow), BorderThickness = new Thickness(0), Child = txtIcon };
        txtText = new TextBlock { Name = "txtText", VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };

        gridButtonContent = new Grid { Name = "gridButtonContent", HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        Columns(gridButtonContent, Auto, Star());
        Rows(gridButtonContent, Auto);
        Place(gridButtonContent, txtIconBorder, 0);
        Place(gridButtonContent, txtText, 0, 1);

        btn = new Button
        {
            Name = "btn",
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Left,
            VerticalContentAlignment = VerticalAlignment.Top,
            Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
            Content = gridButtonContent
        };
        Content = btn;
    }
}
