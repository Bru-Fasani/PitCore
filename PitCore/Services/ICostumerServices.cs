using static PitCore.DTOs.CostumerDTO;

namespace PitCore.Services
{
    public interface ICostumerServices
    {
        public Task <CostumerResponseDTO> GetCostumerByIdAsync(Guid id);
        public Task<CostumerResponseDTO> CreateCostAsync(CostumerCreateDTO costumerCreateDTO);
        public Task<CostumerResponseDTO> UpdateCostumerAsync(Guid id, CostumerCreateDTO costumerCreateDTO);
        public Task<CostumerResponseDTO> DeleteCostumerAsync(Guid id);

    }
}
