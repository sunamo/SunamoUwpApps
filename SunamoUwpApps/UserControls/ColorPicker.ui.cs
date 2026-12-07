#nullable disable
namespace apps.UserControls;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class ColorPicker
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

    private TextBlock RTextBlock;
    private Slider RSlider;
    private TextBlock GTextBlock;
    private Slider GSlider;
    private TextBlock BTextBlock;
    private Slider BSlider;
    private TextBlock ATextBlock;
    private Slider ASlider;
    private Rectangle rectColor;
    private TextBox htmlColor;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        var wrap = new VariableSizedWrapGrid { Width = 345, Margin = new Thickness(10, 5, 5, 5) };
        (RTextBlock, RSlider) = AddComponent(wrap, "RTextBlock", "RSlider", 5);
        RSlider.BorderBrush = new SolidColorBrush(Microsoft.UI.Colors.Black);
        (GTextBlock, GSlider) = AddComponent(wrap, "GTextBlock", "GSlider", 5);
        (BTextBlock, BSlider) = AddComponent(wrap, "BTextBlock", "BSlider", 1);
        (ATextBlock, ASlider) = AddComponent(wrap, "ATextBlock", "ASlider", 5);

        rectColor = new Rectangle { Name = "rectColor", Width = 100, Height = 100, Margin = new Thickness(0), HorizontalAlignment = HorizontalAlignment.Left };
        htmlColor = new TextBox { Name = "htmlColor", FontSize = 20, Width = 200, Height = 50, Margin = new Thickness(5) };
        htmlColor.KeyUp += htmlColor_KeyUp_1;
        htmlColor.TextChanged += htmlColor_TextChanged_1;
        var preview = new StackPanel { Orientation = Orientation.Horizontal };
        Add(preview, rectColor, htmlColor);
        Add(wrap, preview);

        var root = new Grid { Margin = new Thickness(0) };
        Add(root, wrap);
        Content = root;
    }

    /// <summary>Adds the label and the slider of one color component.</summary>
    private (TextBlock, Slider) AddComponent(Panel parent, string textName, string sliderName, double largeChange)
    {
        var text = new TextBlock { Name = textName, FontSize = 20, Foreground = new SolidColorBrush(Microsoft.UI.Colors.Black) };
        var slider = new Slider { Name = sliderName, LargeChange = largeChange, Minimum = 0, BorderThickness = new Thickness(1), Maximum = 255, Width = 325, MaxWidth = 325 };
        slider.ValueChanged += Slider_ValueChanged;
        var panel = new StackPanel { Orientation = Orientation.Vertical };
        Add(panel, text, slider);
        Add(parent, panel);
        return (text, slider);
    }
}
