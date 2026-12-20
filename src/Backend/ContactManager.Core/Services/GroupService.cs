using ContactManager.Core.DTOs;
using ContactManager.Core.Entities;
using ContactManager.Core.Interfaces.Repositories;
using ContactManager.Core.Interfaces.Services;

namespace ContactManager.Core.Services;

public class GroupService : IGroupService
{
    private readonly IUnitOfWork _unitOfWork;

    public GroupService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<GroupDto>> GetAllGroupsAsync(CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Groups.GetAllWithContactCountAsync(cancellationToken);
    }

    public async Task<GroupDto?> GetGroupByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Groups.GetByIdWithContactCountAsync(id, cancellationToken);
    }

    public async Task<GroupDto> CreateGroupAsync(CreateGroupDto dto, CancellationToken cancellationToken = default)
    {
        var trimmedName = dto.Name.Trim();
        var isUnique = await _unitOfWork.Groups.IsNameUniqueAsync(trimmedName, null, cancellationToken);
        if (!isUnique)
        {
            throw new InvalidOperationException($"A group with the name '{trimmedName}' already exists.");
        }

        var group = new Group
        {
            Name = trimmedName,
            Description = dto.Description?.Trim(),
            ColorHex = dto.ColorHex?.Trim()
        };

        await _unitOfWork.Groups.AddAsync(group, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new GroupDto
        {
            Id = group.Id,
            Name = group.Name,
            Description = group.Description,
            ColorHex = group.ColorHex,
            ContactCount = 0
        };
    }

    public async Task<GroupDto?> UpdateGroupAsync(int id, UpdateGroupDto dto, CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(id, cancellationToken);
        if (group is null)
        {
            return null;
        }

        var trimmedName = dto.Name.Trim();
        var isUnique = await _unitOfWork.Groups.IsNameUniqueAsync(trimmedName, id, cancellationToken);
        if (!isUnique)
        {
            throw new InvalidOperationException($"A group with the name '{trimmedName}' already exists.");
        }

        group.Name = trimmedName;
        group.Description = dto.Description?.Trim();
        group.ColorHex = dto.ColorHex?.Trim();

        _unitOfWork.Groups.Update(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _unitOfWork.Groups.GetByIdWithContactCountAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteGroupAsync(int id, CancellationToken cancellationToken = default)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(id, cancellationToken);
        if (group is null)
        {
            return false;
        }

        _unitOfWork.Groups.Remove(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
