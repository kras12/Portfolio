using Portfolio.Umbraco.Setup.Models.PageManipulation.Templates;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Portfolio.Umbraco.Migrations.Versions.V1;

/// <summary>
/// Migration that creates the initial Razor templates required by the Umbraco site.
/// This is the first step in the V1 migration sequence, establishing the view templates
/// needed for rendering content pages.
/// </summary>
/// <remarks>
/// This migration creates three essential templates:
/// - Master: The base layout template that provides common page structure
/// - HomePage: The template for rendering the site's landing page
/// - ProjectsPage: The template for rendering the projects listing page
/// 
/// These templates must be created before:
/// - <see cref="V1AddInitialPageTypesMigration"/> (page types reference these templates)
/// - <see cref="V1AddInitialPagesMigration"/> (content pages use page types that reference these templates)
/// </remarks>
public class V1AddInitialTemplatesMigration : AsyncMigrationBase
{
    private const string _migrationName = "AddInitialTemplates";
    private ITemplateSetupService _templateSetupService;

    /// <summary>
    /// Initializes a new instance of the <see cref="V1AddInitialTemplatesMigration"/> class.
    /// </summary>
    /// <param name="context">The migration context provided by Umbraco.</param>
    /// <param name="templateSetupService">The service used to create and manage templates.</param>
    public V1AddInitialTemplatesMigration(IMigrationContext context, ITemplateSetupService templateSetupService) : base(context)
    {
        _templateSetupService = templateSetupService;
    }

    /// <summary>
    /// Executes the migration to create initial templates.
    /// </summary>
    /// <returns>A task that represents the asynchronous migration operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a template with the same name or alias already exists.</exception>
    /// <exception cref="FileNotFoundException">Thrown when a template file does not exist at the specified path.</exception>
    /// <exception cref="Exception">Thrown when there's a failure during the template creation process.</exception>
    protected override async Task MigrateAsync()
    {
        Logger.LogInformation("Starting migration: {MigrationName}", _migrationName);

        try
        {
            await _templateSetupService.CreateTemplates(BuildTemplatesToAdd());
            Logger.LogInformation("Migration {MigrationName} completed successfully.", _migrationName);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "An error occurred during migration: {MigrationName}", _migrationName);
            throw;
        }
    }

    /// <summary>
    /// Builds the list of templates to be added to Umbraco.
    /// </summary>
    /// <returns>A list of <see cref="TemplateData"/> objects defining the templates to create.</returns>
    private List<TemplateData> BuildTemplatesToAdd()
    {
        List<TemplateData> templatesToAdd = [];

        templatesToAdd.Add(new TemplateData(
            name: "Master",
            alias: "master",
            filePath: "Views/master.cshtml"
        ));

        templatesToAdd.Add(new TemplateData(
           name: "HomePage",
           alias: "homePage",
           filePath: "Views/HomePage.cshtml"
        ));

        templatesToAdd.Add(new TemplateData(
            name: "ProjectsPage",
            alias: "projectsPage",
            filePath: "Views/ProjectsPage.cshtml"
            ));

        templatesToAdd.Add(new TemplateData(
            name: "ProjectPage",
            alias: "projectPage",
            filePath: "Views/ProjectPage.cshtml"
            ));

        return templatesToAdd;
    }
}
