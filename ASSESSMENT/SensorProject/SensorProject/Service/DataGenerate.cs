namespace SensorProject.Services;

public class DataGenerate{

    private static readonly Random _random = new Random();
    public static double[] GenerateRandomData(string name, int numberOfSensors,  int lowerBound, int upperBound){
        double[] data = new double[numberOfSensors];

        for(int i=0;i<numberOfSensors;i++){
            data[i] = _random.Next(lowerBound, upperBound);
        }
         return data;
    }
}