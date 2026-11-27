using PitCore.Data;
using PitCore.Domain.entities;

namespace PitCore.Repository
{
    public class CostumerRepository : ICostumerRepository
    {
        private readonly PitCoreDbContext _context;

        public CostumerRepository(PitCoreDbContext context)
        {
            _context = context;
        }

        public 

        public async Task<Costumer> CreateCostumerAsync (Costumer costumer)
        {
            costumer.Id = Guid.NewGuid();

            await _context.Costumers.AddAsync(costumer);
            await _context.SaveChangesAsync();
            return costumer;
        }
    }
}
