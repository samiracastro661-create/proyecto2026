//conversion de moneda inversa: escribe un programa que solicite una cantidad en pesos argentinos y el tipo de cambio actual para convertirlo a dolares.  
namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float pesos;
            float valor_dolar;
            float resultado_conversion;
            Console.WriteLine("ingrese la cantidad de pesos argentinos que desea convertir: ");
            pesos = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el valor actual del dolar oficial:  ");
            valor_dolar = float.Parse(Console.ReadLine());
            resultado_conversion = pesos / valor_dolar;
            Console.WriteLine($"la cantidad en dolares es:  { resultado_conversion}");
        }
    }
}
