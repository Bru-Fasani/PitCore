using PitCore.Repository;

namespace PitCore.Services
{
    public class VehicleServices : IVehicleServices
    {
        private readonly VehicleRepository _vehicleRepository;

        public VehicleServices(VehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }

    }
}
