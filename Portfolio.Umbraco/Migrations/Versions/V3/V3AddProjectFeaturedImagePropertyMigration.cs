using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Portfolio.Umbraco.Migrations.Versions.V3;

/// <summary>
/// Migration that adds a featured image property to the project page type.
/// This migration extends the project page type with a new media picker property 
/// to allow editors to select a featured image for each project.
/// </summary>
public class V3AddProjectFeaturedImagePropertyMigration : AsyncMigrationBase
{
    /// <summary>
    /// The name of this migration used in logging.
    /// </summary>
    private const string _migrationName = "AddProjectFeaturedImageProperty";
    
    /// <summary>
    /// The page type setup service used to update the project page type with new properties.
    /// </summary>
    private readonly IPageTypeSetupService _pageTypeSetupService;

    /// <summary>
    /// Initializes a new instance of the <see cref="V3AddProjectFeaturedImagePropertyMigration"/> class.
    /// </summary>
    /// <param name="context">The migration context providing access to Umbraco services and logging.</param>
    /// <param name="pageTypeSetupService">The service used to modify page types in the Umbraco content management system.</param>
    public V3AddProjectFeaturedImagePropertyMigration(IMigrationContext context,
        IPageTypeSetupService pageTypeSetupService)
        : base(context)
    {
        _pageTypeSetupService = pageTypeSetupService;
    }

    /// <summary>
    /// Executes the migration by adding a featured image property to the project page type.
    /// The property is added to the existing content property group.
    /// </summary>
    /// <returns>A task that represents the asynchronous migration operation.</returns>
    /// <exception cref="Exception">Thrown when an error occurs during the migration process.</exception>
    protected override async Task MigrateAsync()
    {
        Logger.LogInformation("Starting migration: {MigrationName}", _migrationName);

        try
        {
            RebuildCache = true;

            await _pageTypeSetupService.UpdatePageTypeAsync(new UpdatePageTypeData(
                pageTypeAlias: "projectPage",
                updatePropertyGroups: [
                    new UpdatePropertyGroupData(
                        existingAlias: "content",
                        newPropertyTypes: [
                            new CreatePropertyTypeData(
                                propertyAlias: "projectFeaturedImage",
                                propertyName: "Project Featured Image",
                                propertyDescription: "The main image to display for the project.",
                                dataTypeName: "Media Picker",
                                mandatory: false,
                                sortOrder: 3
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
