namespace Portfolio.Umbraco.Setup.Models.PageManipulation.Templates;

/// <summary>
/// Represents data required to create or reference a template in the Umbraco content management system.
/// Templates define the HTML layout and structure for content pages in Umbraco.
/// </summary>
public class TemplateData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TemplateData"/> class.
    /// </summary>
    /// <param name="name">The display name of the template as shown in the Umbraco backoffice.</param>
    /// <param name="alias">The unique technical alias used to identify this template in code and in the Umbraco database.</param>
    /// <param name="filePath">The file path where the template's Razor view is located in the project.</param>
    public TemplateData(string name, string alias, string filePath)
    {
        Name = name;
        Alias = alias;
        FilePath = filePath;
    }

    /// <summary>
    /// Gets the unique technical alias used to identify this template in code and in the Umbraco database.
    /// The alias is used when associating templates with content types and for template lookup operations.
    /// </summary>
    public string Alias { get; }

    /// <summary>
    /// Gets the file path where the template's Razor view is located in the project.
    /// When a template is created, the content of this file will be imported into Umbraco.
    /// </summary>
    /// <remarks>
    /// The file must exist at this location for template creation to succeed.
    /// Typically, this points to a .cshtml file in the Views folder.
    /// </remarks>
    public string FilePath { get; }

    /// <summary>
    /// Gets the display name of the template as shown in the Umbraco backoffice.
    /// This name helps editors identify the template when managing content.
    /// </summary>
    public string Name { get; }
}