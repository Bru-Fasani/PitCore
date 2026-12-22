using System.ComponentModel.DataAnnotations;
using static PitCore.DTOs.VehicleDTO;

namespace PitCore.DTOs
{
    public class CostumerDTO
    {
        public class CostumerCreateDTO
        {
            [Required]
            public string Name { get; set; } = string.Empty;
            [Required]
            public string Email { get; set; } = string.Empty;
            [Required]
            public int Phone { get; set; }
        }

        public class CostumerResponseDTO
        {
            public Guid Id { get; set; }
            public string? Name { get; set; }
            public string? Email { get; set; }
            public int Phone { get; set; }
            public List<VehicleResponseDTO> Vehicles { get; set; } = new();
        }
    }
}
