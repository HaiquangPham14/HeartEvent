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
    public class HeartAdjustmentsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public HeartAdjustmentsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public ActionResult<IEnumerable<HeartAdjustmentDto>> GetAll(int pageIndex = 1, int pageSize = 20)
        {
            var q = _uow.HeartAdjustmentRepository.GetV2(
                includeProperties: "Admin,TargetUser,TargetTeam",
                pageIndex: pageIndex, pageSize: pageSize);

            var data = q.ProjectToType<HeartAdjustmentDto>().ToList();
            return Ok(data);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<HeartAdjustmentDto>> Create(HeartAdjustment item)
        {
            var adminIdStr = User.FindFirst("sub")?.Value ?? User.FindFirst("nameid")?.Value;
            if (int.TryParse(adminIdStr, out var adminId))
                item.AdminId = adminId;

            item.CreatedAt = DateTime.UtcNow;

            await _uow.HeartAdjustmentRepository.InsertAsync(item);
            await _uow.SaveAsync();

            var created = _uow.HeartAdjustmentRepository.GetV2(
                x => x.Id == item.Id, includeProperties: "Admin,TargetUser,TargetTeam");
            var dto = created.ProjectToType<HeartAdjustmentDto>().FirstOrDefault();
            return CreatedAtAction(nameof(GetAll), new { id = item.Id }, dto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(int id)
        {
            var exist = _uow.HeartAdjustmentRepository.GetByID(id);
            if (exist == null) return NotFound();
            _uow.HeartAdjustmentRepository.Delete(exist);
            _uow.Save();
            return NoContent();
        }
    }
}
