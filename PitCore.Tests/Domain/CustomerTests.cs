using PitCore.Domain.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PitCore.Tests.Domain
{
    public class CustomerTests
    {
        [Fact]
        public void Custumer_Should_Throw_Exception_When_Email_Is_Empty()
        {
            // Arrange
            var name = "John Doe";
            var email = "";
            var phone = "1234567890";

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(
                () => new Customer(name, email, phone));

            Assert.Equal("Email cannot be empty (Parameter 'email')",
                exception.Message);
        }

    }
}
