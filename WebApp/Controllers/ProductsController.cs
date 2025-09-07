using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApp.Data;
using WebApp.Models;
using WebApp.Services;
using WebApp.Settings;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly IPriceService _price;
        private readonly decimal _vat;

        public ProductsController(ApplicationDbContext ctx, IPriceService price, IOptionsSnapshot<VatSettings> vat)
        {
            _ctx = ctx;
            _price = price;
            _vat = vat.Value.Vat;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _ctx.Products.AsNoTracking().ToListAsync();
            var vm = items.Select(p => new ProductVm
            {
                Id = p.Id,
                Title = p.Title,
                Quantity = p.Quantity,
                Price = p.Price,
                TotalWithVat = _price.CalcTotalWithVat(p.Quantity, p.Price, _vat)
            }).ToList();
            return View(vm);
        }

        [Authorize(Roles = "admin")]
        public IActionResult Create() => View();

        [HttpPost, Authorize(Roles = "admin")]
        public async Task<IActionResult> Create(Product model)
        {
            if (!ModelState.IsValid) return View(model);
            _ctx.Products.Add(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var p = await _ctx.Products.FindAsync(id);
            return p == null ? NotFound() : View(p);
        }

        [HttpPost, Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(Product model)
        {
            if (!ModelState.IsValid) return View(model);
            _ctx.Update(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _ctx.Products.FindAsync(id);
            return p == null ? NotFound() : View(p);
        }

        [HttpPost, ActionName("Delete"), Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _ctx.Products.FindAsync(id);
            if (p != null) _ctx.Products.Remove(p);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
