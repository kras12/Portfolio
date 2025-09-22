namespace Portfolio.Umbraco.Setup.Models.PageManipulation.DataTypes;

/// <summary>
/// Represents an item in an Umbraco dropdown list data type.
/// Each item consists of display text shown to editors in the Umbraco backoffice
/// and a corresponding value that is stored in the database.
/// </summary>
public class DropDownItem
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DropDownItem"/> class.
    /// </summary>
    /// <param name="text">The display text shown to editors in the Umbraco backoffice dropdown.</param>
    /// <param name="value">The underlying value stored in the database when this option is selected.</param>
    public DropDownItem(string text, string value)
    {
        Text = text;
        Value = value;
    }

    /// <summary>
    /// Gets the display text that appears in the dropdown list in the Umbraco backoffice.
    /// </summary>
    public string Text { get; init; }

    /// <summary>
    /// Gets the underlying value that is stored in the database when this item is selected.
    /// </summary>
    public string Value { get; init; }
}
