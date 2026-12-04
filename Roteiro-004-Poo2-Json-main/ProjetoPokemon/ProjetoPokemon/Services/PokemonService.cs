
using System.Text.Json;
using ProjetoPokemon.Models;

namespace ProjetoPokemon.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<Pokemon?> BuscarPokemon(string nome)
        {
            string url = $"https://pokeapi.co/api/v2/pokemon/{nome.ToLower()}";

            HttpResponseMessage resposta = await _httpClient.GetAsync(url);

            if (!resposta.IsSuccessStatusCode)
            {
                return null;
            }

            string json = await resposta.Content.ReadAsStringAsync();

            using JsonDocument documento = JsonDocument.Parse(json);

            JsonElement dados = documento.RootElement;

            Pokemon pokemon = new Pokemon();

            pokemon.Id = dados.GetProperty("id").GetInt32();

            pokemon.Name = dados.GetProperty("name").GetString() ?? "";

            pokemon.Height = dados.GetProperty("height").GetInt32();

            pokemon.Weight = dados.GetProperty("weight").GetInt32();

            pokemon.BaseExperience = dados.GetProperty("base_experience").GetInt32();

            foreach (JsonElement tipo in dados.GetProperty("types").EnumerateArray())
            {
                string nomeTipo = tipo
                    .GetProperty("type")
                    .GetProperty("name")
                    .GetString() ?? "";

                pokemon.Types.Add(nomeTipo);
            }

            return pokemon;
        }

        public async Task<Pokemon?> BuscarPokemonAleatorio()
        {
            Random random = new Random();

            int id = random.Next(1, 1026);

            return await BuscarPokemon(id.ToString());
        }
    }
}
