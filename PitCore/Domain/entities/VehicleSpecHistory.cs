namespace PitCore.Domain.entities
{
    public class VehicleSpecHistory
    {
        public Guid Id { get; private set; }

        public Guid VehicleSpecificationId { get; private set; }

        public int Version { get; private set; }

        public string Snapshot { get; private set; }

        public string? ChangeDescription { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public VehicleSpecHistory(
            Guid vehicleSpecificationId,
            int version,
            string snapshot,
            string? changeDescription)
        {
            Id = Guid.NewGuid();
            VehicleSpecificationId = vehicleSpecificationId;
            Version = version;
            Snapshot = snapshot;
            ChangeDescription = changeDescription;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
