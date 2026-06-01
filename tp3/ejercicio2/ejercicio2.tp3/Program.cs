//2. El programa debe solicitar una letra que represente el tipo de vehículo: M (Motocicleta), A (Auto), C (Camión)u O(Ómnibus).Según la letra ingresada, debe imprimir el costo del peaje correspondiente.
//Asegúrate de manejar tanto mayúsculas como minúsculas.

namespace ejercicio2.tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char tipo;
            Console.WriteLine("ingresa el tipo de vehiculo (M, A, C, O): ");
            tipo = char.Parse(Console.ReadLine().ToUpper());
            switch (tipo)
            {
                case 'M':
                    Console.WriteLine("es una motocicleta y el costo del peaje es de 1000");
                    break;
                case 'A':
                    Console.WriteLine("es un auto y el costo del peaje es de 1500");
                    break;
                case 'C':
                    Console.WriteLine("es un camion y el costo del peaje es de 3000");
                    break;
                case 'O':
                    Console.WriteLine("es un omnibus y el costo del peaje es de 2000");
                    break;

                default:
                    Console.WriteLine("el tipo de vehiculo no es valido ");
                    break;
            }
        }
    }
}
