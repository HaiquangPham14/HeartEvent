using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.DTOs;
using Repositories.Interface;
using Repositories.Models;
using Repositories.Utils;

namespace HeartEventAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public UsersController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public ActionResult<IEnumerable<UserDto>> GetAll(int pageIndex = 1, int pageSize = 20)
        {
            var q = _uow.UserRepository.GetV2(pageIndex: pageIndex, pageSize: pageSize);
            var data = q.ProjectToType<UserDto>().ToList();
            return Ok(data);
        }

        [HttpGet("{id}")]
        [Authorize]
        public ActionResult<UserDto> GetById(int id)
        {
            var q = _uow.UserRepository.GetV2(u => u.Id == id);
            var dto = q.ProjectToType<UserDto>().FirstOrDefault();
            return dto == null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<UserDto>> Create(User user)
        {
            if (!string.IsNullOrWhiteSpace(user.Password) && user.Password.Length < 60)
                user.Password = PasswordHasher.Hash(user.Password);

            await _uow.UserRepository.InsertAsync(user);
            await _uow.SaveAsync();

            var created = _uow.UserRepository.GetV2(u => u.Id == user.Id);
            var dto = created.ProjectToType<UserDto>().FirstOrDefault();
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, dto);
        }

        [HttpPut("{id}")]
        [Authorize]
        public ActionResult<UserDto> Update(int id, User update)
        {
            var exist = _uow.UserRepository.GetByID(id);
            if (exist == null) return NotFound();

            var isAdmin = User.IsInRole("admin");
            var userIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (!isAdmin && userIdStr != id.ToString()) return Forbid();

            exist.FullName = update.FullName ?? exist.FullName;
            exist.Email = update.Email ?? exist.Email;
            if (!string.IsNullOrWhiteSpace(update.Password))
                exist.Password = PasswordHasher.Hash(update.Password);
            exist.AvatarUrl = update.AvatarUrl ?? exist.AvatarUrl;
            if (isAdmin && !string.IsNullOrWhiteSpace(update.Role))
                exist.Role = update.Role;

            _uow.UserRepository.Update(exist);
            _uow.Save();

            var q = _uow.UserRepository.GetV2(u => u.Id == id);
            var dto = q.ProjectToType<UserDto>().FirstOrDefault();
            return Ok(dto);
        }

        [HttpPatch("{id}/role")]
        [Authorize(Roles = "admin")]
        public IActionResult UpdateRole(int id, [FromBody] Repositories.DTOs.UpdateRoleRequest req)
        {
            var user = _uow.UserRepository.GetByID(id);
            if (user == null) return NotFound();
            user.Role = req.Role;
            _uow.UserRepository.Update(user);
            _uow.Save();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(int id)
        {
            var user = _uow.UserRepository.GetByID(id);
            if (user == null) return NotFound();
            _uow.UserRepository.Delete(user);
            _uow.Save();
            return NoContent();
        }

        [HttpGet("users/{id}/hearts/count")]
        [Authorize]
        public IActionResult GetUserHeartsCount(int id)
        {
            var hearts = _uow.HeartRepository.GetV2(h => h.ReceiverUserId == id).Count();
            var adj = _uow.HeartAdjustmentRepository.GetV2(a => a.TargetUserId == id)
                .Select(a => a.Amount).DefaultIfEmpty(0).Sum();
            return Ok(new { userId = id, hearts, adjustments = adj, total = hearts + adj });
        }

        [HttpGet("UserSummary/{id}")]
        [Authorize]
        public IActionResult Get(int id, DateTime? from = null, DateTime? to = null)
        {
            var start = from ?? DateTime.MinValue;
            var end = to ?? DateTime.MaxValue;

            var heartsReceived = _uow.HeartRepository.GetV2(h => h.ReceiverUserId == id && h.CreatedAt >= start && h.CreatedAt <= end).Count();
            var heartsSent = _uow.HeartRepository.GetV2(h => h.SenderId == id && h.CreatedAt >= start && h.CreatedAt <= end).Count();
            var msgsReceived = _uow.MessageRepository.GetV2(m => m.ReceiverId == id && m.CreatedAt >= start && m.CreatedAt <= end).Count();
            var msgsSent = _uow.MessageRepository.GetV2(m => m.SenderId == id && m.CreatedAt >= start && m.CreatedAt <= end).Count();
            var adjustments = _uow.HeartAdjustmentRepository.GetV2(a => a.TargetUserId == id && a.CreatedAt >= start && a.CreatedAt <= end)
                                   .Select(a => a.Amount).DefaultIfEmpty(0).Sum();

            return Ok(new
            {
                userId = id,
                range = new { from = start, to = end },
                heartsReceived,
                heartsSent,
                messagesReceived = msgsReceived,
                messagesSent = msgsSent,
                adjustments,
                totalHearts = heartsReceived + adjustments
            });
        }

        [HttpGet("users/leaderboard")]
        [Authorize(Roles = "admin")]
        public IActionResult GetUsersLeaderboard(int top = 10)
        {
            var heartCounts = _uow.HeartRepository.GetV2(h => h.ReceiverUserId != null)
                .GroupBy(h => h.ReceiverUserId)
                .Select(g => new { UserId = g.Key.Value, Hearts = g.Count() });

            var adjCounts = _uow.HeartAdjustmentRepository.GetV2(a => a.TargetUserId != null)
                .GroupBy(a => a.TargetUserId)
                .Select(g => new { UserId = g.Key.Value, Adj = g.Sum(x => x.Amount) });

            var q = from u in _uow.UserRepository.GetV2()
                    join hc in heartCounts on u.Id equals hc.UserId into hcg
                    from hc in hcg.DefaultIfEmpty()
                    join ac in adjCounts on u.Id equals ac.UserId into acg
                    from ac in acg.DefaultIfEmpty()
                    select new
                    {
                        u.Id,
                        u.Username,
                        u.FullName,
                        Total = (hc != null ? hc.Hearts : 0) + (ac != null ? ac.Adj : 0)
                    };

            var data = q.OrderByDescending(x => x.Total).Take(top).ToList();
            return Ok(data);
        }

        [HttpGet("search")]
        [Authorize] 
        public ActionResult<IEnumerable<UserDto>> Search([FromQuery] string? query = null, int pageIndex = 1, int pageSize = 20)
        {
            var q = _uow.UserRepository.GetV2(pageIndex: pageIndex, pageSize: pageSize);
            if (!string.IsNullOrWhiteSpace(query))
            {
                var lower = query.ToLower();
                q = q.Where(u => (u.Username != null && u.Username.ToLower().Contains(lower))
                              || (u.FullName != null && u.FullName.ToLower().Contains(lower)));
            }
            var data = q.ProjectToType<UserDto>().ToList();
            return Ok(data);
        }
    }
}
