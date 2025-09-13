using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.ElementTypes;

/// <summary>
/// Represents data required to create a new element type in the Umbraco content management system.
/// Element types define the structure and available fields for elements that can be used in block editors, nested content, etc.
/// </summary>
public class CreateElementTypeData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateElementTypeData"/> class.
    /// </summary>
    /// <param name="elementTypeAlias">The unique technical alias for this element type.</param>
    /// <param name="elementTypeName">The display name of this element type shown in the Umbraco backoffice.</param>
    /// <param name="elementTypeDescription">A description of the element type's purpose and usage.</param>
    /// <param name="icon">The icon name to use for this element type in the Umbraco backoffice.</param>
    /// <param name="propertyGroups">A collection of property groups that define the fields available in this element type.</param>
    /// <param name="contentVariation">Defines how content can vary (by culture, segment, or both).</param>
    public CreateElementTypeData(string elementTypeAlias,
                               string elementTypeName,
                               string elementTypeDescription,
                               string icon,
                               List<CreatePropertyGroupData> propertyGroups,
                               ContentVariation contentVariation = ContentVariation.Nothing)
    {
        ElementTypeAlias = elementTypeAlias;
        ElementTypeName = elementTypeName;
        ElementTypeDescription = elementTypeDescription;
        Icon = icon;
        PropertyGroups = propertyGroups;
        ContentVariation = contentVariation;
    }

    /// <summary>
    /// Gets the content variation setting that defines how content can vary (by culture, segment, or both).
    /// This controls multilingual and segment functionality for this element type.
    /// </summary>
    public ContentVariation ContentVariation { get; init; }

    /// <summary>
    /// Gets the unique technical alias for this element type.
    /// This is used as an identifier in code and in the Umbraco database.
    /// </summary>
    public string ElementTypeAlias { get; init; } = "";

    /// <summary>
    /// Gets a description of the element type's purpose and usage.
    /// This appears in the Umbraco backoffice to help editors understand when to use this element type.
    /// </summary>
    public string ElementTypeDescription { get; init; } = "";

    /// <summary>
    /// Gets the display name of this element type shown in the Umbraco backoffice.
    /// </summary>
    public string ElementTypeName { get; init; } = "";

    /// <summary>
    /// Gets the icon name to use for this element type in the Umbraco backoffice.
    /// </summary>
    public string Icon { get; init; } = "";

    /// <summary>
    /// Gets the collection of property groups that define the fields available in this element type.
    /// Property groups organize related properties in the Umbraco backoffice.
    /// </summary>
    public List<CreatePropertyGroupData> PropertyGroups { get; init; } = [];
}
