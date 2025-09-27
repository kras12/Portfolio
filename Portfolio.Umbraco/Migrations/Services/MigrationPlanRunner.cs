using Portfolio.Umbraco.Migrations.Versions.V1;
using Portfolio.Umbraco.Migrations.Versions.V2;
using Portfolio.Umbraco.Migrations.Versions.V3;
using Portfolio.Umbraco.Migrations.Versions.V4;
using Portfolio.Umbraco.Migrations.Versions.V5;
using Portfolio.Umbraco.Migrations.Versions.V6;
using Portfolio.Umbraco.Migrations.Versions.V7;
using Portfolio.Umbraco.Migrations.Versions.V8;
using Umbraco.Cms.Core.Migrations;
using Umbraco.Cms.Core.Scoping;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Infrastructure.Migrations;
using Umbraco.Cms.Infrastructure.Migrations.Upgrade;

namespace Portfolio.Umbraco.Migrations.Services;

/// <summary>
/// Implements the migration plan runner for the Portfolio.Umbraco application.
/// This class orchestrates the execution of all database migrations in the proper sequence,
/// ensuring that the Umbraco database schema and content are properly initialized and updated.
/// </summary>
/// <remarks>
/// This runner is automatically invoked during application startup via the
/// <see cref="Portfolio.Umbraco.Notifications.UmbracoApplicationStartingHandler"/>.
/// </remarks>
public class MigrationPlanRunner : IMigrationPlanRunner
{
    private readonly ICoreScopeProvider _coreScopeProvider;
    private readonly IKeyValueService _keyValueService;
    private readonly ILogger<MigrationPlanRunner> _logger;
    private readonly IMigrationPlanExecutor _migrationPlanExecutor;

    /// <summary>
    /// Initializes a new instance of the <see cref="MigrationPlanRunner"/> class.
    /// </summary>
    /// <param name="coreScopeProvider">The core scope provider used to create database transaction scopes.</param>
    /// <param name="keyValueService">The key-value service used to store migration state.</param>
    /// <param name="logger">The logger used to record migration operations and errors.</param>
    /// <param name="migrationPlanExecutor">The executor that runs individual migration steps.</param>
    public MigrationPlanRunner(ICoreScopeProvider coreScopeProvider, IKeyValueService keyValueService,
        ILogger<MigrationPlanRunner> logger, IMigrationPlanExecutor migrationPlanExecutor)
    {
        _coreScopeProvider = coreScopeProvider;
        _keyValueService = keyValueService;
        _logger = logger;
        _migrationPlanExecutor = migrationPlanExecutor;
    }

    /// <summary>
    /// Executes the migration plan, applying all pending migrations in sequence.
    /// Each migration is executed only once, even across application restarts.
    /// </summary>
    /// <returns>A task that represents the asynchronous migration operation.</returns>
    /// <exception cref="Exception">Propagates any exceptions that occur during the migration process.</exception>
    public async Task MigrateAsync()
    {
        try
        {
            var migrationPlan = new MigrationPlan("Portfolio.Umbraco");

            migrationPlan.From(string.Empty)
                // === V1.0 MIGRATIONS ===
                .To<V1AddInitialTemplatesMigration>("V1.0-AddInitialTemplatesMigration")
                .To<V1AddInitialPageTypesMigration>("V1.0-AddInitialPageTypesMigration")
                .To<V1AddInitialPagesMigration>("V1.0-AddInitialPagesMigration")
                .To<V2AddProjectLinksPropertiesMigration>("V2.0-AddProjectLinksPropertiesMigration")
                .To<V3AddProjectFeaturedImagePropertyMigration>("V3.0-AddProjectFeaturedImagePropertyMigration")
                .To<V4AddProjectSummaryPropertyMigration>("V4.0-AddProjectSummaryPropertyMigration")
                .To<V5AddProjectDemoCredentialsPropertiesMigration>("V5.0-AddProjectDemoCredentialsPropertiesMigration")
                .To<V6ConvertProjectDemoLinkCredentialCategoryToDropdownMigration>("V6.0-ConvertProjectDemoLinkCredentialCategoryToDropdownMigration")
                .To<V7AddHomePageProfileImagePropertyMigration>("V7.0-AddHomePageProfileImagePropertyMigration")
                .To<V8AddProjectLinksPropertiesMigration>("V8.0-AddProjectLinksPropertiesMigration")
                ;

            var upgrader = new Upgrader(migrationPlan);
            await upgrader.ExecuteAsync(_migrationPlanExecutor, _coreScopeProvider, _keyValueService);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while running migrations: {ErrorMessage}", ex.Message);
            throw;
        }
    }
}
