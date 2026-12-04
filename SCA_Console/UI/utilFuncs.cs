namespace SCA_Console.UI
{
    public class utilFuncs
    {
        public static int EntrarId()
        {
            try
            {
                int id = Convert.ToInt32(Console.ReadLine());
                if (id > 0)
                {
                    return id;
                }
                return 0;
            }
            catch (FormatException)
            {
                Console.Write("Formato inválido. Insira um número válido: ");
                return EntrarId();
            }
            catch (OverflowException)
            {
                Console.Write("Número muito grande. Insira um número válido: ");
                return EntrarId();
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////
        //////////////////////////////////////////////////////////////////////////////////////

        public static string EntrarNome()
        {
            string nome = Console.ReadLine()!;

            if (string.IsNullOrWhiteSpace(nome) || nome.Length < 2 ||
                double.TryParse(nome, out _)    || nome.Length > 100 )
            {
                Console.Write("Nome inválido. Insira um nome válido: ");
                return EntrarNome();
            }
            return nome;
        }
    }
}
