//Genera una funcione que calcule el IVA de un producto. La función reside dos parámetros uno el
//precio del producto y el segundo parámetro el tipo de IVA (21% General, 10.5% reducida, 27%
//aumentada). La función deberá retornar el precio + IVA.
namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio;
            int tipoIVA;
            Console.WriteLine("ingrese el precio del producto");
            precio=double.Parse (Console.ReadLine());
            Console.WriteLine("ingrese el tipo de IVA:");
            Console.WriteLine("1. 21% general ");
            Console.WriteLine("2. 10.5% reducida ");
            Console.WriteLine("3. 27% aumentada ");
            tipoIVA = int.Parse(Console.ReadLine());
            Console.WriteLine($"precio final: $ {CalcularIVA(precio, tipoIVA)}");
        }

        public static double CalcularIVA (double precio, int tipoIVA)
        {
            if (tipoIVA == 1)
            {
                return precio + (precio * 21 / 100);
            }
            else if (tipoIVA == 2)
                {
                    return precio + (precio * 10.5 / 100);
                }
            else
            {
                return precio + (precio * 27 / 100);
            }
            

        }
    }
}
 