using Portfolio.Umbraco.Setup.Models.PageManipulation.PageFields;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.Pages;

/// <summary>
/// Represents data required to update an existing page in the Umbraco content management system.
/// This class is used in the page setup process to modify the content and properties of existing pages.
/// </summary>
public class UpdatePageData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePageData"/> class.
    /// </summary>
    /// <param name="pageTypeAlias">The alias of the content type (document type) of the page to update.</param>
    /// <param name="existingPageName">The current name of the page to update. Used to locate the page in the content tree.</param>
    /// <param name="newPageName">The new name to assign to the page. If null, the page name will not be changed.</param>
    /// <param name="newPageDescription">A description of the update operation, used for documentation purposes. If null, no description is set.</param>
    /// <param name="newFieldValues">A collection of field name-value pairs that define the updated content of the page. If null, no fields are updated.</param>
    /// <param name="newParentPage">Optional reference to a new parent page if the page is being moved. If null, the page remains at its current location.</param>
    public UpdatePageData(
        string pageTypeAlias, 
        string existingPageName,
        string? newPageName = null,
        string? newPageDescription = null,
        List<FieldData>? newFieldValues = null, 
        ParentPageData? newParentPage = null)
    {
        PageTypeAlias = pageTypeAlias;
        ExistingPageName = existingPageName;
        NewPageName = newPageName ?? "";
        NewPageDescription = newPageDescription ?? "";
        NewFieldValues = newFieldValues ?? [];
        NewParentPage = newParentPage;
    }

    /// <summary>
    /// Gets the name of the existing page to update.
    /// This is used to locate the page in the Umbraco content tree.
    /// </summary>
    public string ExistingPageName { get; init; } = "";

    /// <summary>
    /// Gets the collection of field values to update on the page.
    /// Each field is represented as a name-value pair. Only fields included in this collection will be updated.
    /// An empty collection means no fields will be updated.
    /// </summary>
    public List<FieldData> NewFieldValues { get; } = [];

    /// <summary>
    /// Gets thew new description of the page.
    /// This is used for documentation purposes in the Umbraco back office and is not displayed on the actual page.
    /// </summary>
    public string NewPageDescription { get; } = "";

    /// <summary>
    /// Gets the new name to assign to the page.
    /// If this is empty or matches the existing name, the page name will not be changed.
    /// </summary>
    public string NewPageName { get; init; } = "";

    /// <summary>
    /// Gets the new parent page information if the page is being moved to a different location in the content tree.
    /// If null, the page remains at its current location.
    /// </summary>
    public ParentPageData? NewParentPage { get; } = null;

    /// <summary>
    /// Gets the alias of the content type (document type) of the page to update.
    /// Used in conjunction with the existing page name to uniquely identify the page in the content tree.
    /// </summary>
    public string PageTypeAlias { get; } = "";
}
