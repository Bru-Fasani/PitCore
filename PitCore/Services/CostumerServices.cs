using PitCore.Repository;

namespace PitCore.Services
{
    public class CostumerServices : ICostumerServices
    {
        private readonly CostumerRepository _costumerRepository;
        public CostumerServices(CostumerRepository costumerRepository)
        {
            _costumerRepository = costumerRepository;
        }

    }
}
