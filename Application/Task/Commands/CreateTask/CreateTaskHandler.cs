using Application.Common.Interfaces.Task;
using Application.Task.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Commands.CreateTask
{
    public class CreateTaskHandler : IRequestHandler<CreateTaskRequest, Unit>
    {
        private readonly ITaskRepository _taskRepository;

        public CreateTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async System.Threading.Tasks.Task<Unit> Handle(CreateTaskRequest request, CancellationToken cancellationToken)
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
            return Unit.Value;
        }

    }
}
