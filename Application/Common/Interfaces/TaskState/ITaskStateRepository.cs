using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskStateEntity = Domain.Entities.TaskState;

namespace Application.Common.Interfaces.TaskState
{
    public interface ITaskStateRepository
    {
        System.Threading.Tasks.Task<TaskStateEntity?> GetByIdAsync(int id);
        System.Threading.Tasks.Task<List<TaskStateEntity>> GetAllAsync();
        System.Threading.Tasks.Task AddAsync(TaskStateEntity task);
        System.Threading.Tasks.Task UpdateAsync(TaskStateEntity task);
        System.Threading.Tasks.Task DeleteAsync(TaskStateEntity task);
    }
}
