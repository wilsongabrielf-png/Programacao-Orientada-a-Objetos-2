using System;

[Serializable]
public class IdadeInvalidaException : Exception
{
    public IdadeInvalidaException(string mensagem)
        : base(mensagem)
    {
    }
}

public class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }

    public Pessoa(string nome, int idade)
    {
        if (idade < 0 || idade > 120)
            throw new IdadeInvalidaException(
                "A idade deve estar entre 0 e 120 anos.");

        Nome = nome;
        Idade = idade;
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            Pessoa p = new Pessoa("João", 150);
        }
        catch (IdadeInvalidaException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}