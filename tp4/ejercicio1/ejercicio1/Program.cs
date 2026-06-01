//Escribe un programa que solicite al usuario ingresar su edad y valide que esté en el rango de 1 a 120 años. Si
//la edad no es válida, el programa continuará pidiéndola hasta que se ingrese un valor correcto.
namespace ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad;
            do
            {
                Console.WriteLine("ingrese su edad (que este en el rango de 1 a 120): ");
                edad = int.Parse(Console.ReadLine());
                if (edad < 1 || edad > 120)
                {
                    Console.WriteLine("la edad ingresa es invalida, intente nuevamente ");
                }
            }
            while (edad < 1 || edad > 120);
             Console.WriteLine($"su edad es valida ud tiene: {edad} años");
        }
    }
}
