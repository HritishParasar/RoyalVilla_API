using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Model;

namespace RoyalVilla_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        public DbSet<Villa> Villas { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Villa>().HasData(
                new Villa
                {
                    Id = 1,
                    Name = "Royal Villa",
                    Detail = "This is the Royal Villa",
                    ImageURL = "",
                    Occupancy = 4,
                    Rate = 200.0,
                    SqrFt = 550,
                    CreatedDate = new DateTime(2026, 01, 13)
                },
                new Villa
                {
                    Id = 2,
                    Name = "Premium Pool Villa",
                    Detail = "This is the Premium Pool Villa",
                    ImageURL = "",
                    Occupancy = 4,
                    Rate = 300.0,
                    SqrFt = 550,
                    CreatedDate = new DateTime(2026, 01, 13)
                },
                new Villa
                {
                    Id = 3,
                    Name = "Standard Villa",
                    Detail = "This is the Standard Villa",
                    ImageURL = "",
                    Occupancy = 4,
                    Rate = 200.0,
                    SqrFt = 350,
                    CreatedDate = new DateTime(2026, 01, 13)
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    UserName = "Admin",
                    Email = "admin123@gmail.com",
                    Password = "Admin@123",
                    Role = "Admin"

                });
        }
    }
}
