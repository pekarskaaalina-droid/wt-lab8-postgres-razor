using System.ComponentModel.DataAnnotations;

namespace Wt8RazorPages_pekarskaya.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите ФИО")]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Введите группу")]
    public string Group { get; set; } = "";

    [Range(0, 10, ErrorMessage = "Балл от 0 до 10")]
    public double AverageGrade { get; set; }

    public bool IsActive { get; set; }
    
    public string Email { get; set; } = "";
}
