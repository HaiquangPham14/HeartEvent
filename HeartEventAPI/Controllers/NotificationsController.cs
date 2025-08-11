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
    public class NotificationsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public NotificationsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public ActionResult<IEnumerable<NotificationDto>> GetAll(int pageIndex = 1, int pageSize = 20)
        {
            var q = _uow.NotificationRepository.GetV2(
                includeProperties: "Sender",
                pageIndex: pageIndex, pageSize: pageSize);

            var data = q.ProjectToType<NotificationDto>().ToList();
            return Ok(data);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<NotificationDto>> Create(Notification n)
        {
            var adminIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (int.TryParse(adminIdStr, out var adminId)) n.SenderId = adminId;

            n.CreatedAt = DateTime.UtcNow;

            await _uow.NotificationRepository.InsertAsync(n);
            await _uow.SaveAsync();

            var created = _uow.NotificationRepository.GetV2(x => x.Id == n.Id, includeProperties: "Sender");
            var dto = created.ProjectToType<NotificationDto>().FirstOrDefault();
            return CreatedAtAction(nameof(GetAll), new { id = n.Id }, dto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public ActionResult<NotificationDto> Update(int id, Notification update)
        {
            var exist = _uow.NotificationRepository.GetByID(id);
            if (exist == null) return NotFound();

            exist.Title = update.Title ?? exist.Title;
            exist.Content = update.Content ?? exist.Content;
            exist.ScheduledTime = update.ScheduledTime ?? exist.ScheduledTime;
            exist.SentAt = update.SentAt ?? exist.SentAt;

            _uow.NotificationRepository.Update(exist);
            _uow.Save();

            var q = _uow.NotificationRepository.GetV2(x => x.Id == id, includeProperties: "Sender");
            var dto = q.ProjectToType<NotificationDto>().FirstOrDefault();
            return Ok(dto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(int id)
        {
            var exist = _uow.NotificationRepository.GetByID(id);
            if (exist == null) return NotFound();
            _uow.NotificationRepository.Delete(exist);
            _uow.Save();
            return NoContent();
        }

        [HttpGet("public")]
        [AllowAnonymous] 
        public ActionResult<IEnumerable<NotificationDto>> PublicList()
        {
            var now = DateTime.UtcNow;
            var q = _uow.NotificationRepository.GetV2(
                n => (n.SentAt != null) || (n.ScheduledTime != null && n.ScheduledTime <= now),
                includeProperties: "Sender"
            );
            var data = q.ProjectToType<NotificationDto>().OrderByDescending(x => x.SentAt ?? x.ScheduledTime).ToList();
            return Ok(data);
        }
    }
}
