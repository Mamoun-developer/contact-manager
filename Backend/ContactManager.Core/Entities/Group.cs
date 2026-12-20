namespace ContactManager.Core.Entities;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ColorHex { get; set; }

    public ICollection<ContactGroup> ContactGroups { get; set; } = new List<ContactGroup>();
}
