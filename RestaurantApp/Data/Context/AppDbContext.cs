using Microsoft.EntityFrameworkCore;
using RestaurantApp.Configurations;
using RestaurantApp.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Data.Context;


    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=DESKTOP-0AB20FL\SQLEXPRESS; Initial Catalog=RestaurantDb; Integrated Security=True; TrustServerCertificate=True");
        }

        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<DiningTable> DiningTables { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DiningTable>()
                .HasOne(d => d.Restaurant)
                .WithMany(r => r.DiningTables)
                .HasForeignKey(r => r.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Reservation>()
                 .HasOne(r => r.Restaurant)
                 .WithMany(rt => rt.Reservations)
                 .HasForeignKey(r => r.RestaurantId)
                 .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.DiningTable)
                .WithMany(d => d.Reservations)
                .HasForeignKey(r => r.DiningTableId)
                .OnDelete(DeleteBehavior.Restrict);


            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new RestaurantConfiguration());        
            modelBuilder.ApplyConfiguration(new DiningTableConfiguration());
            modelBuilder.ApplyConfiguration(new ReservationConfiguration());
            

    }
    }


