//perimetro de un circulo: escribe un programa que solicite el radio de un circulo y calcule su perimetro (longitud) usando la formula P=2**r
namespace ejercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double radio;
            double perimetro; 
            Console.WriteLine("ingrese el radio del circulo: ");
            radio = double.Parse(Console.ReadLine());
            perimetro = 2 * Math.PI * radio;
            Console.WriteLine($"el perimetro del circulo es: {perimetro} ");
        }
    }
}
