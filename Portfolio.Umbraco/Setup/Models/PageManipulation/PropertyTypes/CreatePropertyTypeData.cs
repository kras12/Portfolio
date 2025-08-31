using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;

/// <summary>
/// Represents the configuration data required to create a new property type in an Umbraco content type.
/// Property types define individual fields that editors can populate with content in the Umbraco backoffice.
/// </summary>
public class CreatePropertyTypeData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePropertyTypeData"/> class.
    /// </summary>
    /// <param name="propertyAlias">The unique technical alias used to identify this property in code and in the database.</param>
    /// <param name="propertyName">The display name shown to editors in the Umbraco backoffice.</param>
    /// <param name="propertyDescription">A helpful description of the property shown to editors in the Umbraco backoffice.</param>
    /// <param name="dataTypeAlias">The alias of an existing Umbraco data type that defines how the property's data is stored and edited.</param>
    /// <param name="mandatory">When true, the property must have a value before the content can be published.</param>
    /// <param name="sortOrder">Determines the order in which this property appears within its property group.</param>
    /// <param name="variations">Defines how this property can vary (by culture, segment, or both) for multilingual content.</param>
    public CreatePropertyTypeData(
        string propertyAlias,
        string propertyName,
        string propertyDescription,
        string dataTypeAlias,
        bool mandatory = false,
        int sortOrder = 0,
        ContentVariation variations = ContentVariation.Nothing)
    {
        PropertyAlias = propertyAlias;
        PropertyName = propertyName;
        PropertyDescription = propertyDescription;
        DataTypeAlias = dataTypeAlias;
        Mandatory = mandatory;
        SortOrder = sortOrder;
        Variations = variations;
    }

    /// <summary>
    /// Gets the alias of an existing Umbraco data type that defines how the property's data is stored and edited.
    /// Common data types include "Textstring", "Richtext editor", "Media Picker", etc.
    /// </summary>
    public string DataTypeAlias { get; }

    /// <summary>
    /// Gets a value indicating whether the property must have a value before the content can be published.
    /// </summary>
    public bool Mandatory { get; }

    /// <summary>
    /// Gets the unique technical alias used to identify this property in code and in the database.
    /// </summary>
    public string PropertyAlias { get; }
    /// <summary>
    /// Gets a helpful description of the property shown to editors in the Umbraco backoffice.
    /// </summary>
    public string PropertyDescription { get; }
    /// <summary>
    /// Gets the display name shown to editors in the Umbraco backoffice.
    /// </summary>
    public string PropertyName { get; }

    /// <summary>
    /// Gets the order in which this property appears within its property group.
    /// Properties are sorted in ascending order by this value.
    /// </summary>
    public int SortOrder { get; }

    /// <summary>
    /// Gets the content variation setting that defines how this property can vary 
    /// (by culture, segment, or both) for multilingual content.
    /// The default is ContentVariation.Nothing, meaning no variation.
    /// </summary>
    public ContentVariation Variations { get; } = ContentVariation.Nothing;
}
