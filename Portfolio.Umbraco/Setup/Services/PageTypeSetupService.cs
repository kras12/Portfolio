using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Persistence.Querying;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Strings;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Infrastructure.Scoping;
using UmbracoOperationStatus = Umbraco.Cms.Core.Services.OperationStatus;
using UmbracoQuerying = Umbraco.Cms.Infrastructure.Persistence.Querying;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, updating, and managing page types (document types) in the Umbraco content management system.
/// This service handles operations related to content type structure, property groups, and property types during setup and migration processes.
/// </summary>
public class PageTypeSetupService : IPageTypeSetupService
{
    #region Fields
    
    private readonly IContentService _contentService;
    private readonly IContentTypeService _contentTypeService;
    private readonly IDataTypeService _dataTypeService;
    private readonly IDocumentUrlService _documentUrlService;
    private readonly ILogger<PageTypeSetupService> _logger;
    private readonly IScopeProvider _scopeProvider;
    private readonly IShortStringHelper _shortStringHelper;
    private readonly ISqlContext _sqlContext;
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
    /// <param name="documentUrlService">The service used to work with document URLs.</param>
    public PageTypeSetupService(IContentTypeService contentTypeService,
        IScopeProvider scopeProvider, ILogger<PageTypeSetupService> logger,
        IShortStringHelper shortStringHelper, IDataTypeService dataTypeService, ITemplateService templateService, IContentService contentService, ISqlContext sqlContext, IDocumentUrlService documentUrlService)
    {
        _contentTypeService = contentTypeService;
        _scopeProvider = scopeProvider;
        _logger = logger;
        _shortStringHelper = shortStringHelper;
        _dataTypeService = dataTypeService;
        _templateService = templateService;
        _contentService = contentService;
        _sqlContext = sqlContext;
        _documentUrlService = documentUrlService;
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

        var pageType = new ContentType(_shortStringHelper, -1)
        {
            Alias = pageTypeInput.PageTypeAlias,
            Name = pageTypeInput.PageTypeName,
            Description = pageTypeInput.PageTypeDescription,
            AllowedAsRoot = pageTypeInput.IsAllowedAsRoot,
            Icon = pageTypeInput.Icon,
            IsElement = pageTypeInput.IsElement,
            Variations = pageTypeInput.ContentVariation
        };

        pageType.SetDefaultTemplate(template);

        foreach (var propertyGroup in pageTypeInput.NewPropertyGroups)
        {
            pageType.PropertyGroups.Add(await BuildPropertyGroup(propertyGroup));
        }

        if (!string.IsNullOrWhiteSpace(pageTypeInput.AllowedContentTypeAlias))
        {
            // Set up that page can only contain specific content types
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

        await CreatePageTypeOrThrowAsync(pageType);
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
        var existingPageType = _contentTypeService.Get(pageTypeAlias);

        if (existingPageType == null)
        {
            _logger.LogInformation("Page type '{Alias}' does not exist, nothing to delete.", pageTypeAlias);
            throw new InvalidOperationException($"Page type '{pageTypeAlias}' does not exist, nothing to delete.");
        }

        using var scope = _scopeProvider.CreateScope();
        _logger.LogInformation("Deleting page type: '{Alias}'", pageTypeAlias);
        var result = await _contentTypeService.DeleteAsync(existingPageType.Key, Constants.Security.SuperUserKey);

        if (result != UmbracoOperationStatus.ContentTypeOperationStatus.Success)
        {
            _logger.LogError("Failed to delete page type: '{PageTypeAlias}' - StatusCode: '{StatusCode}'", existingPageType.Alias, result);
            throw new Exception($"Failed to delete page type with alias: '{existingPageType.Alias}' - StatusCode: ${result}");
        }

        _logger.LogInformation("Successfully deleted page type: '{PageTypeName}'", existingPageType.Alias);
        scope.Complete();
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
        var existingPageType = GetPageType(pageTypeAlias);

        if (existingPageType == null)
        {
            _logger.LogError("Page type '{PageTypeAlias}' does not exist, cannot replace property.", pageTypeAlias);
            throw new InvalidOperationException($"Page type '{pageTypeAlias}' does not exist, cannot replace property.");
        }

        var existingGroup = existingPageType.PropertyGroups?
            .SingleOrDefault(x => x.Alias.Equals(groupAlias, StringComparison.OrdinalIgnoreCase));

        if (existingGroup == null)
        {
            _logger.LogError("Property group '{GroupAlias}' does not exist in page type '{PageTypeAlias}'.", groupAlias, pageTypeAlias);
            throw new InvalidOperationException($"Property group '{groupAlias}' does not exist in page type '{pageTypeAlias}'.");
        }

        if (existingGroup.PropertyTypes?.Any(x => x.Alias.Equals(sourcePropertyAlias, StringComparison.OrdinalIgnoreCase)) != true)
        {
            _logger.LogError("Source property '{SourcePropertyAlias}' does not exist in group '{GroupAlias}' of page type '{PageTypeAlias}'.", sourcePropertyAlias, groupAlias, pageTypeAlias);
            throw new InvalidOperationException($"Source property '{sourcePropertyAlias}' does not exist in group '{groupAlias}' of page type '{pageTypeAlias}'.");
        }

        using var scope = _scopeProvider.CreateScope();
        _logger.LogInformation("Replacing property '{SourcePropertyAlias}' with '{NewPropertyAlias}' in group '{GroupAlias}' of page type '{PageTypeAlias}'.", sourcePropertyAlias, newPropertyData.PropertyAlias, groupAlias, pageTypeAlias);

        // Step 1: Add the new property
        var newProperty = (await BuildPagePropertyTypes([newPropertyData])).Single();
        existingGroup.PropertyTypes.Add(newProperty);
        await UpdatePageTypeOrThrowAsync(existingPageType);

        // Step 2: Copy values from old property to new property
        var pagesToUpdate = GetPagesOfType(existingPageType);
        CopyPagePropertyValues(pagesToUpdate, sourcePropertyAlias, newProperty.Alias);
        pagesToUpdate.ForEach(x => UpdatePageOrThrow(x));

        // Step 3: Delete the old property
        DeleteProperty(existingGroup, sourcePropertyAlias);
        await UpdatePageTypeOrThrowAsync(existingPageType);

        scope.Complete();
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
            await UpdatePropertyGroup(existingPageType, data.UpdatePropertyGroups);
        }

        // Save 
        await UpdatePageTypeOrThrowAsync(existingPageType);
        _logger.LogInformation("Successfully updated page type: '{PageTypeName}'", existingPageType.Alias);
        scope.Complete();
    }

    /// <summary>
    /// Builds a collection of property types from the provided property type data.
    /// </summary>
    /// <param name="propertyTypes">A list of data objects defining property types to build.</param>
    /// <returns>A task that represents the asynchronous operation, yielding the collection of built property types.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a specified data type doesn't exist.</exception>
    private async Task<PropertyTypeCollection> BuildPagePropertyTypes(List<CreatePropertyTypeData> propertyTypes)
    {
        var propertyTypesCollection = new PropertyTypeCollection(supportsPublishing: true);

        foreach (var propertyTypeData in propertyTypes)
        {
            var dataType = await _dataTypeService.GetAsync(propertyTypeData.DataTypeAlias);

            if (dataType == null)
            {
                _logger.LogError("Data type '{DataTypeAlias}' not found for property '{PropertyAlias}'.", propertyTypeData.DataTypeAlias, propertyTypeData.PropertyAlias);
                throw new InvalidOperationException($"Data type '{propertyTypeData.DataTypeAlias}' not found for property '{propertyTypeData.PropertyAlias}'.");
            }

            propertyTypesCollection.Add(
                new PropertyType(_shortStringHelper, dataType, propertyTypeData.PropertyAlias)
                {
                    Name = propertyTypeData.PropertyName,
                    Description = propertyTypeData.PropertyDescription,
                    Mandatory = propertyTypeData.Mandatory,
                    SortOrder = propertyTypeData.SortOrder,
                    Variations = propertyTypeData.Variations
                }
             );
        }

        return propertyTypesCollection;
    }

    /// <summary>
    /// Builds a property group with its associated property types.
    /// </summary>
    /// <param name="propertyGroup">The data defining the property group to create.</param>
    /// <returns>A task that represents the asynchronous operation, yielding the created property group.</returns>
    private async Task<PropertyGroup> BuildPropertyGroup(CreatePropertyGroupData propertyGroup)
    {
        return new PropertyGroup(isPublishing: true)
        {
            Name = propertyGroup.Name,
            Alias = propertyGroup.Alias,
            SortOrder = propertyGroup.SortOrder,
            PropertyTypes = await BuildPagePropertyTypes(propertyGroup.PropertyTypes)
        };
    }

    /// <summary>
    /// Builds multiple property groups for an existing page type.
    /// </summary>
    /// <param name="data">The collection of property group data to create.</param>
    /// <param name="existingPageType">The page type to add the property groups to.</param>
    /// <returns>A task that represents the asynchronous operation, yielding a list of the created property groups.</returns>
    private async Task<List<PropertyGroup>> BuildPropertyGroups(List<CreatePropertyGroupData> data, IContentType existingPageType)
    {
        List<PropertyGroup> result = [];

        foreach (var item in data)
        {
            result.Add(await BuildPropertyGroup(item));
        }

        return result;
    }

    /// <summary>
    /// Copies property values from a source property to a target property for a collection of content pages.
    /// </summary>
    /// <param name="pages">The collection of content pages to update.</param>
    /// <param name="sourcePropertyAlias">The alias of the source property to copy values from.</param>
    /// <param name="targetPropertyAlias">The alias of the target property to copy values to.</param>
    private void CopyPagePropertyValues(List<IContent> pages, string sourcePropertyAlias, string targetPropertyAlias)
    {
        foreach (var page in pages)
        {
            var sourceValue = page.GetValue(sourcePropertyAlias);

            if (sourceValue == null)
            {
                _logger.LogInformation("No value found for source property '{SourcePropertyAlias}' on page '{PageName}'. Skipping.", sourcePropertyAlias, page.Name);
                continue;
            }

            page.SetValue(targetPropertyAlias, sourceValue);
        }
    }

    /// <summary>
    /// Creates a page type in Umbraco and throws an exception if the operation fails.
    /// </summary>
    /// <param name="pageType">The page type to create.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the operation fails.</exception>
    private async Task CreatePageTypeOrThrowAsync(IContentType pageType)
    {
        var saveResult = await _contentTypeService.CreateAsync(pageType, Constants.Security.SuperUserKey);

        if (!saveResult.Success)
        {
            _logger.LogError("Failed to create page type '{PageTypeAlias}'.", pageType.Alias);
            throw new InvalidOperationException($"Failed to create page type '{pageType.Alias}'.");
        }
    }

    /// <summary>
    /// Deletes a property from a property group.
    /// </summary>
    /// <param name="propertyGroup">The property group containing the property.</param>
    /// <param name="propertyAlias">The alias of the property to delete.</param>
    /// <exception cref="InvalidOperationException">Thrown when the property group has no property types or the specified property doesn't exist.</exception>
    private void DeleteProperty(PropertyGroup propertyGroup, string propertyAlias)
    {
        if (propertyGroup.PropertyTypes == null || propertyGroup.PropertyTypes.Count == 0)
        {
            _logger.LogError("Property group '{GroupAlias}' has no property types to delete.", propertyGroup.Alias);
            throw new InvalidOperationException($"Property group '{propertyGroup.Alias}' has no property types to delete.");
        }

        var propertyType = propertyGroup.PropertyTypes
            .SingleOrDefault(x => x.Alias.Equals(propertyAlias, StringComparison.OrdinalIgnoreCase));

        if (propertyType == null)
        {
            _logger.LogError("Property '{PropertyAlias}' does not exist in group '{GroupAlias}', cannot delete.", propertyAlias, propertyGroup.Alias);
            throw new InvalidOperationException($"Property '{propertyAlias}' does not exist in group '{propertyGroup.Alias}', cannot delete.");
        }

        propertyGroup.PropertyTypes.Remove(propertyType);
    }

    /// <summary>
    /// Deletes property groups from a page type.
    /// </summary>
    /// <param name="existingPageType">The page type containing the property groups.</param>
    /// <param name="deletePropertyGroupsAliases">The aliases of the property groups to delete.</param>
    private void DeletePropertyGroups(IContentType existingPageType, List<string> deletePropertyGroupsAliases)
    {
        foreach (var deletePropertyGroupAlias in deletePropertyGroupsAliases)
        {
            var propertyGroup = existingPageType.PropertyGroups
                           .SingleOrDefault(x => x.Alias.Equals(deletePropertyGroupAlias, StringComparison.OrdinalIgnoreCase));

            if (propertyGroup != null)
            {
                existingPageType.PropertyGroups.Remove(propertyGroup);
            }
        }
    }

    /// <summary>
    /// Updates an existing property group with new values, properties, and modifications.
    /// </summary>
    /// <param name="existingPropertyGroup">The property group to update.</param>
    /// <param name="propertyGroup">The data defining the updates to apply.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a property type doesn't exist or there's a failure during the update operation.</exception>
    private async Task FillUpdatedPropertyGroupValues(PropertyGroup existingPropertyGroup, UpdatePropertyGroupData propertyGroup)
    {
        if (!string.IsNullOrWhiteSpace(propertyGroup.NewName))
        {
            existingPropertyGroup.Name = propertyGroup.NewName;
        }

        if (propertyGroup.NewSortOrder != null)
        {
            existingPropertyGroup.SortOrder = propertyGroup.NewSortOrder.Value;
        }

        if (propertyGroup.DeletePropertyTypesAliases != null && existingPropertyGroup.PropertyTypes != null && existingPropertyGroup.PropertyTypes.Count > 0)
        {
            foreach (var deletePropertyTypeAlias in propertyGroup.DeletePropertyTypesAliases)
            {
                var propertyType = existingPropertyGroup.PropertyTypes
                    .SingleOrDefault(x => x.Alias.Equals(deletePropertyTypeAlias, StringComparison.OrdinalIgnoreCase));

                if (propertyType != null)
                {
                    existingPropertyGroup.PropertyTypes.Remove(propertyType);
                }
            }
        }

        if (propertyGroup.NewPropertyTypes != null)
        {
            var newPropertyTypes = await BuildPagePropertyTypes(propertyGroup.NewPropertyTypes);

            if (existingPropertyGroup.PropertyTypes == null)
            {
                existingPropertyGroup.PropertyTypes = new PropertyTypeCollection(supportsPublishing: true);
            }

            foreach (var newPropertyType in newPropertyTypes)
            {
                existingPropertyGroup.PropertyTypes.Add(newPropertyType);
            }
        }

        if (propertyGroup.UpdatePropertyTypes != null)
        {
            if (existingPropertyGroup.PropertyTypes == null)
            {
                _logger.LogError("Property group '{GroupAlias}' has no property types to update.", propertyGroup.ExistingAlias);
                throw new InvalidOperationException($"Property group '{propertyGroup.ExistingAlias}' has no property types to update.");
            }

            foreach (var updatePropertyType in propertyGroup.UpdatePropertyTypes)
            {
                var existingPropertyType = existingPropertyGroup.PropertyTypes
                .FirstOrDefault(x => x.Alias.Equals(updatePropertyType.ExistingPropertyAlias, StringComparison.OrdinalIgnoreCase));

                if (existingPropertyType == null)
                {
                    _logger.LogError("Property type '{PropertyAlias}' does not exist in group '{GroupAlias}' of page type '{PageTypeAlias}', cannot update.", updatePropertyType.ExistingPropertyAlias, propertyGroup.ExistingAlias, existingPropertyType);
                    throw new InvalidOperationException($"Property type '{updatePropertyType.ExistingPropertyAlias}' does not exist in group '{propertyGroup.ExistingAlias}' of page type '{existingPropertyType}', cannot update.");
                }

                await FillUpdatedPropertyTypeValues(existingPropertyType, updatePropertyType);
            }
        }
    }

    /// <summary>
    /// Updates an existing property type with new values.
    /// </summary>
    /// <param name="existingPropertyType">The property type to update.</param>
    /// <param name="updatePropertyType">The data defining the updates to apply.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a specified data type doesn't exist.</exception>
    private async Task FillUpdatedPropertyTypeValues(IPropertyType existingPropertyType, UpdatePropertyTypeData updatePropertyType)
    {
        if (updatePropertyType.NewPropertyName != null)
        {
            existingPropertyType.Name = updatePropertyType.NewPropertyName;
        }

        if (updatePropertyType.NewPropertyDescription != null)
        {
            existingPropertyType.Description = updatePropertyType.NewPropertyDescription;
        }

        if (updatePropertyType.NewIsMandatory.HasValue)
        {
            existingPropertyType.Mandatory = updatePropertyType.NewIsMandatory.Value;
        }

        if (updatePropertyType.NewSortOrder.HasValue)
        {
            existingPropertyType.SortOrder = updatePropertyType.NewSortOrder.Value;
        }

        if (updatePropertyType.NewVariations.HasValue)
        {
            existingPropertyType.Variations = updatePropertyType.NewVariations.Value;
        }

        if (updatePropertyType.NewDataTypeAlias != null)
        {
            var dataType = await _dataTypeService.GetAsync(updatePropertyType.NewDataTypeAlias);

            if (dataType == null)
            {
                _logger.LogError("Data type '{DataTypeAlias}' not found for property '{PropertyAlias}'.", updatePropertyType.ExistingPropertyAlias, updatePropertyType.ExistingPropertyAlias);
                throw new InvalidOperationException($"Data type '{updatePropertyType.ExistingPropertyAlias}' not found for property '{updatePropertyType.ExistingPropertyAlias}'.");
            }

            existingPropertyType.DataTypeId = dataType.Id;
        }
    }

    /// <summary>
    /// Gets all content pages of a specific page type.
    /// </summary>
    /// <param name="contentType">The page type to get pages for.</param>
    /// <returns>A list of content pages of the specified type.</returns>
    private List<IContent> GetPagesOfType(IContentType contentType)
    {
        List<IContent> allPages = [];
        const int pageSize = 100;
        int pageIndex = 0;
        long totalRecords = 0;

        IQuery<IContent> filter = new UmbracoQuerying.Query<IContent>(_sqlContext);

        do
        {
            var pages = _contentService.GetPagedOfType(contentType.Id, pageIndex, pageSize, out totalRecords, filter, null);
            allPages.AddRange(pages);
            pageIndex++;
        } while (pageIndex * pageSize < totalRecords);

        return allPages;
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

    /// <summary>
    /// Updates a content page and throws an exception if the operation fails.
    /// Also ensures that published pages remain published after updates.
    /// </summary>
    /// <param name="page">The content page to update.</param>
    /// <exception cref="InvalidOperationException">Thrown when the save or publish operation fails.</exception>
    private void UpdatePageOrThrow(IContent page)
    {
        var saveResult = _contentService.Save(page);

        if (!saveResult.Success)
        {
            _logger.LogError("Failed to save page '{PageName}'.", page.Name);
            throw new InvalidOperationException($"Failed to save page '{page.Name}'.");
        }

        // Republish the page if it was already published to ensure changes are live
        if (page.Published)
        {
            var publishResult = _contentService.Publish(page, page.PublishedCultures.ToArray());
            
            if (!publishResult.Success)
            {
                _logger.LogError("Failed to publish page '{PageName}'.", page.Name);
                throw new InvalidOperationException($"Failed to publish page '{page.Name}'.");
            }
        }
    }

    /// <summary>
    /// Updates a page type and throws an exception if the operation fails.
    /// </summary>
    /// <param name="pageType">The page type to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the update operation fails.</exception>
    private async Task UpdatePageTypeOrThrowAsync(IContentType pageType)
    {
        var saveResult = await _contentTypeService.UpdateAsync(pageType, Constants.Security.SuperUserKey);

        if (!saveResult.Success)
        {
            _logger.LogError("Failed to save page type '{PageTypeAlias}'.", pageType.Alias);
            throw new InvalidOperationException($"Failed to save page type '{pageType.Alias}'.");
        }
    }

    /// <summary>
    /// Updates property groups in an existing page type.
    /// </summary>
    /// <param name="existingPageType">The page type containing the property groups.</param>
    /// <param name="updatePropertyGroups">The collection of property group updates to apply.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a specified property group doesn't exist.</exception>
    private async Task UpdatePropertyGroup(IContentType existingPageType, List<UpdatePropertyGroupData> updatePropertyGroups)
    {
        foreach (var propertyGroup in updatePropertyGroups)
        {
            var existingGroup = existingPageType.PropertyGroups
                .SingleOrDefault(x => x.Alias.Equals(propertyGroup.ExistingAlias, StringComparison.OrdinalIgnoreCase));

            if (existingGroup == null)
            {
                _logger.LogError("Property group '{GroupAlias}' does not exist in page type '{PageTypeAlias}', cannot update.", propertyGroup.ExistingAlias, existingPageType.Alias);
                throw new InvalidOperationException($"Property group '{propertyGroup.ExistingAlias}' does not exist in page type '{existingPageType.Alias}', cannot update.");
            }

            await FillUpdatedPropertyGroupValues(existingGroup, propertyGroup);
        }
    }

    #endregion
}
