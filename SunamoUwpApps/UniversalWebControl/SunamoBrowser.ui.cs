#nullable disable
namespace apps.UniversalWebControl;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class SunamoBrowser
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

    /// <summary>Command going back.</summary>
    public GoBackCommand cmdGoBackCommand;
    /// <summary>Command going forward.</summary>
    public GoForwardCommand cmdGoForwardCommand;
    /// <summary>Command reloading the page.</summary>
    public ReloadCommand cmdReloadCommand;
    /// <summary>Command stopping the loading.</summary>
    public StopLoadingCommand cmdStopLoadingCommand;
    private Border border;
    private WebView2 webView;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        Resources["cmdGoBackCommand"] = cmdGoBackCommand = new GoBackCommand();
        Resources["cmdGoForwardCommand"] = cmdGoForwardCommand = new GoForwardCommand();
        Resources["cmdReloadCommand"] = cmdReloadCommand = new ReloadCommand();
        Resources["cmdStopLoadingCommand"] = cmdStopLoadingCommand = new StopLoadingCommand();

        webView = new WebView2 { Name = "webView" };
        webView.NavigationStarting += webView_NavigationStarting;
        webView.NavigationCompleted += webView_NavigationCompleted;

        var root = new Grid();
        Rows(root, Star());
        Columns(root, Star());
        Place(root, webView, 0);

        border = new Border { Name = "border", BorderBrush = new SolidColorBrush(Microsoft.UI.Colors.White), BorderThickness = new Thickness(2), Background = new SolidColorBrush(Microsoft.UI.Colors.White), Child = root };
        Content = border;
    }
}
