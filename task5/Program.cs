namespace task5;

class Program
{
    static void Main(string[] args)
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop = new Laptop("Dell", 120000);
        Smartphone smartphone = new Smartphone("Samsung", 80000);

        store.AddDevice(laptop);
        store.AddDevice(smartphone);

        Console.WriteLine("\nAll Device Details:\n");

        store.ShowAllDeviceDetails();
    }
}