using QuasarQuant.Core.Models;

namespace QuasarQuant.Core.Repositories;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task AddAsync(
        UserProfile profile,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        UserProfile profile,
        CancellationToken cancellationToken);
}
