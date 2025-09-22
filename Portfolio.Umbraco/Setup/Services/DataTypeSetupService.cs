using Portfolio.Umbraco.Setup.Models.PageManipulation.DataTypes;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Services;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, updating, and managing data types in the Umbraco content management system.
/// This service handles operations related to data types, which define how properties store and display content in the Umbraco backoffice.
/// </summary>
public class DataTypeSetupService : IDataTypeSetupService
{
    /// <summary>
    /// The UI alias used for Block List Editor data types in Umbraco.
    /// </summary>
    private const string _blockListEditorUiAlias = "Umb.PropertyEditorUi.BlockList";

    /// <summary>
    /// The JSON serializer used for handling data type configuration.
    /// </summary>
    private readonly IConfigurationEditorJsonSerializer _configurationEditorJsonSerializer;
    
    /// <summary>
    /// The Umbraco data type service used to create, retrieve, update, and delete data types.
    /// </summary>
    private readonly IDataTypeService _dataTypeService;
    
    /// <summary>
    /// The element type setup service used to retrieve element types for block list configurations.
    /// </summary>
    private readonly IElementTypeSetupService _elementTypeSetupService;
    
    /// <summary>
    /// The logger used to record operations and errors.
    /// </summary>
    private readonly ILogger<DataTypeSetupService> _logger;
    
    /// <summary>
    /// The collection of available property editors in Umbraco.
    /// </summary>
    private readonly PropertyEditorCollection _propertyEditors;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataTypeSetupService"/> class.
    /// </summary>
    /// <param name="dataTypeService">The Umbraco data type service used to create, retrieve, update, and delete data types.</param>
    /// <param name="logger">The logger used to record operations and errors.</param>
    /// <param name="propertyEditors">The collection of available property editors in Umbraco.</param>
    /// <param name="configurationEditorJsonSerializer">The JSON serializer used for handling data type configuration.</param>
    /// <param name="elementTypeSetupService">The element type setup service used to retrieve element types for block list configurations.</param>
    public DataTypeSetupService(
        IDataTypeService dataTypeService,
        ILogger<DataTypeSetupService> logger,
        PropertyEditorCollection propertyEditors,
        IConfigurationEditorJsonSerializer configurationEditorJsonSerializer,
        IElementTypeSetupService elementTypeSetupService)
    {
        _dataTypeService = dataTypeService;
        _logger = logger;
        _propertyEditors = propertyEditors;
        _configurationEditorJsonSerializer = configurationEditorJsonSerializer;
        _elementTypeSetupService = elementTypeSetupService;
    }

    /// <summary>
    /// Creates a new Block List data type in the Umbraco content management system.
    /// </summary>
    /// <param name="data">The data defining the Block List data type to create, including name, alias, description, and the element type to use.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="Exception">Thrown when a data type with the same name already exists or there's a failure during the save operation.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the built-in Block List editor is not found or the specified element type doesn't exist.</exception>
    public async Task CreateBlockListDataTypeAsync(CreateBlockListDataTypeData data)
    {

        var existingDataType = await _dataTypeService.GetAsync(data.DataTypeName);

        if (existingDataType != null)
        {
            _logger.LogError("Data type with name '{DataTypeName}' already exists.", data.DataTypeName);
            throw new Exception($"Data type with name '{data.DataTypeName}' already exists.");
        }

        // Create the Block List Data Type
        var blockListEditor = _propertyEditors.FirstOrDefault(x => x.Alias == Constants.PropertyEditors.Aliases.BlockList);

        if (blockListEditor == null)
        {
            _logger.LogError("Built-in Block List editor not found. Ensure Umbraco is properly installed.");
            throw new InvalidOperationException("Built-in Block List editor not found. Ensure Umbraco is properly installed.");
        }

        var blockListDataType = new DataType(blockListEditor, _configurationEditorJsonSerializer)
        {
            Name = data.DataTypeName,
            DatabaseType = ValueStorageType.Ntext,
            EditorUiAlias = _blockListEditorUiAlias
        };

        // Add the Element Type to the Block List configuration
        var elementType = _elementTypeSetupService.GetElementType(data.ElementTypeAlias);
        
        if (elementType == null)
        {
            _logger.LogError("Element type with alias '{ElementTypeAlias}' not found.", data.ElementTypeAlias);
            throw new InvalidOperationException($"Element type with alias '{data.ElementTypeAlias}' not found.");
        }

        var configurationData = new Dictionary<string, object>
        {
            {
                "blocks", new[]
                {
                    new Dictionary<string, object>
                    {
                        { "contentElementTypeKey", elementType.Key.ToString() },
                        { "label", "{{technology}}: {{linkUrl.Name}}" }
                    }
                }
            }        
        };

        blockListDataType.ConfigurationData = configurationData;

        // Save the Data Type
        var result = await _dataTypeService.CreateAsync(blockListDataType, Constants.Security.SuperUserKey);

        if (!result.Success)
        {
            _logger.LogError("Failed to create Block List data type '{DataTypeName}'. Status: '{Status}'", data.DataTypeName, result.Status);
            throw new Exception($"Failed to create Block List data type '{data.DataTypeName}'. Status: '{result.Status}'");
        }

        _logger.LogInformation("Successfully created Block List data type '{DataTypeName}'.", data.DataTypeName);
    }

    /// <summary>
    /// Creates a new dropdown data type in the Umbraco content management system.
    /// </summary>
    /// <param name="data">The data defining the dropdown data type to create, including name, description, and dropdown items.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="Exception">Thrown when a data type with the same name already exists or there's a failure during the save operation.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the built-in dropdown editor is not found in the Umbraco installation.</exception>
    /// <remarks>
    /// This method creates a flexible dropdown list editor data type with the specified configuration.
    /// The created dropdown allows single selection and is configured as mandatory by default.
    /// </remarks>
    public async Task CreateDropdownDataTypeAsync(CreateDropdownDataTypeData data)
    {
        var existingDataType = await _dataTypeService.GetAsync(data.DataTypeName);

        if (existingDataType != null)
        {
            _logger.LogError("Data type with name '{DataTypeName}' already exists.", data.DataTypeName);
            throw new Exception($"Data type with name '{data.DataTypeName}' already exists.");
        }

        var dropdownEditor = _propertyEditors.FirstOrDefault(x => x.Alias == Constants.PropertyEditors.Aliases.DropDownListFlexible);

        if (dropdownEditor == null)
        {
            _logger.LogError("Built-in Dropdown editor not found. Ensure Umbraco is properly installed.");
            throw new InvalidOperationException("Built-in Dropdown editor not found. Ensure Umbraco is properly installed.");
        }

        var dropdownDataType = new DataType(dropdownEditor, _configurationEditorJsonSerializer)
        {
            Name = data.DataTypeName,
            DatabaseType = ValueStorageType.Nvarchar,
            EditorUiAlias = "Umb.PropertyEditorUi.Dropdown"
        };

        var configurationData = new Dictionary<string, object>
        {
            { "items", data.DropDownItems.Select(
                item => item.Text
                ).ToList()
            },
            { "multiple", false }
        };

        dropdownDataType.ConfigurationData = configurationData;

        var result = await _dataTypeService.CreateAsync(dropdownDataType, Constants.Security.SuperUserKey);

        if (!result.Success)
        {
            _logger.LogError("Failed to create Dropdown data type '{DataTypeName}'. Status: '{Status}'", data.DataTypeName, result.Status);
            throw new Exception($"Failed to create Dropdown data type '{data.DataTypeName}'. Status: '{result.Status}'");
        }

        _logger.LogInformation("Successfully created Dropdown data type '{DataTypeName}'.", data.DataTypeName);
    }

    /// <summary>
    /// Deletes a data type from the Umbraco content management system.
    /// </summary>
    /// <param name="dataTypeName">The name of the data type to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the data type doesn't exist.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the delete operation.</exception>
    public async Task DeleteDataTypeAsync(string dataTypeName)
    {
        var existingDataType = await GetDataTypeAsync(dataTypeName);

        if (existingDataType == null)
        {
            _logger.LogInformation("Data type '{Name}' does not exist, nothing to delete.", dataTypeName);
            throw new InvalidOperationException($"Data type '{dataTypeName}' does not exist, nothing to delete.");
        }

        _logger.LogInformation("Deleting data type: '{Name}'", dataTypeName);
        var result = await _dataTypeService.DeleteAsync(existingDataType.Key, Constants.Security.SuperUserKey);

        if (!result.Success)
        {
            _logger.LogError("Failed to delete data type: '{DataTypeName}' - StatusCode: '{StatusCode}'", existingDataType.Name, result);
            throw new Exception($"Failed to delete data type with name: '{existingDataType.Name}' - StatusCode: ${result.Status}");
        }

        _logger.LogInformation("Successfully deleted data type: '{DataTypeName}'", existingDataType.Name);
    }

    /// <summary>
    /// Gets a data type by its name.
    /// </summary>
    /// <param name="name">The name of the data type to get.</param>
    /// <returns>A task that resolves to the data type if found; otherwise, null.</returns>
    public Task<IDataType?> GetDataTypeAsync(string name)
    {
        return _dataTypeService.GetAsync(name);
    }
}
