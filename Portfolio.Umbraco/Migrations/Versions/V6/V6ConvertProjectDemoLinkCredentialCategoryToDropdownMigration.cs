using Portfolio.Umbraco.Setup.Models.PageManipulation.DataTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.ElementTypes;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;
using Portfolio.Umbraco.Setup.Services;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Portfolio.Umbraco.Migrations.Versions.V6;

/// <summary>
/// Migration that converts the credential category property from a text string to a dropdown selection.
/// This ensures consistent category naming and provides a better user experience in the Umbraco backoffice.
/// </summary>
public class V6ConvertProjectDemoLinkCredentialCategoryToDropdownMigration : AsyncMigrationBase
{
    /// <summary>
    /// The name of this migration used in logging.
    /// </summary>
    private const string _migrationName = "ConvertProjectDemoLinkCredentialCategoryToDropdown";

    /// <summary>
    /// The data type setup service used to create the dropdown data type for credential categories.
    /// </summary>
    private readonly IDataTypeSetupService _dataTypeSetupService;

    /// <summary>
    /// The element type setup service used to update the credential element type with the new dropdown property.
    /// </summary>
    private readonly IElementTypeSetupService _elementTypeSetupService;

    public V6ConvertProjectDemoLinkCredentialCategoryToDropdownMigration(IMigrationContext context,
        IDataTypeSetupService dataTypeSetupService, IElementTypeSetupService elementTypeSetupService)
        : base(context)
    {
        _dataTypeSetupService = dataTypeSetupService;
        _elementTypeSetupService = elementTypeSetupService;
    }

    /// <summary>
    /// Executes the migration to convert the credential category property from a text string to a dropdown.
    /// </summary>
    /// <remarks>
    /// This migration performs the following operations:
    /// 1. Creates a new dropdown data type with predefined options for credential categories (Customer, Admin)
    /// 2. Updates the projectDemoCredentialsElement to use the dropdown data type for the credentialCategory property
    /// </remarks>
    /// <returns>A task representing the asynchronous migration operation.</returns>
    /// <exception cref="Exception">Thrown when any part of the migration fails.</exception>
    protected override async Task MigrateAsync()
    {
        Logger.LogInformation("Starting migration: {MigrationName}", _migrationName);

        try
        {
            RebuildCache = true;

            await _dataTypeSetupService.CreateDropdownDataTypeAsync(new CreateDropdownDataTypeData
            (
                dataTypeName: "Credential Category Dropdown Type",
                dataTypeDescription: "Dropdown for selecting credential categories.",
                dropDownItems:
                [
                    new DropDownItem("Customer", "customer"),
                    new DropDownItem("Admin", "admin"),
                ])
            );

            await _elementTypeSetupService.UpdateElementTypeAsync(new UpdateElementTypeData(
                elementTypeAlias: "projectDemoCredentialsElement",
                updatePropertyGroups: [
                    new UpdatePropertyGroupData(
                        existingAlias: "projectDemoCredentialsGroup",
                        updatePropertyTypes: [
                            new UpdatePropertyTypeData(
                                existingPropertyAlias: "credentialCategory",
                                newDataTypeName: "Credential Category Dropdown Type"
                            )
                        ]
                    )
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
