using SensorProject.Services;
namespace SensorProject.Models;

public class Temperature{
    public static string name = "Temperature";
    public static int numberOfSensors = 3;
    public static int temperatureLowerBound = -20;
    public static int temperatureUpperBound = 39;
    public static double[] getTemperatureData() => DataGenerate.GenerateRandomData(name,numberOfSensors,temperatureLowerBound, temperatureUpperBound);
}   