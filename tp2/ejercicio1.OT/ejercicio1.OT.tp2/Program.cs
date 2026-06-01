//Ingrese un número y determine si es positivo o negativo usando una estructura condicional if/else y
//también resuelva el mismo problema utilizando un operador ternario.
namespace ejercicio1.OT.tp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            Console.WriteLine("Ingrese un numero:");
            numero=int.Parse(Console.ReadLine());
            string resultado = (numero > 0) ? "positivo" : (numero < 0) ? "negativo" : "cero";
            Console.WriteLine($"el numero ingresado es: {resultado} ");
        }
    }
}
