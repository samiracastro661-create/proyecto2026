//promedio extendido: escribe un programa que solicite al usuario ingresar cinco notas de examenes y calcule el promedio final del estudiante.
namespace ejercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float nota1, nota2, nota3, nota4, nota5;
            float promedio; 
            Console.WriteLine("ingrese la primer nota: ");
            nota1 = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la segunda nota: ");
            nota2 = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la tercer nota: ");
            nota3 = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la cuarta nota: ");
            nota4 = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese la quinta nota: ");
            nota5 = float.Parse(Console.ReadLine());
            promedio = (nota1 + nota2 + nota3 + nota4 + nota5) / 5;
            Console.WriteLine($"el promedio final es: {promedio} ");
        }
    }
}
