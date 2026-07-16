using Application.Common.Interfaces.Task;
using Application.Task.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Queries.GetTasksByParentId
{
    public class GetTasksByParentIdHandler
    {
        private readonly ITaskRepository _taskRepository;
        public GetTasksByParentIdHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }
        public async Task<List<TaskDto>> Handle(GetTasksByParentIdRequest request)
        {
            var tasks = await _taskRepository.GetTasksByParentIdAsync(request.parentId);
            if (tasks == null || !tasks.Any())
            {
                return new List<TaskDto>();
            }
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
