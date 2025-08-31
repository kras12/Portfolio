using Portfolio.Umbraco.Setup.Models.PageManipulation.Templates;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Infrastructure.Scoping;
using File = System.IO.File;
using UmbracoOperationStatus = Umbraco.Cms.Core.Services.OperationStatus;

namespace Portfolio.Umbraco.Setup.Services;

/// <summary>
/// Provides services for creating, retrieving, and deleting templates (views) in the Umbraco content management system.
/// This service handles template management operations during setup and migration processes.
/// </summary>
public class TemplateSetupService : ITemplateSetupService
{
    #region Fields

    private readonly IContentTypeService _contentTypeService;
    private readonly ILogger<TemplateSetupService> _logger;
    private readonly IScopeProvider _scopeProvider;
    private readonly ITemplateService _templateService;

    #endregion

    #region Constructors    

    /// <summary>
    /// Initializes a new instance of the <see cref="TemplateSetupService"/> class.
    /// </summary>
    /// <param name="templateService">The Umbraco template service used to create, retrieve, and delete templates.</param>
    /// <param name="logger">The logger used to record operations and errors.</param>
    /// <param name="scopeProvider">The scope provider used for managing database transaction scopes.</param>
    /// <param name="contentTypeService">The Umbraco content type service used to check if templates are in use.</param>
    public TemplateSetupService(ITemplateService templateService, ILogger<TemplateSetupService> logger, IScopeProvider scopeProvider, IContentTypeService contentTypeService)
    {
        _templateService = templateService;
        _logger = logger;
        _scopeProvider = scopeProvider;
        _contentTypeService = contentTypeService;
    }

    #endregion

    #region Methods    

    /// <summary>
    /// Creates a single template in Umbraco based on the provided template data.
    /// </summary>
    /// <param name="template">The template data object defining the template to create.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a template with the same name or alias already exists.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the template file does not exist at the specified path.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the template creation process.</exception>
    public async Task CreateTemplate(TemplateData template)
    {
        await CreateTemplates([template]);
    }

    /// <summary>
    /// Creates multiple templates in Umbraco based on the provided template data.
    /// Each template is created from a file at the specified path.
    /// </summary>
    /// <param name="templates">A collection of template data objects defining the templates to create.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a template with the same name or alias already exists.</exception>
    /// <exception cref="FileNotFoundException">Thrown when a template file does not exist at the specified path.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the template creation process.</exception>
    public async Task CreateTemplates(List<TemplateData> templates)
    {
        try
        {
            _logger.LogInformation("Starting template registration process.");
            using var scope = _scopeProvider.CreateScope();            

            foreach (var template in templates)
            {
                var existingTemplate = await _templateService.GetAsync(template.Alias);

                if (existingTemplate != null)
                {
                    _logger.LogError("Template '{TemplateName}' with alias '{TemplateAlias}' already exists.", template.Name, template.Alias);
                    throw new InvalidOperationException($"Template '{template.Name}' with alias '{template.Alias}' already exists.");
                }

                if (!File.Exists(template.FilePath))
                {
                    _logger.LogError("Template file '{FilePath}' not found.", template.FilePath);
                    throw new FileNotFoundException($"Template file '{template.FilePath}' not found.");
                }

                var content = await File.ReadAllTextAsync(template.FilePath);
                var result = await _templateService.CreateAsync(template.Name, template.Alias, content, Constants.Security.SuperUserKey);
                
                if (result.Status != UmbracoOperationStatus.TemplateOperationStatus.Success)
                {
                    _logger.LogError("Failed to register new template: '{TemplateName}' - StatusCode: '{StatusCode}'", template.Name, result.Status);
                    throw new Exception($"Failed to register new template: '{template.Name}' - StatusCode: ${result.Status}");
                }

                _logger.LogInformation("Successfully registered template: '{TemplateName}'", template.Name);
            }

            scope.Complete();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while registering template: '{Error}'", ex.Message);
            throw;
        }
    }


    /// <summary>
    /// Deletes a template from Umbraco by its alias.
    /// The template will only be deleted if it exists and is not in use by any content types.
    /// </summary>
    /// <param name="alias">The alias of the template to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the template doesn't exist or is in use by a content type.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the template deletion process.</exception>
    public async Task DeleteTemplatesAsync(string alias)
    {
        try
        {
            _logger.LogInformation("Starting template removal process.");
            using var scope = _scopeProvider.CreateScope();

            var existingTemplate = await _templateService.GetAsync(alias);

            if (existingTemplate == null)
            {
                _logger.LogError("Template '{TemplateAlias}' does not exist.", alias);
                throw new InvalidOperationException($"Template '{alias}' does not exist.");
            }

            var isInUse = IsTemplateInUse(alias);

            if (isInUse)
            {
                _logger.LogError("Template '{TemplateAlias}' is in use and cannot be removed.", alias);
                throw new InvalidOperationException($"Template '{alias}' is in use and cannot be removed.");
            }

            await _templateService.DeleteAsync(existingTemplate.Alias, Constants.Security.SuperUserKey);
            _logger.LogInformation("Successfully removed template: '{TemplateAlias}'", alias);


            scope.Complete();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while removing templates: '{Error}'", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Retrieves a template from Umbraco by its alias.
    /// </summary>
    /// <param name="templateAlias">The alias of the template to retrieve.</param>
    /// <returns>A task that represents the asynchronous operation, yielding the template if found; otherwise, null.</returns>
    public Task<ITemplate?> GetTemplateAsync(string templateAlias)
    {
        return _templateService.GetAsync(templateAlias);
    }

    /// <summary>
    /// Checks if a template is in use by any content type in Umbraco.
    /// </summary>
    /// <param name="templateAlias">The alias of the template to check.</param>
    /// <returns>True if the template is in use by at least one content type; otherwise, false.</returns>
    private bool IsTemplateInUse(string templateAlias)
    {
        return _contentTypeService.GetAll()
            .Where(x => x.IsAllowedTemplate(templateAlias))
            .Any();
    }

    #endregion
}
