using ContactManager.Core.DTOs;

namespace ContactManager.Core.Interfaces.Services;

public interface IContactService
{
    Task<PagedResult<ContactSummaryDto>> GetContactsAsync(ContactQueryParameters queryParams, CancellationToken cancellationToken = default);
    Task<ContactDetailDto?> GetContactByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ContactDetailDto> CreateContactAsync(CreateContactDto dto, CancellationToken cancellationToken = default);
    Task<ContactDetailDto?> UpdateContactAsync(int id, UpdateContactDto dto, CancellationToken cancellationToken = default);
    Task<bool?> ToggleFavoriteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> DeleteContactAsync(int id, CancellationToken cancellationToken = default);
}
