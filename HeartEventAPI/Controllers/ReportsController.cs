using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.Interface;

namespace HeartEventAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class ReportsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        public ReportsController(IUnitOfWork uow) => _uow = uow;

        [HttpGet("export/teams")]
        public IActionResult ExportTeams()
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Teams");
            ws.Cell(1, 1).Value = "TeamId";
            ws.Cell(1, 2).Value = "TeamName";
            ws.Cell(1, 3).Value = "Hearts";
            ws.Cell(1, 4).Value = "Adjustments";
            ws.Cell(1, 5).Value = "Total";

            var heartByTeam = _uow.HeartRepository.GetV2(h => h.ReceiverTeamId != null)
                .GroupBy(h => h.ReceiverTeamId!.Value)
                .Select(g => new { TeamId = g.Key, Hearts = g.Count() })
                .ToDictionary(x => x.TeamId, x => x.Hearts);

            // Tính trước adjustments theo team (dictionary)
            var adjByTeam = _uow.HeartAdjustmentRepository.GetV2(a => a.TargetTeamId != null)
                .GroupBy(a => a.TargetTeamId!.Value)
                .Select(g => new { TeamId = g.Key, Adj = g.Sum(z => z.Amount) })
                .ToDictionary(x => x.TeamId, x => x.Adj);

            // Lấy danh sách team rồi map trên memory (OK cho export/report)
            var teams = _uow.TeamRepository.GetV2().ToList();

            var data = teams.Select(t => new
            {
                t.Id,
                t.Name,
                Hearts = heartByTeam.TryGetValue(t.Id, out var h) ? h : 0,
                Adjustments = adjByTeam.TryGetValue(t.Id, out var a) ? a : 0,
                Total = (heartByTeam.TryGetValue(t.Id, out h) ? h : 0) + (adjByTeam.TryGetValue(t.Id, out a) ? a : 0)
            }).ToList();

            int row = 2;
            foreach (var i in data)
            {
                ws.Cell(row, 1).Value = i.Id;
                ws.Cell(row, 2).Value = i.Name;
                ws.Cell(row, 3).Value = i.Hearts;
                ws.Cell(row, 4).Value = i.Adjustments;
                ws.Cell(row, 5).Value = i.Hearts + i.Adjustments;
                row++;
            }

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"teams_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
        }

        [HttpGet("export/users")]
        public IActionResult ExportUsers()
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Users");
            ws.Cell(1, 1).Value = "UserId";
            ws.Cell(1, 2).Value = "Username";
            ws.Cell(1, 3).Value = "FullName";
            ws.Cell(1, 4).Value = "HeartsReceived";
            ws.Cell(1, 5).Value = "Adjustments";
            ws.Cell(1, 6).Value = "TotalHearts";
            ws.Cell(1, 7).Value = "MessagesSent";
            ws.Cell(1, 8).Value = "MessagesReceived";

            // Hearts nhận theo user
            var heartsByUser = _uow.HeartRepository.GetV2(h => h.ReceiverUserId != null)
                .GroupBy(h => h.ReceiverUserId!.Value)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.UserId, x => x.Count);

            // Adjustments theo user
            var adjByUser = _uow.HeartAdjustmentRepository.GetV2(a => a.TargetUserId != null)
                .GroupBy(a => a.TargetUserId!.Value)
                .Select(g => new { UserId = g.Key, Sum = g.Sum(z => z.Amount) })
                .ToDictionary(x => x.UserId, x => x.Sum);

            // Messages sent/received theo user
            var sentByUser = _uow.MessageRepository.GetV2()
                .GroupBy(m => m.SenderId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.UserId, x => x.Count);

            var recvByUser = _uow.MessageRepository.GetV2()
                .GroupBy(m => m.ReceiverId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.UserId, x => x.Count);

            // Lấy users rồi ghép số liệu
            var users = _uow.UserRepository.GetV2().ToList();

            var data = users.Select(u =>
            {
                heartsByUser.TryGetValue(u.Id, out var hr);
                adjByUser.TryGetValue(u.Id, out var adj);
                sentByUser.TryGetValue(u.Id, out var ms);
                recvByUser.TryGetValue(u.Id, out var mr);

                return new
                {
                    u.Id,
                    u.Username,
                    u.FullName,
                    HeartsReceived = hr,
                    Adjustments = adj,
                    MessagesSent = ms,
                    MessagesReceived = mr,
                    TotalHearts = hr + adj
                };
            }).ToList();


            int row = 2;
            foreach (var i in data)
            {
                ws.Cell(row, 1).Value = i.Id;
                ws.Cell(row, 2).Value = i.Username;
                ws.Cell(row, 3).Value = i.FullName;
                ws.Cell(row, 4).Value = i.HeartsReceived;
                ws.Cell(row, 5).Value = i.Adjustments;
                ws.Cell(row, 6).Value = i.HeartsReceived + i.Adjustments;
                ws.Cell(row, 7).Value = i.MessagesSent;
                ws.Cell(row, 8).Value = i.MessagesReceived;
                row++;
            }

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"users_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
        }
    }

}
