#nullable disable
namespace SunamoUwpApps._sunamo;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.Windows.ApplicationModel.Resources;

/// <summary>Applies .resw property identifiers to elements, the code counterpart of x:Uid.</summary>
internal static class XUidResources
{
    /// <summary>Resource map of all Resources.resw files shipped with this library, including the web controls.</summary>
    internal const string LibraryMap = "SunamoUwpApps/Resources";

    /// <summary>
    /// Applies the identifiers of the hosting application's Resources.resw, overriding values set in code.
    /// Strings of the library fill only the properties which have no value yet.
    /// </summary>
    internal static void Apply(FrameworkElement element, string uid)
    {
        try
        {
            var map = new ResourceManager().MainResourceMap;
            Apply(element, map, LibraryMap + "/" + uid, true);
            Apply(element, map, "Resources/" + uid, false);
        }
        catch (Exception exception)
        {
            DebugLogger.Instance.WriteLine("Resources of " + uid + " were not applied", exception);
        }
    }

    /// <summary>Applies all values of the resource subtree to the element.</summary>
    private static void Apply(FrameworkElement element, ResourceMap map, string path, bool onlyEmpty)
    {
        // The tool tip is nested one level deeper than the other properties, so it is looked up by its full path
        var toolTip = map.TryGetValue(path + "/ToolTipService/ToolTip");
        if (toolTip != null)
        {
            Set(element, "ToolTipService.ToolTip", toolTip.ValueAsString, onlyEmpty);
        }
        var subtree = map.TryGetSubtree(path);
        if (subtree == null)
        {
            return;
        }
        for (uint index = 0; index < subtree.ResourceCount; index++)
        {
            var entry = subtree.GetValueByIndex(index);
            Set(element, entry.Key, entry.Value.ValueAsString, onlyEmpty);
        }
    }

    /// <summary>Sets one property or supported attached property of the element.</summary>
    private static void Set(FrameworkElement element, string name, string value, bool onlyEmpty)
    {
        if (name.Contains("ToolTipService"))
        {
            if (!onlyEmpty || ToolTipService.GetToolTip(element) == null)
            {
                ToolTipService.SetToolTip(element, value);
            }
            return;
        }
        if (name.Contains("AutomationProperties") && name.EndsWith("Name", StringComparison.Ordinal))
        {
            if (!onlyEmpty || string.IsNullOrEmpty(AutomationProperties.GetName(element)))
            {
                AutomationProperties.SetName(element, value);
            }
            return;
        }
        var property = element.GetType().GetProperty(name.Substring(name.LastIndexOf('/') + 1));
        if (property == null || !property.CanWrite)
        {
            DebugLogger.Instance.WriteLine("Unsupported resource property " + name + " of " + element.Name);
            return;
        }
        if (onlyEmpty)
        {
            var current = property.GetValue(element);
            if (current != null && !(current is string text && text.Length == 0))
            {
                return;
            }
        }
        var converted = property.PropertyType == typeof(string) || property.PropertyType == typeof(object)
            ? value
            : XamlBindingHelper.ConvertValue(property.PropertyType, value);
        property.SetValue(element, converted);
    }
}
