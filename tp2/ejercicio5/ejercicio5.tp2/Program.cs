//5 - Una plataforma de venta de pasajes (terrestres) desea realizar una aplicación web que permita realizar la venta de los mismos, para ello el dueño propone las siguientes reglas tratando de promover las ventas.
//• Si la cantidad de Pasajes es mayor a 3 y el importe total de la compra es mayor a 250.000,00 pesos, se aplicará un descuento del 11% sobre el total de la compra.
//• Si la cantidad de pasajes es mayor a 3 y el importe total de la compra es mayor a 500.000,00 pesos, se aplicará un descuento del 15% sobre el total de la compra.
//El programa debe solicitar que se ingrese:
//• cantidad de pasajes
//• importe pasaje (precio unitario)
namespace ejercicio5.tp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidad;
            double precio, total, descuento = 0, total_final;

            Console.WriteLine("Ingrese la cantidad de pasajes: ");
            cantidad = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el precio del pasaje: ");
            precio = float.Parse(Console.ReadLine());

            total = cantidad * precio;

            if (cantidad > 3 && total > 500000)
            {
                descuento = total * 0.15;
            }
            else if (cantidad > 3 && total > 250000)
            {
                descuento = total * 0.11;
            }

            total_final = total - descuento;

            Console.WriteLine($"Total sin descuento: $ { total}");
            Console.WriteLine($"Descuento aplicado: $ { descuento}");
            Console.WriteLine($"Total a pagar: $ { total_final}");
        }
    }
}
