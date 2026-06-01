//Realice un programa que muestre todos los números pares entre 1 y 50.
namespace ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int num = 1; num <= 50; num++)
            {
                if (num % 2 == 0)
                {
                    Console.WriteLine($" {num} ");
                }
            }
      
        }
    }
}
