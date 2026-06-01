//El programa debe permitir ingresar números enteros hasta que el usuario ingrese 0.
//Al finalizar, mostrar la cantidad de números positivos ingresados.
//Utilizar una estructura while.
namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            int positivos = 0;

            Console.Write("Ingrese un numero: ");
            numero = int.Parse(Console.ReadLine());

            while (numero != 0)
            {
                if (numero > 0)
                {
                    positivos++;
                }

                Console.Write("Ingrese un numero: ");
                numero = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Cantidad de positivos: " + positivos);
        }
    }
}

