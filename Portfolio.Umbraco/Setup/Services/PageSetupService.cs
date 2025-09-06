using Portfolio.Umbraco.Setup.Models.PageManipulation.Pages;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Persistence.Querying;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Infrastructure.Persistence;
using UmbracoQuerying = Umbraco.Cms.Infrastructure.Persistence.Querying;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, updating, and deleting pages in the Umbraco content management system.
/// This implementation manages content pages programmatically during setup and migration processes.
/// </summary>
public class PageSetupService : IPageSetupService
{
    #region Fields
    
    private readonly IContentService _contentService;
    private readonly IContentTypeService _contentTypeService;
    private readonly IDocumentUrlService _documentUrlService;
    private readonly ILogger<PageSetupService> _logger;
    private readonly ISqlContext _sqlContext;

    #endregion

    #region Constructors    

    /// <summary>
    /// Initializes a new instance of the <see cref="PageSetupService"/> class.
    /// </summary>
    /// <param name="contentService">The Umbraco content service used to manipulate content items.</param>
    /// <param name="contentTypeService">The Umbraco content type service used to retrieve content type definitions.</param>
    /// <param name="documentUrlService">The service used to refresh URL segments after page creation or updates.</param>
    /// <param name="logger">The logger used to record operations and errors.</param>
    /// <param name="sqlContext">The SQL context used for content querying.</param>
    public PageSetupService(IContentService contentService, IContentTypeService contentTypeService,
        IDocumentUrlService documentUrlService, ILogger<PageSetupService> logger, ISqlContext sqlContext)
    {
        _contentService = contentService;
        _contentTypeService = contentTypeService;
        _documentUrlService = documentUrlService;
        _logger = logger;
        _sqlContext = sqlContext;
    }

    #endregion

    #region Properties    

    /// <summary>
    /// Gets or sets a value indicating whether newly created pages should be automatically published.
    /// When set to true (default), pages are created and immediately published; when false, pages are created as drafts.
    /// </summary>
    public bool PublishNewPages { get; set; } = true;

    #endregion

    #region Methods    

    /// <summary>
    /// Creates a single page in the Umbraco content tree based on the provided page data.
    /// </summary>
    /// <param name="pageData">The data defining the page to create, including name, type, fields, and parent.</param>
    /// <returns>The newly created <see cref="IContent"/> instance representing the Umbraco page.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page already exists, the page type doesn't exist, or there's a failure during the save operation.</exception>
    /// <exception cref="ArgumentException">Thrown when a parent is required but not provided for non-root page types.</exception>
    public async Task<IContent> CreatePageAsync(CreatePageData pageData)
    {
        return (await CreatePagesInternalAsync([pageData])).Single();
    }

    /// <summary>
    /// Creates multiple pages in the Umbraco content tree based on the provided collection of page data.
    /// </summary>
    /// <param name="pageData">A collection of data objects defining the pages to create.</param>
    /// <returns>A list of the newly created <see cref="IContent"/> instances representing the Umbraco pages.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a page already exists, a page type doesn't exist, or there's a failure during the save operation.</exception>
    /// <exception cref="ArgumentException">Thrown when a parent is required but not provided for non-root page types.</exception>
    public async Task<List<IContent>> CreatePagesAsync(List<CreatePageData> pageData)
    {
        return await CreatePagesInternalAsync(pageData);
    }

    /// <summary>
    /// Deletes a page from the Umbraco content tree.
    /// </summary>
    /// <param name="pageName">The name of the page to delete.</param>
    /// <param name="pageTypeAlias">The content type alias of the page to delete.</param>
    /// <param name="parentId">Optional ID of the parent page to narrow the search when multiple pages with the same name might exist.</param>
    /// <returns>The deleted <see cref="IContent"/> instance representing the Umbraco page.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page doesn't exist, multiple pages match the criteria, or there's a failure during the delete operation.</exception>
    public IContent DeletePage(string pageName, string pageTypeAlias, int? parentId = null)
    {
        var existingPage = GetPage(pageName, pageTypeAlias, parentId);

        if (existingPage == null)
        {
            _logger.LogError("Page '{Name}' not found for deletion.", pageName);
            throw new InvalidOperationException($"Page '{pageName}' not found for deletion.");
        }

        if (existingPage.Id <= 0)
        {
            _logger.LogError("Page '{Name}' has not been saved yet.", existingPage.Name);
            throw new InvalidOperationException($"Page '{existingPage.Name}' has not been saved yet.");
        }
        var deleteResult = _contentService.Delete(existingPage);

        if (!deleteResult.Success)
        {
            _logger.LogError("Failed to delete page '{Name}'", existingPage.Name);
            throw new InvalidOperationException($"Failed to delete page '{existingPage.Name}'.");
        }

        _logger.LogInformation("Page '{Name}' deleted successfully.", existingPage.Name);

        return existingPage;
    }

    /// <summary>
    /// Updates an existing page in the Umbraco content tree with the provided data.
    /// </summary>
    /// <param name="updatePageData">The data defining the updates to apply to the page, including fields to update and potentially a new name.</param>
    /// <returns>The updated <see cref="IContent"/> instance representing the Umbraco page.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page doesn't exist, multiple pages match the criteria, or there's a failure during the save operation.</exception>
    public IContent UpdatePage(UpdatePageData updatePageData)
    {
        var existingPage = GetPage(updatePageData.ExistingPageName, updatePageData.PageTypeAlias);

        if (existingPage == null)
        {
            _logger.LogError("Page '{Name}' not found for update.", updatePageData.ExistingPageName);
            throw new InvalidOperationException($"Page '{updatePageData.ExistingPageName}' not found for update.");
        }

        if (updatePageData.NewPageName != null)
        {
            existingPage.Name = updatePageData.NewPageName;
        }

        foreach (var field in updatePageData.NewFieldValues)
        {
            existingPage.SetValue(field.FieldName, field.FieldValue);
        }

        var saveResult = _contentService.Save(existingPage);

        if (!saveResult.Success)
        {
            _logger.LogError("Failed to save page '{Name}'", updatePageData.ExistingPageName);
            throw new InvalidOperationException($"Failed to save page '{updatePageData.ExistingPageName}'.");
        }

        _logger.LogInformation("Successfully updated page '{Name}'", updatePageData.ExistingPageName);

        return existingPage;
    }

    /// <summary>
    /// Creates multiple pages in the Umbraco content tree using the internal implementation.
    /// </summary>
    /// <param name="createPageData">A collection of data objects defining the pages to create.</param>
    /// <returns>A list of the newly created <see cref="IContent"/> instances.</returns>
    /// <exception cref="InvalidOperationException">Thrown for various page creation failures.</exception>
    /// <exception cref="ArgumentException">Thrown when a parent is required but not provided.</exception>
    private async Task<List<IContent>> CreatePagesInternalAsync(List<CreatePageData> createPageData)
    {
        try
        {
            List<IContent> newPages = [];

            foreach (var pageData in createPageData)
            {
                IContent? parentPage = null;

                if (pageData.ParentPage != null)
                {
                    parentPage = GetPage(pageData.ParentPage.PageName, pageData.ParentPage.PageTypeAlias);

                    if (parentPage == null)
                    {
                        _logger.LogError("Parent page '{ParentPageName}' not found.", pageData.ParentPage.PageName);
                        throw new InvalidOperationException($"Parent page '{pageData.ParentPage.PageName}' not found.");
                    }
                }

                if (PageExists(pageData.PageName, pageData.PageTypeAlias))
                {
                    ThrowPageAlreadyExistsException(pageData.PageName);
                }

                var contentType = _contentTypeService.Get(pageData.PageTypeAlias);

                if (contentType == null)
                {
                    _logger.LogError("Page type '{PageTypeAlias}' not found.", pageData.PageTypeAlias);
                    throw new InvalidOperationException($"PageTypeAlias '{pageData.PageTypeAlias}' not found.");
                }

                if (!contentType.AllowedAsRoot && parentPage == null)
                {
                    throw new ArgumentException("Parent must be provided for non-root pages.");
                }

                _logger.LogInformation("Creating page: '{Name}'", pageData.PageName);

                var newPage = _contentService.Create(pageData.PageName, parentPage?.Id ?? -1, pageData.PageTypeAlias);

                foreach (var field in pageData.FieldValues)
                {
                    if (field.FieldValue != null)
                    {
                        newPage.SetValue(field.FieldName, field.FieldValue);
                    }
                }

                var saveResult = _contentService.Save(newPage);

                if (!saveResult.Success)
                {
                    _logger.LogError("Failed to save page: '{Name}'", pageData.PageName);
                    throw new InvalidOperationException($"Failed to save page '{pageData.PageName}'.");
                }

                _logger.LogInformation("Successfully created page: '{Name}'", pageData.PageName);

                if (PublishNewPages)
                {
                    PublishPage(newPage);
                }

                newPages.Add(newPage);
            }

            if (PublishNewPages)
            {
                await RefreshUrlSegmentsAsync(newPages);
            }

            return newPages;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating pages - Error: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Retrieves a page from the Umbraco content tree that matches the specified criteria.
    /// </summary>
    /// <param name="pageName">The name of the page to retrieve.</param>
    /// <param name="pageTypeAlias">The content type alias of the page to retrieve.</param>
    /// <param name="parentId">Optional ID of the parent page to narrow the search when multiple pages with the same name might exist.</param>
    /// <returns>The matching <see cref="IContent"/> instance, or null if no matching page is found.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the specified content type doesn't exist or multiple pages match the criteria.</exception>
    private IContent? GetPage(string pageName, string pageTypeAlias, int? parentId = null)
    {
        const int pageSize = 100;
        int pageIndex = 0;
        long totalRecords = 0;

        var contentType = _contentTypeService.Get(pageTypeAlias);

        if (contentType == null)
        {
            throw new InvalidOperationException($"Content type '{pageTypeAlias}' not found.");
        }

        IQuery<IContent> filter = new UmbracoQuerying.Query<IContent>(_sqlContext)
            .Where(
                x => x.Name == pageName 
                && (parentId == null || x.ParentId == parentId)
            );

        do
        {
            var pages = _contentService.GetPagedOfType(contentType.Id, pageIndex, pageSize, out totalRecords, filter);

            if (pages.Count() > 1)
            {
                _logger.LogError("Multiple pages found with name '{Name}' and type '{TypeAlias}'.", pageName, pageTypeAlias);
                throw new InvalidOperationException($"Multiple pages found with name '{pageName}' and type '{pageTypeAlias}'.");
            }

            var existingPage = pages.SingleOrDefault();
            
            if (existingPage != null)
            {
                return existingPage;
            }

            pageIndex++;
        } while (pageIndex * pageSize < totalRecords);

        return null;
    }

    /// <summary>
    /// Checks if a page with the specified name and type exists in the Umbraco content tree.
    /// </summary>
    /// <param name="pageName">The name of the page to check.</param>
    /// <param name="pageTypeAlias">The content type alias of the page to check.</param>
    /// <returns>True if the page exists; otherwise, false.</returns>
    private bool PageExists(string pageName, string pageTypeAlias)
    {
        return GetPage(pageName, pageTypeAlias) != null;
    }

    /// <summary>
    /// Publishes an Umbraco content page.
    /// </summary>
    /// <param name="page">The page to publish.</param>
    /// <param name="cultures">Optional list of cultures to publish for multilingual content.</param>
    /// <exception cref="InvalidOperationException">Thrown when the page hasn't been saved, is already published, or there's a failure during the publish operation.</exception>
    private void PublishPage(IContent page, List<string>? cultures = null)
    {
        if (page.Id <= 0)
        {
            _logger.LogError("Page '{Name}' has not been saved yet.", page.Name);
            throw new InvalidOperationException($"Page '{page.Name}' has not been saved yet.");
        }

        if (page.Published)
        {
            _logger.LogError("Page '{Name}' is already published.", page.Name);
            throw new InvalidOperationException($"Page '{page.Name}' is already published.");
        }

        var publishResult = _contentService.Publish(page, cultures?.ToArray() ?? []);

        if (!publishResult.Success)
        {
            _logger.LogError("Failed to publish page '{Name}'", page.Name);
            throw new InvalidOperationException($"Failed to publish page '{page.Name}'.");
        }

        _logger.LogInformation("Page '{Name}' published successfully.", page.Name);
    }

    /// <summary>
    /// Refreshes the URL segments for the specified pages.
    /// This ensures that the pages have proper URLs after creation or update.
    /// </summary>
    /// <param name="pages">The list of pages to refresh URL segments for.</param>
    /// <exception cref="ArgumentException">Thrown when no pages are provided.</exception>
    private async Task RefreshUrlSegmentsAsync(List<IContent> pages)
    {
        if (pages == null || pages.Count == 0)
        {
            _logger.LogError("No pages provided for URL segment refresh.");
            throw new ArgumentException("No pages provided for URL segment refresh.");
        }

        _logger.LogInformation("Refreshing URL segments for {Count} pages.", pages.Count);

        // Scoped migrations suppresses the ContentPublishedNotification which in turn triggers the URL segment creation.
        await _documentUrlService.CreateOrUpdateUrlSegmentsAsync(pages);
    }

    /// <summary>
    /// Throws an exception indicating that a page with the specified name already exists.
    /// </summary>
    /// <param name="pageName">The name of the existing page.</param>
    /// <exception cref="InvalidOperationException">Always thrown with a message about the existing page.</exception>
    private void ThrowPageAlreadyExistsException(string pageName)
    {
        _logger.LogError("Page '{Name}' already exists.", pageName);
        throw new InvalidOperationException($"Page '{pageName}' already exists.");
    }

    #endregion
}
