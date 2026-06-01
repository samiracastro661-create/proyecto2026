//Escriba un programa que muestre los números del 100 al 0, pero con un decremento de 5 en 5 (100, 95,
//90...). Además, el programa no debe mostrar los números que sean múltiplos de 3.
namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int num = 100; num >= 0; num = num - 5)
            {
                if (num % 3 != 0)
                {
                    Console.WriteLine($"{num}");
                }
            }
        }
    }
}
