using Portfolio.Umbraco.Setup.Models.PageManipulation.DataTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.ElementTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Portfolio.Umbraco.Migrations.Versions.V2;

/// <summary>
/// Migration that adds project demo links and Git links properties to the project page type.
/// This migration creates a new element type for project demo links, configures a Block List data type
/// for managing multiple demo links, and extends the project page type with these new properties.
/// </summary>
public class V2AddProjectLinksPropertiesMigration : AsyncMigrationBase
{
    /// <summary>
    /// The name of this migration used in logging.
    /// </summary>
    private const string _migrationName = "AddProjectLinksProperties";
    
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
    /// Initializes a new instance of the <see cref="V2AddProjectLinksPropertiesMigration"/> class.
    /// </summary>
    /// <param name="context">The migration context that provides access to services and logging.</param>
    /// <param name="elementTypeSetupService">The service for creating and managing element types in Umbraco.</param>
    /// <param name="pageTypeSetupService">The service for updating page types in Umbraco.</param>
    /// <param name="dataTypeSetupService">The service for creating and managing data types in Umbraco.</param>
    public V2AddProjectLinksPropertiesMigration(IMigrationContext context,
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
    /// 1. Creates a new "Project Demo Link" element type with technology and URL properties
    /// 2. Creates a Block List data type for managing multiple demo links
    /// 3. Adds a "Project Git Links" property to the project page
    /// 4. Adds a "Project Demo Links" property using the Block List data type
    /// </summary>
    /// <returns>A task representing the asynchronous migration operation.</returns>
    /// <exception cref="Exception">Thrown when any part of the migration fails.</exception>
    protected override async Task MigrateAsync()
    {
        Logger.LogInformation("Starting migration: {MigrationName}", _migrationName);

        try
        {
            RebuildCache = true;

            await _elementTypeSetupService.CreateElementTypeAsync(new CreateElementTypeData(
                elementTypeAlias: "projectDemoLinkElement",
                elementTypeName: "Project Demo Link",
                elementTypeDescription: "A project demo link with technology label",
                icon: "icon-link",
                propertyGroups: [
                    new CreatePropertyGroupData(
                        alias: "projectDemoLinks",
                        name: "Project Demo Links",
                        sortOrder: 0,
                        propertyTypes: [
                            new CreatePropertyTypeData(
                                propertyAlias: "projectDemolinkTechnology",
                                propertyName: "Project Demo Link Technology",
                                propertyDescription: "The technology used (e.g., React, .NET, etc.)",
                                dataTypeName: "Textstring",
                                mandatory: true
                            ),
                            new CreatePropertyTypeData(
                                propertyAlias: "projectDemolinkUrl",
                                propertyName: "Project Demo Link URL",
                                propertyDescription: "URL to the resource",
                                dataTypeName: "Multi URL Picker",
                                mandatory: true
                            )
                        ]
                    )
                ]
            ));

            await _dataTypeSetupService.CreateBlockListDataTypeAsync(new CreateBlockListDataTypeData
            (
                dataTypeAlias: "projectDemoLinksBlockList",
                dataTypeName: "Project Demo Links Block List",
                dataTypeDescription: "Block list for project demo links",
                elementTypeAlias: "projectDemoLinkElement",
                labelPropertyAliasPattern: "{=projectDemolinkTechnology}:{umbLink: projectDemolinkUrl}"
            ));

            await _pageTypeSetupService.UpdatePageTypeAsync(new UpdatePageTypeData(
                pageTypeAlias: "projectPage",
                updatePropertyGroups: [
                    new UpdatePropertyGroupData(
                        existingAlias: "content",
                        newPropertyTypes: [
                            new CreatePropertyTypeData(
                                propertyAlias: "ProjectGitLinks",
                                propertyName: "Project Git Links",
                                propertyDescription: "URL to the resource",
                                dataTypeName: "Multi URL Picker",
                                mandatory: false,
                                sortOrder: 3
                            )
                        ])
                ]

            ));

            await _pageTypeSetupService.UpdatePageTypeAsync(new UpdatePageTypeData(
                pageTypeAlias: "projectPage",
                updatePropertyGroups: [
                    new UpdatePropertyGroupData(
                        existingAlias: "content",
                        newPropertyTypes: [
                            new CreatePropertyTypeData
                            (
                                propertyAlias: "projectDemoLinks",
                                propertyName: "Project Demo Links",
                                propertyDescription: "Links to demo sites",
                                dataTypeName: "Project Demo Links Block List",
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
