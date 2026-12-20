using ContactManager.Core.DTOs;
using ContactManager.Core.Entities;

namespace ContactManager.Core.Interfaces.Repositories;

public interface IContactRepository : IGenericRepository<Contact>
{
    Task<PagedResult<ContactSummaryDto>> GetPagedContactsAsync(
        ContactQueryParameters queryParams,
        CancellationToken cancellationToken = default);

    Task<Contact?> GetContactWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default);
}
