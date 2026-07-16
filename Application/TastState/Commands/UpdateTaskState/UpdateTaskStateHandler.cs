using Application.Common.Interfaces.TaskState;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Commands.UpdateTaskState
{
    public class UpdateTaskStateHandler
    {
        private readonly ITaskStateRepository _taskStateRepository;
        public UpdateTaskStateHandler(ITaskStateRepository taskStateRepository)
        {
            _taskStateRepository = taskStateRepository;
        }
        public async System.Threading.Tasks.Task Handle(UpdateTaskStateRequest request)
        {
            var taskState = await _taskStateRepository.GetByIdAsync(request.Id);
            if (taskState == null)
            {
                throw new Exception($"Task state with id {request.Id} not found.");
            }
            taskState.Name = request.Name;
            taskState.Description = request.Description;
            taskState.UpdatedAt = DateTime.UtcNow;
            await _taskStateRepository.UpdateAsync(taskState);
        }
    }
}
