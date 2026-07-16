using Application.Common.Interfaces.TaskType;
using Application.TaskType.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Queries.GetAll
{
    public class GetAllTaskTypesHandler
    {
        private readonly ITaskTypeRepository _taskTypeRepository;
        public GetAllTaskTypesHandler(ITaskTypeRepository taskTypeRepository)
        {
            _taskTypeRepository = taskTypeRepository;
        }

        public async Task<List<TaskTypeDto>> Handle()
        {
            var taskTypes = await _taskTypeRepository.GetAllAsync();
            return taskTypes.Select(taskType => new TaskTypeDto
            (
                taskType.Id,
                taskType.Name,
                taskType.Description,
                taskType.CreatedAt,
                taskType.UpdatedAt
            )).ToList();
        }
    }
}
