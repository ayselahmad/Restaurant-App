using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantApp.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Configurations
{
    public class DiningTableConfiguration : IEntityTypeConfiguration<DiningTable>
    {
        public void Configure(EntityTypeBuilder<DiningTable> builder)
        {
            builder.ToTable(nameof(DiningTable), t =>
            {
                t.HasCheckConstraint(
                    "CK_DiningTable_Capacity",
                    "[Capacity] >= 1"
                );
            });

            builder.HasKey(d => d.Id);

            builder.Property(d => d.DiningTableNumber)
                .IsRequired();

            builder.Property(d => d.Capacity)
                .IsRequired();

            builder.Property(d => d.IsActive)
                .HasDefaultValue(true);

            builder.HasIndex(d => new { d.RestaurantId, d.DiningTableNumber })
                .IsUnique();
        }
    }
}
