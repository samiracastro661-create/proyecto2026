//Crea un programa que tenga una función llamada Convertir que reciba dos valores, el primero es el valor a
//convertir y el segundo la unidad a la que quiere convertir. Las opciones deben ser: (1) Kilómetros a millas,
//(2) Celsius a Fahrenheit, (3) Kilogramos a libras.
namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double valor;
            int unidad;
            Console.WriteLine("ingrese el valor que desea convertir: ");
            valor=double.Parse (Console.ReadLine());
            Console.WriteLine("ingrese la unidad a la que quiere convertir: ");
            Console.WriteLine("1. Kilometros a Millas ");
            Console.WriteLine("2. Celsius a Fahrenheit ");
            Console.WriteLine("3. Kilogramos a Libras  ");
            unidad = int.Parse(Console.ReadLine());
            Console.WriteLine($"Resultado: {Convertir(valor, unidad)} ");
        }
        public static double Convertir (double valor, int unidad)
        {
            if (unidad == 1)
            {
                return valor * 0.621;
            }
            else if (unidad == 2)
            {
                return (valor * 9 / 5) + 32;
            }
            else
            {
                return valor * 2.205;
            }
        }
    }
}
