using SensorProject.Services;
namespace SensorProject.Models;

public class Rainfall{
    public static string name = "Rainfall";
    public static int numberOfSensors = 2;
    public static int rainfallLowerBound = 0;
    public static int rainfallUpperBound = 40;

    public static double[] getRainfallData() => DataGenerate.GenerateRandomData(name,numberOfSensors,rainfallLowerBound, rainfallUpperBound);
}   