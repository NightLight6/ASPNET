using Microsoft.AspNetCore.Mvc;
using Schedule_Pr_23._101_fi.Data;
using Schedule_Pr_23._101_fi.Models;
using Schedule_Pr_23._101_fi.Services;
using Microsoft.EntityFrameworkCore;

namespace Schedule_Pr_23._101_fi.Controllers
{
    [ApiController]
    [Route("api/schedule")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _service;
        public ScheduleController(IScheduleService service, AppDbContext db)
        {
            _service = service;
        }
        [HttpGet("group/{groupName}")]
        public async Task<IActionResult> GetSchedule(string groupName, DateTime start, DateTime end)
        {
            // Вызываем бизнес-логику из сервиса
            var result = await _service.GetScheduleForGroup(groupName, start.Date, end.Date);
            // Возвращаем результат со статусом 200 OK
            return Ok(result);
        }
        [HttpGet("groups")]
        public async Task<ActionResult<List<string>>> GetGroups()
        {
            var groups = await _service.GetAllGroupNames();
            return Ok(groups);
        }
    }
}
