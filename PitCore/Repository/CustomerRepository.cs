using PitCore.Data;
using PitCore.Domain.entities;

namespace PitCore.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly PitCoreDbContext _context;

        public CustomerRepository(PitCoreDbContext context)
        {
            _context = context;
        }

        public async Task<Customer> GetCustomerByID (Guid id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                throw new ArgumentException("Customer not found", nameof(id));

            return customer;
        }
 

        public async Task<Customer> CreateCustomerAsync (Customer customer)
        {
            customer.Id = Guid.NewGuid();

            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer> UpdateCustomer (Customer customer)
        {
            var existingCustomer = await _context.Customers.FindAsync(customer.Id);

            if(existingCustomer == null)
                throw new ArgumentException("Customer not found", nameof(customer));

            _context.Entry(existingCustomer).CurrentValues.SetValues(customer);
            await _context.SaveChangesAsync();
            return existingCustomer;
        }

        public async Task<Customer> DeleteCustomer (Customer customer)
        {
            var existingCustomer = await _context.Customers.FindAsync(customer.Id);

            if (existingCustomer == null)
                throw new ArgumentException("Customer not found", nameof(customer));

            _context.Customers.Remove(existingCustomer);
            await _context.SaveChangesAsync();
            return existingCustomer;
        }

    }
}
