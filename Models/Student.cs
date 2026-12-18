using System.ComponentModel.DataAnnotations;

namespace EduCore.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(12, MinimumLength = 8)]
    public string DocumentNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();
}