using ContactManager.Core.DTOs;

namespace ContactManager.Core.Interfaces.Services;

public interface IGroupService
{
    Task<IReadOnlyList<GroupDto>> GetAllGroupsAsync(CancellationToken cancellationToken = default);
    Task<GroupDto?> GetGroupByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<GroupDto> CreateGroupAsync(CreateGroupDto dto, CancellationToken cancellationToken = default);
    Task<GroupDto?> UpdateGroupAsync(int id, UpdateGroupDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteGroupAsync(int id, CancellationToken cancellationToken = default);
}
