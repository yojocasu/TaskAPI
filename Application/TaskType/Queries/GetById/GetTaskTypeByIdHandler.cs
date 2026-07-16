using Application.Common.Interfaces.TaskType;
using Application.TaskType.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Queries.GetById
{
    public class GetTaskTypeByIdHandler
    {
        private readonly ITaskTypeRepository _taskTypeRepository;
        public GetTaskTypeByIdHandler(ITaskTypeRepository taskTypeRepository)
        {
            _taskTypeRepository = taskTypeRepository;
        }
        public async Task<TaskTypeDto?> Handle(GetTaskTypeByIdRequest request)
        {
            var taskType = await _taskTypeRepository.GetByIdAsync(request.id);
            if (taskType == null)
            {
                return null;
            }
            return new TaskTypeDto
                (
                    taskType.Id,
                    taskType.Name,
                    taskType.Description,
                    taskType.CreatedAt,
                    taskType.UpdatedAt
                );
        }
    }
}
