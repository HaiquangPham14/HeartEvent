using Microsoft.VisualBasic;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Heart> HeartRepository { get; }
        IGenericRepository<HeartAdjustment> HeartAdjustmentRepository { get; }
        IGenericRepository<Team> TeamRepository { get; }
        IGenericRepository<Notification> NotificationRepository { get; }
        
        IGenericRepository<Message> MessageRepository { get; }
       
        IGenericRepository<User> UserRepository { get; }
        

        void Save();
        Task SaveAsync();
    }
}
