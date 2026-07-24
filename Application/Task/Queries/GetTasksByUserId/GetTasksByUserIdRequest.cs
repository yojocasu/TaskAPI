using Application.Task.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Queries.GetTasksByUserId
{
    public record GetTasksByUserIdRequest(int userId): IRequest<List<TaskDto>>;
}
