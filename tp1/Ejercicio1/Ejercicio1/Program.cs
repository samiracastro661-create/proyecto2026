//area de un triangulo: escribe un programa que solicite la base y la altura de un trangulo y calcule su area utulizando la formula A=(base*altura)/2
namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float altura;
            float Base;
            float area;
            Console.WriteLine("ingrese la altura del triangulo: ");
            altura=float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la base del triangulo: ");
            Base=float.Parse (Console.ReadLine());
            area = (Base * altura) / 2;
            Console.WriteLine($"el area del triangulo es: {area}");

        }
    }
}
