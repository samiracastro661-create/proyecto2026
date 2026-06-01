//Crear una función EsPalindromo que reciba una cadena y devuelva true si es un palíndromo (se lee igual al
//derecho y al revés, ignorando mayúsculas y espacios).
namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string palabra;
            Console.WriteLine("ingresar una palabra: ");
            palabra= Console.ReadLine();
            if(EsPalindromo (palabra))
            {
                Console.WriteLine("La palabra es Palindromo ");
            }
            else
            {
                Console.WriteLine("La palabra no es Palindromo ");
            }
        }
        public static bool EsPalindromo(string palabra)
        {
            string invertida = "";
            for (int i=palabra.Length-1; i>=0; i--)
            {
                invertida = invertida + palabra[i];
            }
            if (palabra==invertida)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
