using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KJSD.Temperatura
{
    public class ConvertidorTemperatura
    {
        public double CelsiusAFahrenheit(double celsius)
        {
            return (celsius * 1.8) + 32.0;
        }

        public double FahrenheitACelsius(double fahrenheit)
        {
            return (fahrenheit - 32.0) * (5.0 / 9.0);
        }

        public double CelsiusAKelvin(double celsius)
        {
            if (celsius < -273.15)
            {
                throw new ArgumentException("La temperatura es inferior al cero absoluto (-273.15 °C).");
            }

            return celsius + 273.15;
        }
    }
}