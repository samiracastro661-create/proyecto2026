//Desarrolla un programa que pida al usuario ingresar números enteros positivos. El programa debe sumar
//todos los dígitos de cada número ingresado y mostrar el resultado. La ejecución terminará cuando se ingrese
//el número 0.
namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;

            Console.WriteLine("Ingrese un numero: ");
            numero = int.Parse(Console.ReadLine());

            while (numero != 0)
            {
                if (numero > 0)
                {
                    int suma = 0;

                    while (numero > 0)
                    {
                        suma = suma + (numero % 10);
                        numero = numero / 10;
                    }

                    Console.WriteLine("La suma de los digitos es: " + suma);
                }
                else
                {
                    Console.WriteLine("Numero invalido");
                }

                Console.WriteLine("Ingrese un numero: ");
                numero = int.Parse(Console.ReadLine());
            }
        }
    }
}
