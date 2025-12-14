using AuthSampleToken.Data;
using AuthSampleToken.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthSampleToken.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _ctx;
        public UserController(ApplicationDbContext ctx)
        {
            _ctx = ctx;
        }
        [HttpGet]
        public IActionResult Get([FromQuery] string search = "", int page = 1, int pageSize = 5)
        {
            var q = _ctx.Users.AsQueryable();
            if (!string.IsNullOrEmpty(search)) q = q.Where(u => u.Username.Contains(search));
            var total = q.Count();
            var users = q.Skip((page - 1) * pageSize).Take(pageSize).Select(u => new { u.Id, u.Username, u.Role }).ToList();
            return Ok(new { total, users });
        }
        [HttpGet("stats")]
        public IActionResult Stats()
        {
            var g = _ctx.Users.GroupBy(u => u.Role).Select(x => new { Role = x.Key, Count = x.Count() }).ToList();
            return Ok(g);
        }
        [HttpPost]
        public IActionResult Create([FromBody] User m)
        {
            if (_ctx.Users.Any(u => u.Username == m.Username)) return BadRequest("exists");
            m.Password = BCrypt.Net.BCrypt.HashPassword(m.Password);
            _ctx.Users.Add(m);
            _ctx.SaveChanges();
            return Ok();
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] User m)
        {
            var u = _ctx.Users.Find(id);
            if (u == null) return NotFound();

            if (int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0") == id)
                return BadRequest("Cannot delete/mutate yourself");

            u.Role = m.Role; 
            _ctx.SaveChanges();
            return Ok();
        }
        [HttpPut("{id}/role")]
        public IActionResult UpdateRole(int id, [FromBody] UpdateRoleModel model)
        {
            var user = _ctx.Users.Find(id);
            if (user == null) return NotFound();

            user.Role = model.Role;
            _ctx.SaveChanges();

            return Ok(new { message = "Role updated" });
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var u = _ctx.Users.Find(id);

            if (u == null) return NotFound();

            var me = User.Identity?.Name;

            if (u.Username == me) return BadRequest("Cannot delete yourself");

            _ctx.Users.Remove(u);
            _ctx.SaveChanges();

            return Ok();
        }
        [HttpPost("{id}/reset-password")]
        public IActionResult Reset(int id)
        {
            var u = _ctx.Users.Find(id);
            if (u == null) return NotFound();
            var newPw = "123456";
            u.Password = BCrypt.Net.BCrypt.HashPassword(newPw);
            _ctx.SaveChanges();
            return Ok(new { message = $"New password: {newPw}" });
        }
    }
}
