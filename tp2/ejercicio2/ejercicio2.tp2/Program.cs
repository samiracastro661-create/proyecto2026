//realizar un programa que permita introducir un valor (x) y determinar si el mismo es PAR o IMPAR.
namespace ejercicio2.tp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            Console.WriteLine("ingrese un numero");
            numero = int.Parse(Console.ReadLine());
            if (numero % 2==0)
            {
                Console.WriteLine("el numero ingresado es PAR");
            }
            else
            {
                Console.WriteLine("el numero ingresado es IMPAR");
            }
        }
    }
}
