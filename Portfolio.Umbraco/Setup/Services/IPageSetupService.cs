using Portfolio.Umbraco.Setup.Models.PageManipulation.Pages;
using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, updating, and deleting pages in the Umbraco content management system.
/// This interface supports programmatic management of content pages during setup and migration processes.
/// </summary>
public interface IPageSetupService
{
    /// <summary>
    /// Gets or sets a value indicating whether newly created pages should be automatically published.
    /// When set to true, pages are created and immediately published; when false, pages are created as drafts.
    /// </summary>
    bool PublishNewPages { get; set; }

    /// <summary>
    /// Creates a single page in the Umbraco content tree based on the provided page data.
    /// </summary>
    /// <param name="pageData">The data defining the page to create, including name, type, fields, and parent.</param>
    /// <returns>The newly created <see cref="IContent"/> instance representing the Umbraco page.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page already exists, the page type doesn't exist, or there's a failure during the save operation.</exception>
    /// <exception cref="ArgumentException">Thrown when a parent is required but not provided for non-root page types.</exception>
    Task<IContent> CreatePageAsync(CreatePageData pageData);

    /// <summary>
    /// Creates multiple pages in the Umbraco content tree based on the provided collection of page data.
    /// </summary>
    /// <param name="pageData">A collection of data objects defining the pages to create.</param>
    /// <returns>A list of the newly created <see cref="IContent"/> instances representing the Umbraco pages.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a page already exists, a page type doesn't exist, or there's a failure during the save operation.</exception>
    /// <exception cref="ArgumentException">Thrown when a parent is required but not provided for non-root page types.</exception>
    Task<List<IContent>> CreatePagesAsync(List<CreatePageData> pageData);
    
    /// <summary>
    /// Deletes a page from the Umbraco content tree.
    /// </summary>
    /// <param name="pageName">The name of the page to delete.</param>
    /// <param name="pageTypeAlias">The content type alias of the page to delete.</param>
    /// <param name="parentId">Optional ID of the parent page to narrow the search when multiple pages with the same name might exist.</param>
    /// <returns>The deleted <see cref="IContent"/> instance representing the Umbraco page.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page doesn't exist, multiple pages match the criteria, or there's a failure during the delete operation.</exception>
    IContent DeletePage(string pageName, string pageTypeAlias, int? parentId = null);

    /// <summary>
    /// Updates an existing page in the Umbraco content tree with the provided data.
    /// </summary>
    /// <param name="updatePageData">The data defining the updates to apply to the page, including fields to update and potentially a new name.</param>
    /// <returns>The updated <see cref="IContent"/> instance representing the Umbraco page.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page doesn't exist or there's a failure during the save operation.</exception>
    IContent UpdatePage(UpdatePageData updatePageData);
}
