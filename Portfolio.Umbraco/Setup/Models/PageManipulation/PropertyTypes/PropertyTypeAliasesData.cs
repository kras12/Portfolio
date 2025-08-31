namespace Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;

/// <summary>
/// Contains constant string identifiers for standard property types used throughout the Umbraco setup process.
/// These constants provide a centralized reference for property aliases, ensuring consistency and preventing typos
/// when creating or updating content types and their properties.
/// </summary>
public static class PropertyTypeAliasesData
{
    /// <summary>
    /// Represents the property alias for the main content of a page.
    /// This property typically stores rich text content that forms the body of a page.
    /// </summary>
    public const string PageContent = "pageContent";

    /// <summary>
    /// Represents the property alias for the title of a page.
    /// This property typically stores the main heading text that appears at the top of a page.
    /// </summary>
    public const string PageTitle = "pageTitle";
}
