using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestApi.Entities;

namespace TestApi.Data.Configurations;

/// <summary>
///     Конфигурация сущности PowerUnit для Entity Framework
/// </summary>
public class PowerUnitConfiguration : IEntityTypeConfiguration<PowerUnit>
{
    public void Configure(EntityTypeBuilder<PowerUnit> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
        builder.HasOne(e => e.Station)
            .WithMany(s => s.PowerUnits)
            .HasForeignKey(e => e.StationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}