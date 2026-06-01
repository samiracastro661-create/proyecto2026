//Crea un programa que solicite al usuario dos números (inicio y fin) y muestre todos los números primos
//dentro de ese rango. Validar que el número de inicio sea menor al de fin.
namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int inicio, fin;

            Console.Write("Ingresá el número de inicio: ");
            inicio = int.Parse(Console.ReadLine());

            Console.Write("Ingresá el número final: ");
            fin = int.Parse(Console.ReadLine());

            // Validación
            if (inicio >= fin)
            {
                Console.WriteLine("Error: el inicio debe ser menor que el fin");
            }
            else
            {
                int i = inicio;

                while (i <= fin)
                {
                    int j = 2;
                    bool esPrimo = true;

                    while (j < i)
                    {
                        if (i % j == 0)
                        {
                            esPrimo = false;
                        }
                        j++;
                    }

                    if (esPrimo && i > 1)
                    {
                        Console.WriteLine(i);
                    }

                    i++;
                }
           
            }         
        }
    }
}
