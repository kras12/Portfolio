using Portfolio.Umbraco.Setup.Models.PageManipulation.PageFields;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.Pages;

/// <summary>
/// Represents data required to create a new page in the Umbraco content management system.
/// This class is used in the page setup process to define the structure and content of pages.
/// </summary>
public class CreatePageData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePageData"/> class.
    /// </summary>
    /// <param name="pageTypeAlias">The alias of the content type (document type) to be used for this page.</param>
    /// <param name="pageName">The name of the page, which will typically be used in the URL and navigation.</param>
    /// <param name="pageDescription">A description of the page, used for documentation purposes in the setup process.</param>
    /// <param name="fieldValues">A collection of field name-value pairs that define the content of the page.</param>
    /// <param name="parentPage">Optional reference to a parent page. If null, the page will be created as a root page.</param>
    public CreatePageData(string pageTypeAlias, string pageName, string pageDescription,
        List<FieldData> fieldValues, ParentPageData? parentPage)
    {
        PageDescription = pageDescription;
        FieldValues = fieldValues;
        PageName = pageName;
        PageTypeAlias = pageTypeAlias;
        ParentPage = parentPage;
    }

    /// <summary>
    /// Gets the collection of field values that define the content of the page.
    /// Each field is represented as a name-value pair.
    /// </summary>
    public List<FieldData> FieldValues { get; init; } = [];

    /// <summary>
    /// Gets a description of the page.
    /// This is used for documentation purposes in the Umbraco back office and is not displayed on the actual page.
    /// </summary>
    public string PageDescription { get; init; } = "";

    /// <summary>
    /// Gets the name of the page, which typically appears in the Umbraco backoffice,
    /// in the URL (as part of the slug), and in navigation elements.
    /// </summary>
    public string PageName { get; init; } = "";

    /// <summary>
    /// Gets the alias of the content type (document type) used for this page.
    /// This determines the structure, available fields, and templates for the page.
    /// </summary>
    public string PageTypeAlias { get; init; }

    /// <summary>
    /// Gets the parent page information for this page.
    /// If null, the page will be created as a root page in the content tree.
    /// </summary>
    public ParentPageData? ParentPage { get; init; } = null;
}
