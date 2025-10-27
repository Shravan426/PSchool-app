using System.ComponentModel.DataAnnotations;

namespace PschoolAPI.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 12)]
    public int Grade { get; set; }

    public int ParentId { get; set; }
    public Parent? Parent { get; set; }
}