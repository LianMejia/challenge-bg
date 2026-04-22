using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ChallengeBG.Modules.Users.Domain.Entity;

namespace ChallengeBG.Modules.Users.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Uuid)
            .IsRequired()
            .HasMaxLength(36);
            
        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(u => u.FullName)
            .HasMaxLength(100);
            
        builder.Property(u => u.Role)
            .HasMaxLength(50)
            .HasDefaultValue("User");
            
        builder.Property(u => u.State)
            .HasDefaultValue(true);
            
        builder.HasIndex(u => u.Username)
            .IsUnique();
            
        builder.HasIndex(u => u.Email)
            .IsUnique();
            
        builder.HasIndex(u => u.Uuid)
            .IsUnique();
    }
}