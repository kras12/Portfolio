using Portfolio.Umbraco.Setup.Models.PageManipulation.ElementTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Defines operations for creating, updating, and managing element types in the Umbraco content management system.
/// Element types are used in block lists, nested content, and other reusable content structures.
/// </summary>
public interface IElementTypeSetupService
{
    /// <summary>
    /// Creates a new element type in the Umbraco content management system.
    /// </summary>
    /// <param name="elementTypeInput">The data defining the element type to create, including name, alias, and property groups.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the element type already exists or there's a failure during the save operation.</exception>
    Task CreateElementTypeAsync(CreateElementTypeData elementTypeInput);

    /// <summary>
    /// Deletes an element type from the Umbraco content management system.
    /// </summary>
    /// <param name="elementTypeAlias">The alias of the element type to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the element type doesn't exist.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the delete operation.</exception>
    Task DeleteElementTypeAsync(string elementTypeAlias);

    /// <summary>
    /// Gets an element type by its alias.
    /// </summary>
    /// <param name="alias">The alias of the element type to get.</param>
    /// <returns>The element type if found; otherwise, null.</returns>
    IContentType? GetElementType(string alias);

    /// <summary>
    /// Replaces a property in an element type by creating a new property, copying content values from the source property to the new property, and then removing the source property.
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
    Task ReplacePropertyAsync(string elementTypeAlias, string groupAlias, string sourcePropertyAlias, CreatePropertyTypeData newPropertyData);

    /// <summary>
    /// Updates an existing element type in the Umbraco content management system.
    /// </summary>
    /// <param name="data">The data defining the updates to apply to the element type.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the element type doesn't exist or there's a failure during the update operation.</exception>
    Task UpdateElementTypeAsync(UpdateElementTypeData data);
}
