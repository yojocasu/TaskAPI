using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Commands.UpdateTaskType
{
    public record UpdateTaskTypeRequest(
        int Id,
        string Name,
        string Description
    ): IRequest<Unit>;
}
