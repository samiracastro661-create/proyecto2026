namespace ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] asistencias = new int[15];
            int suma=0;
            double promedio;
            int mayor=0, menor=0;
            int diamayor = 0, diamenor = 1;
            for (int i=0; i<asistencias.Length; i++)
            {
                Console.WriteLine("ingrese la cantidad de los alumnos presentes: ");
                asistencias[i]=int.Parse(Console.ReadLine());
                suma = suma + asistencias[i];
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
            promedio = suma / 15;
            Console.WriteLine($"el promedio de asistencia es {promedio}%");
            Console.WriteLine($"el dia {menor} es el dia con menor asistencia.");
            Console.WriteLine($"el dia {mayor} es el dia con mayor asistencia.");
            



        }
    }
}
