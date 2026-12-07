#nullable disable
namespace apps.UserControls;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class UpDownNumeric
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

    private Button btnDecrement;
    private TextBox txtValue;
    private Button btnIncrement;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        btnDecrement = new Button { Name = "btnDecrement", Content = new TextBlock { FontWeight = FontWeights.Bold, Text = "-" } };
        btnDecrement.Click += btnDecrement_Click_1;
        txtValue = new TextBox { Name = "txtValue" };
        txtValue.TextChanged += txtValue_TextChanged_1;
        btnIncrement = new Button { Name = "btnIncrement", Content = new TextBlock { FontWeight = FontWeights.Bold, Text = "+" } };
        btnIncrement.Click += btnIncrement_Click_1;

        var panel = new StackPanel { Orientation = Orientation.Horizontal };
        Add(panel, btnDecrement, txtValue, btnIncrement);
        Content = panel;
    }
}
