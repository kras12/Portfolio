using Portfolio.Umbraco.Setup.Models.PageManipulation.DataTypes;
using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Defines operations for creating, updating, and managing data types in the Umbraco content management system.
/// Data types define how properties store and display content in the Umbraco backoffice.
/// </summary>
public interface IDataTypeSetupService
{
    /// <summary>
    /// Creates a new Block List data type in the Umbraco content management system.
    /// </summary>
    /// <param name="data">The data defining the Block List data type to create, including name, alias, description, and the element type to use.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="Exception">Thrown when a data type with the same name already exists or there's a failure during the save operation.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the built-in Block List editor is not found or the specified element type doesn't exist.</exception>
    Task CreateBlockListDataTypeAsync(CreateBlockListDataTypeData data);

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
    Task CreateDropdownDataTypeAsync(CreateDropdownDataTypeData data);

    /// <summary>
    /// Deletes a data type from the Umbraco content management system.
    /// </summary>
    /// <param name="dataTypeName">The name of the data type to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the data type doesn't exist.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the delete operation.</exception>
    Task DeleteDataTypeAsync(string dataTypeName);

    /// <summary>
    /// Gets a data type by its name.
    /// </summary>
    /// <param name="name">The name of the data type to get.</param>
    /// <returns>A task that resolves to the data type if found; otherwise, null.</returns>
    Task<IDataType?> GetDataTypeAsync(string name);
}