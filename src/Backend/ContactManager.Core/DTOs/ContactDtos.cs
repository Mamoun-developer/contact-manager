using ContactManager.Core.Enums;

namespace ContactManager.Core.DTOs;

public class ContactSummaryDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public string? Company { get; set; }
    public bool IsFavorite { get; set; }
    public string? PrimaryPhone { get; set; }
    public List<GroupBadgeDto> Groups { get; set; } = new();
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public class ContactDetailDto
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
    public List<ContactPhoneDto> Phones { get; set; } = new();
    public List<ContactAddressDto> Addresses { get; set; } = new();
    public List<SocialProfileDto> SocialProfiles { get; set; } = new();
    public List<GroupBadgeDto> Groups { get; set; } = new();
}

public class CreateContactDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public string? Company { get; set; }
    public string? Notes { get; set; }
    public bool IsFavorite { get; set; }
    public List<CreateContactPhoneDto> Phones { get; set; } = new();
    public List<CreateContactAddressDto> Addresses { get; set; } = new();
    public List<CreateSocialProfileDto> SocialProfiles { get; set; } = new();
    public List<int> GroupIds { get; set; } = new();
}

public class UpdateContactDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public string? Company { get; set; }
    public string? Notes { get; set; }
    public bool IsFavorite { get; set; }
    public List<CreateContactPhoneDto> Phones { get; set; } = new();
    public List<CreateContactAddressDto> Addresses { get; set; } = new();
    public List<CreateSocialProfileDto> SocialProfiles { get; set; } = new();
    public List<int> GroupIds { get; set; } = new();
}

public class ContactPhoneDto
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public PhoneType PhoneType { get; set; }
    public bool IsPrimary { get; set; }
}

public class CreateContactPhoneDto
{
    public string PhoneNumber { get; set; } = string.Empty;
    public PhoneType PhoneType { get; set; }
    public bool IsPrimary { get; set; }
}

public class ContactAddressDto
{
    public int Id { get; set; }
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public AddressType AddressType { get; set; }
}

public class CreateContactAddressDto
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public AddressType AddressType { get; set; }
}

public class SocialProfileDto
{
    public int Id { get; set; }
    public SocialPlatform Platform { get; set; }
    public string ProfileUrl { get; set; } = string.Empty;
}

public class CreateSocialProfileDto
{
    public SocialPlatform Platform { get; set; }
    public string ProfileUrl { get; set; } = string.Empty;
}

public class GroupBadgeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
}
