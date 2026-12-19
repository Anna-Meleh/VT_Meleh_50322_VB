using Meleh.API.Data;
using Meleh.API.Services;
using Meleh.Domain.Entities;
using Meleh.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meleh.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingsController(AppDbContext context, ImageStorage imageStorage) : ControllerBase
    {
        // GET: api/buildings?category=houses&pageNo=1&pageSize=3
        [HttpGet]
        public async Task<ActionResult<ResponseData<ListModel<Building>>>> GetBuildings(
            string? category, int pageNo = 1, int pageSize = 3)
        {
            var result = new ResponseData<ListModel<Building>>();
            if (pageNo < 1 || pageSize < 1)
            {
                result.Success = false;
                result.ErrorMessage = "Номер и размер страницы должны быть больше нуля.";
                return BadRequest(result);
            }

            var data = context.Buildings.AsNoTracking().Include(b => b.Category)
                .Where(b => string.IsNullOrEmpty(category)
                    || b.Category!.NormalizedName == category);
            int count = await data.CountAsync();
            if (count == 0)
            {
                result.Data = new ListModel<Building>();
                result.Success = false;
                result.ErrorMessage = "Нет объектов в выбранной категории";
                return result;
            }

            int totalPages = (int)Math.Ceiling(count / (double)pageSize);
            if (pageNo > totalPages)
                pageNo = totalPages;

            result.Data = new ListModel<Building>
            {
                Items = await data.OrderBy(b => b.Id)
                    .Skip((pageNo - 1) * pageSize).Take(pageSize).ToListAsync(),
                CurrentPage = pageNo,
                TotalPages = totalPages
            };
            return result;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Building>> GetBuilding(int id)
        {
            var building = await context.Buildings.AsNoTracking()
                .Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);
            return building == null ? NotFound() : building;
        }

        [HttpPost]
        public async Task<ActionResult<Building>> PostBuilding(Building building)
        {
            if (building.Id != 0)
                return BadRequest("Id нового объекта назначается базой данных.");
            if (!await context.Categories.AnyAsync(c => c.Id == building.CategoryId))
                return BadRequest("Категория не найдена.");

            building.Category = null;
            context.Buildings.Add(building);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBuilding), new { id = building.Id }, building);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutBuilding(int id, Building building)
        {
            if (id != building.Id)
                return BadRequest();
            if (!await context.Categories.AnyAsync(c => c.Id == building.CategoryId))
                return BadRequest("Категория не найдена.");

            building.Category = null;
            context.Entry(building).State = EntityState.Modified;
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Buildings.AnyAsync(b => b.Id == id))
                    return NotFound();
                throw;
            }
            return NoContent();
        }

        // POST api/buildings/5 — multipart form-data с полем image.
        [HttpPost("{id:int}")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<ActionResult<Building>> SaveImage(int id, IFormFile image)
        {
            var building = await context.Buildings.FindAsync(id);
            if (building == null) return NotFound();
            var name = await imageStorage.SaveAsync(image);
            if (name == null) return BadRequest("Выберите PNG, JPEG, GIF или WebP размером до 5 МБ.");
            var oldImage = building.Image;
            var url = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/Images/{name}";
            building.Image = url;
            try { await context.SaveChangesAsync(); }
            catch
            {
                imageStorage.Delete(url, Request.Host);
                throw;
            }
            if (oldImage != null && !await context.Buildings.AnyAsync(b => b.Image == oldImage))
                imageStorage.Delete(oldImage, Request.Host);
            return Ok(building);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBuilding(int id)
        {
            var building = await context.Buildings.FindAsync(id);
            if (building == null)
                return NotFound();
            var oldImage = building.Image;
            context.Buildings.Remove(building);
            await context.SaveChangesAsync();
            if (oldImage != null && !await context.Buildings.AnyAsync(b => b.Image == oldImage))
                imageStorage.Delete(oldImage, Request.Host);
            return NoContent();
        }
    }
}
