//3. Escribe un programa en C# que simule una calculadora. El programa solicitará al usuario dos números y la operación a realizar (+, -, \*, /, %).
//Utiliza la estructura `switch` para realizar la operación seleccionada.
//Además, Si el usuario ingresa una operación no válida, muestra un mensaje de error.
//Si intenta dividir por cero, también muestra un mensaje de error y evita la división.
namespace ejercicio3.tp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num1, num2, resultado;
            char operacion;
            Console.WriteLine("ingrese el primer numero: ");
            num1= double.Parse(Console.ReadLine());

            Console.WriteLine("ingrese el segundo numero: ");
            num2 = double.Parse(Console.ReadLine());

            Console.WriteLine(" ingresa la operacion que desea realizar (+, -, *, /, % ): ");
            operacion= char.Parse(Console.ReadLine());
            switch (operacion)
            {
                case '+':
                    resultado = num1 + num2;
                    Console.WriteLine($"el resultado de la suma es {resultado}");
                    break;
                case '-':
                    resultado = num1 - num2;
                    Console.WriteLine($"el resultado de la resta es {resultado}");
                    break;
                case '*':
                    resultado = num1 * num2;
                    Console.WriteLine($"el resultado de la multiplicacion es {resultado}");
                    break;
                case '/':
                    if (num2 == 0)
                    {
                        Console.WriteLine("ERROR: no se puede dividir por 0");
                    }
                    else
                    {
                        resultado = num1 / num2;
                        Console.WriteLine($"el resultado de la division es: {resultado}");
                    }
                    break;
                case '%':
                    if (num2 == 0)
                    {
                        Console.WriteLine("ERROR: no se puede calcular el modulo con 0");
                    }
                    else
                    {
                        resultado = num1 % num2;
                        Console.WriteLine($"el resultado es: {resultado}");
                    }
                    break;
                default:
                    Console.WriteLine("la operacion que ingreso no es valida.");
                    break;
            }

        }

    }
}
