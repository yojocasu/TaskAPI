using Application.Common.Interfaces.Task;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Task
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TasksDbContext _context;

        public TaskRepository(TasksDbContext context)
        {
            _context = context;
        }

        public async System.Threading.Tasks.Task AddAsync(Domain.Entities.Task task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task DeleteAsync(Domain.Entities.Task task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Domain.Entities.Task>> GetAllAsync()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<Domain.Entities.Task?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FirstOrDefaultAsync(x=> x.Id == id);
        }

        public async System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetTasksByParentIdAsync(int id)
        {
            return await _context.Tasks.Where(x => x.ParentId == id).ToListAsync();
        }

        public async Task<List<Domain.Entities.Task>> GetTasksByUserId(int userId)
        {
            return await _context.Tasks.Where(x => x.UserId == userId).ToListAsync();
        }

        public async System.Threading.Tasks.Task UpdateAsync(Domain.Entities.Task task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }
    }
}
