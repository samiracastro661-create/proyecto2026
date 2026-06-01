//El programa genera un número aleatorio entre 1 y 50. El usuario debe adivinarlo, pero ahora:
//• El programa da pistas ("frío", "tibio" o "caliente") según cuán cerca esté el intento del número secreto.
//• Limita a 5 intentos máximo. Muestra si perdió al acabarse los intentos.
namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random numeroaleatorio = new Random();
            int numerosecreto = numeroaleatorio.Next(1, 51);
            int numusuario = 0;
            for (int i = 0; i <= 4; i++)
            {
                Console.WriteLine("ingrese un numero para adivinar el secreto: ");
                numusuario = int.Parse(Console.ReadLine());
                 if (numusuario == numerosecreto)
                {
                    Console.WriteLine("¡¡adivinaste el numero secreto!!");
                    break;
                }
                
                else if (numusuario < numerosecreto)
                {
                    if (numerosecreto-numusuario<=2)
                    Console.WriteLine("caliente, estas muy cerca ");
                    else if (numerosecreto-numusuario<=4)
                    Console.WriteLine("tibio estas cerca  ");
                    else
                        Console.WriteLine("frio, estas lejos  ");
                }
                else 
                {
                    if (numusuario - numerosecreto<=2)
                        Console.WriteLine("caliente, estas muy cerca");
                    else if (numusuario-numerosecreto<=4)
                    Console.WriteLine(" tibio estas cerca");
                    else
                        Console.WriteLine(" frio estas lejos");
                }
                
            }
            if (numusuario!=numerosecreto)
            Console.WriteLine($"se acabaron los intentos. El numero era: {numerosecreto} ");
        }
    }
}
