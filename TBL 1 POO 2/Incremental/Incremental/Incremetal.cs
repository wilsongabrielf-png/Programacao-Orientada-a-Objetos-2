using System;
using System.Collections.Generic;

class Produto
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
}

class Carrinho
{
    public List<Produto> Produtos { get; set; }

    public Carrinho()
    {
        Produtos = new List<Produto>();
    }

    public void AdicionarProduto(Produto produto)
    {
        Produtos.Add(produto);
    }

    public void VisualizarCarrinho()
    {
        Console.WriteLine("Carrinho de Compras:");
        foreach (Produto produto in Produtos)
        {
            Console.WriteLine(
                $"Produto: {produto.Nome} | " +
                $"Preço: R$ {produto.Preco: F2} | " +
                $"Quantidade: {produto.Quantidade}"
            );

    }
}
}

class Incremetal
{
    static void Main()
    {
        Carrinho carrinho = new Carrinho();

        carrinho.AdicionarProduto(new Produto
        {
            Nome = "Camiseta",
            Preco = 50,
            Quantidade = 1

        });

        carrinho.AdicionarProduto(new Produto
        {
            Nome = "Calça",
            Preco = 120,
            Quantidade = 2
        });
        carrinho.VisualizarCarrinho();
    }
}
