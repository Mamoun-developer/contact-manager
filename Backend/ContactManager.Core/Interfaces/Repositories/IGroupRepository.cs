using ContactManager.Core.DTOs;
using ContactManager.Core.Entities;

namespace ContactManager.Core.Interfaces.Repositories;

public interface IGroupRepository : IGenericRepository<Group>
{
    Task<IReadOnlyList<GroupDto>> GetAllWithContactCountAsync(CancellationToken cancellationToken = default);
    Task<GroupDto?> GetByIdWithContactCountAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> IsNameUniqueAsync(string name, int? excludeGroupId = null, CancellationToken cancellationToken = default);
}
