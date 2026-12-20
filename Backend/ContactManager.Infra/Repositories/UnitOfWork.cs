using ContactManager.Core.Interfaces.Repositories;
using ContactManager.Infra.Data;

namespace ContactManager.Infra.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(
        ApplicationDbContext context,
        IContactRepository contacts,
        IGroupRepository groups)
    {
        _context = context;
        Contacts = contacts;
        Groups = groups;
    }

    public IContactRepository Contacts { get; }
    public IGroupRepository Groups { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
