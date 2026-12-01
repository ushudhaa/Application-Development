namespace Printer;

class Program
{
    static void Main(string[] args)
    {
        Printer printer = new Printer();

        printer.Print("Hello World");
        printer.Print(100);
        printer.Print("Welcome", 3);
    }
}