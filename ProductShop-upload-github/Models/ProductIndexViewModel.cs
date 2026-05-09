namespace ProductShop.Models;

public class ProductIndexViewModel
{
    public ProductListFilter Filter { get; set; } = new();
    public List<ProductListItemViewModel> Items { get; set; } = new();
}
