using Application.Common.Interfaces.TaskType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Commands.DeleteTaskType
{
    public class DeleteTaskTypeHandler
    {
        private readonly ITaskTypeRepository _taskTypeRepository;
        public DeleteTaskTypeHandler(ITaskTypeRepository taskTypeRepository)
        {
            _taskTypeRepository = taskTypeRepository;
        }
        public async System.Threading.Tasks.Task Handle(DeleteTaskTypeRequest request)
        {
            var taskType = await _taskTypeRepository.GetByIdAsync(request.Id);
            if (taskType == null)
            {
                throw new Exception($"Task type with ID {request.Id} not found.");
            }
            await _taskTypeRepository.DeleteAsync(taskType);
        }
    }
}
