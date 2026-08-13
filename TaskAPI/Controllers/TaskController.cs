using Application.Task.Commands.CreateTask;
using Application.Task.Commands.DeleteTask;
using Application.Task.Commands.UpdateTask;
using Application.Task.Queries.GetAll;
using Application.Task.Queries.GetByIdAsync;
using Application.Task.Queries.GetTasksByParentId;
using Application.Task.Queries.GetTasksByUserId;
using Application.TastState.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskAPI.Controllers.Base;

namespace TaskAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController : BaseController
    {
        private readonly IMediator _mediator;

        public TaskController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTask()
        {
            var result = await _mediator.Send(new GetAllTasksRequest());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var result = await _mediator.Send(new GetTaskByIdRequest(id));
            return Ok(result);
        }

        [HttpGet("parent/{parentId:int}")]
        public async Task<IActionResult> GetTaskByParentId(int parentId)
        {
            var result = await _mediator.Send(new GetTasksByParentIdRequest(parentId));
            return Ok(result);
        }

        //get task by user id
        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetTaskByUserId(int userId)
        {
            var result = await _mediator.Send(new GetTasksByUserIdRequest(userId));
            return Ok(result);

        }

        //add create, update and delete endpoints for task
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest("Id in URL does not match Id in request body");
            }
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var result = await _mediator.Send(new DeleteTaskRequest(id));
            return Ok(result);
        }
    }
}
