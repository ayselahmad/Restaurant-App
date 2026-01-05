using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantApp.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable(nameof(Reservation), r =>
        {
            r.HasCheckConstraint(
                "CK_Reservation_GuestCount",
                "[GuestCount]>=1");

            r.HasCheckConstraint(
                "CK_Reservation_ReservationDate",
                "[ReservationDate]>=GetUtcDate()");

        });

        builder.HasKey(r=>r.Id);

        builder.Property(r => r.GuestCount)
            .IsRequired();

        builder.Property(r => r.ReservationDate)
            .IsRequired();

        builder.Property(r => r.CustomerName)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .HasDefaultValueSql("GetUtcDate()");
    }
}
