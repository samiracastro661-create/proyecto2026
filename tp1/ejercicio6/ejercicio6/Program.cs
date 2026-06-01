//calculo de velocidad: escribe un programa que solicite la distancia recorrida (en km) y el tiempo empleado (en horas) para calcular la velocidad promedio (v=d/t).
namespace ejercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float distancia_km;
            float tiempo_horas;
            float velocidad;
            Console.WriteLine(" ingrese la distancia recorrida en kilometros: ");
            distancia_km = float.Parse(Console.ReadLine());
            Console.WriteLine(" ingrese el tiempo empleado en horas:  ");
            tiempo_horas = float.Parse(Console.ReadLine());
            velocidad = distancia_km / tiempo_horas;
            Console.WriteLine($" la velocidad promedio es: {velocidad} km/h ");
        }
    }
}
