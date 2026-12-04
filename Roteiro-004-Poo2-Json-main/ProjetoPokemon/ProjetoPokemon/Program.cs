
using ProjetoPokemon.Models;
using ProjetoPokemon.Services;

PokemonService service = new PokemonService();

while (true)
{
    Console.WriteLine("\n===== POKEDEX =====");
    Console.WriteLine("1 - Buscar Pokemon pelo nome");
    Console.WriteLine("2 - Buscar Pokemon aleatorio");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opcao: ");

    string opcao = Console.ReadLine() ?? "";

    if (opcao == "0")
    {
        Console.WriteLine("Encerrando a Pokedex...");
        break;
    }

    Pokemon? pokemon = null;

    try
    {
        if (opcao == "1")
        {
            Console.Write("\nDigite o nome do Pokemon: ");

            string nome = Console.ReadLine() ?? "";

            pokemon = await service.BuscarPokemon(nome);
        }
        else if (opcao == "2")
        {
            Console.WriteLine("\nSorteando um Pokemon...");

            pokemon = await service.BuscarPokemonAleatorio();
        }
        else
        {
            Console.WriteLine("Opcao invalida!");
            continue;
        }

        if (pokemon != null)
        {
            Console.WriteLine("\n===== POKEMON ENCONTRADO! =====");

            Console.WriteLine($"ID: {pokemon.Id}");
            Console.WriteLine($"Nome: {pokemon.Name}");
            Console.WriteLine($"Altura: {pokemon.Height}");
            Console.WriteLine($"Peso: {pokemon.Weight}");
            Console.WriteLine($"Tipos: {string.Join(", ", pokemon.Types)}");
            Console.WriteLine($"Base experience: {pokemon.BaseExperience}");
        }
        else
        {
            Console.WriteLine("\nPokemon nao encontrado!");
        }
    }
    catch (HttpRequestException)
    {
        Console.WriteLine("Erro ao conectar com a API.");
    }
    catch (System.Text.Json.JsonException)
    {
        Console.WriteLine("Erro ao interpretar os dados recebidos.");
    }
}

Console.WriteLine("Programa finalizado!");
