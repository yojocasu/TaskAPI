using Application.Common.Interfaces.TaskState;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Commands.DeleteTaskState
{
    public class DeleteTaskStateHandler : IRequestHandler<DeleteTaskStateRequest, Unit>
    {
        private readonly ITaskStateRepository _taskStateRepository;

        public DeleteTaskStateHandler(ITaskStateRepository taskStateRepository)
        {
            _taskStateRepository = taskStateRepository;
        }

        public async System.Threading.Tasks.Task<Unit> Handle(DeleteTaskStateRequest request, CancellationToken cancellationToken)
        {
            var taskState = await _taskStateRepository.GetByIdAsync(request.Id);
            if (taskState == null)
            {
                throw new Exception($"TaskState with Id {request.Id} not found.");
            }
            await _taskStateRepository.DeleteAsync(taskState);
            return Unit.Value;
        }
    }
}
