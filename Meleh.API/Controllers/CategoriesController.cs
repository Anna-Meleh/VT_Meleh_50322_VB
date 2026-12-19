using Meleh.API.Data;
using Meleh.Domain.Entities;
using Meleh.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meleh.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ResponseData<IEnumerable<Category>>>> GetCategories()
            => new ResponseData<IEnumerable<Category>>
            {
                Data = await context.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync()
            };

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await context.Categories.FindAsync(id);
            return category == null ? NotFound() : category;
        }

        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            if (category.Id != 0)
                return BadRequest("Id новой категории назначается базой данных.");
            if (await context.Categories.AnyAsync(c => c.NormalizedName == category.NormalizedName))
                return Conflict("Категория с таким NormalizedName уже существует.");
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutCategory(int id, Category category)
        {
            if (id != category.Id)
                return BadRequest();
            if (await context.Categories.AnyAsync(c => c.Id != id && c.NormalizedName == category.NormalizedName))
                return Conflict("Категория с таким NormalizedName уже существует.");
            context.Entry(category).State = EntityState.Modified;
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Categories.AnyAsync(c => c.Id == id))
                    return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();
            if (await context.Buildings.AnyAsync(b => b.CategoryId == id))
                return Conflict("Сначала удалите или перенесите объекты категории.");
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
