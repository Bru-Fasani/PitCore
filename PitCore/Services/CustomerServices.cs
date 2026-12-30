using PitCore.Domain.entities;
using PitCore.DTOs;
using PitCore.Repository;
using static PitCore.DTOs.CustomerDTO;

namespace PitCore.Services
{
    public class CustomerServices : ICustomerServices   
    {
        private readonly CustomerRepository _customerRepository;
        public CustomerServices(CustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerResponseDTO> GetCustomerByIdAsync(Guid id)
        {
            var customer = await _customerRepository.GetCustomerByID(id);
            if (customer == null)
            {
                throw new Exception("Customer not found");
            }
            return CustomerMapToResponse(customer);
        }

        public async Task<CustomerResponseDTO> CreateCustomerAsync (CustomerCreateDTO customerCreateDTO)
        {
            var customer = new Customer (customerCreateDTO.Name, customerCreateDTO.Email, customerCreateDTO.Phone)
            {
                Name = customerCreateDTO.Name,
                Email = customerCreateDTO.Email,
                Phone = customerCreateDTO.Phone,
            };

            var createdCustomer = await _customerRepository.CreateCustomerAsync(customer);
            return CustomerMapToResponse(createdCustomer);

        }

        public async Task<CustomerResponseDTO> UpdateCustomerAsync (Guid id, CustomerCreateDTO customerCreateDTO)
        {
            var existingCustomer = await _customerRepository.GetCustomerByID(id);

            if (existingCustomer == null)
            {
                throw new Exception("Customer not found");
            }

            existingCustomer.Name = customerCreateDTO.Name;
            existingCustomer.Email = customerCreateDTO.Email;
            existingCustomer.Phone = customerCreateDTO.Phone;

            var updatedCustomer = await _customerRepository.UpdateCustomer(existingCustomer);
            return CustomerMapToResponse(updatedCustomer);
        }

        public async Task<CustomerResponseDTO> DeleteCustomerAsync(Guid id)
        {
            var existingCustomer = await _customerRepository.GetCustomerByID(id);
            if (existingCustomer == null)
            {
                throw new Exception("Customer not found");
            }
            var deletedCustomer = await _customerRepository.DeleteCustomer(existingCustomer);
            return CustomerMapToResponse(deletedCustomer);
        }

        private CustomerResponseDTO CustomerMapToResponse(Customer createdCustomer)
        {
            return new CustomerResponseDTO  
            {
                Id = createdCustomer.Id,
                Name = createdCustomer.Name,
                Email = createdCustomer.Email,
                Phone = createdCustomer.Phone,
                Vehicles = createdCustomer.Vehicles.Select(v => new VehicleDTO.VehicleResponseDTO
                {
                    Id = v.Id,
                    Name = v.Name,      
                    Model = v.Model,
                    Brand = v.Brand,
                    Year = v.Year,
                    Plate = v.Plate,
                    Engine = v.Engine,
                }).ToList()
            };
        }

    }
}
