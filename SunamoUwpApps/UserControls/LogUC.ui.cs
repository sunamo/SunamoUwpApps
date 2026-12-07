#nullable disable
namespace apps.UserControls;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class LogUC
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

    private Grid gridLog;
    private ScrollViewer lbLogsSV;
    /// <summary>Panel with the log messages.</summary>
    public StackPanel lbLogs;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        var header = new TextBlock { Margin = new Thickness(5, 5, 15, 5), TextWrapping = TextWrapping.WrapWholeWords };
        XUidResources.Apply(header, "tbGridLogHeader");

        lbLogs = new StackPanel { Name = "lbLogs" };
        lbLogsSV = new ScrollViewer { Name = "lbLogsSV", VerticalScrollBarVisibility = ScrollBarVisibility.Visible, VerticalScrollMode = ScrollMode.Enabled, Content = lbLogs };

        gridLog = new Grid { Name = "gridLog" };
        Rows(gridLog, Auto, Star());
        Place(gridLog, header, 0);
        Place(gridLog, lbLogsSV, 1);
        Content = gridLog;
    }
}
