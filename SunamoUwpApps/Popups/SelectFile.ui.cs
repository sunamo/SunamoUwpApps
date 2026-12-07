#nullable disable
namespace apps.Popups;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class SelectFile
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

    private TextBlock tbSelectedFile;
    private Button btnSelectFile;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        tbSelectedFile = new TextBlock { Name = "tbSelectedFile" };
        btnSelectFile = new Button { Name = "btnSelectFile", Content = "Select", Margin = new Thickness(10) };
        btnSelectFile.Click += btnSelectFile_Click;

        var panel = new StackPanel { Orientation = Orientation.Vertical };
        Add(panel, tbSelectedFile, btnSelectFile);
        Content = panel;
    }
}
