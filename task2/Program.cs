namespace task2;

class Program
{
    static void Main(string[] args)
    {
        
        Car car = new Car("Toyota", 180, 5);
        Motorcycle motorcycle = new Motorcycle("Yamaha", 120, "Sports");

        Console.WriteLine("Car Information:");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        Console.WriteLine("Motorcycle Information:");
        motorcycle.Start();
        motorcycle.DisplayInfo();
        motorcycle.Stop();
    }
}