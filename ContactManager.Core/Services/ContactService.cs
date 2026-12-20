using ContactManager.Core.DTOs;
using ContactManager.Core.Entities;
using ContactManager.Core.Interfaces.Repositories;
using ContactManager.Core.Interfaces.Services;

namespace ContactManager.Core.Services;

public class ContactService : IContactService
{
    private readonly IUnitOfWork _unitOfWork;

    public ContactService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ContactSummaryDto>> GetContactsAsync(
        ContactQueryParameters queryParams,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Contacts.GetPagedContactsAsync(queryParams, cancellationToken);
    }

    public async Task<ContactDetailDto?> GetContactByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var contact = await _unitOfWork.Contacts.GetContactWithDetailsAsync(id, cancellationToken);
        return contact is null ? null : MapToDetailDto(contact);
    }

    public async Task<ContactDetailDto> CreateContactAsync(
        CreateContactDto dto,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var contact = new Contact
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            JobTitle = dto.JobTitle?.Trim(),
            Company = dto.Company?.Trim(),
            Notes = dto.Notes?.Trim(),
            IsFavorite = dto.IsFavorite,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Phones = dto.Phones.Select(p => new ContactPhone
            {
                PhoneNumber = p.PhoneNumber.Trim(),
                PhoneType = p.PhoneType,
                IsPrimary = p.IsPrimary
            }).ToList(),
            Addresses = dto.Addresses.Select(a => new ContactAddress
            {
                Street = a.Street.Trim(),
                City = a.City.Trim(),
                State = a.State.Trim(),
                PostalCode = a.PostalCode.Trim(),
                Country = a.Country.Trim(),
                AddressType = a.AddressType
            }).ToList(),
            SocialProfiles = dto.SocialProfiles.Select(s => new SocialProfile
            {
                Platform = s.Platform,
                ProfileUrl = s.ProfileUrl.Trim()
            }).ToList(),
            ContactGroups = dto.GroupIds.Distinct().Select(groupId => new ContactGroup
            {
                GroupId = groupId,
                AssignedAtUtc = now
            }).ToList()
        };

        await _unitOfWork.Contacts.AddAsync(contact, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _unitOfWork.Contacts.GetContactWithDetailsAsync(contact.Id, cancellationToken);
        return MapToDetailDto(created!);
    }

    public async Task<ContactDetailDto?> UpdateContactAsync(
        int id,
        UpdateContactDto dto,
        CancellationToken cancellationToken = default)
    {
        var contact = await _unitOfWork.Contacts.GetContactWithDetailsAsync(id, cancellationToken);
        if (contact is null)
        {
            return null;
        }

        var now = DateTime.UtcNow;

        contact.FirstName = dto.FirstName.Trim();
        contact.LastName = dto.LastName.Trim();
        contact.JobTitle = dto.JobTitle?.Trim();
        contact.Company = dto.Company?.Trim();
        contact.Notes = dto.Notes?.Trim();
        contact.IsFavorite = dto.IsFavorite;
        contact.UpdatedAtUtc = now;

        // Sync Phones
        contact.Phones.Clear();
        foreach (var phone in dto.Phones)
        {
            contact.Phones.Add(new ContactPhone
            {
                PhoneNumber = phone.PhoneNumber.Trim(),
                PhoneType = phone.PhoneType,
                IsPrimary = phone.IsPrimary
            });
        }

        // Sync Addresses
        contact.Addresses.Clear();
        foreach (var address in dto.Addresses)
        {
            contact.Addresses.Add(new ContactAddress
            {
                Street = address.Street.Trim(),
                City = address.City.Trim(),
                State = address.State.Trim(),
                PostalCode = address.PostalCode.Trim(),
                Country = address.Country.Trim(),
                AddressType = address.AddressType
            });
        }

        // Sync SocialProfiles
        contact.SocialProfiles.Clear();
        foreach (var social in dto.SocialProfiles)
        {
            contact.SocialProfiles.Add(new SocialProfile
            {
                Platform = social.Platform,
                ProfileUrl = social.ProfileUrl.Trim()
            });
        }

        // Sync Groups
        contact.ContactGroups.Clear();
        foreach (var groupId in dto.GroupIds.Distinct())
        {
            contact.ContactGroups.Add(new ContactGroup
            {
                ContactId = contact.Id,
                GroupId = groupId,
                AssignedAtUtc = now
            });
        }

        _unitOfWork.Contacts.Update(contact);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _unitOfWork.Contacts.GetContactWithDetailsAsync(contact.Id, cancellationToken);
        return MapToDetailDto(updated!);
    }

    public async Task<bool?> ToggleFavoriteAsync(int id, CancellationToken cancellationToken = default)
    {
        var contact = await _unitOfWork.Contacts.GetByIdAsync(id, cancellationToken);
        if (contact is null)
        {
            return null;
        }

        contact.IsFavorite = !contact.IsFavorite;
        contact.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.Contacts.Update(contact);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return contact.IsFavorite;
    }

    public async Task<bool> DeleteContactAsync(int id, CancellationToken cancellationToken = default)
    {
        var contact = await _unitOfWork.Contacts.GetByIdAsync(id, cancellationToken);
        if (contact is null)
        {
            return false;
        }

        _unitOfWork.Contacts.Remove(contact);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ContactDetailDto MapToDetailDto(Contact contact)
    {
        return new ContactDetailDto
        {
            Id = contact.Id,
            FirstName = contact.FirstName,
            LastName = contact.LastName,
            JobTitle = contact.JobTitle,
            Company = contact.Company,
            Notes = contact.Notes,
            IsFavorite = contact.IsFavorite,
            CreatedAtUtc = contact.CreatedAtUtc,
            UpdatedAtUtc = contact.UpdatedAtUtc,
            Phones = contact.Phones.Select(p => new ContactPhoneDto
            {
                Id = p.Id,
                PhoneNumber = p.PhoneNumber,
                PhoneType = p.PhoneType,
                IsPrimary = p.IsPrimary
            }).ToList(),
            Addresses = contact.Addresses.Select(a => new ContactAddressDto
            {
                Id = a.Id,
                Street = a.Street,
                City = a.City,
                State = a.State,
                PostalCode = a.PostalCode,
                Country = a.Country,
                AddressType = a.AddressType
            }).ToList(),
            SocialProfiles = contact.SocialProfiles.Select(s => new SocialProfileDto
            {
                Id = s.Id,
                Platform = s.Platform,
                ProfileUrl = s.ProfileUrl
            }).ToList(),
            Groups = contact.ContactGroups.Select(cg => new GroupBadgeDto
            {
                Id = cg.Group.Id,
                Name = cg.Group.Name,
                ColorHex = cg.Group.ColorHex
            }).ToList()
        };
    }
}
