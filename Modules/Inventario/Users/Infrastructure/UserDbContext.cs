using Microsoft.EntityFrameworkCore;
using ChallengeBG.Modules.Users.Domain.Entity;
using ChallengeBG.Modules.Users.Infrastructure.Persistence.Configurations;

namespace ChallengeBG.Modules.Users.Infrastructure.Persistence;

public class UserDbContext : DbContext
{
    public DbSet<User> Users { get; set; }

    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}