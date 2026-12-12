using System.ComponentModel.DataAnnotations;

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
            public string Phone { get; set; } = string.Empty;
        }

        public class CostumerResponseDTO
        {
            public Guid Id { get; set; }
            public string? Name { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
        }
    }
}
