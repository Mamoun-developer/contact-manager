namespace ContactManager.Core.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IContactRepository Contacts { get; }
    IGroupRepository Groups { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
