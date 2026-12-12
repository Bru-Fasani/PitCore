using PitCore.Domain.enums;
using System.ComponentModel.DataAnnotations;

namespace PitCore.DTOs
{
    public class VehicleDTO
    {
        public class VehicleCreateDTO
        {
            [Required]
            public string Name { get; set; } = string.Empty;

            [Required]
            public string Model { get; set; } = string.Empty;

            [Required]
            public string Brand { get; set; } = string.Empty;

            [Required]
            public string Color { get; set; } = string.Empty;

            [Required]
            public string Plate { get; set; } = string.Empty;

            [Required]  
            public int Year { get; set; }

            [Required]
            public int Engine { get; set; }

            public string? Description { get; set; }
         
        }

        public class VehicleResponseDTO
        {
            public Guid Id { get; set; }
            public string? Name { get; set; }
            public string? Model { get; set; }
            public string? Brand { get; set; }
            public string? Color { get; set; }
            public string? Plate { get; set; }
            public int Year { get; set; }
            public int Engine { get; set; }
            public string? Description { get; set; }
            public Guid CostumerId { get; private set; }
            public int VehicleSpecificationId { get; set; }
            public VehicleConfigurationType ConfigurationType { get; set; } 
        }
    }
}
