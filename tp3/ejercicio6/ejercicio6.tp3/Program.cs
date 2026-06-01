//6. Crea un programa que solicite al usuario ingresar 12 números enteros.
//Al finalizar el ingreso, elprograma debe informar cuántos de los números ingresados eran pares y cuántos eran impares.
namespace ejercicio6.tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i, npares=0, nimpares=0, nenteros;
            for (i = 0; i < 12; i++)
            {
                Console.WriteLine("ingrese un numero entero: ");
                nenteros=int.Parse (Console.ReadLine());
                if (nenteros % 2 == 0)
                {
                    npares++;
                }
                else
                {
                    nimpares++;
                }
            }
            Console.WriteLine($"la cantidad de numeros pares es de: {npares} ");
            Console.WriteLine($"la cantidad de numeros impares es de: {nimpares} ");
        }
    }
}
