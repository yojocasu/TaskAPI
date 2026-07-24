using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Commands.CreateTaskType
{
    public record CreateTaskTypeRequest(
        string Name,
        string Description
    ):IRequest<Unit>;
}
