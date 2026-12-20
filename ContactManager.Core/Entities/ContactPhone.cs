using ContactManager.Core.Enums;

namespace ContactManager.Core.Entities;

public class ContactPhone
{
    public int Id { get; set; }
    public int ContactId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public PhoneType PhoneType { get; set; }
    public bool IsPrimary { get; set; }

    public Contact Contact { get; set; } = null!;
}
