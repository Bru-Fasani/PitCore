using Microsoft.EntityFrameworkCore;
using PitCore.Domain.entities;

namespace PitCore.Data
{
    public class PitCoreDbContext : DbContext
    {
        public PitCoreDbContext(DbContextOptions<PitCoreDbContext> options) : base(options)
        {
        }
        public DbSet<Costumer> Costumers { get; set; } = null!;
        public DbSet<Vehicle> Vehicles { get; set; } = null!;
        public DbSet<VehicleSpecification> VehicleSpecifications { get; set; } = null!;
        public DbSet<VehicleSpecHistory> VehicleSpecHistories { get; set; } = null!;
    }
}
