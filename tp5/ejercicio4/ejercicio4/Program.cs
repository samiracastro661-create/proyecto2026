//Realice un programa que recorra los números del 1 al 100. Debe mostrar por pantalla solo aquellos
//números que sean pares y al mismo tiempo sean múltiplos de 7.
namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int num = 1; num <= 100; num ++)
            {
                if (num % 2 == 0 && num % 7 == 0)
                {
                    Console.WriteLine($"{num}");
                }
            }
        }
    }
}
