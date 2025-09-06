using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.Templates;
using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;

/// <summary>
/// Represents data required to update an existing content type (document type) in the Umbraco content management system.
/// This class allows for selective updates to content type properties while leaving other properties unchanged.
/// </summary>
public class UpdatePageTypeData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePageTypeData"/> class.
    /// </summary>
    /// <param name="pageTypeAlias">The alias of the existing content type to update.</param>
    /// <param name="pageTypeName">The new display name for the content type. If null, the existing name is retained.</param>
    /// <param name="pageTypeDescription">The new description for the content type. If null, the existing description is retained.</param>
    /// <param name="allowedContentTypeAlias">The new alias of a content type that can be created as a child of this content type. 
    /// If null, existing child type restrictions are retained.</param>
    /// <param name="contentVariation">The new content variation setting that defines how content can vary (by culture, segment, or both).
    /// If null, the existing variation setting is retained.</param>
    /// <param name="icon">The new icon name for this content type in the Umbraco backoffice. 
    /// If null, the existing icon is retained.</param>
    /// <param name="isAllowedAsRoot">The new setting for whether pages of this content type can be created at the root level. 
    /// If null, the existing root permission is retained.</param>
    /// <param name="isElement">The new setting for whether this is an element type rather than a full document type.
    /// If null, the existing element type setting is retained.</param>
    /// <param name="template">The new template data for this content type.
    /// If null, the existing template association is retained.</param>
    /// <param name="newPropertyGroups">A collection of new property groups to add to this content type.
    /// If empty, no new property groups are added.</param>
    /// <param name="updatePropertyGroups">A collection of existing property groups to update within this content type.
    /// If empty, no existing property groups are updated.</param>
    /// <param name="deletePropertyGroupsAliases">A collection of property group aliases to remove from this content type.
    /// If empty, no property groups are removed.</param>
    public UpdatePageTypeData(string pageTypeAlias, string? pageTypeName = null,
        string? pageTypeDescription = null, string? allowedContentTypeAlias = null,
        ContentVariation? contentVariation = null, string? icon = null, bool? isAllowedAsRoot = null,
        bool? isElement = null, TemplateData? template = null, List<CreatePropertyGroupData>? newPropertyGroups = null, 
        List<UpdatePropertyGroupData>? updatePropertyGroups = null, List<string>? deletePropertyGroupsAliases = null)
    {
        AllowedContentTypeAlias = allowedContentTypeAlias;
        ContentVariation = contentVariation;
        Icon = icon;
        IsAllowedAsRoot = isAllowedAsRoot;
        IsElement = isElement;
        PageTypeDescription = pageTypeDescription;
        PageTypeName = pageTypeName;
        PageTypeAlias = pageTypeAlias;
        Template = template;
        
        NewPropertyGroups = newPropertyGroups ?? [];
        UpdatePropertyGroups = updatePropertyGroups ?? [];
        DeletePropertyGroupsAliases = deletePropertyGroupsAliases ?? [];
    }

    /// <summary>
    /// Gets the new alias of a content type that can be created as a child of this content type.
    /// If null, existing child type restrictions are retained.
    /// </summary>
    public string? AllowedContentTypeAlias { get; }

    /// <summary>
    /// Gets the new content variation setting that defines how content can vary (by culture, segment, or both).
    /// If null, the existing variation setting is retained.
    /// </summary>
    public ContentVariation? ContentVariation { get; }

    /// <summary>
    /// Gets the collection of property group aliases to remove from this content type.
    /// An empty collection means no property groups will be removed.
    /// </summary>
    public List<string> DeletePropertyGroupsAliases { get; } = [];

    /// <summary>
    /// Gets the new icon name for this content type in the Umbraco backoffice.
    /// If null, the existing icon is retained.
    /// </summary>
    public string? Icon { get; }

    /// <summary>
    /// Gets the new setting for whether pages of this content type can be created at the root level.
    /// If null, the existing root permission is retained.
    /// </summary>
    public bool? IsAllowedAsRoot { get; }

    /// <summary>
    /// Gets the new setting for whether this is an element type rather than a full document type.
    /// If null, the existing element type setting is retained.
    /// </summary>
    public bool? IsElement { get; }

    /// <summary>
    /// Gets the collection of new property groups to add to this content type.
    /// An empty collection means no new property groups will be added.
    /// </summary>
    public List<CreatePropertyGroupData> NewPropertyGroups { get; } = [];

    /// <summary>
    /// Gets the alias of the existing content type to update.
    /// This is required to identify the content type in the Umbraco content type service.
    /// </summary>
    public string PageTypeAlias { get; } = "";

    /// <summary>
    /// Gets the new description for the content type.
    /// If null, the existing description is retained.
    /// </summary>
    public string? PageTypeDescription { get; }

    /// <summary>
    /// Gets the new display name for the content type.
    /// If null, the existing name is retained.
    /// </summary>
    public string? PageTypeName { get; }

    /// <summary>
    /// Gets the new template data for this content type.
    /// If null, the existing template association is retained.
    /// </summary>
    public TemplateData? Template { get; }

    /// <summary>
    /// Gets the collection of existing property groups to update within this content type.
    /// An empty collection means no existing property groups will be updated.
    /// </summary>
    public List<UpdatePropertyGroupData> UpdatePropertyGroups { get; } = [];
}
