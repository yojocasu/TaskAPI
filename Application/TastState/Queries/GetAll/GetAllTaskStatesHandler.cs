using Application.Common.Interfaces.TaskState;
using Application.TastState.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Queries.GetAll
{
    public class GetAllTaskStatesHandler
    {
        private readonly ITaskStateRepository _taskStateRepository;
        public GetAllTaskStatesHandler(ITaskStateRepository taskStateRepository)
        {
            _taskStateRepository = taskStateRepository;
        }

        public async Task<List<TaskStateDto>> Handle()
        {
            var taskStates = await _taskStateRepository.GetAllAsync();
            return taskStates.Select(ts => new TaskStateDto(ts.Id, ts.Name, ts.Description, ts.CreatedAt, ts.UpdatedAt)).ToList();
        }
    }
}
