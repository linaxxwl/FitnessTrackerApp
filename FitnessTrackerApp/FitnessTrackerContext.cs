using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FitnessTrackerApp.Models;

namespace FitnessTrackerApp
{
    public class FitnessTrackerContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<Workout> Workouts { get; set; }

        public DbSet<HeartRateZone> HeartRateZones { get; set; }

        public DbSet<WorkoutHeartRate> WorkoutHeartRates { get; set; }

        public DbSet<Exercise> Exercises { get; set; }

        public DbSet<WorkoutExercise> WorkoutExercises { get; set; }

        public DbSet<Progress> ProgressRecords { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
    @"Server=(localdb)\MSSQLLocalDB;Database=FitnessTrackerDB;Trusted_Connection=True;");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HeartRateZone>()
                .HasKey(h => h.ZoneId);

            modelBuilder.Entity<Workout>()
                .HasOne(w => w.WorkoutHeartRate)
                .WithOne(h => h.Workout)
                .HasForeignKey<WorkoutHeartRate>(h => h.WorkoutId);

            modelBuilder.Entity<WorkoutHeartRate>()
                .HasIndex(h => h.WorkoutId)
                .IsUnique();

            modelBuilder.Entity<Account>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .IsRequired(false);

            // admin account
            modelBuilder.Entity<Account>().HasData(new Account
            {
                AccountId = 1,
                Login = "admin",
                Password = "admin123",
                Role = "Admin",
                FullName = "Администратор"
            });
        }
    }
}
