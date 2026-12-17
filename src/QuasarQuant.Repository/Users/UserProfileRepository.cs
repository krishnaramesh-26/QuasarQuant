using Microsoft.EntityFrameworkCore;
using QuasarQuant.Core.Models;
using QuasarQuant.Core.Repositories;
using QuasarQuant.Repository.Data;

namespace QuasarQuant.Repository.Users;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly AppDbContext dbContext;

    public UserProfileRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task AddAsync(
        UserProfile profile,
        CancellationToken cancellationToken)
    {
        await dbContext.UserProfiles.AddAsync(profile, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserProfile?> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                profile => profile.UserId == userId,
                cancellationToken);
    }

    public async Task UpdateAsync(
        UserProfile profile,
        CancellationToken cancellationToken)
    {
        dbContext.UserProfiles.Update(profile);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
