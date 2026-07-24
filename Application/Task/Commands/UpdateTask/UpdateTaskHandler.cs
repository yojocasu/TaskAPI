using Application.Common.Interfaces.Task;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Commands.UpdateTask
{
    public class UpdateTaskHandler : IRequestHandler<UpdateTaskRequest, Unit>
    {
        private readonly ITaskRepository _taskRepository;

        public UpdateTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async System.Threading.Tasks.Task<Unit> Handle(UpdateTaskRequest request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(request.Id);
            if (task == null)
            {
                throw new Exception($"Task with ID {request.Id} not found.");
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
            return Unit.Value;
        }
    }
}
