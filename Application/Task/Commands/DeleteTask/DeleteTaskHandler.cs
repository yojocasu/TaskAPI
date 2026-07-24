using Application.Common.Interfaces.Task;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Application.Task.Commands.DeleteTask
{
    public class DeleteTaskHandler : IRequestHandler<DeleteTaskRequest, Unit>
    {
        private readonly ITaskRepository _taskRepository;
        public DeleteTaskHandler(ITaskRepository taskRepository) 
        {
            _taskRepository = taskRepository;
        }
        public async System.Threading.Tasks.Task<Unit> Handle(DeleteTaskRequest request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(request.Id);
            if (task == null)
            {
                throw new Exception($"Task with ID {request.Id} not found.");
            }
            await _taskRepository.DeleteAsync(task);
            return Unit.Value;
        }
    }
}
