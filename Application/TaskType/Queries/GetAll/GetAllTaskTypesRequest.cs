using Application.TaskType.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Queries.GetAll
{
    public record GetAllTaskTypesRequest(): IRequest<List<TaskTypeDto>>;
}
