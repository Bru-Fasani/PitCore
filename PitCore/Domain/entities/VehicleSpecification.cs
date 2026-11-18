using PitCore.Domain.enums;

namespace PitCore.Domain.entities
{
    public class VehicleSpecification
    {
        public Guid Id { get; private set; }

        public Guid VehicleId { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public VehicleConfigurationType ConfigurationType
        {
            get;
            private set;
        }

        public bool IsCurrent { get; private set; }

        public DateTime RecordedAt { get; private set; }

        // Navegação do EF Core
        public Vehicle Vehicle { get; private set; } = null!;

        private VehicleSpecification()
        {
            // Utilizado pelo EF Core
        }

        internal VehicleSpecification(
            Guid vehicleId,
            string name,
            string? description,
            VehicleConfigurationType configurationType,
            bool isCurrent)
        {
            if (vehicleId == Guid.Empty)
                throw new ArgumentException(
                    "O veículo é obrigatório.",
                    nameof(vehicleId));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "O nome da configuração é obrigatório.",
                    nameof(name));

            if (!Enum.IsDefined(configurationType))
                throw new ArgumentOutOfRangeException(
                    nameof(configurationType));

            Id = Guid.NewGuid();
            VehicleId = vehicleId;
            Name = name.Trim();
            Description = NormalizeDescription(description);
            ConfigurationType = configurationType;
            IsCurrent = isCurrent;
            RecordedAt = DateTime.UtcNow;
        }

        internal void SetAsCurrent(bool isCurrent)
        {
            IsCurrent = isCurrent;
        }

        private static string? NormalizeDescription(string? description)
        {
            return string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();
        }
    }
}
