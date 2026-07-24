using Application.Task.DTOs;
using Application.Task.Queries.GetAll;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Queries.GetTasksByParentId
{
    public record GetTasksByParentIdRequest(int parentId) : IRequest<List<TaskDto>>;

}
