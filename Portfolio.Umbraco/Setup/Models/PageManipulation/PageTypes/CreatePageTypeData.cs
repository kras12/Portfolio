using Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;
using Portfolio.Umbraco.Setup.Models.PageManipulation.Templates;
using Umbraco.Cms.Core.Models;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.PageTypes;

/// <summary>
/// Represents data required to create a new content type (document type) in the Umbraco content management system.
/// Content types define the structure and available fields for pages in Umbraco.
/// </summary>
public class CreatePageTypeData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePageTypeData"/> class.
    /// </summary>
    /// <param name="pageTypeAlias">The unique technical alias for this content type.</param>
    /// <param name="pageTypeName">The display name of this content type shown in the Umbraco backoffice.</param>
    /// <param name="pageTypeDescription">A description of the content type's purpose and usage.</param>
    /// <param name="allowedContentTypeAlias">Optional alias of a content type that can be created as a child of this content type. 
    /// If null, no restrictions are placed on child content types.</param>
    /// <param name="contentVariation">Defines how content can vary (by culture, segment, or both).</param>
    /// <param name="icon">The icon name to use for this content type in the Umbraco backoffice.</param>
    /// <param name="isAllowedAsRoot">Determines whether pages of this content type can be created at the root level of the content tree.</param>
    /// <param name="isElement">Determines whether this is an element type (used for nested content) rather than a full document type.</param>
    /// <param name="template">The template data defining the view file associated with this content type.</param>
    /// <param name="newPropertyGroups">A collection of property groups that define the fields available in this content type.</param>
    public CreatePageTypeData(string pageTypeAlias, string pageTypeName,
        string pageTypeDescription, string? allowedContentTypeAlias, ContentVariation contentVariation, 
        string icon, bool isAllowedAsRoot, bool isElement, TemplateData template, 
        List<CreatePropertyGroupData> newPropertyGroups)
    {
        AllowedContentTypeAlias = allowedContentTypeAlias;
        ContentVariation = contentVariation;
        Icon = icon;
        IsAllowedAsRoot = isAllowedAsRoot;
        IsElement = isElement;
        PageTypeAlias = pageTypeAlias;
        PageTypeDescription = pageTypeDescription;
        PageTypeName = pageTypeName;
        NewPropertyGroups = newPropertyGroups;
        Template = template;
    }

    /// <summary>
    /// Gets the optional alias of a content type that can be created as a child of this content type.
    /// If null, no restrictions are placed on child content types.
    /// </summary>
    public string? AllowedContentTypeAlias { get; init; } = null;

    /// <summary>
    /// Gets the content variation setting that defines how content can vary (by culture, segment, or both).
    /// This controls multilingual and segment functionality for this content type.
    /// </summary>
    public ContentVariation ContentVariation { get; init; }

    /// <summary>
    /// Gets the icon name to use for this content type in the Umbraco backoffice.
    /// </summary>
    public string Icon { get; init; } = "";

    /// <summary>
    /// Gets a value indicating whether pages of this content type can be created at the root level of the content tree.
    /// If false, pages of this type must be created under a parent page.
    /// </summary>
    public bool IsAllowedAsRoot { get; init; }

    /// <summary>
    /// Gets a value indicating whether this is an element type rather than a full document type.
    /// Element types are used for nested content and don't have associated URLs or templates.
    /// </summary>
    public bool IsElement { get; init; }

    /// <summary>
    /// Gets the collection of property groups that define the fields available in this content type.
    /// Property groups organize related properties in the Umbraco backoffice.
    /// </summary>
    public List<CreatePropertyGroupData> NewPropertyGroups { get; init; } = [];

    /// <summary>
    /// Gets the unique technical alias for this content type.
    /// This is used as an identifier in code and in the Umbraco database.
    /// </summary>
    public string PageTypeAlias { get; init; } = "";

    /// <summary>
    /// Gets a description of the content type's purpose and usage.
    /// This appears in the Umbraco backoffice to help editors understand when to use this content type.
    /// </summary>
    public string PageTypeDescription { get; init; } = "";

    /// <summary>
    /// Gets the display name of this content type shown in the Umbraco backoffice.
    /// </summary>
    public string PageTypeName { get; init; } = "";

    /// <summary>
    /// Gets the template data defining the view file associated with this content type.
    /// The template controls the HTML output when rendering pages of this content type.
    /// </summary>
    public TemplateData Template { get; init; }
}
