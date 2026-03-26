// See https://aka.ms/new-console-template for more information
using quaso;
static void Main(string[] args)
{
        Pan pan = new Pan("quaso", 20);
        pan.Comerse(5);
    Console.WriteLine("se han comido"+pan.Cantidad);
}