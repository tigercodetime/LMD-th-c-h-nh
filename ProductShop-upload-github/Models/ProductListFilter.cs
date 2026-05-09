using System.ComponentModel.DataAnnotations;

namespace ProductShop.Models;

public class ProductListFilter
{
    [Display(Name = "Tìm theo tên")]
    public string? Name { get; set; }

    [Display(Name = "Nhà SX")]
    public int? ManufacturerId { get; set; }

    [Display(Name = "Cỡ")]
    public string? Size { get; set; }

    [Display(Name = "Được bán")]
    public bool? Status { get; set; }

    [Display(Name = "Giá từ")]
    public decimal? MinPrice { get; set; }

    [Display(Name = "Giá đến")]
    public decimal? MaxPrice { get; set; }

    [Display(Name = "Hạn trước ngày")]
    [DataType(DataType.Date)]
    public DateTime? ExpireBefore { get; set; }
}
