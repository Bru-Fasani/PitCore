using PitCore.Domain.entities;

namespace PitCore.Repository
{
    public interface ICustomerRepository
    {
        public Task<Customer> GetCustomerByID(Guid id);
        public Task<Customer> CreateCustomerAsync(Customer customer);
        public Task<Customer> UpdateCustomer(Customer customer);
        public Task<Customer> DeleteCustomer(Customer customer);
    }
}
