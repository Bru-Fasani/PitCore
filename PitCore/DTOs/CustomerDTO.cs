using System.ComponentModel.DataAnnotations;
using static PitCore.DTOs.VehicleDTO;

namespace PitCore.DTOs
{
    public class CustomerDTO
    {
        public class CustomerCreateDTO
        {
            [Required]
            public string Name { get; set; } = string.Empty;
            [Required]
            public string Email { get; set; } = string.Empty;
            [Required]
            public string Phone { get; set; } = string.Empty;
        }

        public class CustomerResponseDTO
        {
            public Guid Id { get; set; }
            public string? Name { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public List<VehicleResponseDTO> Vehicles { get; set; } = new();
        }
    }
}
