using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Models;

namespace CarRentalSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure relationships
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.CustomerID)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Car)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CarID)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Seed sample cars with diverse models and years
            modelBuilder.Entity<Car>().HasData(
                new Car
                {
                    CarID = 1,
                    CarName = "Honda Civic",
                    CarModel = "2024",
                    ImageUrl = "https://images.unsplash.com/photo-1449965408869-eaa3f722e40d?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 2,
                    CarName = "Toyota Camry",
                    CarModel = "2024",
                    ImageUrl = "https://images.unsplash.com/photo-1605559424843-9e4c228bf1c2?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 3,
                    CarName = "BMW X5",
                    CarModel = "2024",
                    ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?w=500",
                    IsAvailable = false
                },
                new Car
                {
                    CarID = 4,
                    CarName = "Mercedes-Benz C-Class",
                    CarModel = "2023",
                    ImageUrl = "https://images.unsplash.com/photo-1563694983011-6f4d90358083?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 5,
                    CarName = "Audi A4",
                    CarModel = "2023",
                    ImageUrl = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 6,
                    CarName = "Tesla Model 3",
                    CarModel = "2024",
                    ImageUrl = "https://images.unsplash.com/photo-1560958089-b8a1929cea89?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 7,
                    CarName = "Ford Mustang",
                    CarModel = "2023",
                    ImageUrl = "https://images.unsplash.com/photo-1584345604476-8ec5e12e42dd?w=500",
                    IsAvailable = false
                },
                new Car
                {
                    CarID = 8,
                    CarName = "Chevrolet Camaro",
                    CarModel = "2024",
                    ImageUrl = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 9,
                    CarName = "Jeep Wrangler",
                    CarModel = "2023",
                    ImageUrl = "https://images.unsplash.com/photo-1606016159991-735a4d0fa4c8?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 10,
                    CarName = "Nissan Altima",
                    CarModel = "2024",
                    ImageUrl = "https://images.unsplash.com/photo-1619767886558-efdc259cde1a?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 11,
                    CarName = "Hyundai Elantra",
                    CarModel = "2023",
                    ImageUrl = "https://images.unsplash.com/photo-1565857238629-4d17d4e95f1e?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 12,
                    CarName = "Mazda CX-5",
                    CarModel = "2024",
                    ImageUrl = "https://images.unsplash.com/photo-1544636331-e26879cd4d9b?w=500",
                    IsAvailable = false
                },
                new Car
                {
                    CarID = 13,
                    CarName = "Volkswagen Passat",
                    CarModel = "2023",
                    ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 14,
                    CarName = "Subaru Outback",
                    CarModel = "2024",
                    ImageUrl = "https://images.unsplash.com/photo-1581540222194-0def2dda95b8?w=500",
                    IsAvailable = true
                },
                new Car
                {
                    CarID = 15,
                    CarName = "Kia Optima",
                    CarModel = "2023",
                    ImageUrl = "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=500",
                    IsAvailable = true
                }
            );
        }
    }
}