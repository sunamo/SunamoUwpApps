#nullable disable
namespace apps.PopupsNoResponsive;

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
        tbTitle = new TextBlock { Name = "tbTitle", Margin = new Thickness(10), FontSize = 28, FontWeight = FontWeights.Light, TextWrapping = TextWrapping.Wrap, Text = "", Foreground = new SolidColorBrush(Microsoft.UI.Colors.Black) };
        tbCoZadat = new TextBlock { Name = "tbCoZadat", Margin = new Thickness(10, 0, 10, 0), FontSize = 14.6667, FontWeight = FontWeights.SemiLight, TextWrapping = TextWrapping.Wrap, Text = "Zde zadejte " };
        wtbZadani = new TextBox { Name = "wtbZadani", Margin = new Thickness(10, 5, 10, 0), HorizontalAlignment = HorizontalAlignment.Left, Width = 400, Height = 35 };

        var ok = new Button { Content = "OK", Width = 90, Margin = new Thickness(10) };
        ok.Click += OnClickOK;
        var cancel = new Button { Content = "Cancel", Width = 90, Margin = new Thickness(10) };
        cancel.Click += OnClickCancel;
        var buttons = new StackPanel { Margin = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Left, Orientation = Orientation.Horizontal };
        Add(buttons, ok, cancel);

        var panel = new StackPanel { Orientation = Orientation.Vertical, Width = 512 };
        Add(panel, tbTitle, tbCoZadat, wtbZadani, buttons);

        border = FixedPopupLayout.Create(panel, Microsoft.UI.Colors.White);
        Content = border;
    }
}
