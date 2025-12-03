using SensorProject.Services;
namespace SensorProject.Models;

public class CO2Emissions{
    public static string name = "CO2Emissions";
    public static int numberOfSensors = 5;
    public static int cO2EmissionsLowerBound = 1;
    public static int cO2EmissionsUpperBound = 100;
    public static double[] getcO2EmissionsData() => DataGenerate.GenerateRandomData(name,numberOfSensors,cO2EmissionsLowerBound, cO2EmissionsUpperBound);
}   