using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HistoryApi.Data;
using HistoryApi.DTOs;

namespace HistoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoriesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public HistoriesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool desc = false,
            [FromQuery] string? filterText = null,
            [FromQuery] string? filterUser = null,
            [FromQuery] int? filterEventType = null)


        {
            var query = _db.Histories
                .Include(h => h.User)
                .Include(h => h.EventType)
                .AsQueryable();
            Console.WriteLine($"filterEventType = {filterEventType}");

            // Фильтры
            if (!string.IsNullOrEmpty(filterText))
                query = query.Where(x => x.Text.Contains(filterText));

            if (!string.IsNullOrEmpty(filterUser))
                query = query.Where(x => x.User.FullName.Contains(filterUser));

            if (!string.IsNullOrEmpty(filterEventTypeName))
            {
                query = query.Where(h => h.EventType.Name == filterEventTypeName);
            }

            if (dateFrom.HasValue)
                query = query.Where(h => h.Dt >= dateFrom.Value);





            // Сортировка
            if (!string.IsNullOrEmpty(sortBy))
            {
                query = (sortBy.ToLower()) switch
                {
                    "id" => desc ? query.OrderByDescending(h => h.Id) : query.OrderBy(h => h.Id),
                    "text" => desc ? query.OrderByDescending(h => h.Text) : query.OrderBy(h => h.Text),
                    "user" => desc ? query.OrderByDescending(h => h.User.FullName) : query.OrderBy(h => h.User.FullName),
                    "dt" => desc ? query.OrderByDescending(h => h.Dt) : query.OrderBy(h => h.Dt),
                    "eventtype" => desc ? query.OrderByDescending(h => h.EventType.Name) : query.OrderBy(h => h.EventType.Name),
                    _ => query
                };
            }

            var totalItems = await query.CountAsync();

            var data = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(h => new HistoryDto
                {
                    Id = h.Id,
                    Text = h.Text,
                    UserFullName = h.User.FullName,
                    Dt = h.Dt,
                    EventTypeName = h.EventType.Name
                })
                .ToListAsync();

            return Ok(new
            {
                totalItems,
                page,
                pageSize,
                data
            });
        }
    }
}

