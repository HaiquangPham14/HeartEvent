using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.DTOs
{
    public class ObjectDTO
    {
        public record UserBriefDto(int Id, string Username, string FullName);
        public record TeamBriefDto(int Id, string Name);

        public record HeartDto(
            int Id,
            DateTime? CreatedAt,
            UserBriefDto Sender,
            UserBriefDto? ReceiverUser,
            TeamBriefDto? ReceiverTeam
        );

        public record MessageDto(
            int Id,
            string Content,
            bool? IsRead,
            DateTime? CreatedAt,
            UserBriefDto Sender,
            UserBriefDto Receiver
        );

        public record NotificationDto(
            int Id,
            string Title,
            string Content,
            DateTime? ScheduledTime,
            DateTime? SentAt,
            DateTime? CreatedAt,
            UserBriefDto Sender
        );

        public record HeartAdjustmentDto(
            int Id,
            int Amount,
            string? Reason,
            DateTime? CreatedAt,
            UserBriefDto Admin,
            UserBriefDto? TargetUser,
            TeamBriefDto? TargetTeam
        );
    }
}
