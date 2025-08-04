using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestApi.Entities;

namespace TestApi.Data.Configurations;

/// <summary>
///     Конфигурация сущности User для Entity Framework
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.PasswordHash)
            .IsRequired();
            
        builder.Property(e => e.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.HasIndex(e => e.Email)
            .IsUnique();
    }
}