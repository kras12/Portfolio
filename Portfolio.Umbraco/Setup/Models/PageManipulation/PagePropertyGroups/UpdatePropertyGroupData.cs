using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;

/// <summary>
/// Represents data required to update an existing property group in an Umbraco content type.
/// Property groups are containers for property types that organize fields in the Umbraco backoffice.
/// </summary>
public class UpdatePropertyGroupData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePropertyGroupData"/> class.
    /// </summary>
    /// <param name="existingAlias">The alias of the existing property group to update.</param>
    /// <param name="newName">The new display name for the property group. If null, the name remains unchanged.</param>
    /// <param name="newSortOrder">The new sort order for the property group. If null, the sort order remains unchanged.</param>
    /// <param name="newPropertyTypes">A collection of new property types to add to this property group. If null, no new property types are added.</param>
    /// <param name="updatePropertyTypes">A collection of existing property types to update within this property group. If null, no property types are updated.</param>
    /// <param name="deletePropertyTypesAliases">A collection of property type aliases to remove from this property group. If null, no property types are deleted.</param>
    public UpdatePropertyGroupData(
        string existingAlias, 
        string? newName = null, 
        int? newSortOrder = null,
        List<CreatePropertyTypeData>? newPropertyTypes = null, 
        List<UpdatePropertyTypeData>? updatePropertyTypes = null, 
        List<string>? deletePropertyTypesAliases = null)
    {
        ExistingAlias = existingAlias;
        NewName = newName;        
        NewSortOrder = newSortOrder;
        NewPropertyTypes = newPropertyTypes ?? [];
        UpdatePropertyTypes = updatePropertyTypes ?? [];
        DeletePropertyTypesAliases = deletePropertyTypesAliases ?? [];
    }

    /// <summary>
    /// Gets the collection of property type aliases to remove from this property group.
    /// An empty collection means no property types should be deleted.
    /// </summary>
    public List<string> DeletePropertyTypesAliases { get; } = [];

    /// <summary>
    /// Gets the alias of the existing property group to update.
    /// </summary>
    public string ExistingAlias { get; }

    /// <summary>
    /// Gets the new display name for the property group.
    /// If null, the name remains unchanged.
    /// </summary>
    public string? NewName { get; }

    /// <summary>
    /// Gets the collection of new property types to add to this property group.
    /// An empty collection means no new property types should be added.
    /// </summary>
    public List<CreatePropertyTypeData> NewPropertyTypes { get; } = [];

    /// <summary>
    /// Gets the new sort order for the property group.
    /// If null, the sort order remains unchanged.
    /// </summary>
    public int? NewSortOrder { get; }

    /// <summary>
    /// Gets the collection of existing property types to update within this property group.
    /// An empty collection means no property types should be updated.
    /// </summary>
    public List<UpdatePropertyTypeData> UpdatePropertyTypes { get; } = [];
}
