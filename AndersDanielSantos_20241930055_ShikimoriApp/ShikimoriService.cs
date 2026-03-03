using AndersDanielSantos_20241930055_ShikimoriApp;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

public class ShikimoriService
{
    private readonly HttpClient _httpClient;

    public ShikimoriService()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://shikimori.one/api/");
    }

    // Método para listar animes
    public async Task<List<Anime>> ObtenerAnimesAsync()
    {
        HttpResponseMessage response = await _httpClient.GetAsync("animes?page=1&limit=10");

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        List<Anime> animes = JsonConvert.DeserializeObject<List<Anime>>(json);

        return animes;
    }

    // Método para buscar anime por ID
    public async Task<Anime> ObtenerAnimePorIdAsync(int id)
    {
        HttpResponseMessage response = await _httpClient.GetAsync($"animes/{id}");

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        Anime anime = JsonConvert.DeserializeObject<Anime>(json);

        return anime;
    }
}