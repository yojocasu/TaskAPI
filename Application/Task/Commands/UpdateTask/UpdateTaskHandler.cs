using Application.Common.Interfaces.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Commands.UpdateTask
{
    public class UpdateTaskHandler
    {
        private readonly ITaskRepository _taskRepository;

        public UpdateTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async System.Threading.Tasks.Task Handle(UpdateTaskRequest request)
        {
            var task = await _taskRepository.GetByIdAsync(request.TaskId);
            if (task == null)
            {
                throw new Exception($"Task with ID {request.TaskId} not found.");
            }

            task.Name = request.Name;
            task.Description = request.Description;
            task.StartDate = request.StartDate;
            task.EndDate = request.EndDate;
            task.Priority = request.Priority;
            task.StateId = request.TaskStateId;
            task.TypeId = request.TaskTypeId;
            task.UpdatedAt = DateTime.UtcNow;
            await _taskRepository.UpdateAsync(task);
        }
    }
}
