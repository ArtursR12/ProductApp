using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Controllers
{

    [ApiController]
    [Route("api/audit")]
    [Authorize(Roles = "admin")]
    public class AuditController : ControllerBase
    {
        private readonly ApplicationDbContext _ctx;
        public AuditController(ApplicationDbContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var q = _ctx.ProductAudits.AsNoTracking().AsQueryable();
            if (from.HasValue) q = q.Where(a => a.ChangedAtUtc >= from.Value.ToUniversalTime());
            if (to.HasValue) q = q.Where(a => a.ChangedAtUtc <= to.Value.ToUniversalTime());
            var items = await q.OrderByDescending(a => a.ChangedAtUtc).ToListAsync();
            return Ok(items);
        }
    }
}
