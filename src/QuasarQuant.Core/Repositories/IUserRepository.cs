using QuasarQuant.Core.Models;
namespace QuasarQuant.Core.Repositories;

public interface IUserRepository
{
    Task<UserProfile?> GetProfileAsync(
    Guid userId,
    CancellationToken cancellationToken);

    Task<IdentityUser?> GetByIdAsync(
    Guid userId,
    CancellationToken cancellationToken);

    Task<IReadOnlyList<IdentityUser>> GetBatchByIdAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken);

    Task<IdentityUser?> GetByEmailAsync(
        string emailAddress,
        CancellationToken cancellationToken);

    Task<bool> ExistsByEmailAsync(
        string emailAddress,
        CancellationToken cancellationToken);

    Task AddAsync(
        IdentityUser user,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        IdentityUser user,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
    
}
