using Portfolio.Umbraco.Setup.Models.PageManipulation.DataTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.ElementTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Portfolio.Umbraco.Migrations.Versions.V5;

/// <summary>
/// Migration that adds project demo credentials properties to the project page type.
/// This migration creates a new element type for storing demo credentials, configures a Block List data type
/// for managing multiple credential sets, and extends the project page type with these new properties.
/// </summary>
public class V5AddProjectDemoCredentialsPropertiesMigration : AsyncMigrationBase
{
    /// <summary>
    /// The name of this migration used in logging.
    /// </summary>
    private const string _migrationName = "ProjectDemoCredentialsProperties";
    
    /// <summary>
    /// The element type setup service used to create the project demo link element type.
    /// </summary>
    private readonly IElementTypeSetupService _elementTypeSetupService;
    
    /// <summary>
    /// The page type setup service used to update the project page type with new properties.
    /// </summary>
    private readonly IPageTypeSetupService _pageTypeSetupService;
    
    /// <summary>
    /// The data type setup service used to create the Block List data type for project demo links.
    /// </summary>
    private readonly IDataTypeSetupService _dataTypeSetupService;

    /// <summary>
    /// Initializes a new instance of the <see cref="V5AddProjectDemoCredentialsPropertiesMigration"/> class.
    /// </summary>
    /// <param name="context">The migration context providing access to Umbraco services and logging.</param>
    /// <param name="elementTypeSetupService">The service for creating and managing element types in Umbraco.</param>
    /// <param name="pageTypeSetupService">The service for updating page types in Umbraco.</param>
    /// <param name="dataTypeSetupService">The service for creating and managing data types in Umbraco.</param>

    public V5AddProjectDemoCredentialsPropertiesMigration(IMigrationContext context,
        IElementTypeSetupService elementTypeSetupService, IPageTypeSetupService pageTypeSetupService, 
        IDataTypeSetupService dataTypeSetupService)
        : base(context)
    {
        _elementTypeSetupService = elementTypeSetupService;
        _pageTypeSetupService = pageTypeSetupService;
        _dataTypeSetupService = dataTypeSetupService;
    }

    /// <summary>
    /// Executes the migration by creating necessary element types, data types, and updating the project page type.
    /// This migration performs the following operations:
    /// 1. Creates a new "Project Demo Credentials" element type with category, username and password properties
    /// 2. Creates a Block List data type for managing multiple credential sets
    /// 3. Adds a "Project Demo Credentials" property to the project page using the Block List data type
    /// </summary>
    /// <returns>A task that represents the asynchronous migration operation.</returns>
    /// <exception cref="Exception">Thrown when any part of the migration fails.</exception>
    protected override async Task MigrateAsync()
    {
        Logger.LogInformation("Starting migration: {MigrationName}", _migrationName);

        try
        {
            RebuildCache = true;

            await _elementTypeSetupService.CreateElementTypeAsync(new CreateElementTypeData(
                elementTypeAlias: "projectDemoCredentialsElement",
                elementTypeName: "Project Demo Credentials",
                elementTypeDescription: "A project demo credential element containing login information for demo sites.",
                icon: "icon-lock",
                propertyGroups: [
                    new CreatePropertyGroupData(
                        alias: "projectDemoCredentialsGroup",
                        name: "Project Demo Credentials Group",
                        sortOrder: 1,
                        propertyTypes: [
                            new CreatePropertyTypeData(
                                propertyAlias: "credentialCategory ",
                                propertyName: "Credentials Category",
                                propertyDescription: "The category of credentials (e.g., Customer, Admin, etc.).",
                                dataTypeName: "Textstring",
                                mandatory: true,
                                sortOrder: 1
                            ),
                            new CreatePropertyTypeData(
                                propertyAlias: "userName",
                                propertyName: "User Name",
                                propertyDescription: "The username.",
                                dataTypeName: "Textstring",
                                mandatory: true,
                                sortOrder: 2
                            ),
                            new CreatePropertyTypeData(
                                propertyAlias: "password",
                                propertyName: "Password",
                                propertyDescription: "The password.",
                                dataTypeName: "Textstring",
                                mandatory: true,
                                sortOrder: 3
                            )
                        ]
                    )
                ]
            ));

            await _dataTypeSetupService.CreateBlockListDataTypeAsync(new CreateBlockListDataTypeData
            (
                dataTypeAlias: "projectDemoCredentialsBlockList",
                dataTypeName: "Project Demo Credentials Block List",
                dataTypeDescription: "Block list for project demo credentials.",
                elementTypeAlias: "projectDemoCredentialsElement",
                labelPropertyAliasPattern: "{=credentialCategory}:{=userName}"
            ));

            await _pageTypeSetupService.UpdatePageTypeAsync(new UpdatePageTypeData(
                pageTypeAlias: "projectPage",
                updatePropertyGroups: [
                    new UpdatePropertyGroupData(
                        existingAlias: "content",
                        newPropertyTypes: [
                            new CreatePropertyTypeData
                            (
                                propertyAlias: "projectDemoCredentials",
                                propertyName: "Project Demo Credentials",
                                propertyDescription: "Login credentials for demo sites.",
                                dataTypeName: "Project Demo Credentials Block List",
                                mandatory: false,
                                sortOrder: 7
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
