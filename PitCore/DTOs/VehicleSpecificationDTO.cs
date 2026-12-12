using PitCore.Domain.enums;
using System.ComponentModel.DataAnnotations;

namespace PitCore.DTOs
{
    public class VehicleSpecificationDTO
    {
        public class VehicleSpecificationCreateDTO
        {
            public Guid VehicleId { get; set; }

            [Required]
            public string Name { get; set; } = string.Empty;

            [Required]
            public VehicleConfigurationType ConfigurationType { get; set; }

            [Required]
            public bool IsCurrent { get; set; }

            public DateTime RecordedAt { get; set; }
        }

        public class VehicleSpecificationResponseDTO
        {
            public Guid Id { get; set; }
            public Guid VehicleId { get; set; }
            public string Name { get; set; } = string.Empty;
            public VehicleConfigurationType ConfigurationType { get; set; }
            public bool IsCurrent { get; set; }
            public DateTime RecordedAt { get; set; }
        }

    }
}
