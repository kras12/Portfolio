namespace Portfolio.Umbraco.Migrations.Services;

/// <summary>
/// Defines a service responsible for executing Umbraco migration plans.
/// This interface abstracts the migration execution process, allowing for centralized management
/// of database schema and content migrations.
/// </summary>
/// <remarks>
/// The migration plan runner is typically invoked during application startup and orchestrates
/// the execution of migrations in the correct sequence, ensuring database consistency.
/// 
/// Implementations should handle:
/// - Defining the migration sequence
/// - Tracking completed migrations
/// - Managing database transactions
/// - Error handling during migration
/// </remarks>
public interface IMigrationPlanRunner
{
    /// <summary>
    /// Executes all pending migrations defined in the migration plan.
    /// Each migration is executed only once, even across application restarts.
    /// </summary>
    /// <returns>A task representing the asynchronous migration operation.</returns>
    /// <exception cref="System.Exception">Thrown when a migration fails to execute properly.</exception>
    Task MigrateAsync();
}
