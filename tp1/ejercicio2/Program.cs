//volumen de una caja: escribe un programa que solicite el largo, el ancho, y el alto de una caja rectangular para calcular su volumen (V=largo*ancho*alto)
namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float largo_caja;
            float ancho_caja;
            float alto_caja;
            float volumen_caja;
            Console.WriteLine("ingrese el largo de la caja: ");
            largo_caja = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el ancho de la caja: ");
            ancho_caja = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el alto de la caja: ");
            alto_caja = float.Parse(Console.ReadLine());
            volumen_caja = (largo_caja * ancho_caja * alto_caja);
            Console.WriteLine($"el volumen de la caja es: {volumen_caja}");
        }
    }
}
