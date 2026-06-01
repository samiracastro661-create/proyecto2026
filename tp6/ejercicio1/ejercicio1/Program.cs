//Crear una función CalcularPotencia que reciba dos números enteros (base y exponente) y devuelva el
//resultado de elevar la base al exponente.
namespace ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            int exponente;
            Console.WriteLine("ingrese la base: ");
            num= int.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el exponente: ");
            exponente = int.Parse(Console.ReadLine());

          //  int res = Calcularpotencia(num,exponente);

            Console.WriteLine($"el resultado es:{Calcularpotencia(num,exponente)} ");

        }

        public static int Calcularpotencia (int num, int exponente)
        {
            int aux = num;
            for (int i = 1; i < exponente; i++)
            {
                num = num * aux;
            }
            return num;

        }
    }
}
