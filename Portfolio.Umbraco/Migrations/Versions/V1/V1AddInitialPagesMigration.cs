using Portfolio.Umbraco.Setup.Models.PageManipulation.PageFields;
using Portfolio.Umbraco.Setup.Models.PageManipulation.Pages;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Portfolio.Umbraco.Migrations.Versions.V1;

/// <summary>
/// Migration that creates the initial content pages in Umbraco.
/// This is the final step in the V1 migration sequence, populating the content tree with starter pages.
/// </summary>
/// <remarks>
/// This migration creates two essential content pages:
/// - Home page: The site's landing page using the homePage document type
/// - Projects page: The projects listing page using the projectsPage document type
/// 
/// This migration depends on the successful completion of:
/// - <see cref="V1AddInitialTemplatesMigration"/> (templates must exist)
/// - <see cref="V1AddInitialPageTypesMigration"/> (document types must exist)
/// </remarks>
public class V1AddInitialPagesMigration : AsyncMigrationBase
{
    private const string _migrationName = "AddInitialPages";
    private IPageSetupService _pageSetupService;

    /// <summary>
    /// Initializes a new instance of the <see cref="V1AddInitialPagesMigration"/> class.
    /// </summary>
    /// <param name="context">The migration context provided by Umbraco.</param>
    /// <param name="pageSetupService">The service used to create and manage content pages.</param>
    public V1AddInitialPagesMigration(IMigrationContext context, IPageSetupService pageSetupService) : base(context)
    {
        _pageSetupService = pageSetupService;
    }

    /// <summary>
    /// Executes the migration to create initial content pages.
    /// Sets the RebuildCache flag to ensure Umbraco refreshes its content cache after page creation.
    /// </summary>
    /// <returns>A task that represents the asynchronous migration operation.</returns>
    /// <exception cref="Exception">Thrown when page creation fails.</exception>
    protected override async Task MigrateAsync()
    {
        Logger.LogInformation("Starting migration: {MigrationName}", _migrationName);

        try
        {
            RebuildCache = true;
            await _pageSetupService.CreatePagesAsync(GeneratePageCreationData());
            Logger.LogInformation("Migration {MigrationName} completed successfully.", _migrationName);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "An error occurred during migration: {MigrationName}", _migrationName);
            throw;
        }
    }

    /// <summary>
    /// Generates the data for the initial pages to be created.
    /// </summary>
    /// <returns>A list of <see cref="CreatePageData"/> objects defining the pages to create.</returns>
    private List<CreatePageData> GeneratePageCreationData()
    {
        List<CreatePageData> newPages = [];

        newPages.Add(new CreatePageData(
            pageDescription: "Add Home page",
            pageName: "Home",
            pageTypeAlias: "homePage",
            fieldValues:
            [
                new FieldData(PropertyTypeAliasesData.PageTitle, fieldValue: "Welcome to My Portfolio"),
                new FieldData(PropertyTypeAliasesData.PageContent, fieldValue: "This is the home page of my portfolio website.")
            ],
            parentPage: null
        ));

        newPages.Add(new CreatePageData(
            pageDescription: "Add Projects page",
            pageName: "Projects",
            pageTypeAlias: "projectsPage",
            fieldValues:
            [
                new FieldData(PropertyTypeAliasesData.PageTitle, fieldValue: "Projects"),
                new FieldData(PropertyTypeAliasesData.PageContent, fieldValue: "Here are some of my projects.")
            ],
            parentPage: null
        ));

        return newPages;
    }
}
