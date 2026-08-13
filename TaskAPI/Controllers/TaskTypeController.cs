using Application.TaskType.Commands.CreateTaskType;
using Application.TaskType.Commands.DeleteTaskType;
using Application.TaskType.Commands.UpdateTaskType;
using Application.TaskType.Queries.GetAll;
using Application.TaskType.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskAPI.Controllers.Base;

namespace TaskAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskTypeController : BaseController
    {
        private readonly IMediator _mediator;

        public TaskTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTaskTypes()
        {
            var result = await _mediator.Send(new GetAllTaskTypesRequest());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTaskTypeById(int id)
        {
            var result = await _mediator.Send(new GetTaskTypeByIdRequest(id));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTaskType([FromBody] CreateTaskTypeRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTaskType(int id, [FromBody] UpdateTaskTypeRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest("Id in URL does not match Id in request body");
            }

            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTaskType(int id)
        {
            var result = await _mediator.Send(new DeleteTaskTypeRequest(id));
            return Ok(result);
        }
    }
}