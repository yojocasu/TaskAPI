using Application.Common.Interfaces.TaskType;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.TaskType
{
    public class TaskTypeRepository : ITaskTypeRepository
    {
        private readonly TasksDbContext _context;

        public TaskTypeRepository(TasksDbContext context)
        {
            _context = context;
        }

        public async System.Threading.Tasks.Task AddAsync(Domain.Entities.TaskType task)
        {
            _context.TaskTypes.Add(task);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task DeleteAsync(Domain.Entities.TaskType task)
        {
            _context.TaskTypes.Remove(task);    
            await _context.SaveChangesAsync();
        }

        public async Task<List<Domain.Entities.TaskType>> GetAllAsync()
        {
            return await _context.TaskTypes.ToListAsync();
        }

        public async Task<Domain.Entities.TaskType?> GetByIdAsync(int id)
        {
            return await _context.TaskTypes.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async System.Threading.Tasks.Task UpdateAsync(Domain.Entities.TaskType task)
        {
            _context.TaskTypes.Update(task);
            await _context.SaveChangesAsync();
        }
    }
}
