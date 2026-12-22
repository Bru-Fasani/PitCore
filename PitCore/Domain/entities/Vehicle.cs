using PitCore.Domain.enums;
using System.ComponentModel.DataAnnotations;

namespace PitCore.Domain.entities
{
    public class Vehicle
    {
        [Key]
        public Guid Id { get; set; }

        private readonly List<VehicleSpecification> _specifications = [];

        [Required]
        public string Brand { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Model { get; set; } = string.Empty;

        [Required]
        public string Color { get; set; } = string.Empty;

        [Required]
        public string Plate { get; set; } = string.Empty;

        [Required]  
        public int Year { get; set; }

        [Required]
        public int Engine { get; set; }

        public Guid CostumerId { get; private set; }
        public Costumer Costumer { get; set; } = null!;
        public VehicleConfigurationType ConfigurationType { get; set; }

        public IReadOnlyCollection<VehicleSpecification> Specifications 
            => _specifications.AsReadOnly();

        private Vehicle() { }

        public Vehicle(
            string brand,
            string model, 
            string color,
            string plate,
            int year,
            int engine,
            Guid costumer)
        {
            if(costumer == Guid.Empty)
                throw new ArgumentException("Costumer Cannot be empty", nameof(costumer));

            if(string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Brand cannot be empty" , nameof(brand));

            if(string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Model cannot be empty" , nameof(model));

            var maximumYear = DateTime.Now.Year + 1;

            if(year < 1900 || year > maximumYear)
                throw new ArgumentOutOfRangeException("Year must be between 1900 and " + maximumYear, nameof(year));

            if(engine <= 0)
                throw new ArgumentOutOfRangeException("Engine must be greater than 0", nameof(engine));

            Id = Guid.NewGuid();
            Brand = brand;
            Model = model;
            Color = color;
            Plate = plate;
            Year = year;
            Engine = engine;
            CostumerId = costumer;
        }

        public VehicleSpecification AddOriginalSpecification(
        string name,
        string? description = null)
        {
            if (_specifications.Any(s =>
                s.ConfigurationType ==
                VehicleConfigurationType.Original))
            {
                throw new InvalidOperationException(
                    "A configuração original já foi registrada.");
            }

            var specification = new VehicleSpecification(
                Id,
                name,
                VehicleConfigurationType.Original,
                isCurrent: _specifications.Count == 0);

            _specifications.Add(specification);

            return specification;
        }

        public VehicleSpecification AddModification(
            string name,
            string? description = null)
        {
            if (!_specifications.Any(s =>
                s.ConfigurationType ==
                VehicleConfigurationType.Original))
            {
                throw new InvalidOperationException(
                    "Registre a configuração original primeiro.");
            }

            var specification = new VehicleSpecification(
                Id,
                name,
                VehicleConfigurationType.Custom,
                isCurrent: false);

            _specifications.Add(specification);

            return specification;
        }

        public void SetCurrentSpecification(Guid specificationId)
        {
            var selected = _specifications.SingleOrDefault(
                s => s.Id == specificationId);

            if (selected is null)
                throw new InvalidOperationException(
                    "Configuração não encontrada para este veículo.");

            foreach (var specification in _specifications)
            {
                specification.SetAsCurrent(
                    specification.Id == specificationId);
            }
        }

    }
}
