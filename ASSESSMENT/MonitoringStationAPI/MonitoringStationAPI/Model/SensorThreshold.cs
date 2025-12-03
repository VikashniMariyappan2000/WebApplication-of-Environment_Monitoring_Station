namespace MonitoringStationAPI.Model
{
    public class SensorThreshold{

        public double temperatureLowerBound = -9;
        public readonly double temperatureUpperBound = 30;
        public readonly double rainfallLowerBound = 0;
        public readonly double rainfallUpperBound = 32;
        public readonly double humidityLowerBound = 0;
        public readonly double humidityUpperBound = 100;
        public readonly double airpollutionLowerBound = 1;
        public readonly double airpollutionUpperBound = 9;
        public readonly double co2emissionLowerBound = 1;
        public readonly double co2emissionUpperBound = 100;
    }
}
