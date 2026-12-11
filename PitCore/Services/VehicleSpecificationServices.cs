using PitCore.Repository;

namespace PitCore.Services
{
    public class VehicleSpecificationServices : IVehicleSpecificationSevices
    {
        private readonly VehicleSpecificationRepository _repository;

        public VehicleSpecificationServices(VehicleSpecificationRepository repository)
        {
            _repository = repository;
        }
    }
}
