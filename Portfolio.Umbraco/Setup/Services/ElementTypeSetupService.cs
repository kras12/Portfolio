using Portfolio.Umbraco.Setup.Models.PageManipulation.ElementTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Strings;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Infrastructure.Scoping;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, updating, and managing element types in the Umbraco content management system.
/// This service handles operations related to element types, which are used in block list editors, nested content, 
/// and other reusable content structures.
/// </summary>
public class ElementTypeSetupService : DocumentTypeSetupService, IElementTypeSetupService
{
    #region Fields
    
    private readonly IContentTypeService _contentTypeService;
    private readonly ILogger<ElementTypeSetupService> _logger;
    private readonly IScopeProvider _scopeProvider;
    private readonly IShortStringHelper _shortStringHelper;

    #endregion

    #region Constructors    

    /// <summary>
    /// Initializes a new instance of the <see cref="ElementTypeSetupService"/> class.
    /// </summary>
    /// <param name="contentTypeService">The Umbraco content type service used to create, retrieve, update, and delete content types.</param>
    /// <param name="scopeProvider">The scope provider used for managing database transaction scopes.</param>
    /// <param name="logger">The logger used to record operations and errors.</param>
    /// <param name="shortStringHelper">The helper used for string operations in Umbraco.</param>
    /// <param name="dataTypeService">The Umbraco data type service used to retrieve data type definitions.</param>
    /// <param name="contentService">The Umbraco content service used to manipulate content items.</param>
    /// <param name="sqlContext">The SQL context used for content querying.</param>

    public ElementTypeSetupService(IContentTypeService contentTypeService, IScopeProvider scopeProvider, 
        ILogger<ElementTypeSetupService> logger, IShortStringHelper shortStringHelper, IDataTypeService dataTypeService, 
        IContentService contentService, ISqlContext sqlContext) : 
        base(contentTypeService, scopeProvider, logger, shortStringHelper, dataTypeService, contentService, sqlContext)
    {
        _contentTypeService = contentTypeService;
        _scopeProvider = scopeProvider;
        _logger = logger;
        _shortStringHelper = shortStringHelper;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Creates a new element type in the Umbraco content management system.
    /// </summary>
    /// <param name="elementTypeInput">The data defining the element type to create, including name, alias, and property groups.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the element type already exists or there's a failure during the save operation.</exception>
    public async Task CreateElementTypeAsync(CreateElementTypeData elementTypeInput)
    {
        var existingElementType = _contentTypeService.Get(elementTypeInput.ElementTypeAlias);

        if (existingElementType != null)
        {
            _logger.LogInformation("Element type '{Alias}' already exists.", elementTypeInput.ElementTypeAlias);
            throw new InvalidOperationException($"Element type '{elementTypeInput.ElementTypeAlias}' already exists.");
        }

        using var scope = _scopeProvider.CreateScope();
        _logger.LogInformation("Creating elment type: '{Name}'", elementTypeInput.ElementTypeName);

        // Create the new content type (document type)
        var elementType = new ContentType(_shortStringHelper, -1)
        {
            Alias = elementTypeInput.ElementTypeAlias,
            Name = elementTypeInput.ElementTypeName,
            Description = elementTypeInput.ElementTypeDescription,
            AllowedAsRoot = false,
            Icon = elementTypeInput.Icon,
            IsElement = true,
            Variations = elementTypeInput.ContentVariation
        };

        // Add property groups and their properties
        foreach (var propertyGroup in elementTypeInput.PropertyGroups)
        {
            elementType.PropertyGroups.Add(await BuildPropertyGroup(propertyGroup));
        }

        await CreateDocumentTypeOrThrowAsync(elementType);
        _logger.LogInformation("Successfully created element type: '{ElementTypeName}'", elementType.Alias);

        scope.Complete();
    }

    /// <summary>
    /// Deletes an element type from the Umbraco content management system.
    /// </summary>
    /// <param name="elementTypeAlias">The alias of the element type to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the element type doesn't exist.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the delete operation.</exception>
    public async Task DeleteElementTypeAsync(string elementTypeAlias)
    {
        _logger.LogInformation("Deleting element type: '{ElementTypeAlias}'", elementTypeAlias);
        await DeleteDocumentTypeAsync(elementTypeAlias);
        _logger.LogInformation("Successfully deleted element type: '{ElementTypeName}'", elementTypeAlias);
    }

    /// <summary>
    /// Gets an element type by its alias.
    /// </summary>
    /// <param name="alias">The alias of the element type to get.</param>
    /// <returns>The element type if found; otherwise, null.</returns>
    public IContentType? GetElementType(string alias)
    {
        return _contentTypeService.Get(alias);
    }

    /// <summary>
    /// Replaces a property in an element type by creating a new property, copying content values from the 
    /// source property to the new property, and then removing the source property.
    /// </summary>
    /// <param name="elementTypeAlias">The alias of the element type containing the property to be replaced.</param>
    /// <param name="groupAlias">The alias of the property group containing the property to be replaced.</param>
    /// <param name="sourcePropertyAlias">The alias of the source property whose data will be copied before it is removed.</param>
    /// <param name="newPropertyData">The definition for the new property that will receive the copied content values.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when:
    /// - The element type doesn't exist
    /// - The property group doesn't exist in the element type
    /// - The source property doesn't exist in the property group
    /// - There's a failure during any step of the replacement process
    /// </exception>
    public async Task ReplacePropertyAsync(string elementTypeAlias, string groupAlias, string sourcePropertyAlias, CreatePropertyTypeData newPropertyData)
    {
        _logger.LogInformation("Starting property replacement: '{SourcePropertyAlias}' with '{NewPropertyAlias}' in element type '{ElementTypeAlias}'", sourcePropertyAlias, newPropertyData.PropertyAlias, elementTypeAlias);
        await ReplaceDocumentPropertyAsync(elementTypeAlias, groupAlias, sourcePropertyAlias, newPropertyData);
        _logger.LogInformation("Successfully replaced property '{SourcePropertyAlias}' with '{NewPropertyAlias}' in element type '{ElementTypeAlias}'", sourcePropertyAlias, newPropertyData.PropertyAlias, elementTypeAlias);
    }

    /// <summary>
    /// Updates an existing element type in the Umbraco content management system.
    /// </summary>
    /// <param name="data">The data defining the updates to apply to the element type.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the element type doesn't exist or there's a failure during the update operation.</exception>
    public async Task UpdateElementType(UpdateElementTypeData data)
    {
        var existingElementType = GetElementType(data.ElementTypeAlias);

        if (existingElementType == null)
        {
            _logger.LogError("Element type '{Alias}' does not exist, cannot update.", data.ElementTypeAlias);
            throw new InvalidOperationException($"Element type '{data.ElementTypeAlias}' does not exist, cannot update.");
        }

        using var scope = _scopeProvider.CreateScope();
        _logger.LogInformation("Updating element type: '{Name}'", data.ElementTypeAlias);

        // Update basic properties
        if (!string.IsNullOrWhiteSpace(data.ElementTypeName))
        {
            existingElementType.Name = data.ElementTypeName;
        }

        if (!string.IsNullOrWhiteSpace(data.ElementTypeDescription))
        {
            existingElementType.Description = data.ElementTypeDescription;
        }

        if (!string.IsNullOrWhiteSpace(data.Icon))
        {
            existingElementType.Icon = data.Icon;
        }

        if (data.ContentVariation.HasValue)
        {
            existingElementType.Variations = data.ContentVariation.Value;
        }

        // Update property groups
        if (data.DeletePropertyGroupsAliases != null && existingElementType.PropertyGroups != null && existingElementType.PropertyGroups.Count > 0)
        {
            DeletePropertyGroups(existingElementType, data.DeletePropertyGroupsAliases);
        }

        if (data.NewPropertyGroups != null)
        {
            if (existingElementType.PropertyGroups == null)
            {
                existingElementType.PropertyGroups = new PropertyGroupCollection();
            }

            var newPropertyGroups = await BuildPropertyGroups(data.NewPropertyGroups, existingElementType);
            newPropertyGroups.ForEach(x => existingElementType.PropertyGroups.Add(x));
        }

        if (data.UpdatePropertyGroups != null)
        {
            await UpdatePropertyGroups(existingElementType, data.UpdatePropertyGroups);
        }

        // Save 
        await UpdateDocumentTypeOrThrowAsync(existingElementType);
        _logger.LogInformation("Successfully updated element type: '{ElementTypeName}'", existingElementType.Alias);
        scope.Complete();
    }

    #endregion
}
