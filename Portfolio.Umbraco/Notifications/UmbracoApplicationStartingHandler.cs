using Portfolio.Umbraco.Migrations.Services;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;

namespace Portfolio.Umbraco.Notifications;

/// <summary>
/// Handles the Umbraco application startup notification to execute database migrations.
/// This notification handler runs when the Umbraco application is starting up and executes
/// all pending migrations defined in the migration plan.
/// </summary>
/// <remarks>
/// This handler is registered in the <see cref="Portfolio.Umbraco.Composers.DefaultUmbracoComposer"/>
/// and only executes migrations when the application is in the "Run" runtime level,
/// which indicates that Umbraco is fully initialized and ready for normal operation.
/// </remarks>
public class UmbracoApplicationStartingHandler : INotificationAsyncHandler<UmbracoApplicationStartingNotification>
{
    private readonly ILogger<UmbracoApplicationStartingHandler> _logger;
    private readonly IMigrationPlanRunner _migrationPlanRunner;

    /// <summary>
    /// Initializes a new instance of the <see cref="UmbracoApplicationStartingHandler"/> class.
    /// </summary>
    /// <param name="logger">The logger used to record operations and errors.</param>
    /// <param name="migrationPlanRunner">The migration plan runner used to execute database migrations.</param>
    public UmbracoApplicationStartingHandler(ILogger<UmbracoApplicationStartingHandler> logger, IMigrationPlanRunner migrationPlanRunner)
    {
        _logger = logger;
        _migrationPlanRunner = migrationPlanRunner;
    }

    /// <summary>
    /// Handles the Umbraco application starting notification by executing pending migrations.
    /// Migrations are only executed when the application is in the "Run" runtime level.
    /// </summary>
    /// <param name="notification">The notification containing application startup information.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="Exception">Propagates any exceptions that occur during migration execution.</exception>
    public async Task HandleAsync(UmbracoApplicationStartingNotification notification, CancellationToken cancellationToken)
    {
        try
        {
            if (notification.RuntimeLevel == RuntimeLevel.Run)
            {
                await _migrationPlanRunner.MigrateAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while setting up the Umbraco application: '{Error}'", ex.Message);
            throw;
        }
    }
}
