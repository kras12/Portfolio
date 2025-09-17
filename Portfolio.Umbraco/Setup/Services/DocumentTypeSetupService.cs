using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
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
/// Base service for creating, updating, and managing document types in the Umbraco content management system.
/// This abstract class provides common functionality for different document type variants like page types, element types, and block list types.
/// </summary>
public abstract class DocumentTypeSetupService
{
    #region Fields
    
    private readonly IContentService _contentService;
    private readonly IContentTypeService _contentTypeService;
    private readonly IDataTypeService _dataTypeService;
    private readonly ILogger<DocumentTypeSetupService> _logger;
    private readonly IScopeProvider _scopeProvider;
    private readonly IShortStringHelper _shortStringHelper;
    private readonly ISqlContext _sqlContext;

    #endregion

    #region Constructors    

    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentTypeSetupService"/> class.
    /// </summary>
    /// <param name="contentTypeService">The Umbraco content type service used to create, retrieve, update, and delete content types.</param>
    /// <param name="scopeProvider">The scope provider used for managing database transaction scopes.</param>
    /// <param name="logger">The logger used to record operations and errors.</param>
    /// <param name="shortStringHelper">The helper used for string operations in Umbraco.</param>
    /// <param name="dataTypeService">The Umbraco data type service used to retrieve data type definitions.</param>
    /// <param name="contentService">The Umbraco content service used to manipulate content items.</param>
    /// <param name="sqlContext">The SQL context used for content querying.</param>
    protected DocumentTypeSetupService(IContentTypeService contentTypeService,
        IScopeProvider scopeProvider, ILogger<DocumentTypeSetupService> logger,
        IShortStringHelper shortStringHelper, IDataTypeService dataTypeService, 
        IContentService contentService, ISqlContext sqlContext)
    {
        _contentTypeService = contentTypeService;
        _scopeProvider = scopeProvider;
        _logger = logger;
        _shortStringHelper = shortStringHelper;
        _dataTypeService = dataTypeService;
        _contentService = contentService;
        _sqlContext = sqlContext;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Builds a collection of property types from the provided property type data.
    /// </summary>
    /// <param name="propertyTypes">A list of data objects defining property types to build.</param>
    /// <returns>A task that represents the asynchronous operation, yielding the collection of built property types.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a specified data type doesn't exist.</exception>
    protected async Task<PropertyTypeCollection> BuildDocumentPropertyTypes(List<CreatePropertyTypeData> propertyTypes)
    {
        var propertyTypesCollection = new PropertyTypeCollection(supportsPublishing: true);

        foreach (var propertyTypeData in propertyTypes)
        {
            var dataType = await _dataTypeService.GetAsync(propertyTypeData.DataTypeName);

            if (dataType == null)
            {
                _logger.LogError("Data type '{DataTypeName}' not found for property '{PropertyAlias}' while building document property types.", propertyTypeData.DataTypeName, propertyTypeData.PropertyAlias);
                throw new InvalidOperationException($"Data type '{propertyTypeData.DataTypeName}' not found for property '{propertyTypeData.PropertyAlias}' while building document property types.");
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
    protected async Task<PropertyGroup> BuildPropertyGroup(CreatePropertyGroupData propertyGroup)
    {
        return new PropertyGroup(isPublishing: true)
        {
            Name = propertyGroup.Name,
            Alias = propertyGroup.Alias,
            SortOrder = propertyGroup.SortOrder,
            PropertyTypes = await BuildDocumentPropertyTypes(propertyGroup.PropertyTypes)
        };
    }

    /// <summary>
    /// Builds multiple property groups for a document type.
    /// </summary>
    /// <param name="data">The collection of data defining the property groups to create.</param>
    /// <param name="existingPageType">The existing document type to which the property groups will be added.</param>
    /// <returns>A task that represents the asynchronous operation, yielding a list of the created property groups.</returns>
    protected async Task<List<PropertyGroup>> BuildPropertyGroups(List<CreatePropertyGroupData> data, IContentType existingPageType)
    {
        List<PropertyGroup> result = [];

        foreach (var item in data)
        {
            result.Add(await BuildPropertyGroup(item));
        }

        return result;
    }

    /// <summary>
    /// Creates a document type in Umbraco and throws an exception if the operation fails.
    /// </summary>
    /// <param name="documentType">The document type to create.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the creation operation fails.</exception>
    protected async Task CreateDocumentTypeOrThrowAsync(IContentType documentType)
    {
        var saveResult = await _contentTypeService.CreateAsync(documentType, Constants.Security.SuperUserKey);

        if (!saveResult.Success)
        {
            _logger.LogError("Failed to create document type '{DocumentTypeAlias}'.", documentType.Alias);
            throw new InvalidOperationException($"Failed to create document type '{documentType.Alias}'.");
        }

        _logger.LogInformation("Successfully created document type: '{DocumentTypeAlias}'", documentType.Alias);
    }

    /// <summary>
    /// Deletes a document type from Umbraco.
    /// </summary>
    /// <param name="documentTypeAlias">The alias of the document type to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the document type doesn't exist.</exception>
    /// <exception cref="Exception">Thrown when the delete operation fails.</exception>

    protected async Task DeleteDocumentTypeAsync(string documentTypeAlias)
    {
        var existingDocumentType = GetDocumentType(documentTypeAlias);

        if (existingDocumentType == null)
        {
            _logger.LogInformation("Document type '{Alias}' does not exist, nothing to delete.", documentTypeAlias);
            throw new InvalidOperationException($"Document type '{documentTypeAlias}' does not exist, nothing to delete.");
        }

        using var scope = _scopeProvider.CreateScope();
        _logger.LogInformation("Deleting Document type: '{Alias}'", documentTypeAlias);
        var result = await _contentTypeService.DeleteAsync(existingDocumentType.Key, Constants.Security.SuperUserKey);

        if (result != UmbracoOperationStatus.ContentTypeOperationStatus.Success)
        {
            _logger.LogError("Failed to delete Document type: '{DocumentTypeAlias}' - StatusCode: '{StatusCode}'", existingDocumentType.Alias, result);
            throw new Exception($"Failed to delete Document type with alias: '{existingDocumentType.Alias}' - StatusCode: ${result}");
        }

        _logger.LogInformation("Successfully deleted Document type: '{DocumentTypeName}'", existingDocumentType.Alias);
        scope.Complete();
    }

    /// <summary>
    /// Deletes property groups from a document type.
    /// </summary>
    /// <param name="existingDocumentType">The document type containing the property groups to delete.</param>
    /// <param name="deletePropertyGroupsAliases">A list of aliases identifying the property groups to delete.</param>

    protected void DeletePropertyGroups(IContentType existingDocumentType, List<string> deletePropertyGroupsAliases)
    {
        foreach (var deletePropertyGroupAlias in deletePropertyGroupsAliases)
        {
            var propertyGroup = existingDocumentType.PropertyGroups
                           .SingleOrDefault(x => x.Alias.Equals(deletePropertyGroupAlias, StringComparison.OrdinalIgnoreCase));

            if (propertyGroup != null)
            {
                existingDocumentType.PropertyGroups.Remove(propertyGroup);
            }
        }
    }

    /// <summary>
    /// Retrieves a document type from Umbraco by its alias.
    /// </summary>
    /// <param name="alias">The unique alias of the document type to retrieve.</param>
    /// <returns>
    /// The <see cref="IContentType"/> if found; otherwise, <see langword="null"/>.
    /// </returns>
    protected IContentType? GetDocumentType(string alias)
    {
        return _contentTypeService.Get(alias);
    }

    /// <summary>
    /// Replaces a property in a document type by creating a new property, copying content values from the source property to the new property, and then removing the source property.
    /// </summary>
    /// <param name="documentTypeAlias">The alias of the document type containing the property to be replaced.</param>
    /// <param name="groupAlias">The alias of the property group containing the property to be replaced.</param>
    /// <param name="sourcePropertyAlias">The alias of the source property whose data will be copied before it is removed.</param>
    /// <param name="newPropertyData">The definition for the new property that will receive the copied content values.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when:
    /// - The document type doesn't exist
    /// - The property group doesn't exist in the document type
    /// - The source property doesn't exist in the property group
    /// - There's a failure during any step of the replacement process
    /// </exception>
    protected async Task ReplaceDocumentPropertyAsync(string documentTypeAlias, string groupAlias, string sourcePropertyAlias, CreatePropertyTypeData newPropertyData)
    {
        var existingDocumentType = GetDocumentType(documentTypeAlias);

        if (existingDocumentType == null)
        {
            _logger.LogError("Document type '{DocumentTypeAlias}' does not exist, cannot replace property.", documentTypeAlias);
            throw new InvalidOperationException($"Document type '{documentTypeAlias}' does not exist, cannot replace property.");
        }

        var existingGroup = existingDocumentType.PropertyGroups?
            .SingleOrDefault(x => x.Alias.Equals(groupAlias, StringComparison.OrdinalIgnoreCase));

        if (existingGroup == null)
        {
            _logger.LogError("Property group '{GroupAlias}' does not exist in document type '{DocumentTypeAlias}'.", groupAlias, documentTypeAlias);
            throw new InvalidOperationException($"Property group '{groupAlias}' does not exist in document type '{documentTypeAlias}'.");
        }

        if (existingGroup.PropertyTypes?.Any(x => x.Alias.Equals(sourcePropertyAlias, StringComparison.OrdinalIgnoreCase)) != true)
        {
            _logger.LogError("Source property '{SourcePropertyAlias}' does not exist in group '{GroupAlias}' of document type '{DocumentTypeAlias}'.", sourcePropertyAlias, groupAlias, documentTypeAlias);
            throw new InvalidOperationException($"Source property '{sourcePropertyAlias}' does not exist in group '{groupAlias}' of document type '{documentTypeAlias}'.");
        }

        using var scope = _scopeProvider.CreateScope();
        _logger.LogInformation("Replacing property '{SourcePropertyAlias}' with '{NewPropertyAlias}' in group '{GroupAlias}' of document type '{DocumentTypeAlias}'.", sourcePropertyAlias, newPropertyData.PropertyAlias, groupAlias, documentTypeAlias);

        // Step 1: Add the new property
        var newProperty = (await BuildDocumentPropertyTypes([newPropertyData])).Single();
        existingGroup.PropertyTypes.Add(newProperty);
        await UpdateDocumentTypeOrThrowAsync(existingDocumentType);

        // Step 2: Copy values from old property to new property
        var documentsToUpdate = GetDocumentsOfType(existingDocumentType);
        CopyDocumentPropertyValues(documentsToUpdate, sourcePropertyAlias, newProperty.Alias);
        documentsToUpdate.ForEach(x => UpdateDocumentOrThrow(x));

        // Step 3: Delete the old property
        DeleteProperty(existingGroup, sourcePropertyAlias);
        await UpdateDocumentTypeOrThrowAsync(existingDocumentType);

        scope.Complete();
    }

    /// <summary>
    /// Updates a document type in Umbraco and throws an exception if the operation fails.
    /// </summary>
    /// <param name="documentType">The document type to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the update operation fails.</exception>

    protected async Task UpdateDocumentTypeOrThrowAsync(IContentType documentType)
    {
        var saveResult = await _contentTypeService.UpdateAsync(documentType, Constants.Security.SuperUserKey);

        if (!saveResult.Success)
        {
            _logger.LogError("Failed to save document type '{DocumentTypeAlias}'.", documentType.Alias);
            throw new InvalidOperationException($"Failed to save document type '{documentType.Alias}'.");
        }
    }

    /// <summary>
    /// Updates property groups in an existing document type.
    /// </summary>
    /// <param name="existingDocumentType">The document type containing the property groups to update.</param>
    /// <param name="updatePropertyGroups">The collection of property group updates to apply.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a specified property group doesn't exist in the document type.</exception>

    protected async Task UpdatePropertyGroups(IContentType existingDocumentType, List<UpdatePropertyGroupData> updatePropertyGroups)
    {
        foreach (var propertyGroup in updatePropertyGroups)
        {
            var existingGroup = existingDocumentType.PropertyGroups
                .SingleOrDefault(x => x.Alias.Equals(propertyGroup.ExistingAlias, StringComparison.OrdinalIgnoreCase));

            if (existingGroup == null)
            {
                _logger.LogError("Property group '{GroupAlias}' does not exist in document type '{DocumentTypeAlias}', cannot update.", propertyGroup.ExistingAlias, existingDocumentType.Alias);
                throw new InvalidOperationException($"Property group '{propertyGroup.ExistingAlias}' does not exist in document type '{existingDocumentType.Alias}', cannot update.");
            }

            await FillUpdatedPropertyGroupValues(existingGroup, propertyGroup);
        }
    }

    /// <summary>
    /// Copies property values from a source property to a target property for a collection of documents.
    /// </summary>
    /// <param name="documents">The collection of documents to update.</param>
    /// <param name="sourcePropertyAlias">The alias of the source property to copy values from.</param>
    /// <param name="targetPropertyAlias">The alias of the target property to copy values to.</param>
    private void CopyDocumentPropertyValues(List<IContent> documents, string sourcePropertyAlias, string targetPropertyAlias)
    {
        foreach (var document in documents)
        {
            var sourceValue = document.GetValue(sourcePropertyAlias);

            if (sourceValue == null)
            {
                _logger.LogInformation("No value found for source property '{SourcePropertyAlias}' on document '{DocumentName}'. Skipping.", sourcePropertyAlias, document.Name);
                continue;
            }

            document.SetValue(targetPropertyAlias, sourceValue);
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

        // Handle property type deletions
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

        // Handle new property types
        if (propertyGroup.NewPropertyTypes != null)
        {
            var distinctNewSortOrders = propertyGroup.NewPropertyTypes
                .Select(x => x.SortOrder)
                .Distinct()
                .Count();

            if (distinctNewSortOrders != propertyGroup.NewPropertyTypes.Count)
            {
                _logger.LogWarning("Duplicate sort orders found in new property types for group '{PropertyGroupAlias}'. Sort orders should be unique to ensure consistent ordering.", propertyGroup.ExistingAlias);
            }

            var newPropertyTypes = await BuildDocumentPropertyTypes(propertyGroup.NewPropertyTypes);

            if (existingPropertyGroup.PropertyTypes == null)
            {
                existingPropertyGroup.PropertyTypes = new PropertyTypeCollection(supportsPublishing: true);
            }

            foreach (var newPropertyType in newPropertyTypes)
            {
                // Ensure a non negative sort order or at the end if SortOrder is high
                var insertIndex = Math.Min(
                    Math.Max(newPropertyType.SortOrder - 1, 0),
                    existingPropertyGroup.PropertyTypes.Count
                );

                existingPropertyGroup.PropertyTypes.Insert(insertIndex, newPropertyType);
            }
        }

        // Handle property type updates
        if (propertyGroup.UpdatePropertyTypes != null)
        {
            if (existingPropertyGroup.PropertyTypes == null)
            {
                _logger.LogError("Property group '{GroupAlias}' has no property types to update.", propertyGroup.ExistingAlias);
                throw new InvalidOperationException($"Property group '{propertyGroup.ExistingAlias}' has no property types to update.");
            }

            var distinctUpdatedSortOrders = propertyGroup.UpdatePropertyTypes
                .Where(x => x.NewSortOrder.HasValue)
                .Select(x => x.NewSortOrder)
                .Distinct()
                .Count();

            var totalUpdatedSortOrders = propertyGroup.UpdatePropertyTypes
                .Where(x => x.NewSortOrder.HasValue)
                .Count();

            if (distinctUpdatedSortOrders != totalUpdatedSortOrders)
            {
                _logger.LogWarning("Duplicate sort orders found in updated property types for group '{PropertyGroupAlias}'. Sort orders should be unique to ensure consistent ordering.", propertyGroup.ExistingAlias);
            }

            // Sort updates by new sort order to ensure correct reordering
            // Reordering insertions needs to happen top to bottom to maintain correct positioning
            var sortedUpdates = propertyGroup.UpdatePropertyTypes
                .OrderBy(x => x.NewSortOrder ?? int.MaxValue) // Properties without a new sort order go to the end
                .ToList();

            foreach (var updatePropertyType in sortedUpdates)
            {
                var existingPropertyType = existingPropertyGroup.PropertyTypes
                .FirstOrDefault(x => x.Alias.Equals(updatePropertyType.ExistingPropertyAlias, StringComparison.OrdinalIgnoreCase));

                if (existingPropertyType == null)
                {
                    _logger.LogError("Property '{PropertyAlias}' does not exist in group '{GroupAlias}', cannot update.", updatePropertyType.ExistingPropertyAlias, propertyGroup.ExistingAlias);
                    throw new InvalidOperationException($"Property '{updatePropertyType.ExistingPropertyAlias}' does not exist in group '{propertyGroup.ExistingAlias}', cannot update.");
                }

                var oldSortOrder = existingPropertyType.SortOrder;
                await FillUpdatedPropertyTypeValues(existingPropertyType, updatePropertyType);
                var newSortOrder = existingPropertyType.SortOrder;

                // Reorder the property types collection if the sort order has changed
                if (newSortOrder != oldSortOrder)
                {
                    _logger.LogDebug("Sort order for property '{PropertyAlias}' changed from {OldSortOrder} to {NewSortOrder} in group '{GroupAlias}'.", 
                        existingPropertyType.Alias, oldSortOrder, newSortOrder, propertyGroup.ExistingAlias);

                    var existingIndex = existingPropertyGroup.PropertyTypes.IndexOf(existingPropertyType);
                    existingPropertyGroup.PropertyTypes.RemoveAt(existingIndex);

                    var newIndex = Math.Min(
                        Math.Max(newSortOrder - 1, 0),
                        existingPropertyGroup.PropertyTypes.Count
                    );

                    existingPropertyGroup.PropertyTypes.Insert(newIndex, existingPropertyType);
                }
            }
        }

        // Recalculate sort orders to ensure they are sequential
        if (existingPropertyGroup.PropertyTypes != null)
        {
            ReCalculatePropertySortOrders(existingPropertyGroup.PropertyTypes);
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

        if (updatePropertyType.NewDataTypeName != null)
        {
            var dataType = await _dataTypeService.GetAsync(updatePropertyType.NewDataTypeName);

            if (dataType == null)
            {
                _logger.LogError("Data type '{DataTypeName}' not found for property '{PropertyAlias}'.", updatePropertyType.NewDataTypeName, updatePropertyType.ExistingPropertyAlias);
                throw new InvalidOperationException($"Data type '{updatePropertyType.NewDataTypeName}' not found for property '{updatePropertyType.ExistingPropertyAlias}'.");
            }

            existingPropertyType.DataTypeId = dataType.Id;
        }
    }

    /// <summary>
    /// Retrieves all content items of a specific document type from the Umbraco content repository.
    /// </summary>
    /// <param name="documentType">The document type definition used to filter content items.</param>
    /// <returns>
    /// A list of content items (<see cref="IContent"/>) that are based on the specified document type.
    /// Returns an empty list if no matching content items are found.
    /// </returns>
    /// <remarks>
    /// This method uses paging to efficiently retrieve large sets of content items.
    /// Content is retrieved in batches of 100 items to prevent memory issues with large content repositories.
    /// The method continues fetching pages until all matching content items have been retrieved.
    /// </remarks>
    private List<IContent> GetDocumentsOfType(IContentType documentType)
    {
        List<IContent> allDocuments = [];
        const int pageSize = 100;
        int pageIndex = 0;
        long totalRecords = 0;

        IQuery<IContent> filter = new UmbracoQuerying.Query<IContent>(_sqlContext);

        do
        {
            var documents = _contentService.GetPagedOfType(documentType.Id, pageIndex, pageSize, out totalRecords, filter, null);
            allDocuments.AddRange(documents);
            pageIndex++;
        } while (pageIndex * pageSize < totalRecords);

        return allDocuments;
    }

    /// <summary>
    /// Ensures that property sort order values are sequential and consistent with their physical position in the collection.
    /// This method explicitly assigns new SortOrder values to each property type, starting from 1 and incrementing sequentially.
    /// </summary>
    /// <param name="propertyTypes">The collection of property types whose SortOrder values will be updated.</param>
    /// <remarks>
    /// This method addresses a limitation in Umbraco where both the SortOrder property values and the physical order in the 
    /// PropertyTypeCollection must be synchronized for proper display in the backoffice. 
    /// </remarks>
    private void ReCalculatePropertySortOrders(PropertyTypeCollection propertyTypes)
    {
        var currentSortOrder = 1;

        foreach (var propertyType in propertyTypes)
        {
            _logger.LogDebug("Setting sort order for property '{PropertyAlias}' to {SortOrder}.", propertyType.Alias, currentSortOrder);
            propertyType.SortOrder = currentSortOrder;            
            currentSortOrder++;
        }
    }

    /// <summary>
    /// Gets all content documents of a specific document type.
    /// </summary>
    /// <param name="documentType">The document type to get documents for.</param>
    /// <returns>A list of content documents of the specified type.</returns>
    /// <summary>
    /// Updates a content document and throws an exception if the operation fails.
    /// Also ensures that published documents remain published after updates.
    /// </summary>
    /// <param name="document">The content document to update.</param>
    /// <exception cref="InvalidOperationException">Thrown when the save or publish operation fails.</exception>

    private void UpdateDocumentOrThrow(IContent document)
    {
        var saveResult = _contentService.Save(document);

        if (!saveResult.Success)
        {
            _logger.LogError("Failed to save document '{DocumentName}'.", document.Name);
            throw new InvalidOperationException($"Failed to save document '{document.Name}'.");
        }

        // Republish the document if it was already published to ensure changes are live
        if (document.Published)
        {
            var publishResult = _contentService.Publish(document, document.PublishedCultures.ToArray());
            
            if (!publishResult.Success)
            {
                _logger.LogError("Failed to publish document '{DocumentName}'.", document.Name);
                throw new InvalidOperationException($"Failed to publish document '{document.Name}'.");
            }
        }
    }

    #endregion
}
