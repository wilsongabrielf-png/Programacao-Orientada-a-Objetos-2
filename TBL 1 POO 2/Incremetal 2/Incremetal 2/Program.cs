using System;
using System.Collections.Generic;

class Produto
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }

    public decimal CalcularSubtotal()
    {
        return Preco * Quantidade;
    }
}

class Carrinho
{
    public List<Produto> Produtos { get; set; }
    public string FormaPagamento { get; set; }

    public Carrinho()
    {
        Produtos = new List<Produto>();
    }

    public void AdicionarProduto(Produto produto)
    {
        Produtos.Add(produto);
    }

    public void RemoverProduto(string nome)
    {
        Produto produto = Produtos.Find(p => p.Nome == nome);

        if (produto != null)
        {
            Produtos.Remove(produto);
            Console.WriteLine($"Produto {nome} removido.");
        }
        else
        {
            Console.WriteLine("Produto não encontrado.");
        }
    }

    public void VisualizarCarrinho()
    {
        Console.WriteLine("=== CARRINHO ===");

        foreach (Produto produto in Produtos)
        {
            Console.WriteLine(
                $"Produto: {produto.Nome} | " +
                $"Preço: R$ {produto.Preco:F2} | " +
                $"Quantidade: {produto.Quantidade} | " +
                $"Subtotal: R$ {produto.CalcularSubtotal():F2}"
            );
        }
    }

    public decimal CalcularTotal()
    {
        decimal total = 0;

        foreach (Produto produto in Produtos)
        {
            total += produto.CalcularSubtotal();
        }

        return total;
    }

    public void EscolherFormaPagamento(string formaPagamento)
    {
        FormaPagamento = formaPagamento;
    }
}

class Program
{
    static void Main()
    {
        Carrinho carrinho = new Carrinho();

        carrinho.AdicionarProduto(new Produto
        {
            Nome = "Teclado",
            Preco = 100,
            Quantidade = 2
        });

        carrinho.AdicionarProduto(new Produto
        {
            Nome = "Mouse",
            Preco = 50,
            Quantidade = 1
        });

        carrinho.VisualizarCarrinho();

        Console.WriteLine();

        Console.WriteLine($"Total: R$ {carrinho.CalcularTotal():F2}");

        carrinho.EscolherFormaPagamento("Pix");

        Console.WriteLine($"Forma de pagamento: {carrinho.FormaPagamento}");

        Console.WriteLine();

        carrinho.RemoverProduto("Mouse");

        Console.WriteLine();

        carrinho.VisualizarCarrinho();

        Console.WriteLine(
            $"Novo total: R$ {carrinho.CalcularTotal():F2}"
        );
    }
}