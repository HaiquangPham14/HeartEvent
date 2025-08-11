using Microsoft.EntityFrameworkCore;
using Repositories.Interface;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Implement
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HeartEventDbContext _context;
        private IGenericRepository<Heart> heartRepository;

        private IGenericRepository<HeartAdjustment> heartAdjustmentRepository;

        private IGenericRepository<Team> teamRepository;

        private IGenericRepository<Notification> notificationRepository;

        private IGenericRepository<Message> messageRepository;

        private IGenericRepository<User> userRepository;
        public IGenericRepository<Heart> HeartRepository
        {
            get
            {
                return heartRepository ??= new GenericRepository<Heart>(_context);
            }
        }
        public IGenericRepository<Notification> NotificationRepository
        {
            get
            {
                return notificationRepository ??= new GenericRepository<Notification>(_context);
            }
        }
        public UnitOfWork(HeartEventDbContext context)
        {
            _context = context;
        }
        public IGenericRepository<HeartAdjustment> HeartAdjustmentRepository
        {
            get
            {
                return heartAdjustmentRepository ??= new GenericRepository<HeartAdjustment>(_context);
            }
        }

        public IGenericRepository<Team> TeamRepository {
            get
            {
                return teamRepository ??= new GenericRepository<Team>(_context);
            }
        }

        public IGenericRepository<Message> MessageRepository {
            get
            {
                return messageRepository ??= new GenericRepository<Message>(_context);
            }
        }

        public IGenericRepository<User> UserRepository
        {
            get
            {
                return userRepository ??= new GenericRepository<User>(_context);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
        //chat 
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        //
        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
                disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
