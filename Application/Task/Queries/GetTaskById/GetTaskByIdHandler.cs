using Application.Common.Interfaces.Task;
using Application.Task.DTOs;
using Application.Task.Queries.GetByIdAsync;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Queries.GetTaskById
{
    public class GetTaskByIdHandler : IRequestHandler<GetTaskByIdRequest, TaskDto>
    {
        private readonly ITaskRepository _taskRepository;
        public GetTaskByIdHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }
        public async Task<TaskDto?> Handle(GetTaskByIdRequest request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetByIdAsync(request.Id);
            if (task == null)
            {
                return null;
            }
            return new TaskDto(
                            task.Id,
                            task.Name,
                            task.Description,
                            task.Priority,
                            task.StartDate,
                            task.EndDate,
                            task.UserId,
                            task.TypeId,
                            task.StateId,
                            task.ParentId,
                            task.CreatedAt,
                            task.UpdatedAt
                        );
        }
    }
}
