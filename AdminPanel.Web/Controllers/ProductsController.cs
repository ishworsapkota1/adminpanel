using Microsoft.AspNetCore.Mvc;
using AdminPanel.Application.Interfaces;
using AdminPanel.Domain.Entities;

namespace AdminPanel.Web.Controllers;

public class ProductsController : Controller
{
    private readonly IGenericRepository<Product> _productRepository;

    public ProductsController(IGenericRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    // ==========================================
    // READ: Show all products in the table
    // ==========================================
    public async Task<IActionResult> Index()
    {
        var products = await _productRepository.GetAllAsync();
        return View(products);
    }

    // ==========================================
    // CREATE: Add a new product
    // ==========================================
    // GET: /Products/Create (Shows the empty form)
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Products/Create (Saves to database)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (ModelState.IsValid)
        {
            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // ==========================================
    // EDIT: Update an existing product
    // ==========================================
    // GET: /Products/Edit/5 (Shows form with existing data)
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null) return NotFound();
        
        return View(product);
    }

    // POST: /Products/Edit/5 (Saves updates to database)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // ==========================================
    // DELETE: Remove a product
    // ==========================================
    // GET: /Products/Delete/5 (Shows the "Are you sure?" page)
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null) return NotFound();

        return View(product);
    }

    // POST: /Products/Delete/5 (Actually removes it from database)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product != null)
        {
            _productRepository.Delete(product);
            await _productRepository.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}