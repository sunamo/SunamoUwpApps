namespace SunamoUwpApps._sunamo;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;

/// <summary>Small helpers for composing views in code.</summary>
internal static class CodeUi
{
    /// <summary>Height or width sized to the content.</summary>
    internal static GridLength Auto => GridLength.Auto;

    /// <summary>Proportional height or width.</summary>
    internal static GridLength Star(double value = 1) => new GridLength(value, GridUnitType.Star);

    /// <summary>Adds row definitions with the given heights.</summary>
    internal static void Rows(Grid grid, params GridLength[] heights)
    {
        foreach (var height in heights)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = height });
        }
    }

    /// <summary>Adds column definitions with the given widths.</summary>
    internal static void Columns(Grid grid, params GridLength[] widths)
    {
        foreach (var width in widths)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = width });
        }
    }

    /// <summary>Adds the element to the grid cell.</summary>
    internal static void Place(Grid grid, FrameworkElement element, int row, int column = 0, int columnSpan = 1)
    {
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        Grid.SetColumnSpan(element, columnSpan);
        grid.Children.Add(element);
    }

    /// <summary>Adds the elements to the panel in the given order.</summary>
    internal static void Add(Panel panel, params UIElement[] children)
    {
        foreach (var child in children)
        {
            panel.Children.Add(child);
        }
    }

    /// <summary>Binds the property to the path of the data context or of the source.</summary>
    internal static void Bind(FrameworkElement element, DependencyProperty property, string? path, object? source = null, BindingMode mode = BindingMode.OneWay)
    {
        var binding = new Binding { Mode = mode };
        if (path != null)
        {
            binding.Path = new PropertyPath(path);
        }
        if (source != null)
        {
            binding.Source = source;
        }
        element.SetBinding(property, binding);
    }
}
