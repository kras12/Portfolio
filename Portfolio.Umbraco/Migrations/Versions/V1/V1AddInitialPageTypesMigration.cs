using Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;
using UmbracoModels = Umbraco.Cms.Core.Models;
using Portfolio.Umbraco.Setup.Models.PageManipulation.Templates;

namespace Portfolio.Umbraco.Migrations.Versions.V1;

/// <summary>
/// Migration that creates the initial page types (document types) in Umbraco.
/// This is the middle step in the V1 migration sequence, creating the content models
/// that define the structure of pages in the CMS.
/// </summary>
/// <remarks>
/// This migration creates two essential page types:
/// - homePage: The document type for the site's main landing page
/// - projectsPage: The document type for the projects listing page
/// 
/// Each page type includes:
/// - Basic settings like alias, name, icon
/// - Template association
/// - Property groups with fields for content editing
/// 
/// This migration depends on the successful completion of:
/// - <see cref="V1AddInitialTemplatesMigration"/> (templates must exist)
/// 
/// And is required before:
/// - <see cref="V1AddInitialPagesMigration"/> (content pages need these document types)
/// </remarks>
public class V1AddInitialPageTypesMigration : AsyncMigrationBase
{
    private const string _migrationName = "AddInitialPageTypes";
    private IPageTypeSetupService _pageTypeSetupService; 

    /// <summary>
    /// Initializes a new instance of the <see cref="V1AddInitialPageTypesMigration"/> class.
    /// </summary>
    /// <param name="context">The migration context provided by Umbraco.</param>
    /// <param name="pageTypeSetupService">The service used to create and manage page types.</param>
    public V1AddInitialPageTypesMigration(IMigrationContext context, IPageTypeSetupService pageTypeSetupService) 
        : base(context)
    {
        _pageTypeSetupService = pageTypeSetupService;
    }

    /// <summary>
    /// Executes the migration to create initial page types.
    /// Sets the RebuildCache flag to ensure Umbraco refreshes its content type cache after creation.
    /// </summary>
    /// <returns>A task that represents the asynchronous migration operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a page type already exists or templates don't exist.</exception>
    /// <exception cref="Exception">Thrown when page type creation fails.</exception>
    protected override async Task MigrateAsync()
    {
        Logger.LogInformation("Starting migration: {MigrationName}", _migrationName);

        try
        {
            RebuildCache = true;

            await _pageTypeSetupService.CreatePageTypeAsync(
                new CreatePageTypeData(
                    pageTypeAlias: "homePage",
                    pageTypeName: "Home Page",
                    pageTypeDescription: "The main landing page of the site",
                    allowedContentTypeAlias: null,
                    contentVariation: UmbracoModels.ContentVariation.Nothing,
                    icon: "icon-document",
                    isAllowedAsRoot: true,
                    isElement: false,
                    template: new TemplateData(
                        name: "HomePage",
                        alias: "homePage",
                        filePath: "Views/HomePage.cshtml"
                    ),
                    newPropertyGroups:
                    [
                        new CreatePropertyGroupData(
                            alias: "content",
                            name: "Content",
                            sortOrder: 1,
                            propertyTypes:
                            [
                                new CreatePropertyTypeData(
                                    propertyAlias: PropertyTypeAliasesData.PageTitle,
                                    propertyName: "Page Title",
                                    propertyDescription: "The title of the home page",
                                    dataTypeAlias: "Textstring",
                                    mandatory: true,
                                    sortOrder: 1
                                ),
                                new CreatePropertyTypeData(
                                    propertyAlias: PropertyTypeAliasesData.PageContent,
                                    propertyName: "Page Content",
                                    propertyDescription: "The main content of the home page",
                                    dataTypeAlias: "Richtext editor",
                                    mandatory: true,
                                    sortOrder: 2
                                )
                            ]
                        )
                    ]
                )
            );

            await _pageTypeSetupService.CreatePageTypeAsync(
                new CreatePageTypeData(
                    pageTypeAlias: "projectPage",
                    pageTypeName: "Project Page",
                    pageTypeDescription: "A single project page",
                    allowedContentTypeAlias: null,
                    contentVariation: UmbracoModels.ContentVariation.Nothing,
                    icon: "icon-document",
                    isAllowedAsRoot: false,
                    isElement: false,
                    template: new TemplateData(
                        name: "ProjectPage",
                        alias: "projectPage",
                        filePath: "Views/ProjectPage.cshtml"
                    ),
                    newPropertyGroups:
                    [
                        new CreatePropertyGroupData(
                            alias: "content",
                            name: "Content",
                            sortOrder: 1,
                            propertyTypes:
                            [
                                new CreatePropertyTypeData(
                                    propertyAlias: PropertyTypeAliasesData.PageTitle,
                                    propertyName: "Page Title",
                                    propertyDescription: "The title of the project page",
                                    dataTypeAlias: "Textstring",
                                    mandatory: true,
                                    sortOrder: 1
                                ),
                                new CreatePropertyTypeData(
                                    propertyAlias: PropertyTypeAliasesData.PageContent,
                                    propertyName: "Page Content",
                                    propertyDescription: "The main content for the project page",
                                    dataTypeAlias: "Richtext editor",
                                    mandatory: false,
                                    sortOrder: 2
                                )
                            ]
                        )
                    ]
                )
            );

            await _pageTypeSetupService.CreatePageTypeAsync(
                new CreatePageTypeData(
                    pageTypeAlias: "projectsPage",
                    pageTypeName: "Projects Page",
                    pageTypeDescription: "A page to showcase projects",
                    allowedContentTypeAlias: "projectPage",
                    contentVariation: UmbracoModels.ContentVariation.Nothing,
                    icon: "icon-document",
                    isAllowedAsRoot: true,
                    isElement: false,
                    template: new TemplateData(
                        name: "ProjectsPage",
                        alias: "projectsPage",
                        filePath: "Views/ProjectsPage.cshtml"
                    ),
                    newPropertyGroups:
                    [
                        new CreatePropertyGroupData(
                            alias: "content",
                            name: "Content",
                            sortOrder: 1,
                            propertyTypes:
                            [
                                new CreatePropertyTypeData(
                                    propertyAlias: PropertyTypeAliasesData.PageTitle,
                                    propertyName: "Page Title",
                                    propertyDescription: "The title of the projects page",
                                    dataTypeAlias: "Textstring",
                                    mandatory: true,
                                    sortOrder: 1
                                ),
                                new CreatePropertyTypeData(
                                    propertyAlias: PropertyTypeAliasesData.PageContent,
                                    propertyName: "Page Content",
                                    propertyDescription: "The main content for the projects page",
                                    dataTypeAlias: "Richtext editor",
                                    mandatory: false,
                                    sortOrder: 2
                                )
                            ]
                        )
                    ]
                )
            );            

            Logger.LogInformation("Migration {MigrationName} completed successfully.", _migrationName);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "An error occurred during migration: {MigrationName}", _migrationName);
            throw;
        }
    }
}
