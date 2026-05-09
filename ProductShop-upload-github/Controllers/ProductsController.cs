using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductShop.Models;
using ProductShop.Services;

namespace ProductShop.Controllers;

public class ProductsController : Controller
{
    private readonly IProductRepository _products;
    private readonly IManufacturerRepository _manufacturers;

    public ProductsController(IProductRepository products, IManufacturerRepository manufacturers)
    {
        _products = products;
        _manufacturers = manufacturers;
    }

    public async Task<IActionResult> Index([Bind(Prefix = "Filter")] ProductListFilter filter)
    {
        var list = await _products.GetFilteredAsync(filter);
        var mfg = await _manufacturers.GetAllAsync();
        var nameById = mfg.ToDictionary(m => m.Id, m => m.Name);

        var items = list.Select(p => new ProductListItemViewModel
        {
            Product = p,
            ManufacturerName = nameById.GetValueOrDefault(p.ManufacturerId, $"#{p.ManufacturerId}")
        }).ToList();

        ViewBag.Manufacturers = new SelectList(mfg, "Id", "Name", filter.ManufacturerId);
        ViewBag.Sizes = new SelectList(new[] { "S", "M", "L", "X" }, filter.Size);
        return View(new ProductIndexViewModel { Filter = filter, Items = items });
    }

    public async Task<IActionResult> Create()
    {
        await FillManufacturerSelectAsync(null);
        return View(new Product
        {
            ExpirationDate = DateTime.Today.AddMonths(6),
            Status = true,
            Size = "M"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product model)
    {
        NormalizeProduct(model);
        await ValidateManufacturerAsync(model.ManufacturerId);
        if (!ModelState.IsValid)
        {
            await FillManufacturerSelectAsync(model.ManufacturerId);
            return View(model);
        }

        await _products.AddAsync(model);
        TempData["Msg"] = "Đã thêm sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _products.GetByIdAsync(id);
        if (p == null)
            return NotFound();
        await FillManufacturerSelectAsync(p.ManufacturerId);
        return View(p);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product model)
    {
        if (id != model.Id)
            return BadRequest();

        NormalizeProduct(model);
        await ValidateManufacturerAsync(model.ManufacturerId);
        if (!ModelState.IsValid)
        {
            await FillManufacturerSelectAsync(model.ManufacturerId);
            return View(model);
        }

        var existing = await _products.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _products.UpdateAsync(model);
        TempData["Msg"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var p = await _products.GetByIdAsync(id);
        if (p == null)
            return NotFound();
        var m = await _manufacturers.GetByIdAsync(p.ManufacturerId);
        ViewBag.ManufacturerName = m?.Name ?? $"#{p.ManufacturerId}";
        return View(p);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _products.DeleteAsync(id);
        TempData["Msg"] = "Đã xóa sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    private static void NormalizeProduct(Product model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Size = (model.Size ?? string.Empty).Trim().ToUpperInvariant();
    }

    private async Task ValidateManufacturerAsync(int manufacturerId)
    {
        if (manufacturerId <= 0)
        {
            ModelState.AddModelError(nameof(Product.ManufacturerId), "Chọn nhà sản xuất.");
            return;
        }

        if (!await _manufacturers.ExistsAsync(manufacturerId))
            ModelState.AddModelError(nameof(Product.ManufacturerId), "Nhà sản xuất không tồn tại trong CSDL.");
    }

    private async Task FillManufacturerSelectAsync(int? selectedId)
    {
        var list = await _manufacturers.GetAllAsync();
        ViewBag.ManufacturerId = new SelectList(list, "Id", "Name", selectedId);
    }
}
