using System;
using Xunit;

namespace KJSD.Temperatura.UnitTest.AppxUnit
{
    public class ConvertidorTemperaturaTests
    {
        [Fact]
        public void CelsiusAFahrenheit_ShouldReturnCorrectValue()
        {
            // Arrange
            ConvertidorTemperatura convertidor = new ConvertidorTemperatura();
            double celsius = 0.0;

            // Act
            double result = convertidor.CelsiusAFahrenheit(celsius);

            // Assert
            Assert.Equal(32.0, result, 2);
        }

        [Fact]
        public void FahrenheitACelsius_ShouldReturnCorrectValue()
        {
            // Arrange
            ConvertidorTemperatura convertidor = new ConvertidorTemperatura();
            double fahrenheit = 212.0;

            // Act
            double result = convertidor.FahrenheitACelsius(fahrenheit);

            // Assert
            Assert.Equal(100.0, result, 2);
        }

        [Fact]
        public void CelsiusAKelvin_ShouldReturnCorrectValue()
        {
            // Arrange
            ConvertidorTemperatura convertidor = new ConvertidorTemperatura();
            double celsius = -273.15;

            // Act
            double result = convertidor.CelsiusAKelvin(celsius);

            // Assert
            Assert.Equal(0.0, result, 2);
        }

        [Fact]
        public void KelvinAMenorQueCero_ShouldThrowException()
        {
            // Arrange
            ConvertidorTemperatura convertidor = new ConvertidorTemperatura();
            double celsius = -300.0; // temperatura imposible

            // Act & Assert
            Assert.Throws<ArgumentException>(() => convertidor.CelsiusAKelvin(celsius));
        }
    }
}
