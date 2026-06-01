//conversion de tiempo:escribe un programa que solicite una cantidad de horas y calcule su equivalente total en minutos y en segundos.
namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float cantidad_horas;
            float cantidad_minutos;
            float cantidad_segundos;
            Console.WriteLine("ingrese la cantidad de horas: ");
            cantidad_horas = float.Parse(Console.ReadLine ());
            cantidad_minutos = cantidad_horas * 60;
            cantidad_segundos = cantidad_horas * 3600;
            Console.WriteLine( $"la cantidad de horas en minutos es:{cantidad_minutos}  ");
            Console.WriteLine($"la cantidad de horas en segundos es: {cantidad_segundos} ");
        }
    }
}
