using System.ComponentModel.DataAnnotations;

namespace PschoolBlazor.Models;

public class Student
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Range(1, 12)]
    public int Grade { get; set; }
    
    // Foreign key for linking
    public int ParentId { get; set; }
    
    // Simple nav prop for display (no full Parent object load needed here)
    public Parent? Parent { get; set; }
}