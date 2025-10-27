using PschoolBlazor.Models;
using System.Net.Http.Json;

namespace PschoolBlazor.Services;

public class StudentService
{
    private readonly HttpClient _http;

    public StudentService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Student>> GetStudentsAsync() => await _http.GetFromJsonAsync<List<Student>>("api/students") ?? new();
    
    public async Task<List<Student>> GetStudentsByParentAsync(int parentId) => 
        await _http.GetFromJsonAsync<List<Student>>($"api/students?parentId={parentId}") ?? new();
    
    public async Task<Student?> GetStudentAsync(int id) => await _http.GetFromJsonAsync<Student>($"api/students/{id}");
    
    public async Task<Student> CreateStudentAsync(Student student) 
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/students", student);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Student>() ?? student;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Error on Create: {response.StatusCode} - {errorContent}");
                throw new HttpRequestException($"Failed to create student: {response.StatusCode} - {errorContent}");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Http Error: {ex.Message}");
            throw;
        }
    }
    
    public async Task UpdateStudentAsync(Student student)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/students/{student.Id}", student);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Error on Update: {response.StatusCode} - {errorContent}");
                throw new HttpRequestException($"Failed to update student: {response.StatusCode} - {errorContent}");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Http Error: {ex.Message}");
            throw;
        }
    }
    
    public async Task DeleteStudentAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/students/{id}");
        response.EnsureSuccessStatusCode();
    }
}