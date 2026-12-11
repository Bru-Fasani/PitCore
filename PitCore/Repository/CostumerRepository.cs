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

        public async Task<Costumer> GetCostumerByID (Guid id)
        {
            var costumer = await _context.Costumers.FindAsync(id);

            if (costumer == null)
                throw new ArgumentException("Costumer not found", nameof(id));

            return costumer;
        }
 

        public async Task<Costumer> CreateCostumerAsync (Costumer costumer)
        {
            costumer.Id = Guid.NewGuid();

            await _context.Costumers.AddAsync(costumer);
            await _context.SaveChangesAsync();
            return costumer;
        }

        public async Task<Costumer> UpdateCostumer (Costumer costumer)
        {
            var existingCostumer = await _context.Costumers.FindAsync(costumer.Id);

            if(existingCostumer == null)
                throw new ArgumentException("Costumer not found", nameof(costumer));

            _context.Entry(existingCostumer).CurrentValues.SetValues(costumer);
            await _context.SaveChangesAsync();
            return existingCostumer;
        }

        public async Task<Costumer> DeleteCostumer (Costumer costumer)
        {
            var existingCostumer = await _context.Costumers.FindAsync(costumer.Id);

            if (existingCostumer == null)
                throw new ArgumentException("Costumer not found", nameof(costumer));

            _context.Costumers.Remove(existingCostumer);
            await _context.SaveChangesAsync();
            return existingCostumer;
        }



    }
}
