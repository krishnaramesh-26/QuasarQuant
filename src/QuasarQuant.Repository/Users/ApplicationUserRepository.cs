using Microsoft.EntityFrameworkCore;
using QuasarQuant.Core.Models;
using QuasarQuant.Core.Repositories;
using QuasarQuant.Repository.Data;

namespace QuasarQuant.Repository.Users;

public class ApplicationUserRepository : IApplicationUserRepository
{
    private readonly AppDbContext dbContext;

    public ApplicationUserRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ApplicationUser>> GetBatchByIdAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken)
    {
        var ids = userIds
            .Distinct()
            .ToArray();

        if (ids.Length == 0)
        {
            return Array.Empty<ApplicationUser>();
        }

        return await dbContext.Users
            .AsNoTracking()
            .Where(user => ids.Contains(user.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<ApplicationUser?> GetByEmailAsync(
        string emailAddress,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.Email == emailAddress,
                cancellationToken);
    }

    public async Task<ApplicationUser?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.Id == userId,
                cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string emailAddress,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .AnyAsync(
                user => user.Email == emailAddress,
                cancellationToken);
    }
}
