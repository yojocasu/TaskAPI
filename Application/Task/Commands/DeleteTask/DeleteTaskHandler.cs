using Application.Common.Interfaces.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Application.Task.Commands.DeleteTask
{
    public class DeleteTaskHandler
    {
        private readonly ITaskRepository _taskRepository;
        public DeleteTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }
        public async System.Threading.Tasks.Task Handle(DeleteTaskRequest request)
        {
            var task = await _taskRepository.GetByIdAsync(request.TaskId);
            if (task == null)
            {
                throw new Exception($"Task with ID {request.TaskId} not found.");
            }
            await _taskRepository.DeleteAsync(task);
        }
    }
}
