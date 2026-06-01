//1 - Ingrese un número y determine si es positivo o negativo usando una estructura condicional if/else y también resuelva el mismo problema utilizando un operador ternario.
namespace ejercicio1.tp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            Console.WriteLine ("ingrese un numero: ");
            numero = int.Parse(Console.ReadLine());
            if(numero > 0)
            {
                Console.WriteLine("el numero ingresado es positivo ");
            }
            else if (numero < 0)
            {
                Console.WriteLine("el numero ingresado es negativo ");
            }
            else
            {
                Console.WriteLine (
                    "el numero ingresado es cero ");
            }
        }
    }
}
