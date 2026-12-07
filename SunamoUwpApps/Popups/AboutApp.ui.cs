#nullable disable
namespace apps.Popups;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class AboutApp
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
    /// <summary>Root grid of the content.</summary>
    public Grid grid;
    private TextBlock tbTitle;
    /// <summary>Description of the application.</summary>
    public TextBlock tbAboutApp;
    private TextBlock tbAnyFeedbackIsWelcome;
    private ItemsControl wg;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        Name = "uc";
        tbTitle = new TextBlock { Name = "tbTitle", Margin = new Thickness(10, 0, 10, 10), FontSize = 28, FontWeight = FontWeights.Light, TextWrapping = TextWrapping.WrapWholeWords, Text = "About app" };
        tbAboutApp = new TextBlock { Name = "tbAboutApp", Margin = new Thickness(10, 0, 10, 10), TextWrapping = TextWrapping.Wrap };
        Bind(tbAboutApp, FrameworkElement.MaxWidthProperty, nameof(Tag), this, BindingMode.TwoWay);
        XUidResources.Apply(tbAboutApp, "tbAboutApp");
        tbAnyFeedbackIsWelcome = new TextBlock { Name = "tbAnyFeedbackIsWelcome", Margin = new Thickness(10, 0, 10, 10), TextWrapping = TextWrapping.WrapWholeWords };
        Bind(tbAnyFeedbackIsWelcome, FrameworkElement.MaxWidthProperty, nameof(Tag), this, BindingMode.TwoWay);
        XUidResources.Apply(tbAnyFeedbackIsWelcome, "tbAnyFeedbackIsWelcome");
        wg = new ItemsControl { Name = "wg" };
        Bind(wg, ItemsControl.ItemsSourceProperty, null);

        var ok = new Button { Content = "OK", Margin = new Thickness(10) };
        ok.Click += OnClickOK;
        var buttons = new StackPanel { Margin = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Left, Orientation = Orientation.Horizontal };
        Add(buttons, ok);

        grid = new Grid { Name = "grid", Background = new SolidColorBrush(Microsoft.UI.Colors.LightBlue) };
        Rows(grid, Auto, Auto, Auto, Auto, Auto);
        Columns(grid, Star());
        Place(grid, tbTitle, 0);
        Place(grid, tbAboutApp, 1);
        Place(grid, tbAnyFeedbackIsWelcome, 2);
        Place(grid, wg, 3);
        Place(grid, buttons, 4);

        border = new Border { Name = "border", Background = new SolidColorBrush(Microsoft.UI.Colors.LightBlue), BorderThickness = new Thickness(2), Child = grid };
        Content = border;
    }
}
