#nullable disable
namespace apps.Controls;

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using static SunamoUwpApps._sunamo.CodeUi;

public partial class SelectorHelperListViewUC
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

    /// <summary>List of the items, it is enough to set ItemsSource.</summary>
    public ListView lv;

    /// <summary>Composes the visual tree.</summary>
    private void BuildUi()
    {
        Name = "uc";
        lv = new SelectorHelperItemsListView { Name = "lv" };
        ScrollViewer.SetHorizontalScrollBarVisibility(lv, ScrollBarVisibility.Disabled);
        Bind(lv, Microsoft.UI.Xaml.Controls.Primitives.Selector.SelectedItemProperty, nameof(SelectedItem), this, BindingMode.TwoWay);
        Content = lv;
    }
}
