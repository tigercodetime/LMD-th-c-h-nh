using System.ComponentModel.DataAnnotations;

namespace ProductShop.Models;

public class Product
{
    public int Id { get; set; }

    [Display(Name = "Tên sản phẩm")]
    [Required(ErrorMessage = "Bắt buộc nhập tên.")]
    [StringLength(32, MinimumLength = 2, ErrorMessage = "Tên phải từ 2 đến 32 ký tự.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Số lượng")]
    [Range(0, 99, ErrorMessage = "Số lượng phải nhỏ hơn 100 (0–99).")]
    public int Quantity { get; set; }

    [Display(Name = "Giá ($)")]
    [Range(typeof(decimal), "0.01", "999.99", ErrorMessage = "Giá phải lớn hơn 0 và nhỏ hơn 1000.")]
    public decimal Price { get; set; }

    [Display(Name = "Cỡ (S/M/L/X)")]
    [RegularExpression("^[SMLX]$", ErrorMessage = "Cỡ chỉ được S, M, L hoặc X.")]
    [Required(ErrorMessage = "Chọn cỡ.")]
    public string Size { get; set; } = string.Empty;

    [Display(Name = "Được bán")]
    public bool Status { get; set; } = true;

    [Display(Name = "Hạn dùng")]
    [DataType(DataType.Date)]
    public DateTime ExpirationDate { get; set; }

    [Display(Name = "Nhà sản xuất")]
    [Range(1, int.MaxValue, ErrorMessage = "Chọn nhà sản xuất hợp lệ.")]
    public int ManufacturerId { get; set; }
}
