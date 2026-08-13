using Application.TastState.Commands.CreateTaskState;
using Application.TastState.Commands.DeleteTaskState;
using Application.TastState.Commands.UpdateTaskState;
using Application.TastState.Queries.GetAll;
using Application.TastState.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskAPI.Controllers.Base;

namespace TaskAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskStateController : BaseController
    {
        private readonly IMediator _mediator;

        public TaskStateController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTaskStates()
        {
            var result = await _mediator.Send(new GetAllTaskStatesRequest());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTaskStateById(int id)
        {
            var result = await _mediator.Send(new GetTaskStateByIdRequest(id));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTaskState([FromBody] CreateTaskStateRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTaskState(int id, [FromBody] UpdateTaskStateRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest("Id in URL does not match Id in request body");
            }

            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTaskState(int id)
        {
            var result = await _mediator.Send(new DeleteTaskStateRequest(id));
            return Ok(result);
        }
    }
}