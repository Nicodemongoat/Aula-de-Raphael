using ConsoleApp7;

public class Program
{
     static void Main()
    {
        Sensorkelvin sensorkelvin = new Sensorkelvin(459);

        kelvinAdapter kelvinadapter = new kelvinAdapter(sensorkelvin);

        ISensorTemperatura sensor1 = kelvinadapter;
        Console.WriteLine($"Sensor 1: {sensor1.obtercelsius()}");
    }
}