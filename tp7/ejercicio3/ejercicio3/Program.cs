//En una institución educativa se registró la asistencia de un curso durante 15 días.
//Se cuenta con un array de 15 posiciones, donde cada posición contiene la cantidad de alumnos presentes
//en ese día.
//Se solicita desarrollar un programa que permita:
//• Mostrar la cantidad total de alumnos presentes en los 15 días.
//• Calcular el promedio de asistencia.
//• Indicar el día con mayor asistencia.
//• Indicar el día con menor asistencia.
namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] asistencias = new int[15];
            int suma = 0;
            double promedio;
            for (int i = 0; i < asistencias.Length; i++)
            {
                Console.WriteLine("ingrese la cantidad de los alumnos presentes: ");
                asistencias[i] = int.Parse(Console.ReadLine());
                suma = suma + asistencias[i];
            }
            int mayor = asistencias [0], menor = asistencias [0];
            int diamayor = 0, diamenor = 0;
            for (int i = 0; i < asistencias.Length; i++)
            {
                if (asistencias[i] < menor)
                {
                    menor = asistencias[i];
                    diamenor = i;

                }
                else if (asistencias[i] > mayor)
                {
                    mayor = asistencias[i];
                    diamayor = i;
                }

            }
            Console.WriteLine($"la suma de la asistencia es {suma}");
            promedio = suma / asistencias.Length;
            Console.WriteLine($"el promedio de asistencia es {promedio}%");
            Console.WriteLine($"el dia {diamenor +1 } es el dia con menor asistencia. ya que asistieron {menor} alumnos");
            Console.WriteLine($"el dia {diamayor +1} es el dia con mayor asistencia. ya que asistieron {mayor} alumnos");

        }
    }
}