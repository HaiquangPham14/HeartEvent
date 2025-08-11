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
    public class MessagesController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public MessagesController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet("inbox")]
        [Authorize]
        public ActionResult<IEnumerable<MessageDto>> GetInbox(int pageIndex = 1, int pageSize = 20)
        {
            var userIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (!int.TryParse(userIdStr, out var uid)) return Unauthorized();

            var q = _uow.MessageRepository.GetV2(
                m => m.ReceiverId == uid,
                includeProperties: "Sender,Receiver",
                pageIndex: pageIndex, pageSize: pageSize);

            var data = q.ProjectToType<MessageDto>().ToList();
            return Ok(data);
        }

        [HttpGet("sent")]
        [Authorize]
        public ActionResult<IEnumerable<MessageDto>> GetSent(int pageIndex = 1, int pageSize = 20)
        {
            var userIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (!int.TryParse(userIdStr, out var uid)) return Unauthorized();

            var q = _uow.MessageRepository.GetV2(
                m => m.SenderId == uid,
                includeProperties: "Sender,Receiver",
                pageIndex: pageIndex, pageSize: pageSize);

            var data = q.ProjectToType<MessageDto>().ToList();
            return Ok(data);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<MessageDto>> Send(Message msg)
        {
            var userIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (!int.TryParse(userIdStr, out var uid)) return Unauthorized();

            msg.SenderId = uid;
            msg.CreatedAt = DateTime.UtcNow;
            msg.IsRead = false;

            await _uow.MessageRepository.InsertAsync(msg);
            await _uow.SaveAsync();

            var created = _uow.MessageRepository.GetV2(
                m => m.Id == msg.Id, includeProperties: "Sender,Receiver");
            var dto = created.ProjectToType<MessageDto>().FirstOrDefault();
            return CreatedAtAction(nameof(GetInbox), new { id = msg.Id }, dto);
        }

        [HttpPatch("{id}/read")]
        [Authorize]
        public IActionResult MarkRead(int id)
        {
            var msg = _uow.MessageRepository.GetByID(id);
            if (msg == null) return NotFound();

            var userIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (!int.TryParse(userIdStr, out var uid)) return Unauthorized();
            if (msg.ReceiverId != uid) return Forbid();

            msg.IsRead = true;
            _uow.MessageRepository.Update(msg);
            _uow.Save();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            var msg = _uow.MessageRepository.GetByID(id);
            if (msg == null) return NotFound();

            var userIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (!int.TryParse(userIdStr, out var uid)) return Unauthorized();
            if (msg.SenderId != uid && msg.ReceiverId != uid && !User.IsInRole("admin")) return Forbid();

            _uow.MessageRepository.Delete(msg);
            _uow.Save();
            return NoContent();
        }
    }
}
