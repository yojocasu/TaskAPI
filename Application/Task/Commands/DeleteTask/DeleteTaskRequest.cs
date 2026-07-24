using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Commands.DeleteTask
{
    public record DeleteTaskRequest(int Id) : IRequest<Unit>;
}
