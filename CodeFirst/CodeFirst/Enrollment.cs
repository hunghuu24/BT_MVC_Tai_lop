using System.ComponentModel.DataAnnotations;

namespace CodeFirst.Models;

public class Enrollment
{
    public int Id { get; set; }

    [Display(Name = "Sinh vien")]
    public int StudentId { get; set; }

    [Display(Name = "Lop hoc phan")]
    public int CourseClassId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngay dang ky")]
    public DateTime RegisteredAt { get; set; } = DateTime.Today;

    [Required]
    [StringLength(30)]
    [Display(Name = "Trang thai")]
    public string Status { get; set; } = "Dang hoc";

    public Student? Student { get; set; }

    public CourseClass? CourseClass { get; set; }
}
