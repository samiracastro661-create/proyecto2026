//En un supermercado por la baja de ventas quieren implementar una serie de descuentos a partir del
//monto de la compra. Para ello se tiene que modificar el programa de facturación. entonces su tarea va
//a ser crear un programa que recibirá una lista de precios (un array de precios) deberá sumar el total de
//compra, y dependiendo del monto de esta realizará el descuento. la regla para el descuento es:
//● Si el monto de la compra supera los $250.000 el descuento será del 10% del valor de la compra.
//● Si el monto de la compra supera los $400.000 el descuento será del 15% del valor de la compra.
//● Si el monto de la compra supera los $600.000 el descuento será del 20% del valor de la compra.
namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double [] precios = new double[5];
            double total=0;
            double descuento=0;
            double totalfinal = 0;
            for (int i = 0; i <precios.Length; i++)
            {
                Console.WriteLine("ingrese el precio del producto");
                precios[i] = double.Parse(Console.ReadLine());
                total = total + precios[i];
                if (total > 600000)
                {
                    descuento = total * 0.20;
                }
               else  if (total > 400000)
                {
                    descuento = total * 0.15;
                }
                else if (total > 250000)
                {
                    descuento = total * 0.10;
                }
                else
                {
                    descuento = 0;
                }
                totalfinal = total - descuento;
            }
            Console.WriteLine($"el total de la compra es de: {total}");
            Console.WriteLine($"el descuento de la compra es de: {descuento}");
            Console.WriteLine($"el total final a pagar es de: {totalfinal}");
        }
    }
}
