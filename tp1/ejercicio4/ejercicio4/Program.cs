//descuento en tienda: escribe un programa que solicite el precio de un articulo y calcule el precio final tras aplicar un descuento del 15%.
using System;

namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float precio_articulo;
            float precio_descuento;
            float precio_final;
            Console.WriteLine("ingrese el precio de algun articulo: ");
            precio_articulo = float.Parse(Console.ReadLine());
            precio_descuento= precio_articulo* 0.15f;
            precio_final = precio_articulo - precio_descuento;
            Console.WriteLine($"el precio del articulo con descuento es: {precio_final} ");

        }
    }
}

