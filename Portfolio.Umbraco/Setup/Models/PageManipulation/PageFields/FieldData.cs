namespace Portfolio.Umbraco.Setup.Models.PageManipulation.PageFields;

/// <summary>
/// Represents a name-value pair for a field in an Umbraco page.
/// Used for storing field data when creating or updating pages.
/// </summary>
public class FieldData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FieldData"/> class.
    /// </summary>
    /// <param name="fieldName">The name of the field.</param>
    /// <param name="fieldValue">The value of the field.</param>
    public FieldData(string fieldName, string fieldValue)
    {
        FieldName = fieldName;
        FieldValue = fieldValue;
    }

    /// <summary>
    /// Gets the name of the field.
    /// </summary>
    public string FieldName { get; init; }

    /// <summary>
    /// Gets the value of the field.
    /// </summary>
    public string FieldValue { get; init; }
}