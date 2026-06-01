//7. Escribe un programa para calcular la suma de los primeros N números naturales, donde N es unnúmero entero ingresado por el usuario.
//El programa deberá solicitar al usuario ingresar el valor de N y luego calcular la suma de los números desde 1 hasta N, ambos inclusive.
namespace ejercicio7.tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int suma = 0, numero, i;
                Console.WriteLine("ingrese un numero: ");
                numero=int.Parse (Console.ReadLine());
             for (i = 1; i <= numero; i++)
            {
                suma = suma + i;
            }
            Console.WriteLine($"la suma de los numeros desde 1 hasta {numero} es igual a: {suma}");
        }
    }
}
