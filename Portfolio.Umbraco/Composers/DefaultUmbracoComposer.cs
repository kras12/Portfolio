using Portfolio.Umbraco.Migrations.Services;
using Portfolio.Umbraco.Notifications;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;

namespace Portfolio.Umbraco.Composers;

/// <summary>
/// Main composer for the Portfolio.Umbraco application that registers all services required by the application.
/// Implements Umbraco's <see cref="IComposer"/> interface to hook into the Umbraco composition pipeline.
/// </summary>
/// <remarks>
/// This composer centralizes all service registrations in one place, making it easier to:
/// - Maintain an overview of application dependencies
/// - Ensure proper registration of services with appropriate lifetimes
/// - Configure services consistently across the application
/// 
/// Services registered here are available throughout the application via dependency injection.
/// </remarks>
public class DefaultUmbracoComposer : IComposer
{
    /// <summary>
    /// Configures the application by registering services with the Umbraco dependency injection container.
    /// </summary>
    /// <param name="builder">The Umbraco builder used to register services and components.</param>
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddTransient<INotificationAsyncHandler<UmbracoApplicationStartingNotification>, UmbracoApplicationStartingHandler>();
        builder.Services.AddTransient<IPageTypeSetupService, PageTypeSetupService>();
        builder.Services.AddTransient<IPageSetupService, PageSetupService>();
        builder.Services.AddTransient<ITemplateSetupService, TemplateSetupService>();
        builder.Services.AddTransient<IMigrationPlanRunner, MigrationPlanRunner>();
        builder.Services.AddTransient<IElementTypeSetupService, ElementTypeSetupService>();
        builder.Services.AddTransient<IDataTypeSetupService, DataTypeSetupService>();
    }
}
