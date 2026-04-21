using System.ComponentModel.DataAnnotations;

namespace CodeFirst.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Ma khoa hoc")]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Ten khoa hoc")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mo ta")]
    public string? Description { get; set; }

    [Range(1, 10)]
    [Display(Name = "So tin chi")]
    public int Credits { get; set; }

    public string DisplayText => $"{CourseCode} - {Name}";

    public ICollection<CourseClass> CourseClasses { get; set; } = new List<CourseClass>();
}
