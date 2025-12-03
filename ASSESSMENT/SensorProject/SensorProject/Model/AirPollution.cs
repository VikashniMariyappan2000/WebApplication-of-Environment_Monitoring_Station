using SensorProject.Services;
namespace SensorProject.Models;

public class AirPollution{
    public static string name = "AirPollution";
    public static int numberOfSensors = 1;
    public static int airPollutionLowerBound = 1;
    public static int airPollutionUpperBound = 10;
    public static double[] getAirPollutionData() => DataGenerate.GenerateRandomData(name,numberOfSensors,airPollutionUpperBound, airPollutionUpperBound);
}   