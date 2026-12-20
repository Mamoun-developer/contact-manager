using ContactManager.Core.DTOs;
using ContactManager.Core.Entities;
using ContactManager.Core.Interfaces.Repositories;
using ContactManager.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infra.Repositories;

public class GroupRepository : GenericRepository<Group>, IGroupRepository
{
    public GroupRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<GroupDto>> GetAllWithContactCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Groups
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new GroupDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                ColorHex = g.ColorHex,
                ContactCount = g.ContactGroups.Count
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<GroupDto?> GetByIdWithContactCountAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Groups
            .AsNoTracking()
            .Where(g => g.Id == id)
            .Select(g => new GroupDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                ColorHex = g.ColorHex,
                ContactCount = g.ContactGroups.Count
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> IsNameUniqueAsync(
        string name,
        int? excludeGroupId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLower();
        return !await _context.Groups
            .AnyAsync(g => g.Name.ToLower() == normalized && (!excludeGroupId.HasValue || g.Id != excludeGroupId.Value),
                cancellationToken);
    }
}
