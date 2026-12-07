#nullable disable
namespace apps.Popups;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class WebBrowser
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
    private Button btnBack;
    private ToolTip ttBtnBack;
    private Button btnNext;
    private ToolTip ttBtnNext;
    private Button btnReload;
    private ToolTip ttBtnReload;
    private Button btnHome;
    private ToolTip ttBtnHome;
    private Button btnCustom;
    private ToolTip ttBtnCustom;
    private Button btnClose;
    private ToolTip ttBtnClose;
    private TextBox txtAddress;
    private WebView2 webView;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        (btnBack, ttBtnBack) = CreateToolbarButton("btnBack", "ttBtnBack", btnBack_Click_1);
        (btnNext, ttBtnNext) = CreateToolbarButton("btnNext", "ttBtnNext", btnNext_Click_1);
        (btnReload, ttBtnReload) = CreateToolbarButton("btnReload", "ttBtnReload", btnReload_Click_1);
        (btnHome, ttBtnHome) = CreateToolbarButton("btnHome", "ttBtnHome", btnHome_Click_1);
        (btnCustom, ttBtnCustom) = CreateToolbarButton("btnCustom", "ttBtnCustom", btnCustom_Click_1);
        (btnClose, ttBtnClose) = CreateToolbarButton("btnClose", "ttBtnClose", btnClose_Click_1);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        Add(buttons, btnBack, btnNext, btnReload, btnHome, btnCustom, btnClose);

        txtAddress = new TextBox { Name = "txtAddress", Height = 48, Margin = new Thickness(2), HorizontalAlignment = HorizontalAlignment.Stretch, Padding = new Thickness(2), Text = "", FontSize = 25 };
        txtAddress.KeyUp += TextBox_KeyUp_1;

        var toolbar = new Grid();
        Columns(toolbar, Auto, Star());
        Place(toolbar, buttons, 0);
        Place(toolbar, txtAddress, 0, 1);

        webView = new WebView2 { Name = "webView", HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch };

        var root = new Grid();
        Columns(root, Star());
        Rows(root, new GridLength(50), Star());
        Place(root, toolbar, 0);
        Place(root, webView, 1);

        border = new Border { Name = "border", Background = new SolidColorBrush(Microsoft.UI.Colors.White), BorderThickness = new Thickness(2), Child = root };
        Content = border;
    }

    /// <summary>Creates a square toolbar button with an empty tool tip.</summary>
    private static (Button, ToolTip) CreateToolbarButton(string name, string toolTipName, RoutedEventHandler click)
    {
        var button = new Button { Name = name, BorderBrush = new SolidColorBrush(Microsoft.UI.Colors.Black), Margin = new Thickness(2), Padding = new Thickness(0), Width = 48, Height = 48 };
        button.Click += click;
        var toolTip = new ToolTip { Name = toolTipName };
        ToolTipService.SetToolTip(button, toolTip);
        return (button, toolTip);
    }
}
