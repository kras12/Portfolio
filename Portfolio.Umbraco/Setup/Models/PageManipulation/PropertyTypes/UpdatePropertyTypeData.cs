using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;

/// <summary>
/// Represents the configuration data required to update an existing property type in an Umbraco content type.
/// This class enables selective updates to property type attributes while preserving existing values for
/// attributes that don't need to be changed.
/// </summary>
public class UpdatePropertyTypeData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePropertyTypeData"/> class.
    /// </summary>
    /// <param name="existingPropertyAlias">The alias of the existing property type to update.</param>
    /// <param name="newPropertyName">The new display name for the property. If null, the existing name is retained.</param>
    /// <param name="newPropertyDescription">The new description for the property. If null, the existing description is retained.</param>
    /// <param name="newDataTypeAlias">The alias of a new data type for the property. If null, the existing data type is retained.</param>
    /// <param name="newIsMandatory">The new mandatory setting for the property. If null, the existing mandatory setting is retained.</param>
    /// <param name="newSortOrder">The new sort order for the property within its group. If null, the existing sort order is retained.</param>
    /// <param name="newVariations">The new content variation setting for the property. If null, the existing variation setting is retained.</param>
    public UpdatePropertyTypeData(
        string existingPropertyAlias,
        string? newPropertyName = null,
        string? newPropertyDescription = null,
        string? newDataTypeAlias = null,
        bool? newIsMandatory = null,
        int? newSortOrder = null,
        ContentVariation? newVariations = null)
    {
        ExistingPropertyAlias = existingPropertyAlias;
        NewPropertyName = newPropertyName;
        NewPropertyDescription = newPropertyDescription;
        NewDataTypeAlias = newDataTypeAlias;
        NewIsMandatory = newIsMandatory;
        NewSortOrder = newSortOrder;
        NewVariations = newVariations;
    }

    /// <summary>
    /// Gets the alias of the existing property type to update.
    /// This is used to identify the property within its containing property group.
    /// </summary>
    public string ExistingPropertyAlias { get; }

    /// <summary>
    /// Gets the alias of a new data type for the property.
    /// If null, the existing data type is retained.
    /// Common data types include "Textstring", "Richtext editor", "Media Picker", etc.
    /// </summary>
    public string? NewDataTypeAlias { get; } = null;

    /// <summary>
    /// Gets the new mandatory setting for the property.
    /// If null, the existing mandatory setting is retained.
    /// When set to true, the property must have a value before the content can be published.
    /// </summary>
    public bool? NewIsMandatory { get; } = null;

    /// <summary>
    /// Gets the new description for the property.
    /// If null, the existing description is retained.
    /// The description is shown to editors in the Umbraco backoffice.
    /// </summary>
    public string? NewPropertyDescription { get; } = null;

    /// <summary>
    /// Gets the new display name for the property.
    /// If null, the existing name is retained.
    /// The display name is shown to editors in the Umbraco backoffice.
    /// </summary>
    public string? NewPropertyName { get; } = null;

    /// <summary>
    /// Gets the new sort order for the property within its group.
    /// If null, the existing sort order is retained.
    /// Properties are sorted in ascending order by this value.
    /// </summary>
    public int? NewSortOrder { get; } = null;

    /// <summary>
    /// Gets the new content variation setting for the property.
    /// If null, the existing variation setting is retained.
    /// This defines how the property can vary (by culture, segment, or both) for multilingual content.
    /// </summary>
    public ContentVariation? NewVariations { get; } = null;
}
