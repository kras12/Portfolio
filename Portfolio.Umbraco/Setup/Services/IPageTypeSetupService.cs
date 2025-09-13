using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, updating, and managing page types (document types) in the Umbraco content management system.
/// This interface defines operations for programmatic management of content type structure during setup and migration processes.
/// </summary>
public interface IPageTypeSetupService
{
    /// <summary>
    /// Creates a new page type (document type) in the Umbraco content management system.
    /// </summary>
    /// <param name="pageTypeChange">The data defining the page type to create, including name, alias, property groups, and template.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page type already exists, the template doesn't exist, or there's a failure during the save operation.</exception>
    Task CreatePageTypeAsync(CreatePageTypeData pageTypeChange);
    
    /// <summary>
    /// Deletes a page type (document type) from the Umbraco content management system.
    /// </summary>
    /// <param name="pageTypeAlias">The alias of the page type to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page type doesn't exist.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the delete operation.</exception>
    Task DeletePageTypeAsync(string pageTypeAlias);
    
    /// <summary>
    /// Replaces a property in a page type by creating a new property, copying content values from the source property to the new property, and then removing the source property.
    /// </summary>
    /// <param name="pageTypeAlias">The alias of the page type containing the property to be replaced.</param>
    /// <param name="groupAlias">The alias of the property group containing the property to be replaced.</param>
    /// <param name="sourcePropertyAlias">The alias of the source property whose data will be copied before it is removed.</param>
    /// <param name="newPropertyData">The definition for the new property that will receive the copied content values.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page type doesn't exist, the property group doesn't exist, the source property doesn't exist, or there's a failure during the operation.</exception>
    Task ReplacePropertyAsync(string pageTypeAlias, string groupAlias, string sourcePropertyAlias, CreatePropertyTypeData newPropertyData);
    
    /// <summary>
    /// Updates an existing page type (document type) in the Umbraco content management system.
    /// </summary>
    /// <param name="data">The data defining the updates to apply to the page type.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the page type doesn't exist or there's a failure during the update operation.</exception>
    Task UpdatePageTypeAsync(UpdatePageTypeData data);
}
