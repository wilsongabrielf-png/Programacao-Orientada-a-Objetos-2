using System;

[Serializable]
public class EstoqueInsuficienteException : Exception
{
    public EstoqueInsuficienteException(string mensagem)
        : base(mensagem)
    {
    }
}
public class Produto
{
    public string Nome { get; set; }
    public int Estoque { get; set; }

    public Produto(string nome, int estoque)
    {
        Nome = nome;
        Estoque = estoque;
    }

    public void Retirar(int quantidade)
    {
        if (quantidade > Estoque)
        {
            throw new EstoqueInsuficienteException(
                "Quantidade solicitada maior que o estoque disponível.");
        }

        Estoque -= quantidade;
    }
}
public class Program
{
    public static void Main()
    {
        try
        {
            Produto produto = new Produto("Notebook", 5);

            produto.Retirar(10);

            Console.WriteLine("Retirada realizada com sucesso!");
        }
        catch (EstoqueInsuficienteException ex)
        {
            Console.WriteLine("ERRO DE ESTOQUE");
            Console.WriteLine(ex.Message);
        }
    }
}