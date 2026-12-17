using QuasarQuant.Core.Models;
using QuasarQuant.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace QuasarQuant.Repository.Users;

public class UserRepository : IUserRepository
{

    private readonly Data.AppDbContext dbContext;

    public UserRepository(Data.AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    
    public async Task AddAsync(IdentityUser user, CancellationToken cancellationToken)
    {
        await dbContext.IdentityUsers.AddAsync(user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string emailAddress, CancellationToken cancellationToken)
    {
        return await dbContext.IdentityUsers
            .AnyAsync(
                user => user.emailAddress == emailAddress,
                cancellationToken
            );
    }

    public async Task<IReadOnlyList<IdentityUser>> GetBatchByIdAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken)
    {
        var ids = userIds
            .Distinct()
            .ToArray();

        if (ids.Length == 0)
        {
            return Array.Empty<IdentityUser>();
        }

        return await dbContext.IdentityUsers
            .AsNoTracking()
            .Where(user => ids.Contains(user.uuid))
            .ToListAsync(cancellationToken);
    }

    public async Task<IdentityUser?> GetByEmailAsync(
        string emailAddress,
        CancellationToken cancellationToken)
    {
        return await dbContext.IdentityUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.emailAddress == emailAddress,
                cancellationToken);
    }

    public async Task<IdentityUser?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.IdentityUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.uuid == userId,
                cancellationToken);
    }

    public async Task<UserProfile?> GetProfileAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                profile => profile.uuid == userId,
                cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        IdentityUser user,
        CancellationToken cancellationToken)
    {
        dbContext.IdentityUsers.Update(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}