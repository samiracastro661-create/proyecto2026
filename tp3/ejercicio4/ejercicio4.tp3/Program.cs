//4. Escribir un programa que calcule el cuadrado de los 9 primeros números naturales e imprima por pantalla el número seguido de su cuadrado.
//Ejemplo: “2 elevado al cuadrado es igual a 4”, y así sucesivamente.
namespace ejercicio4.tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i, cuadrado;
            for (i = 0; i <= 9; i++)
            {
                cuadrado = i * i;
                Console.WriteLine($"{i} elevado al cuadrado es: {cuadrado}");
            }
        }
    }
}
