//Desarrolla un programa para registrar productos en un inventario. El usuario ingresará:
//a.Nombre del producto
//b. Precio (validar que sea > 0)
//c. Cantidad (validar que sea ≥ 0)
//d. El programa debe mostrar el valor total (precio * cantidad) por producto y acumular el valor total del
//inventario. Finaliza cuando el nombre del producto esté vacío.
namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            double precio;
            int cantidad;
            double totalproducto=0;
            double totalgeneral=0;
            Console.WriteLine("ingresa el nombre del producto: ");
            nombre = Console.ReadLine();
            while (nombre != "")
            {
                Console.WriteLine("ingresa el precio del producto:  ");
                precio = double.Parse(Console.ReadLine());
                while (precio < 0)
                {
                    Console.WriteLine("ERROR: ingresa un precio valido: ");
                    precio = double.Parse(Console.ReadLine());
                }
                Console.WriteLine("ingresa la cantidad de productos: ");
                cantidad = int.Parse(Console.ReadLine());
                while(cantidad <= 0)
                {
                    Console.WriteLine("ERROR: ingresa una cantidad valida: ");
                     cantidad = int.Parse(Console.ReadLine());
                }
                totalproducto = precio * cantidad;
                Console.WriteLine($" el total del producto es: {totalproducto} ");
                totalgeneral = totalgeneral + totalproducto;
                Console.WriteLine("ingresa otro producto o ENTER para terminar. ");
                nombre = Console.ReadLine();
            }
            Console.WriteLine($"total general del inventario es: {totalgeneral} ");
        }
    }
}
