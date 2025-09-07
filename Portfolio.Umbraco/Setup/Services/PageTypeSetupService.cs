using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Strings;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Infrastructure.Scoping;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, updating, and managing page types (document types) in the Umbraco content management system.
/// This service handles operations related to content type structure, property groups, and property types during setup and migration processes.
/// </summary>
public class PageTypeSetupService : DocumentTypeSetupService, IPageTypeSetupService
{
    #region Fields
    
    private readonly IContentTypeService _contentTypeService;
    private readonly ILogger<PageTypeSetupService> _logger;
    private readonly IScopeProvider _scopeProvider;
    private readonly IShortStringHelper _shortStringHelper;
    private readonly ITemplateService _templateService;

    #endregion

    #region Constructors    

    /// <summary>
    /// Initializes a new instance of the <see cref="PageTypeSetupService"/> class.
    /// </summary>
    /// <param name="contentTypeService">The Umbraco content type service used to create, retrieve, update, and delete content types.</param>
    /// <param name="scopeProvider">The scope provider used for managing database transaction scopes.</param>
    /// <param name="logger">The logger used to record operations and errors.</param>
    /// <param name="shortStringHelper">The helper used for string operations in Umbraco.</param>
    /// <param name="dataTypeService">The Umbraco data type service used to retrieve data type definitions.</param>
    /// <param name="templateService">The Umbraco template service used to retrieve templates.</param>
    /// <param name="contentService">The Umbraco content service used to manipulate content items.</param>
    /// <param name="sqlContext">The SQL context used for content querying.</param>
    public PageTypeSetupService(IContentTypeService contentTypeService, IScopeProvider scopeProvider, 
        ILogger<PageTypeSetupService> logger, IShortStringHelper shortStringHelper, IDataTypeService dataTypeService, 
        ITemplateService templateService, IContentService contentService, ISqlContext sqlContext) : 
        base(contentTypeService, scopeProvider, logger, shortStringHelper, dataTypeService, contentService, sqlContext)
    {
        _contentTypeService = contentTypeService;
        _scopeProvider = scopeProvider;
        _logger = logger;
        _shortStringHelper = shortStringHelper;
        _templateService = templateService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Creates a new page type (document type) in the Umbraco content management system.
    /// </summary>
    /// <param name="pageTypeInput">The data defining the page type to create, including name, alias, property groups, and template.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page type already exists, the template doesn't exist, or there's a failure during the save operation.</exception>
    public async Task CreatePageTypeAsync(CreatePageTypeData pageTypeInput)
    {
        var existingPageType = _contentTypeService.Get(pageTypeInput.PageTypeAlias);

        if (existingPageType != null)
        {
            _logger.LogInformation("Page type '{Alias}' already exists.", pageTypeInput.PageTypeAlias);
            throw new InvalidOperationException($"Page type '{pageTypeInput.PageTypeAlias}' already exists.");
        }

        using var scope = _scopeProvider.CreateScope();
        _logger.LogInformation("Creating page type: '{Name}'", pageTypeInput.PageTypeName);

        var template = await _templateService.GetAsync(pageTypeInput.Template.Alias);

        if (template == null)
        {
            throw new InvalidOperationException($"Template with alias '{pageTypeInput.PageTypeAlias}' was not found.");
        }

        // Create the new content type (document type)
        var pageType = new ContentType(_shortStringHelper, -1)
        {
            Alias = pageTypeInput.PageTypeAlias,
            Name = pageTypeInput.PageTypeName,
            Description = pageTypeInput.PageTypeDescription,
            AllowedAsRoot = pageTypeInput.IsAllowedAsRoot,
            Icon = pageTypeInput.Icon,
            IsElement = false,
            Variations = pageTypeInput.ContentVariation
        };

        pageType.SetDefaultTemplate(template);

        // Add property groups and their properties
        foreach (var propertyGroup in pageTypeInput.NewPropertyGroups)
        {
            pageType.PropertyGroups.Add(await BuildPropertyGroup(propertyGroup));
        }

        // Set up allowed child content types if specified
        if (!string.IsNullOrWhiteSpace(pageTypeInput.AllowedContentTypeAlias))
        {
            var contentType = _contentTypeService.Get(pageTypeInput.AllowedContentTypeAlias);

            if (contentType == null)
            {
                throw new InvalidOperationException($"Allowed content type with alias '{pageTypeInput.AllowedContentTypeAlias}' was not found.");
            }

            pageType.AllowedContentTypes =
            [
                new ContentTypeSort(contentType.Key, 0, contentType.Alias)
            ];
        }

        await CreateDocumentTypeOrThrowAsync(pageType);
        _logger.LogInformation("Successfully created page type: '{PageTypeName}'", pageType.Alias);

        scope.Complete();
    }

    /// <summary>
    /// Deletes a page type (document type) from the Umbraco content management system.
    /// </summary>
    /// <param name="pageTypeAlias">The alias of the page type to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page type doesn't exist.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the delete operation.</exception>
    public async Task DeletePageTypeAsync(string pageTypeAlias)
    {
        _logger.LogInformation("Deleting page type: '{PageTypeAlias}'", pageTypeAlias);
        await DeleteDocumentTypeAsync(pageTypeAlias);
        _logger.LogInformation("Successfully deleted page type: '{PageTypeName}'", pageTypeAlias);
    }

    /// <summary>
    /// Replaces a property in a page type by creating a new property, copying content values from the source property to the new property, and then removing the source property.
    /// </summary>
    /// <param name="pageTypeAlias">The alias of the page type containing the property to be replaced.</param>
    /// <param name="groupAlias">The alias of the property group containing the property to be replaced.</param>
    /// <param name="sourcePropertyAlias">The alias of the source property whose data will be copied before it is removed.</param>
    /// <param name="newPropertyData">The definition for the new property that will receive the copied content values.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when:
    /// - The page type doesn't exist
    /// - The property group doesn't exist in the page type
    /// - The source property doesn't exist in the property group
    /// - There's a failure during any step of the replacement process
    /// </exception>
    public async Task ReplacePropertyAsync(string pageTypeAlias, string groupAlias, string sourcePropertyAlias, CreatePropertyTypeData newPropertyData)
    {
        _logger.LogInformation("Starting property replacement: '{SourcePropertyAlias}' with '{NewPropertyAlias}' in page type '{PageTypeAlias}'", sourcePropertyAlias, newPropertyData.PropertyAlias, pageTypeAlias);
        await ReplaceDocumentPropertyAsync(pageTypeAlias, groupAlias, sourcePropertyAlias, newPropertyData);
        _logger.LogInformation("Successfully replaced property '{SourcePropertyAlias}' with '{NewPropertyAlias}' in page type '{PageTypeAlias}'", sourcePropertyAlias, newPropertyData.PropertyAlias, pageTypeAlias);
    }

    /// <summary>
    /// Updates an existing page type (document type) in the Umbraco content management system.
    /// </summary>
    /// <param name="data">The data defining the updates to apply to the page type.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page type doesn't exist or there's a failure during the update operation.</exception>
    public async Task UpdatePageType(UpdatePageTypeData data)
    {
        var existingPageType = GetPageType(data.PageTypeAlias);

        if (existingPageType == null)
        {
            _logger.LogError("Page type '{Alias}' does not exist, cannot update.", data.PageTypeAlias);
            throw new InvalidOperationException($"Page type '{data.PageTypeAlias}' does not exist, cannot update.");
        }

        using var scope = _scopeProvider.CreateScope();
        _logger.LogInformation("Updating page type: '{Name}'", data.PageTypeName);

        // Update basic properties
        if (!string.IsNullOrWhiteSpace(data.PageTypeName))
        {
            existingPageType.Name = data.PageTypeName;
        }

        if (!string.IsNullOrWhiteSpace(data.PageTypeDescription))
        {
            existingPageType.Description = data.PageTypeDescription;
        }

        if (data.IsAllowedAsRoot.HasValue)
        {
            existingPageType.AllowedAsRoot = data.IsAllowedAsRoot.Value;
        }

        if (!string.IsNullOrWhiteSpace(data.Icon))
        {
            existingPageType.Icon = data.Icon;
        }

        if (data.IsElement.HasValue)
        {
            existingPageType.IsElement = data.IsElement.Value;
        }

        if (data.ContentVariation.HasValue)
        {
            existingPageType.Variations = data.ContentVariation.Value;
        }

        // Update property groups
        if (data.DeletePropertyGroupsAliases != null && existingPageType.PropertyGroups != null && existingPageType.PropertyGroups.Count > 0)
        {
            DeletePropertyGroups(existingPageType, data.DeletePropertyGroupsAliases);
        }

        if (data.NewPropertyGroups != null)
        {
            if (existingPageType.PropertyGroups == null)
            {
                existingPageType.PropertyGroups = new PropertyGroupCollection();
            }

            var newPropertyGroups = await BuildPropertyGroups(data.NewPropertyGroups, existingPageType);
            newPropertyGroups.ForEach(x => existingPageType.PropertyGroups.Add(x));
        }

        if (data.UpdatePropertyGroups != null)
        {
            await UpdatePropertyGroups(existingPageType, data.UpdatePropertyGroups);
        }

        // Save 
        await UpdateDocumentTypeOrThrowAsync(existingPageType);
        _logger.LogInformation("Successfully updated page type: '{PageTypeName}'", existingPageType.Alias);
        scope.Complete();
    }

    /// <summary>
    /// Gets a page type by its alias.
    /// </summary>
    /// <param name="alias">The alias of the page type to get.</param>
    /// <returns>The page type if found; otherwise, null.</returns>
    private IContentType? GetPageType(string alias)
    {
        return _contentTypeService.Get(alias);
    }

    #endregion
}
