#nullable disable
namespace apps.Popups;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class CheckBoxListUC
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
    private TextBlock tbInstructions;
    /// <summary>Panel for custom controls of the caller.</summary>
    public StackPanel spCustomControls;
    private CheckBox chbTickAll;
    private StackPanel spCheckBoxes;
    private Button btnOk;
    private Button btnCancel;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        tbInstructions = new TextBlock { Name = "tbInstructions", TextWrapping = TextWrapping.WrapWholeWords };
        spCustomControls = new StackPanel { Name = "spCustomControls", Orientation = Orientation.Vertical };

        chbTickAll = new CheckBox { Name = "chbTickAll", IsThreeState = false, Margin = new Thickness(0, 0, 0, 20) };
        chbTickAll.Checked += chbTickAll_Checked;
        chbTickAll.Unchecked += chbTickAll_Unchecked;
        spCheckBoxes = new StackPanel { Name = "spCheckBoxes", Orientation = Orientation.Vertical };
        var list = new StackPanel { Orientation = Orientation.Vertical };
        Add(list, chbTickAll, spCheckBoxes);
        var scroll = new ScrollViewer
        {
            VerticalContentAlignment = VerticalAlignment.Top,
            HorizontalContentAlignment = HorizontalAlignment.Left,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollMode = ScrollMode.Auto,
            HorizontalScrollMode = ScrollMode.Auto,
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Content = list
        };

        btnOk = new Button { Name = "btnOk", Content = "OK", Margin = new Thickness(10), Background = new SolidColorBrush(Microsoft.UI.Colors.Yellow) };
        btnOk.Click += OnClickOK;
        btnCancel = new Button { Name = "btnCancel", Margin = new Thickness(10) };
        btnCancel.Click += OnClickCancel;
        XUidResources.Apply(btnCancel, "Cancel");
        var buttons = new Grid();
        Columns(buttons, Auto, Auto);
        Place(buttons, btnOk, 0);
        Place(buttons, btnCancel, 0, 1);

        var root = new Grid();
        Rows(root, Auto, Star(), Auto);
        Place(root, tbInstructions, 0);
        Place(root, spCustomControls, 0);
        Place(root, scroll, 1);
        Place(root, buttons, 2);

        border = new Border { Name = "border", Background = new SolidColorBrush(Microsoft.UI.Colors.White), BorderThickness = new Thickness(2), Child = root };
        Content = border;
    }
}
