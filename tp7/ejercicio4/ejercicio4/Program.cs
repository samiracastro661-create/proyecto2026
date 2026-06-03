//Crea un programa que solicite al usuario ingresar una frase. El programa debe:
//• Contar cuántas vocales tiene la frase.
//• Contar cuántos espacios tiene la frase.
//• Mostrar la frase sin espacios (es decir, todo junto).
namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string frase;
            int vocales =0;
            int espacios=0;
            string sinespacios = "";
            Console.WriteLine("ingrese una frase: ");
            frase = Console.ReadLine();
            for (int i = 0;i<frase.Length; i++)
            {
                char letra = frase[i];
                if (letra == ' ')
                {
                    espacios++;
                }
                else
                {
                    sinespacios = sinespacios + letra;
                }
                if (letra=='a'|| letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u' || letra == 'A' || letra == 'E' 
                    || letra == 'I' || letra == 'O' || letra == 'U')
                {
                    vocales++;
                }
            }
            Console.WriteLine($"cantidad de vocales en la frase: {vocales} ");
            Console.WriteLine($"cantidad de espacios en la frase: {espacios} ");
            Console.WriteLine($"frase completa sin espacios: {sinespacios} ");

        }
    }
}
