//calculo de IVA: escribe un programa que solicite el precio neto de un producto y calcule el monto del IVA (21%) y el precio total final. 
namespace ejercicio10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio_producto;
            double montoIVA;
            double precio_final;
            Console.WriteLine("ingrese el precio de un producto: ");
            precio_producto = double.Parse(Console.ReadLine());
            montoIVA = precio_producto * 0.21;
            precio_final = precio_producto + montoIVA;
            Console.WriteLine($"el monto del iva es: {montoIVA} ");
            Console.WriteLine($"el precio final del producto es: {precio_final} ");
        }
    }
}
