using System.ComponentModel.DataAnnotations;

namespace CodeFirst.Models;

public class Teacher
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Ma giao vien")]
    public string TeacherCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Ho ten")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    [Display(Name = "So dien thoai")]
    public string? PhoneNumber { get; set; }

    public string DisplayText => $"{TeacherCode} - {FullName}";

    public ICollection<CourseClass> CourseClasses { get; set; } = new List<CourseClass>();
}
