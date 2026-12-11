using PitCore.Domain.entities;

namespace PitCore.Repository
{
    public interface ICostumerRepository
    {
        public Task<Costumer> GetCostumerByID(Guid id);
        public Task<Costumer> CreateCostumerAsync(Costumer costumer);
        public Task<Costumer> UpdateCostumer(Costumer costumer);
        public Task<Costumer> DeleteCostumer(Costumer costumer);
    }
}
