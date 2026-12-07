#nullable disable
namespace apps.UniversalWebControl;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class SunamoBrowserControls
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

    private Grid gridWrapper;
    /// <summary>Button going back.</summary>
    public Button btnBack;
    /// <summary>Button going forward.</summary>
    public Button btnNext;
    /// <summary>Button reloading the page.</summary>
    public Button btnReload;
    /// <summary>Button stopping the loading.</summary>
    public Button btnStopLoading;
    /// <summary>Button with the action of the caller.</summary>
    public Button btnCustom;
    private TextBlock afBtnBack;
    private TextBlock afBtnNext;
    private TextBlock afBtnReload;
    private TextBlock afBtnStopLoading;
    private TextBlock afBtnCustom;
    /// <summary>Search box.</summary>
    public TextBox txtSearch;
    /// <summary>Address bar.</summary>
    public TextBox txtAddress;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        (btnBack, afBtnBack) = CreateToolbarButton("btnBack", "afBtnBack");
        btnBack.Click += btnBack_Click;
        (btnNext, afBtnNext) = CreateToolbarButton("btnNext", "afBtnNext");
        btnNext.Click += btnNext_Click;
        (btnReload, afBtnReload) = CreateToolbarButton("btnReload", "afBtnReload");
        btnReload.Click += btnReload_Click;
        (btnStopLoading, afBtnStopLoading) = CreateToolbarButton("btnStopLoading", "afBtnStopLoading");
        btnStopLoading.Click += btnStopLoading_Click;
        (btnCustom, afBtnCustom) = CreateToolbarButton("btnCustom", "afBtnCustom");

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Background = new SolidColorBrush(Microsoft.UI.Colors.White) };
        Add(buttons, btnBack, btnNext, btnReload, btnStopLoading, btnCustom);

        txtSearch = new TextBox { Name = "txtSearch", VerticalAlignment = VerticalAlignment.Center };
        txtSearch.KeyUp += txtSearch_KeyUp;
        XUidResources.Apply(txtSearch, "txtSearch");

        txtAddress = new TextBox
        {
            Name = "txtAddress",
            HorizontalContentAlignment = HorizontalAlignment.Left,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            TextAlignment = TextAlignment.Left,
            Height = 48,
            Margin = new Thickness(2),
            Padding = new Thickness(2),
            FontSize = 25
        };
        txtAddress.KeyUp += txtAddress_KeyUp;

        gridWrapper = new Grid { Name = "gridWrapper", Background = new SolidColorBrush(Microsoft.UI.Colors.White) };
        Columns(gridWrapper, Star(), Auto);
        Rows(gridWrapper, Auto, Star());
        Place(gridWrapper, buttons, 0);
        Place(gridWrapper, txtSearch, 0, 1);
        Place(gridWrapper, txtAddress, 1, 0, 2);
        Content = gridWrapper;
    }

    /// <summary>Creates a square toolbar button with an icon text block and its localized resources.</summary>
    private static (Button, TextBlock) CreateToolbarButton(string name, string iconName)
    {
        var icon = new TextBlock { Name = iconName };
        var button = new Button { Name = name, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center, Width = 40, Height = 40, Content = icon };
        XUidResources.Apply(button, name);
        return (button, icon);
    }
}
