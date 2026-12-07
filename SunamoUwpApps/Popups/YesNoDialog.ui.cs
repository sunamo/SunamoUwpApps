#nullable disable
namespace apps.Popups;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class YesNoDialog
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
    private TextBlock tbPromptMessage;
    private Button btnYes;
    private Button btnNo;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        tbPromptMessage = new TextBlock { Name = "tbPromptMessage", TextWrapping = TextWrapping.Wrap };
        btnYes = new Button { Name = "btnYes", Foreground = new SolidColorBrush(Microsoft.UI.Colors.Green), HorizontalAlignment = HorizontalAlignment.Center };
        btnYes.Click += btnYes_Click;
        btnNo = new Button { Name = "btnNo", Foreground = new SolidColorBrush(Microsoft.UI.Colors.Red), HorizontalAlignment = HorizontalAlignment.Center };
        btnNo.Click += btnNo_Click;

        var buttons = new Grid();
        Columns(buttons, Star(50), Star(50));
        Place(buttons, btnYes, 0);
        Place(buttons, btnNo, 0, 1);

        var root = new Grid();
        Rows(root, Auto, Auto);
        Columns(root, Auto);
        Place(root, tbPromptMessage, 0);
        Place(root, buttons, 1);

        border = new Border { Name = "border", BorderThickness = new Thickness(2), Background = new SolidColorBrush(Microsoft.UI.Colors.White), Child = root };
        Content = border;
    }
}
