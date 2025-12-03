using SensorProject.Services;
namespace SensorProject.Models;

public class Humidity{
    public static string name = "Humidity";
    public static int numberOfSensors = 1;
    public static int humidityLowerBound = 0;
    public static int humidityUpperBound = 100;
    public static double[] getHumidityData() => DataGenerate.GenerateRandomData(name,numberOfSensors,humidityLowerBound, humidityUpperBound);

}   