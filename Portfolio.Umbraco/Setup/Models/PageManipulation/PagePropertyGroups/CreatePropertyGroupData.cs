using Portfolio.Umbraco.Setup.Models.PageManipulation.PropertyTypes;

namespace Portfolio.Umbraco.Setup.Models.PageManipulation.PagePropertyGroups;

/// <summary>
/// Represents data required to create a property group in an Umbraco content type.
/// Property groups are containers for property types in the Umbraco backoffice.
/// </summary>
public class CreatePropertyGroupData
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePropertyGroupData"/> class.
    /// </summary>
    /// <param name="alias">The unique alias for the property group, used as a technical identifier.</param>
    /// <param name="name">The display name of the property group shown in the Umbraco backoffice.</param>
    /// <param name="sortOrder">The order in which this group appears relative to other property groups.</param>
    /// <param name="propertyTypes">A collection of property types to include in this property group.</param>
    public CreatePropertyGroupData(string alias, string name, int sortOrder, List<CreatePropertyTypeData> propertyTypes)
    {
        Alias = alias;
        Name = name;
        PropertyTypes = propertyTypes;
        SortOrder = sortOrder;
    }

    /// <summary>
    /// Gets the unique alias for the property group.
    /// </summary>
    public string Alias { get; }
    
    /// <summary>
    /// Gets the display name of the property group.
    /// </summary>
    public string Name { get; }
    
    /// <summary>
    /// Gets the collection of property types to include in this property group.
    /// </summary>
    public List<CreatePropertyTypeData> PropertyTypes { get; } = [];
    
    /// <summary>
    /// Gets the order in which this group appears relative to other property groups.
    /// </summary>
    public int SortOrder { get; }
}
