using QuasarQuant.Core.Models;

namespace QuasarQuant.Core.Repositories;

public interface IApplicationUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ApplicationUser>> GetBatchByIdAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken);

    Task<ApplicationUser?> GetByEmailAsync(
        string emailAddress,
        CancellationToken cancellationToken);

    Task<bool> ExistsByEmailAsync(
        string emailAddress,
        CancellationToken cancellationToken);
}
