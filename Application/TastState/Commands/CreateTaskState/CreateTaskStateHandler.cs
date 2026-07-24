using Application.Common.Interfaces.TaskState;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Commands.CreateTaskState
{
    public class CreateTaskStateHandler : IRequestHandler<CreateTaskStateRequest, Unit>
    {
        private readonly ITaskStateRepository _taskStateRepository;
        public CreateTaskStateHandler(ITaskStateRepository taskStateRepository)
        {
            _taskStateRepository = taskStateRepository;
        }
        public async System.Threading.Tasks.Task<Unit> Handle(CreateTaskStateRequest request,CancellationToken cancellationToken)
        {
            var taskState = new Domain.Entities.TaskState
            {
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };
            await _taskStateRepository.AddAsync(taskState);
            return Unit.Value;
        }
    }
}
