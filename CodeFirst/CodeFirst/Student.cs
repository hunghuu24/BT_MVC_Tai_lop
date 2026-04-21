using System.ComponentModel.DataAnnotations;

namespace CodeFirst.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Ma sinh vien")]
    public string StudentCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Ho ten")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Range(16, 100)]
    [Display(Name = "Tuoi")]
    public int Age { get; set; }

    public string DisplayText => $"{StudentCode} - {FullName}";

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
