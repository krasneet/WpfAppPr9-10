using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfAppPr9_10.DataModel;

namespace WpfAppPr9_10.Classes
{
    public class ComplexWeatherInfo
    {
        private string _time;
        public string Time
        {
            get { return _time; }
            set
            {
                _time = value ?? throw new ArgumentNullException(nameof(value));
            }
        }

        private Type_of_weather _weather;
        public Type_of_weather Weather
        {
            get { return _weather; }
            set { _weather = value ?? throw new ArgumentNullException(nameof(value));
            }
        }

        public double Temperature { get; set; }
        public double Humidity { get; set; }

        public ComplexWeatherInfo() { }

        public ComplexWeatherInfo(string time, Type_of_weather weather, double temperature, double humidity) 
        { 
            Time = time;
            Weather = weather;
            Temperature = temperature;
            Humidity = humidity;
        }
    }
}
