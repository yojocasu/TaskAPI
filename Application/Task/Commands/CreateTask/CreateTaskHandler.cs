using Application.Common.Interfaces.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Commands.CreateTask
{
    public class CreateTaskHandler
    {
        private readonly ITaskRepository _taskRepository;

        public CreateTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async System.Threading.Tasks.Task Handle(CreateTaskRequest request)
        {
            var task = new Domain.Entities.Task
            {
                Name = request.Name,
                Description = request.Description,
                Priority = request.Priority,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                UserId = request.UserId,
                TypeId = request.TaskTypeId,
                StateId = request.TaskStateId,
                ParentId  = request.ParentTaskId,
                CreatedAt = DateTime.Now
            };
            await _taskRepository.AddAsync(task);
        }
    }
}
