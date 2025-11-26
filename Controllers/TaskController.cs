using DTSTechTest.Data;
using DTSTechTest.Models.DTOs;
using DTSTechTest.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DTSTechTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.DueDateTime <= DateTime.UtcNow)
            {
                ModelState.AddModelError("DueDateTime", "Due date/time must be in the future.");
                return BadRequest(ModelState);
            }

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = (Models.Entities.TaskStatus)dto.Status,
                DueDateTime = dto.DueDateTime
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return Ok(task);
        }
    }

}
