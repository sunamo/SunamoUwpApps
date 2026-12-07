#nullable disable
namespace apps.Popups;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class EnterOneValue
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
    private TextBlock tbCoZadat;
    /// <summary>Input of the value.</summary>
    public TextBox wtbZadani;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        tbTitle = new TextBlock { Name = "tbTitle", HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(10), FontSize = 28, FontWeight = FontWeights.Light, TextWrapping = TextWrapping.Wrap, Text = "" };
        tbCoZadat = new TextBlock { Name = "tbCoZadat", HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(10, 0, 10, 0), FontSize = 14.6667, FontWeight = FontWeights.SemiLight, TextWrapping = TextWrapping.Wrap };
        XUidResources.Apply(tbCoZadat, "tbCoZadat");
        wtbZadani = new TextBox { Name = "wtbZadani", Margin = new Thickness(10, 5, 10, 0), HorizontalAlignment = HorizontalAlignment.Stretch };

        var ok = new Button { Content = "OK", HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(10) };
        ok.Click += OnClickOK;
        var cancel = new Button { Content = "Cancel", HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(10) };
        cancel.Click += OnClickCancel;
        XUidResources.Apply(cancel, "Cancel");
        var buttons = new Grid { Margin = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Left };
        Columns(buttons, Star(), Star());
        Place(buttons, ok, 0);
        Place(buttons, cancel, 0, 1);

        var root = new Grid();
        Rows(root, Auto, Auto, Auto, Auto);
        Columns(root, Star());
        Place(root, tbTitle, 0);
        Place(root, tbCoZadat, 1);
        Place(root, wtbZadani, 2);
        Place(root, buttons, 3);

        var scroll = new ScrollViewer
        {
            VerticalScrollMode = ScrollMode.Enabled,
            HorizontalScrollMode = ScrollMode.Enabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = root
        };
        border = new Border { Name = "border", BorderThickness = new Thickness(2), Background = new SolidColorBrush(Microsoft.UI.Colors.White), Child = scroll };
        Content = border;
    }
}
