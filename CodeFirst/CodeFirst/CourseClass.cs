using System.ComponentModel.DataAnnotations;

namespace CodeFirst.Models;

public class CourseClass
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Ma lop hoc phan")]
    public string ClassCode { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Hoc ky")]
    public string Semester { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Lich hoc")]
    public string? Schedule { get; set; }

    [StringLength(50)]
    [Display(Name = "Phong hoc")]
    public string? Room { get; set; }

    [Display(Name = "Khoa hoc")]
    public int CourseId { get; set; }

    [Display(Name = "Giao vien")]
    public int TeacherId { get; set; }

    public Course? Course { get; set; }

    public Teacher? Teacher { get; set; }

    public string DisplayText => $"{ClassCode} - {Semester}";

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
