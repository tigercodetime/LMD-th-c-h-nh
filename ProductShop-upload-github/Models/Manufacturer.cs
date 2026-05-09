using System.ComponentModel.DataAnnotations;

namespace ProductShop.Models;

public class Manufacturer
{
    public int Id { get; set; }

    [Display(Name = "Tên nhà sản xuất")]
    [Required(ErrorMessage = "Bắt buộc nhập tên.")]
    [StringLength(32, MinimumLength = 2, ErrorMessage = "Tên phải từ 2 đến 32 ký tự.")]
    public string Name { get; set; } = string.Empty;
}
