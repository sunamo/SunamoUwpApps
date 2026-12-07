#nullable disable
namespace apps.UniversalWebControl;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class OpenInControl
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

    private RadioButton rbNever;
    private RadioButton rbAlways;
    private RadioButton rbPrompt;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        rbNever = CreateOption("rbNever", rbNever_Click);
        rbAlways = CreateOption("rbAlways", rbAlways_Click);
        rbPrompt = CreateOption("rbPrompt", rbPrompt_Click);

        var panel = new StackPanel { Orientation = Orientation.Vertical, Background = new SolidColorBrush(Microsoft.UI.Colors.White), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        Add(panel, rbNever, rbAlways, rbPrompt);
        Content = panel;
    }

    /// <summary>Creates one radio button of the group.</summary>
    private static RadioButton CreateOption(string name, RoutedEventHandler click)
    {
        var option = new RadioButton { Name = name, GroupName = "rbsOpenInNewTab", IsThreeState = false, Padding = new Thickness(5) };
        option.Click += click;
        return option;
    }
}
