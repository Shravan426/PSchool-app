using System.ComponentModel.DataAnnotations;

namespace PschoolAPI.Models;

public class Parent
 {
    public int Id { get; set;}
    
    [Required]
    [StringLength(100)]
    public string Name { get; set;} = string.Empty;

    [EmailAddress]
    public string Email { get; set;} = string.Empty;

    [Phone]
    public string Phone { get; set; } = string.Empty;

    public List<Student> Students { get; set; } = new();
 }