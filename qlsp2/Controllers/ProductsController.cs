using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using qlsp2.Models;
using qlsp2.Models.Entities;

namespace qlsp2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDBContext _dbContext;
        public ProductsController(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lst = await _dbContext.products.ToListAsync();
            return View(lst);
        }

        [HttpGet]
        public IActionResult Add()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddProductViewModel viewModel)
        {
            var product = new Products
            {
                Name = viewModel.Name,
                Description = viewModel.Description,
            };
            await _dbContext.AddAsync(product);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var pro = await _dbContext.products.FirstOrDefaultAsync(p => p.Id == id);

            return View(pro);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Products viewModel)
        {
            var pro = await _dbContext.products.FirstOrDefaultAsync(p => p.Id == viewModel.Id);
            if(pro is not null)
            {
                pro.Name = viewModel.Name;
                pro.Description = viewModel.Description;
                await _dbContext.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var pro = await _dbContext.products.FirstOrDefaultAsync(p => p.Id == id);
            if (pro is null)
                return NotFound();
            return View(pro);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirm(Guid id)
        {
            var pro = await _dbContext.products.FirstOrDefaultAsync(p => p.Id == id);
            if (pro is null)
                return NotFound();
            else
            {
                _dbContext.products.Remove(pro);
                await _dbContext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
