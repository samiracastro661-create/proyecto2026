//5. Escribe un programa en C# que solicite al usuario ingresar 15 caracteres.
//Al terminar el ingreso de caracteres debe mostrar por pantalla la cantidad de vocales (a, e, i, o, u,) ingresadas y la cantidad de caracteres que no sean vocales.
namespace ejercicio5.tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i, vocales = 0, novocales = 0;
            char letra;
            for (i=1; i<=15; i++)
            {
                Console.WriteLine("ingrese un caracter: ");
                letra=char.Parse (Console.ReadLine().ToLower());
                if (letra=='a'|| letra=='e'|| letra=='i'|| letra== 'o'|| letra == 'u')
                {
                    vocales++;
                }
                else
                {
                    novocales++;
                }

            }
            Console.WriteLine($"vocales: {vocales} ");
            Console.WriteLine($"no vocales: {novocales} ");
        }
    }
}
