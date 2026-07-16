using Application.Common.Interfaces.TaskType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Commands.UpdateTaskType
{
    public class UpdateTaskTypeHandler
    { 
        private readonly ITaskTypeRepository _taskTypeRepository;
        public UpdateTaskTypeHandler(ITaskTypeRepository taskTypeRepository)
        {
            _taskTypeRepository = taskTypeRepository;
        }
        public async System.Threading.Tasks.Task Handle(UpdateTaskTypeRequest request)
        {
            var taskType = await _taskTypeRepository.GetByIdAsync(request.Id);
            if (taskType == null)
            {
                throw new Exception($"Task type with id {request.Id} not found.");
            }
            taskType.Name = request.Name;
            taskType.Description = request.Description;
            taskType.UpdatedAt = DateTime.UtcNow;
            await _taskTypeRepository.UpdateAsync(taskType);
        }
    }
}
