using Application.Common.Interfaces.TaskType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Commands.CreateTaskType
{
    public class CreateTaskTypeHandler
    {
        private readonly ITaskTypeRepository _taskTypeRepository;
        public CreateTaskTypeHandler(ITaskTypeRepository taskTypeRepository)
        {
            _taskTypeRepository = taskTypeRepository;
        }
        public async System.Threading.Tasks.Task Handle(CreateTaskTypeRequest request)
        {
            var taskType = new Domain.Entities.TaskType
            {
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };
            await _taskTypeRepository.AddAsync(taskType);
        }
    }
}
