using System;

[Serializable]
public class UsuarioNaoAutenticadoException : Exception
{
    public UsuarioNaoAutenticadoException(string mensagem)
        : base(mensagem)
    {
    }
}
public class Sistema
{
    public bool UsuarioLogado { get; set; }

    public void AcessarRecurso()
    {
        if (!UsuarioLogado)
        {
            throw new UsuarioNaoAutenticadoException(
                "Usuário não está autenticado.");
        }

        Console.WriteLine("Acesso permitido!");
    }
}
public class Program
{
    public static void Main()
    {
        try
        {
            Sistema sistema = new Sistema();

            sistema.UsuarioLogado = false;

            sistema.AcessarRecurso();
        }
        catch (UsuarioNaoAutenticadoException ex)
        {
            Console.WriteLine("ERRO DE AUTENTICAÇÃO");
            Console.WriteLine(ex.Message);
        }
    }
}