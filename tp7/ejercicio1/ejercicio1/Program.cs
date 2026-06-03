//A usted le pasan una lista de notas finales y le piden que presente un informe o análisis de dichas
//notas.Las notas vienen un array o vector de 20 elementos. debe presentar el siguiente informe,
//cantidad de alumnos que aprobaron, cantidad de alumnos que desaprobaron, nota más alta registrada,
//nota más baja registrada y el promedio de las notas.
//Usted debe realizar un programa que muestre la información que se le solicita, tenga en cuenta que se
//aprueba nota mayor igual a 6 (para facilitar el trabajo parta de un vector ya inicializado con notas o
//cargue las notas con valores aleatorios).
namespace ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] notas = { 7, 6, 8, 3, 8, 2, 10, 5, 8, 4, 1, 7, 9, 10, 3, 5, 8, 3, 9, 4 };
            int suma = 0;
            double promedio = 0;
            int aprobados = 0, desaprobados = 0;
            int mayor = notas[0];
            int menor = notas[0];
            for( int i =0; i < notas.Length; i++)
            {
                suma = suma + notas[i];
                if (notas[i] >= 6)
                {
                    aprobados++;
                }
                else
                {
                    desaprobados++;
                }

                if (notas[i]> mayor)
                {
                    mayor = notas[i];
                }
                else if (notas[i] < menor)
                {
                    menor = notas[i];
                }
            }
            promedio = suma / notas.Length;
            Console.WriteLine($"la cantidad de alumnos aprobados es: {aprobados}");
            Console.WriteLine($"la cantidad de alumnos desaprobados es: {desaprobados}");
            Console.WriteLine($"la nota mas alta registrada es: {mayor}");
            Console.WriteLine($"la nota mas baja registrada es: {menor}");
            Console.WriteLine($"el promedio del alumno es: {promedio}");
        }
    }
}
