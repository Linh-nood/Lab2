using System.ComponentModel.DataAnnotations;

namespace StudentManagementAsp.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên sinh viên không được để trống")]
    [Display(Name = "Họ và tên")]
    [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tuổi không được để trống")]
    [Display(Name = "Tuổi")]
    [Range(16, 30, ErrorMessage = "Tuổi phải từ 16 đến 30")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Ngành học không được để trống")]
    [Display(Name = "Ngành học")]
    public string Major { get; set; } = string.Empty;

    [Display(Name = "Ngày tạo")] public DateTime CreatedAt { get; set; } = DateTime.Now;
}
