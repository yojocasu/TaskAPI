using Application.Common.Interfaces.TaskState;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Commands.DeleteTaskState
{
    public class DeleteTaskStateHandler
    {
        private readonly ITaskStateRepository _taskStateRepository;

        public DeleteTaskStateHandler(ITaskStateRepository taskStateRepository)
        {
            _taskStateRepository = taskStateRepository;
        }

        public async System.Threading.Tasks.Task Handle(DeleteTaskStateRequest request)
        {
            var taskState = await _taskStateRepository.GetByIdAsync(request.Id);
            if (taskState == null)
            {
                throw new Exception($"TaskState with Id {request.Id} not found.");
            }
            await _taskStateRepository.DeleteAsync(taskState);
        }
    }
}
