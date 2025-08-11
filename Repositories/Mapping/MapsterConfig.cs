using Mapster;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Repositories.DTOs.ObjectDTO;

namespace Repositories.Mapping
{
    public class MapsterConfig
    {
        public static void Register(TypeAdapterConfig config)
        {
            config.NewConfig<User, UserBriefDto>();
            config.NewConfig<Team, TeamBriefDto>();

            config.NewConfig<Heart, HeartDto>()
                  .Map(dest => dest.Sender, src => src.Sender);
                  //.Map(dest => dest.ReceiverUser, src => src.ReceiverUser)
                  //.Map(dest => dest.ReceiverTeam, src => src.ReceiverTeam);

            config.NewConfig<Message, MessageDto>()
                  .Map(dest => dest.Sender, src => src.Sender)
                  .Map(dest => dest.Receiver, src => src.Receiver);

            config.NewConfig<Notification, NotificationDto>()
                  .Map(dest => dest.Sender, src => src.Sender);

            config.NewConfig<HeartAdjustment, HeartAdjustmentDto>()
                  .Map(dest => dest.Admin, src => src.Admin)
                  .Map(dest => dest.TargetUser, src => src.TargetUser)
                  .Map(dest => dest.TargetTeam, src => src.TargetTeam);
        }
    }
}
