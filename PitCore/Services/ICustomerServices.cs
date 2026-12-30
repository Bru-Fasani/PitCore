using static PitCore.DTOs.CustomerDTO;

namespace PitCore.Services
{
    public interface ICustomerServices
    {
        public Task <CustomerResponseDTO> GetCustomerByIdAsync(Guid id);
        public Task<CustomerResponseDTO> CreateCustomerAsync(CustomerCreateDTO customerCreateDTO);
        public Task<CustomerResponseDTO> UpdateCustomerAsync(Guid id, CustomerCreateDTO customerCreateDTO);
        public Task<CustomerResponseDTO> DeleteCustomerAsync (Guid id);

    }
}
