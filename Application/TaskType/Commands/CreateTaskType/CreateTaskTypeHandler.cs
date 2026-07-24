using Application.Common.Interfaces.TaskType;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Commands.CreateTaskType
{
    public class CreateTaskTypeHandler : IRequestHandler<CreateTaskTypeRequest, Unit>
    {
        private readonly ITaskTypeRepository _taskTypeRepository;
        public CreateTaskTypeHandler(ITaskTypeRepository taskTypeRepository)
        {
            _taskTypeRepository = taskTypeRepository;
        }
        public async System.Threading.Tasks.Task<Unit> Handle(CreateTaskTypeRequest request, CancellationToken cancellationToken)
        {
            var taskType = new Domain.Entities.TaskType
            {
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };
            await _taskTypeRepository.AddAsync(taskType);
            return Unit.Value;
        }
    }
}
