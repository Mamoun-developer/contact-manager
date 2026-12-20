using ContactManager.Core.DTOs;
using ContactManager.Core.Entities;
using ContactManager.Core.Interfaces.Repositories;
using ContactManager.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Infra.Repositories;

public class ContactRepository : GenericRepository<Contact>, IContactRepository
{
    public ContactRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<ContactSummaryDto>> GetPagedContactsAsync(
        ContactQueryParameters queryParams,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Contacts
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var term = queryParams.SearchTerm.Trim().ToLower();
            query = query.Where(c =>
                c.FirstName.ToLower().Contains(term) ||
                c.LastName.ToLower().Contains(term) ||
                (c.Company != null && c.Company.ToLower().Contains(term)) ||
                c.Phones.Any(p => p.PhoneNumber.ToLower().Contains(term)));
        }

        if (queryParams.GroupId.HasValue)
        {
            query = query.Where(c => c.ContactGroups.Any(cg => cg.GroupId == queryParams.GroupId.Value));
        }

        if (queryParams.IsFavorite.HasValue)
        {
            query = query.Where(c => c.IsFavorite == queryParams.IsFavorite.Value);
        }

        query = (queryParams.SortBy?.ToLowerInvariant(), queryParams.SortDescending) switch
        {
            ("firstname", false) => query.OrderBy(c => c.FirstName).ThenBy(c => c.LastName),
            ("firstname", true) => query.OrderByDescending(c => c.FirstName).ThenByDescending(c => c.LastName),
            ("company", false) => query.OrderBy(c => c.Company ?? string.Empty).ThenBy(c => c.LastName),
            ("company", true) => query.OrderByDescending(c => c.Company ?? string.Empty).ThenByDescending(c => c.LastName),
            ("createdat", false) => query.OrderBy(c => c.CreatedAtUtc),
            ("createdat", true) => query.OrderByDescending(c => c.CreatedAtUtc),
            ("lastname", true) => query.OrderByDescending(c => c.LastName).ThenByDescending(c => c.FirstName),
            _ => query.OrderBy(c => c.LastName).ThenBy(c => c.FirstName)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = queryParams.PageNumber < 1 ? 1 : queryParams.PageNumber;
        var pageSize = queryParams.PageSize;

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ContactSummaryDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                JobTitle = c.JobTitle,
                Company = c.Company,
                IsFavorite = c.IsFavorite,
                PrimaryPhone = c.Phones
                    .OrderByDescending(p => p.IsPrimary)
                    .Select(p => p.PhoneNumber)
                    .FirstOrDefault(),
                Groups = c.ContactGroups
                    .Select(cg => new GroupBadgeDto
                    {
                        Id = cg.Group.Id,
                        Name = cg.Group.Name,
                        ColorHex = cg.Group.ColorHex
                    })
                    .ToList(),
                CreatedAtUtc = c.CreatedAtUtc,
                UpdatedAtUtc = c.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<ContactSummaryDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<Contact?> GetContactWithDetailsAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Contacts
            .Include(c => c.Phones)
            .Include(c => c.Addresses)
            .Include(c => c.SocialProfiles)
            .Include(c => c.ContactGroups)
                .ThenInclude(cg => cg.Group)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }
}
