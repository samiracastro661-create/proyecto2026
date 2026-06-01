//1. Crea un programa que permita al usuario elegir mediante un menú numérico (1-4) qué conversión desea realizar:
//a.Centímetros a Pulgadas.
//b.Kilómetros a Millas.
//c. Kilogramos a Libras.
//d. Celsius a Fahrenheit.
//Utiliza un switch para procesar la opción y mostrar un mensaje de error si la opción no es válida.

namespace ejercicio1.tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            double valor, resultado;
            Console.WriteLine("MENU DE CONVERSIONES: ");
            Console.WriteLine("1-Centimetros a pulgadas. ");
            Console.WriteLine("2-Kilometros a millas. ");
            Console.WriteLine("3-Kilogramos a libras. ");
            Console.WriteLine("4-Celsius a fahrenheit. ");
            Console.WriteLine("Elegi una opcion de (1-4): ");
            opcion = int.Parse(Console.ReadLine());
            Console.WriteLine("ingresa el valor que desea convertir: ");
            valor=double.Parse(Console.ReadLine());
            
            switch (opcion)
            {
                case 1:
                    resultado = valor / 2.54;
                    Console.WriteLine($"resultado: {resultado} pulgadas ");
                    break;
                case 2:
                    resultado = valor *0.621371;
                    Console.WriteLine($"resultado: {resultado} millas ");
                    break;
                case 3:
                    resultado = valor *2.2046;
                    Console.WriteLine($"resultado: {resultado} libras ");
                    break;
                case 4:
                    resultado = valor *(1.8)+32;
                    Console.WriteLine($"resultado: {resultado} fahrenheit ");
                    break;
                default:
                    Console.WriteLine("opcion no valida ");
                    break;
            }
        }
    }
}
