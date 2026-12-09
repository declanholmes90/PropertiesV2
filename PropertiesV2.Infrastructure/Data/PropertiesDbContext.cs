using Microsoft.EntityFrameworkCore;
using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.Infrastructure.Data
{
    public class PropertiesDbContext : DbContext
    {
        public PropertiesDbContext(DbContextOptions<PropertiesDbContext> options)
            : base(options) { }

        public DbSet<PropertyEntity> Properties => Set<PropertyEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PropertyEntity>(entity =>
            {
                entity.ToTable("Properties");
                entity.HasKey(e => e.PropertyId);
                entity.Property(e => e.PropertyName).HasMaxLength(100);
                entity.Property(e => e.Address).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Price).IsRequired();

                entity.HasData(
                    new PropertyEntity
                    {
                        PropertyId = 1,
                        PropertyName = "Modern Apartment",
                        Address = "123 Main St, Cityville",
                        Price = 250000.00m,
                        Description = "A modern apartment in the heart of the city."
                    },
                    new PropertyEntity
                    {
                        PropertyId = 2,
                        PropertyName = "Cozy Cottage",
                        Address = "456 Oak St, Townsville",
                        Price = 150000.00m,
                        Description = "A cozy cottage with a beautiful garden."
                    },
                    new PropertyEntity
                    {
                        PropertyId = 3,
                        PropertyName = "Luxury Villa",
                        Address = "789 Pine St, Beachside",
                        Price = 750000.00m,
                        Description = "A luxurious villa with stunning ocean views."
                    }
                );
            });
        }
    }
}
