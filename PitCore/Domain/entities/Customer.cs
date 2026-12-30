using System.ComponentModel.DataAnnotations;

namespace PitCore.Domain.entities
{
    public class Customer
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        public List<Vehicle> Vehicles { get; set; } = [];


        public Customer(
            string name, 
            string email, 
             string phone)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty", nameof(email));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone cannot be empty", nameof(phone));

            Name = name;
            Email = email;
            Phone = phone;
        }

    }
}
