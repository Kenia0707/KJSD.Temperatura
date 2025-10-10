using Microsoft.VisualStudio.TestTools.UnitTesting;
using KJSD.Temperatura;
using System;

namespace KJSD.Temperatura.Tests
{
    [TestClass()]
    public class ConvertidorTemperaturaTests
    { 
        [TestMethod()]
        public void CelsiusAFahrenheitTest()
        {
            // Arrange
            ConvertidorTemperatura convertidor = new ConvertidorTemperatura();
            double celsius = 0.0;
            double esperado = 32.0;

            // Act
            double resultado = convertidor.CelsiusAFahrenheit(celsius);

            // Assert
            Assert.AreEqual(esperado, resultado, 0.001, "0°C debe ser 32°F");
        }

        [TestMethod()]
        public void FahrenheitACelsiusTest()
        {
            // Arrange
            ConvertidorTemperatura convertidor = new ConvertidorTemperatura();
            double fahrenheit = 212.0;
            double esperado = 100.0;

            // Act
            double resultado = convertidor.FahrenheitACelsius(fahrenheit);

            // Assert
            Assert.AreEqual(esperado, resultado, 0.001, "212°F debe ser 100°C");
        }

        [TestMethod()]
        public void CelsiusAKelvinTest()
        {
            // Arrange
            ConvertidorTemperatura convertidor = new ConvertidorTemperatura();
            double celsius = -273.15;
            double esperado = 0.0;

            // Act
            double resultado = convertidor.CelsiusAKelvin(celsius);

            // Assert
            Assert.AreEqual(esperado, resultado, 0.001, "-273.15°C debe ser 0K");
        }

        [TestMethod()]
        [ExpectedException(typeof(ArgumentException))]
        public void CelsiusAKelvin_MenorQueCeroAbsoluto_DebeLanzarExcepcion()
        {
            // Arrange
            ConvertidorTemperatura convertidor = new ConvertidorTemperatura();
            double celsius = -300.0;

            // Act
            _ = convertidor.CelsiusAKelvin(celsius);

            // Assert → se maneja por el atributo [ExpectedException]
        }
    }
}
