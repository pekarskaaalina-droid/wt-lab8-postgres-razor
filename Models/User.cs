using System.ComponentModel.DataAnnotations;
namespace Wt12Auth_pekarskaya.Models;
public class User
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Введите логин")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин от 3 до 50 символов")]
    public string Login { get; set; } = "";
    [Required(ErrorMessage = "Введите пароль")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "Пароль от 6 до 50 символов")]
    public string Password { get; set; } = "";
}
