//3 - Un comercio que vende bolsas de alimentos para mascotas trabaja y comercializa únicamente con tres grandes marcas de alimentos para perros lo que le permite trabajar con descuentos muy interesantes para sus clientes. Las marcas con las que trabaja son:
//Catálogo de Alimentos

//Código    Descripción            Precio Unitario     Cantidad =>5 y cantidad <= 10          Cantidad =>11
//1         Dogui x 21 kg            $38.000,00                $ 36.000,00                     $ 34.000,00
//2         Tiernitos x 21kg         $31.000,00                $ 29.000,00                     $ 27.000,00
//3         Dogpro x 21 kg           $46.000,00                $ 44.000,00                     $ 42.000,00

//Realice un programa que permita ingresar el código del producto y la cantidad de bolsas a comprar y que solo determine el importe total a pagar.
using System.ComponentModel.Design;

namespace ejercico3.tp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int codigo_producto, cantidad;
            float total, precio = 0;
            Console.WriteLine("ingresar el codigo del producto: ");
            codigo_producto=int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad de bolsas que desea comprar: ");
            cantidad = int.Parse(Console.ReadLine());
            if (codigo_producto == 1)
            {
                if (cantidad >= 5 && cantidad <= 10)
                {
                    precio = 36000;
                }
                else if (cantidad >= 11)
                {
                    precio = 34000;
                }
                else
                {
                    precio = 38000;
                }
            }
            else if (codigo_producto == 2)
            {
                if (cantidad >= 5 && cantidad <= 10)
                {
                    precio = 29000;
                }
                else if (cantidad >= 11)
                {
                    precio = 27000;
                }
                else
                {
                    precio = 31000;
                }
            }
            else if (codigo_producto == 3)
            {
                if (cantidad >= 5 && cantidad <= 10)
                {
                    precio = 44000;
                }
                else if (cantidad >= 11)
                {
                    precio = 42000;
                }
                else
                {
                    precio = 46000;
                }
            }
            else
            {
                Console.WriteLine("El codigo ingresado es invalido. Vuelva a ingresar uno: ");
                return;
            }
            total = precio * cantidad;
            Console.WriteLine($"el total que ud debe pagar es: $  { total}");
        }

    }
}
