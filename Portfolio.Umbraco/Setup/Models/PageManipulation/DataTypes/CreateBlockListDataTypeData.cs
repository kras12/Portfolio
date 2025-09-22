namespace Portfolio.Umbraco.Setup.Models.PageManipulation.DataTypes;

/// <summary>
/// Represents data required to create a new Block List data type in the Umbraco content management system.
/// Block List data types define the structure and behavior of block-based content editors in Umbraco.
/// </summary>
public class CreateBlockListDataTypeData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateBlockListDataTypeData"/> class.
    /// </summary>
    /// <param name="dataTypeAlias">The unique technical alias for this Block List data type, used as an identifier in code and the Umbraco database.</param>
    /// <param name="dataTypeName">The display name of this Block List data type shown in the Umbraco backoffice.</param>
    /// <param name="dataTypeDescription">A description of the Block List data type's purpose and usage, which appears in the Umbraco backoffice.</param>
    /// <param name="elementTypeAlias">The alias of the element type to be used in this Block List data type, which defines the fields and structure available in each block instance.</param>
    /// <param name="labelPropertyAliasPattern">The pattern that defines how blocks will be labeled in the Umbraco backoffice editor. Uses Umbraco's property alias pattern syntax such as {=propertyAlias} or {umbLink: propertyAlias}.</param>

    public CreateBlockListDataTypeData(string dataTypeAlias, string dataTypeName, string dataTypeDescription, string elementTypeAlias, string labelPropertyAliasPattern)
    {
        DataTypeAlias = dataTypeAlias;
        DataTypeDescription = dataTypeDescription;
        DataTypeName = dataTypeName;
        ElementTypeAlias = elementTypeAlias;
        LabelPropertyAliasPattern = labelPropertyAliasPattern;
    }

    /// <summary>
    /// Gets or sets the unique technical alias for this Block List data type.
    /// This is used as an identifier in code and in the Umbraco database.
    /// </summary>
    public string DataTypeAlias { get; init; }

    /// <summary>
    /// Gets or sets a description of the Block List data type's purpose and usage.
    /// This appears in the Umbraco backoffice to help editors understand when to use this data type.
    /// </summary>
    public string DataTypeDescription { get; init; }

    /// <summary>
    /// Gets or sets the display name of this Block List data type shown in the Umbraco backoffice.
    /// </summary>
    public string DataTypeName { get; init; }

    /// <summary>
    /// Gets or sets the alias of the element type to be used in this Block List data type.
    /// The element type defines the fields and structure available in each block instance.
    /// </summary>
    public string ElementTypeAlias { get; init; }

    /// <summary>
    /// Gets or sets the pattern that defines how blocks will be labeled in the Umbraco backoffice editor.
    /// Uses Umbraco's property alias pattern syntax such as {=propertyAlias} or {umbLink: propertyAlias}.
    /// </summary>
    public string LabelPropertyAliasPattern { get; init; }
}
