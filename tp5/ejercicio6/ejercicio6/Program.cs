//Escriba un programa que permita ingresar números hasta que el usuario ingrese 0.
//El programa debe mostrar cuál fue el número mayor ingresado.
namespace ejercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            int mayor = 0;

            Console.Write("Ingrese un numero: ");
            numero = int.Parse(Console.ReadLine());

            while (numero != 0)
            {
                if (numero > mayor)
                {
                    mayor = numero;
                }

                Console.Write("Ingrese un numero: ");
                numero = int.Parse(Console.ReadLine());
            }

            Console.WriteLine($"El numero mayor es:{mayor} " );
        }
    }
    
}
