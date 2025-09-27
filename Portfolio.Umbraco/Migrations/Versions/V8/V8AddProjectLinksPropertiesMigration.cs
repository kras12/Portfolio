using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Portfolio.Umbraco.Migrations.Versions.V8;

/// <summary>
/// Migration that adds a projects link property to the home page content type.
/// </summary>
public class V8AddProjectLinksPropertiesMigration : AsyncMigrationBase
{
    /// <summary>
    /// The name of this migration used in logging.
    /// </summary>
    private const string _migrationName = nameof(V8AddProjectLinksPropertiesMigration);
    
    /// <summary>
    /// The page type setup service used to update the project page type with new properties.
    /// </summary>
    private readonly IPageTypeSetupService _pageTypeSetupService;  

    /// <summary>
    /// Initializes a new instance of the <see cref="V8AddProjectLinksPropertiesMigration"/> class.
    /// </summary>
    /// <param name="context">The migration context that provides access to services and logging capabilities.</param>
    /// <param name="pageTypeSetupService">The page type setup service used to update content types with new properties.</param>
    public V8AddProjectLinksPropertiesMigration(IMigrationContext context, IPageTypeSetupService pageTypeSetupService)
        : base(context)
    {
        _pageTypeSetupService = pageTypeSetupService;
    }

    /// <summary>
    /// Executes the migration asynchronously.
    /// This method adds a new "homePageProjectsLink" property to the "homePage" content type's "content" property group.
    /// The property uses the "Multi URL Picker" data type to allow selection of links to projects pages.
    /// </summary>
    /// <returns>A task representing the asynchronous migration operation.</returns>
    /// <exception cref="Exception">Thrown when an error occurs during the migration process.</exception>
    protected override async Task MigrateAsync()
    {
        Logger.LogInformation("Starting migration: {MigrationName}", _migrationName);

        try
        {
            RebuildCache = true;

            await _pageTypeSetupService.UpdatePageTypeAsync(new UpdatePageTypeData(
                pageTypeAlias: "homePage",
                updatePropertyGroups: [
                    new UpdatePropertyGroupData(
                        existingAlias: "content",
                        newPropertyTypes: [
                            new CreatePropertyTypeData(
                                propertyAlias: "homePageProjectsLink",
                                propertyName: "Home Page Projects Links",
                                propertyDescription: "URL to the projects page. Note: Only the first link will be used.",
                                dataTypeName: "Multi URL Picker",
                                mandatory: false,
                                sortOrder: 4
                            )
                        ])
                ]

            ));            

            Logger.LogInformation("Migration {MigrationName} completed successfully.", _migrationName);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "An error occurred during migration: {MigrationName}", _migrationName);
            throw;
        }
    }
}
