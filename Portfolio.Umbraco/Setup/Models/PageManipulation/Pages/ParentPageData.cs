namespace Portfolio.Umbraco.Setup.Models.PageManipulation.Pages;

/// <summary>
/// Represents information needed to identify a parent page in the Umbraco content tree.
/// Used when creating or updating pages to establish parent-child relationships.
/// </summary>
public class ParentPageData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ParentPageData"/> class.
    /// </summary>
    /// <param name="pageName">The name of the parent page as displayed in the Umbraco backoffice.</param>
    /// <param name="pageAlias">The content type alias of the parent page.</param>
    public ParentPageData(string pageName, string pageAlias)
    {
        PageName = pageName;
        PageTypeAlias = pageAlias;
    }

    /// <summary>
    /// Gets the name of the parent page as displayed in the Umbraco backoffice.
    /// Used to locate the specific parent page in the content tree.
    /// </summary>
    public string PageName { get; init; } 

    /// <summary>
    /// Gets the content type alias of the parent page.
    /// Used in conjunction with the page name to uniquely identify the parent page.
    /// </summary>
    /// <remarks>
    /// The Umbraco system uses both the page name and type alias to locate a specific page,
    /// as multiple pages with the same name but different content types can exist.
    /// </remarks>
    public string PageTypeAlias { get; init; } 
}
