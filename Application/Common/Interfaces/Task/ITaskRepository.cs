using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskEntity = Domain.Entities.Task;

namespace Application.Common.Interfaces.Task
{
    public interface ITaskRepository
    {
        System.Threading.Tasks.Task<TaskEntity?> GetByIdAsync(int id);
        System.Threading.Tasks.Task<List<TaskEntity>> GetTasksByParentIdAsync(int id);
        System.Threading.Tasks.Task<List<TaskEntity>> GetAllAsync();
        System.Threading.Tasks.Task AddAsync(TaskEntity task);
        System.Threading.Tasks.Task UpdateAsync(TaskEntity task);
        System.Threading.Tasks.Task DeleteAsync(TaskEntity task);
        System.Threading.Tasks.Task<List<TaskEntity>> GetTasksByUserId(int userId);

    }
}
