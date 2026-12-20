using ContactManager.Core.Enums;

namespace ContactManager.Core.Entities;

public class ContactAddress
{
    public int Id { get; set; }
    public int ContactId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public AddressType AddressType { get; set; }

    public Contact Contact { get; set; } = null!;
}
