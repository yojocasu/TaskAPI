using Application.TastState.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Queries.GetAll
{
    public record GetAllTaskStatesRequest():IRequest<List<TaskStateDto>>;
}
