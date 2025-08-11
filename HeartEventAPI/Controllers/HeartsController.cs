using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.Interface;
using Repositories.Models;
using static Repositories.DTOs.ObjectDTO;

namespace HeartEventAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HeartsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public HeartsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult<IEnumerable<HeartDto>> GetAll(int pageIndex = 1, int pageSize = 20)
        {
            var q = _uow.HeartRepository.GetV2(
                includeProperties: "Sender,ReceiverUser,ReceiverTeam",
                pageIndex: pageIndex, pageSize: pageSize);

            var data = q.ProjectToType<HeartDto>().ToList();
            return Ok(data);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<HeartDto>> Create(Heart heart)
        {
            var isAdmin = User.IsInRole("admin");
            var userIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (!isAdmin && int.TryParse(userIdStr, out var userId))
            {
                heart.SenderId = userId;
            }

            heart.CreatedAt = DateTime.UtcNow;
            await _uow.HeartRepository.InsertAsync(heart);
            await _uow.SaveAsync();

            var created = _uow.HeartRepository.GetV2(
                h => h.Id == heart.Id, includeProperties: "Sender,ReceiverUser,ReceiverTeam");
            var dto = created.ProjectToType<HeartDto>().FirstOrDefault();
            return CreatedAtAction(nameof(GetAll), new { id = heart.Id }, dto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(int id)
        {
            var exist = _uow.HeartRepository.GetByID(id);
            if (exist == null) return NotFound();
            _uow.HeartRepository.Delete(exist);
            _uow.Save();
            return NoContent();
        }
    }
}
