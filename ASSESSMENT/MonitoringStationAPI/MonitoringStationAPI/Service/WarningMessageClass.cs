using MonitoringStationAPI.Model;

namespace MonitoringStationAPI.Service;

    public class WarningMessageClass{

        public void threshold(double[] readings, string sensorName)
        {

            SensorThreshold sensorThreshold = new SensorThreshold();

            if (sensorName == "Temperature")
            {
                foreach (double val in readings)
                {
                    if ((sensorThreshold.temperatureLowerBound > val || val > sensorThreshold.temperatureUpperBound))
                    {
                        Console.WriteLine($"Warning! Temperature value: {val} execeeds the thershold ");
                    }

                }
            }

            if (sensorName == "Rainfall")
            {
                foreach (double val in readings)
                {
                    if ((sensorThreshold.rainfallLowerBound > val || val > sensorThreshold.rainfallUpperBound))
                    {
                        Console.WriteLine($"Warning! Rainfall value: {val} execeeds the thershold ");
                    }

                }
            }
            if (sensorName == "Humidity")
            {
                foreach (double val in readings)
                {
                    if ((sensorThreshold.humidityLowerBound > val || val > sensorThreshold.humidityUpperBound))
                    {
                        Console.WriteLine($"Warning! Humidity value: {val} execeeds the thershold ");
                    }

                }
            }
            if (sensorName == "AirPollution")
            {
                foreach (double val in readings)
                {
                    if ((sensorThreshold.airpollutionLowerBound > val || val > sensorThreshold.airpollutionUpperBound))
                    {
                        Console.WriteLine($"Warning! AirPollution value: {val} execeeds the thershold ");
                    }

                }
            }
            if (sensorName == "CO2Emissions")
            {
                foreach (double val in readings)
                {
                    if ((sensorThreshold.co2emissionLowerBound > val || val > sensorThreshold.co2emissionUpperBound))
                    {
                        Console.WriteLine($"Warning! CO2Emissions value: {val} execeeds the thershold ");
                    }

                }
            }

        }

    }

