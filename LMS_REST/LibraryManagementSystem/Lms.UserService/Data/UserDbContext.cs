using Lms.UserService.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Lms.UserService.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FirstName = "Alice",
                    LastName = "Johnson",
                    Email = "alice.johnson@example.com",
                    PhoneNumber = "123-456-7890",
                    Address = "123 Main St, Springfield"
                },
                new User
                {
                    UserId = 2,
                    FirstName = "Bob",
                    LastName = "Smith",
                    Email = "bob.smith@example.com",
                    PhoneNumber = "987-654-3210",
                    Address = "456 Elm St, Metropolis"
                },
                new User
                {
                    UserId = 3,
                    FirstName = "Charlie",
                    LastName = "Brown",
                    Email = "charlie.brown@example.com",
                    PhoneNumber = "555-123-4567",
                    Address = "789 Oak St, Gotham"
                },
                new User
                {
                    UserId = 4,
                    FirstName = "Diana",
                    LastName = "Prince",
                    Email = "diana.prince@example.com",
                    PhoneNumber = "444-555-6666",
                    Address = "101 Maple St, Themyscira"
                },
                new User
                {
                    UserId = 5,
                    FirstName = "Ethan",
                    LastName = "Hunt",
                    Email = "ethan.hunt@example.com",
                    PhoneNumber = "333-222-1111",
                    Address = "303 Birch St, IMF Headquarters"
                }
            );
        }
    }
}
