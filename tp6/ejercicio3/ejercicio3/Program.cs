//Crear una función llamada Login, que reciba un nombre de usuario y contraseña. La función debe devolver
//true si el usuario es "admin" y la contraseña es "1234", y permitir hasta 3 intentos antes de bloquear el
//acceso. Mostrar en el programa principal si el acceso fue concedido o denegado.
namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string usuario;
            string contraseña;
            bool acceso = false;
            for (int i=0;i<=2;i++)
            {
                Console.WriteLine("Ingrese el usuario: ");
                usuario=Console.ReadLine();

                Console.WriteLine("Ingrese la contraseña: ");
                contraseña = Console.ReadLine();
                acceso = Login(usuario, contraseña);

                if (acceso)
                {
                    Console.WriteLine("acceso concedido");
                    break;
                }
                else
                {
                    if (i < 2)
                    {
                        Console.WriteLine("usuario o contraseña incorrectos. vuelva a intentar: ");
                    }
                }
            }
            if (acceso==false)
            {
                Console.WriteLine("acceso denegado.Se acabaron los intentos. ");
            }
        }

        public static bool Login (string usuario,  string contraseña)
        {
            if (usuario=="admin" && contraseña == "1234")
            {
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
