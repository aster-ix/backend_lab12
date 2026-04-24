using backend_lab12.Data;
using backend_lab12.Filters;
using backend_lab12.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend_lab12.Controllers;

[ApiController]
[Route("api/[controller]")]

[ServiceFilter(typeof(DatabaseExceptionFilter))]// фильтр бд применяется к контроллеру
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _db.Products.ToListAsync();
        return Ok(products);
    }

    // GET /api/products/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _db.Products.FindAsync(id);

        if (product is null)
        {
            // Глобальный middleware поймает это исключение
            throw new KeyNotFoundException($"Продукт с ID={id} не найден.");
        }

        return Ok(product);
    }

    // POST /api/products
    // обработка ошибок через ModelState
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product product)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // Доп проверка (не покрывается атрибутами)
        if (product.Price > 0 && product.Stock == 0)
        {
            ModelState.AddModelError("Stock",
                "Нельзя создать товар с ценой, но нулевым остатком на складе.");
            return ValidationProblem(ModelState);
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync(); // DatabaseExceptionFilter поймает DbUpdateException

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT /api/products/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Product product)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var existing = await _db.Products.FindAsync(id);
        if (existing is null)
            throw new KeyNotFoundException($"продукт с ID={id} не найден");

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Stock = product.Stock;

        await _db.SaveChangesAsync(); //  DbUpdateException

        return Ok(existing);
    }

    // DELETE /api/products/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
            throw new KeyNotFoundException($"продукт с ID={id} не найден");

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // GET /api/products/trigger-error
    // доп эндпоинт дл мидлвейр
    [HttpGet("trigger-error")]
    public IActionResult TriggerServerError()
    {
        throw new InvalidOperationException("это тестовое необработанное исключение.");
    }
}