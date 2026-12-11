using PitCore.Data;
using PitCore.Domain.entities;

namespace PitCore.Repository
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly PitCoreDbContext _context;

        public VehicleRepository(PitCoreDbContext context)
        {
            _context = context;
        }

        public async Task<Vehicle> GetVehicleByID(Guid id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);

            if (vehicle == null)
                throw new ArgumentException("Vehicle not found", nameof(id));

            return vehicle;
        }

        public async Task<Vehicle> CreateVehicleAsync (Vehicle vehicle)
        {
            vehicle.Id = Guid.NewGuid();
            await _context.Vehicles.AddAsync(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }

        public async Task<Vehicle> UpdateVehicle (Vehicle vehicle)
        {
            var existingVehicle = await _context.Vehicles.FindAsync(vehicle.Id);

            if (existingVehicle == null)
                throw new ArgumentException("Vehicle not found", nameof(vehicle));

            _context.Entry(existingVehicle).CurrentValues.SetValues(vehicle);
            await _context.SaveChangesAsync();
            return existingVehicle;
        }

        public async Task<Vehicle> DeleteVehicle (Vehicle vehicle)
        {
            var existingVehicle = await _context.Vehicles.FindAsync(vehicle.Id);

            if (existingVehicle == null)
                throw new ArgumentException("Vehicle not found", nameof(vehicle));

            _context.Vehicles.Remove(existingVehicle);
            await _context.SaveChangesAsync();
            return existingVehicle;
        }
    }
}
