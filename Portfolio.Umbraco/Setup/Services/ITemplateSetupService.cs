using Portfolio.Umbraco.Setup.Models.PageManipulation.Templates;
using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, retrieving, and deleting templates (views) in the Umbraco content management system.
/// This interface defines operations for programmatic management of templates during setup and migration processes.
/// </summary>
public interface ITemplateSetupService
{
    /// <summary>
    /// Creates a single template in Umbraco based on the provided template data.
    /// The template is created from a file at the specified path in the template data.
    /// </summary>
    /// <param name="template">The template data object defining the template to create.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a template with the same name or alias already exists.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the template file does not exist at the specified path.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the template creation process.</exception>
    Task CreateTemplate(TemplateData templates);

    /// <summary>
    /// Creates multiple templates in Umbraco based on the provided template data.
    /// Each template is created from a file at the specified path.
    /// </summary>
    /// <param name="templates">A collection of template data objects defining the templates to create.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a template with the same name or alias already exists.</exception>
    /// <exception cref="FileNotFoundException">Thrown when a template file does not exist at the specified path.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the template creation process.</exception>
    Task CreateTemplates(List<TemplateData> templates);
    
    /// <summary>
    /// Deletes a template from Umbraco by its alias.
    /// The template will only be deleted if it exists and is not in use by any content types.
    /// </summary>
    /// <param name="alias">The alias of the template to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the template doesn't exist or is in use by a content type.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the template deletion process.</exception>
    Task DeleteTemplatesAsync(string alias);
    
    /// <summary>
    /// Retrieves a template from Umbraco by its alias.
    /// </summary>
    /// <param name="templateName">The alias of the template to retrieve.</param>
    /// <returns>A task that represents the asynchronous operation, yielding the template if found; otherwise, null.</returns>
    Task<ITemplate?> GetTemplateAsync(string templateName);
}
