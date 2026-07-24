using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Commands.UpdateTaskState
{
    public record UpdateTaskStateRequest(
        int Id,
        string Name,
        string Description
    ) :IRequest<Unit>;
}
