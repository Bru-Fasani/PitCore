using PitCore.Domain.entities;

namespace PitCore.Repository
{
    public interface IVehicleSpecification
    {
        public Task<VehicleSpecification> GetVehicleSpecificationByID(Guid id);
        public Task<VehicleSpecification> CreateVehicleSpecificationAsync(VehicleSpecification vehicleSpecification);
        public Task<VehicleSpecification> UpdateVehicleSpecification(VehicleSpecification vehicleSpecification);
        public Task<VehicleSpecification> DeleteVehicleSpecification(VehicleSpecification vehicleSpecification);
    }
}
