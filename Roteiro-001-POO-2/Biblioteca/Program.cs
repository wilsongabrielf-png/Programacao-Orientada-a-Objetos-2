
using System;
using BibliotecaConversao;

class Program
{
    static void Main()
    {
        Conversor conversor = new Conversor();

        // Conversão de temperatura
        Console.Write("Digite a temperatura em Celsius: ");
        double celsius = double.Parse(Console.ReadLine()!);

        double fahrenheit =
            conversor.CelsiusParaFahrenheit(celsius);

        Console.WriteLine(
            $"Temperatura em Fahrenheit: {fahrenheit:F2}"
        );

        // Conversão de distância
        Console.Write("\nDigite a distância em metros: ");
        double metros = double.Parse(Console.ReadLine()!);

        double quilometros =
            conversor.MetrosParaQuilometros(metros);

        Console.WriteLine(
            $"Distância em quilômetros: {quilometros:F3}"
        );

        // Conversão de moeda
        Console.Write("\nDigite o valor em reais: ");
        double valor = double.Parse(Console.ReadLine()!);

        Console.Write("Digite a taxa de câmbio: ");
        double taxa = double.Parse(Console.ReadLine()!);

        double convertido =
            conversor.ConverterMoeda(valor, taxa);

        Console.WriteLine(
            $"Valor convertido: {convertido:F2}"
        );
    }
}
