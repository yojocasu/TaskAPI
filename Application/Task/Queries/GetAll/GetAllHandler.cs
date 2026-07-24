using Application.Common.Interfaces.Task;
using Application.Task.DTOs;
using Application.TaskType.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Queries.GetAll
{
    public class GetAllHandler : IRequestHandler<GetAllTasksRequest, List<TaskDto>>
    {
        private readonly ITaskRepository _taskRepository;

        public GetAllHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<List<TaskDto>> Handle(GetAllTasksRequest request, CancellationToken cancellationToken)
        {
            var tasks = await _taskRepository.GetAllAsync();

            return tasks.Select(task => new TaskDto(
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
            )).ToList();
        }
    }
}
