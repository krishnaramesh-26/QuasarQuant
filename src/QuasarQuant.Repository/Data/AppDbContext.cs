using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using QuasarQuant.Core.Models;

namespace QuasarQuant.Repository.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{

    // the :base(options) calls the parent's constructor with options argument passed in
    // that takes care of all the connection initialisation and stuff
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<TradeSignal> TradeSignals { get; set; } = null!;
    public DbSet<UserProfile> UserProfiles { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TradeSignal>(entity =>
        {
            entity.Ignore(signal => signal.featureVector);
            entity.Ignore(signal => signal.probabilities);
            entity.Ignore(signal => signal.metadata);
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(profile => profile.UserId);
            entity.Property(profile => profile.UserId).ValueGeneratedNever();

            entity.HasOne(profile => profile.ApplicationUser)
                .WithOne(user => user.Profile)
                .HasForeignKey<UserProfile>(profile => profile.UserId)
                .IsRequired();
        });
    }
}