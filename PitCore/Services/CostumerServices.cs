using PitCore.Domain.entities;
using PitCore.DTOs;
using PitCore.Repository;
using static PitCore.DTOs.CostumerDTO;

namespace PitCore.Services
{
    public class CostumerServices : ICostumerServices
    {
        private readonly CostumerRepository _costumerRepository;
        public CostumerServices(CostumerRepository costumerRepository)
        {
            _costumerRepository = costumerRepository;
        }

        public async Task<CostumerResponseDTO> GetCostumerByIdAsync(Guid id)
        {
            var costumer = await _costumerRepository.GetCostumerByID(id);
            if (costumer == null)
            {
                throw new Exception("Costumer not found");
            }
            return CostumerMapToResponse(costumer);
        }

        public async Task<CostumerResponseDTO> CreateCostAsync (CostumerCreateDTO costumerCreateDTO)
        {
            var costumer = new Costumer
            {
                Name = costumerCreateDTO.Name,
                Email = costumerCreateDTO.Email,
                Phone = costumerCreateDTO.Phone
            };

            var createdCostumer = await _costumerRepository.CreateCostumerAsync(costumer);
            return CostumerMapToResponse(createdCostumer);

        }

        public async Task<CostumerResponseDTO> UpdateCostumerAsync (Guid id, CostumerCreateDTO costumerCreateDTO)
        {
            var existingCostumer = await _costumerRepository.GetCostumerByID(id);

            if (existingCostumer == null)
            {
                throw new Exception("Costumer not found");
            }

            existingCostumer.Name = costumerCreateDTO.Name;
            existingCostumer.Email = costumerCreateDTO.Email;
            existingCostumer.Phone = costumerCreateDTO.Phone;

            var updatedCostumer = await _costumerRepository.UpdateCostumer(existingCostumer);
            return CostumerMapToResponse(updatedCostumer);
        }

        public async Task<CostumerResponseDTO> DeleteCostumerAsync(Guid id)
        {
            var existingCostumer = await _costumerRepository.GetCostumerByID(id);
            if (existingCostumer == null)
            {
                throw new Exception("Costumer not found");
            }
            var deletedCostumer = await _costumerRepository.DeleteCostumer(existingCostumer);
            return CostumerMapToResponse(deletedCostumer);
        }

        private CostumerResponseDTO CostumerMapToResponse(Costumer createdCostumer)
        {
            return new CostumerResponseDTO
            {
                Id = createdCostumer.Id,
                Name = createdCostumer.Name,
                Email = createdCostumer.Email,
                Phone = createdCostumer.Phone,
                Vehicles = createdCostumer.Vehicles.Select(v => new VehicleDTO.VehicleResponseDTO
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
