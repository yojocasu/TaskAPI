using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using TaskTypeEntity = Domain.Entities.TaskType;
namespace Application.Common.Interfaces.TaskType
{
    public interface ITaskTypeRepository
    {

        System.Threading.Tasks.Task<TaskTypeEntity?> GetByIdAsync(int id);
        System.Threading.Tasks.Task<List<TaskTypeEntity>> GetAllAsync();
        System.Threading.Tasks.Task AddAsync(TaskTypeEntity task);
        System.Threading.Tasks.Task UpdateAsync(TaskTypeEntity task);
        System.Threading.Tasks.Task DeleteAsync(TaskTypeEntity task);
    }
}
