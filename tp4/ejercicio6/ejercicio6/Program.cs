//Crear un según el siguiente diagrama de flujo.
namespace ejercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int suma = 0;
            int numero = 0;
            int limite = 0;
            Console.WriteLine("ingrese un valor limite (positivo)");
            limite = int.Parse(Console.ReadLine());
            while (suma < limite)
            {
                Console.WriteLine("ingrese un numero: ");
                numero=int.Parse (Console.ReadLine());
                suma = suma + numero;

            }
            Console.WriteLine($"se alcanzo el limite. Suma total: {suma}");
        }
    }
}
