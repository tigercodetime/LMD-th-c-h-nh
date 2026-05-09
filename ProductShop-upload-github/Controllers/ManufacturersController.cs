using Microsoft.AspNetCore.Mvc;
using ProductShop.Models;
using ProductShop.Services;

namespace ProductShop.Controllers;

public class ManufacturersController : Controller
{
    private readonly IManufacturerRepository _repo;

    public ManufacturersController(IManufacturerRepository repo)
    {
        _repo = repo;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repo.GetAllAsync());
    }

    public IActionResult Create()
    {
        return View(new Manufacturer());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Manufacturer model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        if (!ModelState.IsValid)
            return View(model);

        await _repo.AddAsync(model);
        TempData["Msg"] = "Đã thêm nhà sản xuất.";
        return RedirectToAction(nameof(Index));
    }
}
