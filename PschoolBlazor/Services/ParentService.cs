using PschoolBlazor.Models;
using System.Net.Http.Json;

namespace PschoolBlazor.Services;

public class ParentService
{
    private readonly HttpClient _http;

    public ParentService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Parent>> GetParentsAsync() => await _http.GetFromJsonAsync<List<Parent>>("api/parents") ?? new();
    
    public async Task<Parent?> GetParentAsync(int id) => await _http.GetFromJsonAsync<Parent>($"api/parents/{id}");
    
    public async Task<Parent> CreateParentAsync(Parent parent) 
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/parents", parent);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Parent>() ?? parent;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Error on Create: {response.StatusCode} - {errorContent}");  // Log for debug
                throw new HttpRequestException($"Failed to create parent: {response.StatusCode} - {errorContent}");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Http Error: {ex.Message}");
            throw;  
        }
    }
    
    public async Task UpdateParentAsync(Parent parent)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/parents/{parent.Id}", parent);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Error on Update: {response.StatusCode} - {errorContent}");
                throw new HttpRequestException($"Failed to update parent: {response.StatusCode} - {errorContent}");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Http Error: {ex.Message}");
            throw;
        }
    }
    
    public async Task DeleteParentAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/parents/{id}");
        response.EnsureSuccessStatusCode();
    }
}