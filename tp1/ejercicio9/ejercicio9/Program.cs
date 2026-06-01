// porcentaje de asistencia: escribe un programa que solicite la cantidad total de dias de clase y la cantidad de asistencias de un alumno para calcular su porcentaje de presencialidad. 
namespace ejercicio9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float cantidad_dias;
            float cantidad_asistencia;
            float porcentaje_presencialidad;
            Console.WriteLine("ingrese la cantidad total de dias de clases: ");
            cantidad_dias = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la cantidad de asistencias: ");
            cantidad_asistencia = float.Parse(Console.ReadLine());
            porcentaje_presencialidad = (cantidad_asistencia * 100) / cantidad_dias;
            Console.WriteLine($"el porcentaje de presencialidad del alumno es de: {porcentaje_presencialidad} %");
        }
    }
}
