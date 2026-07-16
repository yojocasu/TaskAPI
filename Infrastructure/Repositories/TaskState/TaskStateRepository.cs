using Application.Common.Interfaces.TaskState;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.TaskState
{
    public class TaskStateRepository: ITaskStateRepository
    {
        private readonly TasksDbContext _context;
        public TaskStateRepository(TasksDbContext context) {
            _context = context;
        }

        public async System.Threading.Tasks.Task AddAsync(Domain.Entities.TaskState task)
        {
            _context.TaskStates.Add(task);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task DeleteAsync(Domain.Entities.TaskState task)
        {
            _context.TaskStates.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Domain.Entities.TaskState>> GetAllAsync()
        {
           return await _context.TaskStates.ToListAsync();
        }

        public async Task<Domain.Entities.TaskState?> GetByIdAsync(int id)
        {
            return await _context.TaskStates.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async System.Threading.Tasks.Task UpdateAsync(Domain.Entities.TaskState task)
        {
            _context.TaskStates.Update(task);
            await _context.SaveChangesAsync();
        }
    }
}
