using Application.Common.Interfaces.TaskState;
using Application.TastState.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Queries.GetById
{
    public class GetTaskStateByIdHandler : IRequestHandler<GetTaskStateByIdRequest, TaskStateDto>
    {
        private readonly ITaskStateRepository _taskStateRepository;
        public GetTaskStateByIdHandler(ITaskStateRepository taskStateRepository)
        {
            _taskStateRepository = taskStateRepository;
        }
        public async Task<TaskStateDto> Handle(GetTaskStateByIdRequest request, CancellationToken cancellationToken)
        {
            var taskState = await _taskStateRepository.GetByIdAsync(request.Id);
            if (taskState == null)
            {
                throw new Exception($"TaskState with Id {request.Id} not found.");
            }
            return new TaskStateDto(taskState.Id, taskState.Name, taskState.Description, taskState.CreatedAt, taskState.UpdatedAt);
        }
    }
}
