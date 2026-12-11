using PitCore.Data;
using PitCore.Domain.entities;

namespace PitCore.Repository
{
    public class VehicleSpecificationRepository : IVehicleSpecification
    {
        private readonly PitCoreDbContext _context;

        public VehicleSpecificationRepository(PitCoreDbContext context)
        {
            _context = context;
        }

        public async Task<VehicleSpecification> GetVehicleSpecificationByID(Guid id)
        {
            var vehicleSpecification = await _context.VehicleSpecifications.FindAsync(id);

            if (vehicleSpecification == null)
                throw new ArgumentException("Vehicle Specification not found", nameof(id));

            return vehicleSpecification;
        }

        public async Task<VehicleSpecification> CreateVehicleSpecificationAsync(VehicleSpecification vehicleSpecification)
        {
            vehicleSpecification.Id = Guid.NewGuid();
            await _context.VehicleSpecifications.AddAsync(vehicleSpecification);
            await _context.SaveChangesAsync();
            return vehicleSpecification;
        }

        public async Task<VehicleSpecification> UpdateVehicleSpecification(VehicleSpecification vehicleSpecification)
        {
            var existingVehicleSpecification = await _context.VehicleSpecifications.FindAsync(vehicleSpecification.Id);

            if (existingVehicleSpecification == null)
                throw new ArgumentException("Vehicle Specification not found", nameof(vehicleSpecification));

            _context.Entry(existingVehicleSpecification).CurrentValues.SetValues(vehicleSpecification);
            await _context.SaveChangesAsync();
            return existingVehicleSpecification;
        }

        public async Task<VehicleSpecification> DeleteVehicleSpecification(VehicleSpecification vehicleSpecification)
        {
            var existingVehicleSpecification = await _context.VehicleSpecifications.FindAsync(vehicleSpecification.Id);

            if (existingVehicleSpecification == null)
                throw new ArgumentException("Vehicle Specification not found", nameof(vehicleSpecification));

            _context.VehicleSpecifications.Remove(existingVehicleSpecification);
            await _context.SaveChangesAsync();
            return existingVehicleSpecification;
        }

    }
}
