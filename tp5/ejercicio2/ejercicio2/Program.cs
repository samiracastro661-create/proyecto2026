//Escriba un programa que solicite al usuario un número N y calcule la suma de todos los números desde 1
//hasta N.
namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N;
            int suma = 0;

            Console.Write("Ingrese un numero: ");
            N = int.Parse(Console.ReadLine());

            for (int i = 1; i <= N; i++)
            {
                suma = suma + i;
            }

            Console.WriteLine($"La suma es: {suma} ");

        }
    }
}
