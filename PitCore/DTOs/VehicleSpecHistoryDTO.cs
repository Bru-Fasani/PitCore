namespace PitCore.DTOs
{
    public class VehicleSpecHistoryDTO
    {
        public class VehicleSpecHistoryCreateDTO
        {
            public Guid VehicleSpecificationId { get; set; }
            public int Version { get; set; }
            public string Snapshot { get; set; } = string.Empty;
            public string? ChangeDescription { get; set; }
        }

        public class VehicleSpecHistoryResponseDTO
        {
            public Guid Id { get; set; }
            public Guid VehicleSpecificationId { get; set; }
            public int Version { get; set; }
            public string Snapshot { get; set; } = string.Empty;
            public string? ChangeDescription { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}
