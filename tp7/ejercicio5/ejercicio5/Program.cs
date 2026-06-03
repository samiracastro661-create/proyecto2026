//verificador de usuarios y contraseña. Usted es parte de un grupo de desarrolladores y le solicitan que
//realice una función que verifique que el nombre de usuarios sea válido y si es válido le función debe
//devolver un verdadero y recibe como como parámetro un String.
//El nombre de usuario es valido si no tiene espacios y que no tenga la letra “ñ”.
namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string usuario;
            Console.WriteLine("Ingrese nombre de usuario:");
            usuario = Console.ReadLine();
            if (ValidarUsuario(usuario))
            {
                Console.WriteLine("Usuario válido");
            }
            else
            {
                Console.WriteLine("Usuario inválido");
            }
        }

        static bool ValidarUsuario(string usuario)
        {
            for (int i = 0; i < usuario.Length; i++)
            {
                char letra = usuario[i];
                if (letra == ' ' || letra == 'ñ' || letra == 'Ñ')
                {
                    return false;
                }
            }

            return true;
        }
    }
}
