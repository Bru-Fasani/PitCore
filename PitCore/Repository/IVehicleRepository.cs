using PitCore.Domain.entities;

namespace PitCore.Repository
{
    public interface IVehicleRepository
    {
        public Task<Vehicle> GetVehicleByID(Guid id);
        public Task<Vehicle> CreateVehicleAsync(Vehicle vehicle);
        public Task<Vehicle> UpdateVehicle(Vehicle vehicle);
        public Task<Vehicle> DeleteVehicle(Vehicle vehicle);
    }
}
