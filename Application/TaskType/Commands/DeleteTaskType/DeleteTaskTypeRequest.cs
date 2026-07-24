using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TaskType.Commands.DeleteTaskType
{
    public record DeleteTaskTypeRequest(
        int Id
    ):IRequest<Unit>;
}
