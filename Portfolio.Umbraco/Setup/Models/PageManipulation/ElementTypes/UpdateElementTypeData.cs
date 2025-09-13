using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.ElementTypes;

/// <summary>
/// Represents data required to update an existing element type in the Umbraco content management system.
/// This class allows for selective updates to element type properties while leaving other properties unchanged.
/// </summary>
public class UpdateElementTypeData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateElementTypeData"/> class.
    /// </summary>
    /// <param name="elementTypeAlias">The alias of the existing element type to update.</param>
    /// <param name="elementTypeName">The new display name for the element type. If null, the existing name is retained.</param>
    /// <param name="elementTypeDescription">The new description for the element type. If null, the existing description is retained.</param>
    /// <param name="contentVariation">The new content variation setting that defines how content can vary (by culture, segment, or both).
    /// If null, the existing variation setting is retained.</param>
    /// <param name="icon">The new icon name for this element type in the Umbraco backoffice. 
    /// If null, the existing icon is retained.</param>
    /// <param name="newPropertyGroups">A collection of new property groups to add to this element type.
    /// If empty, no new property groups are added.</param>
    /// <param name="updatePropertyGroups">A collection of existing property groups to update within this element type.
    /// If empty, no existing property groups are updated.</param>
    /// <param name="deletePropertyGroupsAliases">A collection of property group aliases to remove from this element type.
    /// If empty, no property groups are removed.</param>
    public UpdateElementTypeData(
        string elementTypeAlias,
        string? elementTypeName = null,
        string? elementTypeDescription = null,
        ContentVariation? contentVariation = null,
        string? icon = null,
        List<CreatePropertyGroupData>? newPropertyGroups = null,
        List<UpdatePropertyGroupData>? updatePropertyGroups = null,
        List<string>? deletePropertyGroupsAliases = null)
    {
        ElementTypeAlias = elementTypeAlias;
        ElementTypeName = elementTypeName;
        ElementTypeDescription = elementTypeDescription;
        ContentVariation = contentVariation;
        Icon = icon;

        NewPropertyGroups = newPropertyGroups ?? [];
        UpdatePropertyGroups = updatePropertyGroups ?? [];
        DeletePropertyGroupsAliases = deletePropertyGroupsAliases ?? [];
    }

    /// <summary>
    /// Gets the new content variation setting that defines how content can vary (by culture, segment, or both).
    /// If null, the existing variation setting is retained.
    /// </summary>
    public ContentVariation? ContentVariation { get; }

    /// <summary>
    /// Gets the collection of property group aliases to remove from this element type.
    /// An empty collection means no property groups will be removed.
    /// </summary>
    public List<string> DeletePropertyGroupsAliases { get; } = [];

    /// <summary>
    /// Gets the alias of the existing element type to update.
    /// This is required to identify the element type in the Umbraco content type service.
    /// </summary>
    public string ElementTypeAlias { get; } = "";

    /// <summary>
    /// Gets the new description for the element type.
    /// If null, the existing description is retained.
    /// </summary>
    public string? ElementTypeDescription { get; }

    /// <summary>
    /// Gets the new display name for the element type.
    /// If null, the existing name is retained.
    /// </summary>
    public string? ElementTypeName { get; }

    /// <summary>
    /// Gets the new icon name for this element type in the Umbraco backoffice.
    /// If null, the existing icon is retained.
    /// </summary>
    public string? Icon { get; }

    /// <summary>
    /// Gets the collection of new property groups to add to this element type.
    /// An empty collection means no new property groups will be added.
    /// </summary>
    public List<CreatePropertyGroupData> NewPropertyGroups { get; } = [];

    /// <summary>
    /// Gets the collection of existing property groups to update within this element type.
    /// An empty collection means no existing property groups will be updated.
    /// </summary>
    public List<UpdatePropertyGroupData> UpdatePropertyGroups { get; } = [];
}
