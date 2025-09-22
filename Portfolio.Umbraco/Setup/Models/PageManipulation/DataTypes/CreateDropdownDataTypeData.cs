namespace Portfolio.Umbraco.Setup.Models.PageManipulation.DataTypes;

/// <summary>
/// Represents the data required to create a dropdown data type in Umbraco.
/// This class encapsulates all necessary information for creating a dropdown list with predefined options.
/// </summary>
public class CreateDropdownDataTypeData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDropdownDataTypeData"/> class.
    /// </summary>
    /// <param name="dataTypeName">The name for the dropdown data type that will be created in Umbraco.</param>
    /// <param name="dataTypeDescription">The description for the dropdown data type, providing context about its purpose.</param>
    /// <param name="dropDownItems">The collection of items to be displayed in the dropdown list, each with display text and stored value.</param>
    public CreateDropdownDataTypeData(string dataTypeName, string dataTypeDescription, List<DropDownItem> dropDownItems)
    {
        DataTypeName = dataTypeName;
        DropDownItems = dropDownItems;
        DataTypeDescription = dataTypeDescription;
    }

    /// <summary>
    /// Gets the description of the dropdown data type, providing context for editors about its purpose and usage.
    /// </summary>
    public string DataTypeDescription { get; init; }

    /// <summary>
    /// Gets the name of the dropdown data type, which identifies it in the Umbraco backoffice.
    /// </summary>
    public string DataTypeName { get; init; }

    /// <summary>
    /// Gets the collection of items to be displayed in the dropdown list.
    /// Each item consists of display text shown to editors and an underlying value stored in the database.
    /// </summary>
    public List<DropDownItem> DropDownItems { get; init; }
}
