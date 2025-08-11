using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.DTOs;
using Repositories.Interface;
using Repositories.Models;

namespace HeartEventAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public TeamsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult<IEnumerable<TeamDto>> GetAll(int pageIndex = 1, int pageSize = 20)
        {
            var q = _uow.TeamRepository.GetV2(pageIndex: pageIndex, pageSize: pageSize);
            var data = q.ProjectToType<TeamDto>().ToList();
            return Ok(data);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public ActionResult<TeamDto> GetById(int id)
        {
            var q = _uow.TeamRepository.GetV2(t => t.Id == id);
            var dto = q.ProjectToType<TeamDto>().FirstOrDefault();
            return dto == null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<TeamDto>> Create(Team team)
        {
            await _uow.TeamRepository.InsertAsync(team);
            await _uow.SaveAsync();

            var created = _uow.TeamRepository.GetV2(t => t.Id == team.Id);
            var dto = created.ProjectToType<TeamDto>().FirstOrDefault();
            return CreatedAtAction(nameof(GetById), new { id = team.Id }, dto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public ActionResult<TeamDto> Update(int id, Team update)
        {
            var exist = _uow.TeamRepository.GetByID(id);
            if (exist == null) return NotFound();
            exist.Name = update.Name ?? exist.Name;
            exist.Description = update.Description ?? exist.Description;
            exist.HeartCount = update.HeartCount ?? exist.HeartCount;

            _uow.TeamRepository.Update(exist);
            _uow.Save();

            var q = _uow.TeamRepository.GetV2(t => t.Id == id);
            var dto = q.ProjectToType<TeamDto>().FirstOrDefault();
            return Ok(dto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(int id)
        {
            var exist = _uow.TeamRepository.GetByID(id);
            if (exist == null) return NotFound();
            _uow.TeamRepository.Delete(exist);
            _uow.Save();
            return NoContent();
        }

        [HttpGet("teams/{id}/hearts/count")]
        [Authorize]
        public IActionResult GetTeamHeartsCount(int id)
        {
            var hearts = _uow.HeartRepository.GetV2(h => h.ReceiverTeamId == id).Count();
            var adj = _uow.HeartAdjustmentRepository.GetV2(a => a.TargetTeamId == id)
                .Select(a => a.Amount).DefaultIfEmpty(0).Sum();
            return Ok(new { teamId = id, hearts, adjustments = adj, total = hearts + adj });
        }

        [HttpGet("teams/leaderboard")]
        [AllowAnonymous]
        public IActionResult GetTeamsLeaderboard(int top = 10)
        {
            var heartCounts = _uow.HeartRepository.GetV2(h => h.ReceiverTeamId != null)
                .GroupBy(h => h.ReceiverTeamId)
                .Select(g => new { TeamId = g.Key.Value, Hearts = g.Count() });

            var adjCounts = _uow.HeartAdjustmentRepository.GetV2(a => a.TargetTeamId != null)
                .GroupBy(a => a.TargetTeamId)
                .Select(g => new { TeamId = g.Key.Value, Adj = g.Sum(x => x.Amount) });

            var q = from t in _uow.TeamRepository.GetV2()
                    join hc in heartCounts on t.Id equals hc.TeamId into hcg
                    from hc in hcg.DefaultIfEmpty()
                    join ac in adjCounts on t.Id equals ac.TeamId into acg
                    from ac in acg.DefaultIfEmpty()
                    select new
                    {
                        t.Id,
                        t.Name,
                        Total = (hc != null ? hc.Hearts : 0) + (ac != null ? ac.Adj : 0)
                    };

            var data = q.OrderByDescending(x => x.Total).Take(top).ToList();
            return Ok(data);
        }
    }
}
