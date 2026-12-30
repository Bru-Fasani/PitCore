using PitCore.Domain.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace PitCore.Tests.Domain
{
    public class VehicleTests
    {
        [Fact]
        public void Vehicle_Should_Throw_Exception_When_CostumerId_Is_Empty()
        {
            // Arrange
            var brand = "Toyota";
            var model = "Corolla";
            var color = "Black";
            var plate = "ABC123";
            var year = 2020;
            var engine = 1800;
            var custumerId = Guid.Empty;
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => new Vehicle(brand, model, color, plate, year, engine, custumerId));
            Assert.Equal("Custumer Cannot be empty (Parameter 'custumer')", exception.Message);
        }

        [Fact]
        public void Vehicle_Should_Throw_Exception_When_Brand_Is_Empty()
        {
            // Arrange
            var brand = "";
            var model = "Corolla";
            var color = "Black";
            var plate = "ABC123";
            var year = 2020;
            var engine = 1800;
            var costumerId = Guid.NewGuid();
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => new Vehicle(brand, model, color, plate, year, engine, costumerId));
            Assert.Equal("Brand cannot be empty (Parameter 'brand')", exception.Message);
        }

        [Fact]
        public void Vehicle_Should_Throw_Exception_When_Model_Is_Empty()
        {
            // Arrange
            var brand = "Toyota";
            var model = "";
            var color = "Black";
            var plate = "ABC123";
            var year = 2020;
            var engine = 1800;
            var costumerId = Guid.NewGuid();
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => new Vehicle(brand, model, color, plate, year, engine, costumerId));
            Assert.Equal("Model cannot be empty (Parameter 'model')", exception.Message);
        }

    }
}
