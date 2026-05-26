using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace Infrastructure.External.PokemonApi
{
    public class PokemonExternal
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public HttpClient pokeClient { get; set; }

        public PokemonExternal(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            pokeClient = _httpClientFactory.CreateClient("pokeHttpClient");
        }

        public async Task<List<(string name, string url)>> GetAllPokemonDataAsync()
        {
            return await pokeClient.GetFromJsonAsync<List<(string name, string url) >>($"/pokemon/");
        }
    }
}
