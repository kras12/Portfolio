using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Portfolio.Umbraco.Migrations.Versions.V7;

/// <summary>
/// Migration that adds a profile image property to the homepage document type.
/// This allows displaying a profile image on the homepage of the portfolio.
/// </summary>
public class V7AddHomePageProfileImagePropertyMigration : AsyncMigrationBase
{
    /// <summary>
    /// The name of this migration used in logging.
    /// </summary>
    private const string _migrationName = nameof(V7AddHomePageProfileImagePropertyMigration);
    
    /// <summary>
    /// The page type setup service used to update the project page type with new properties.
    /// </summary>
    private readonly IPageTypeSetupService _pageTypeSetupService;

    /// <summary>
    /// Initializes a new instance of the <see cref="V7AddHomePageProfileImagePropertyMigration"/> class.
    /// </summary>
    /// <param name="context">The migration context provided by Umbraco.</param>
    /// <param name="pageTypeSetupService">The service used to update page types.</param>
    public V7AddHomePageProfileImagePropertyMigration(IMigrationContext context,
        IPageTypeSetupService pageTypeSetupService)
        : base(context)
    {
        _pageTypeSetupService = pageTypeSetupService;
    }

    /// <summary>
    /// Executes the migration to add the profile image property to the homepage document type.
    /// </summary>
    /// <returns>A task representing the asynchronous migration operation.</returns>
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
                                propertyAlias: "homePageProfileImage",
                                propertyName: "Home Page Profile Image",
                                propertyDescription: "The profile image to display on the homepage.",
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
