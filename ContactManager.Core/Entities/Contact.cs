namespace ContactManager.Core.Entities;

public class Contact
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public string? Company { get; set; }
    public string? Notes { get; set; }
    public bool IsFavorite { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    public ICollection<ContactPhone> Phones { get; set; } = new List<ContactPhone>();
    public ICollection<ContactAddress> Addresses { get; set; } = new List<ContactAddress>();
    public ICollection<SocialProfile> SocialProfiles { get; set; } = new List<SocialProfile>();
    public ICollection<ContactGroup> ContactGroups { get; set; } = new List<ContactGroup>();
}
