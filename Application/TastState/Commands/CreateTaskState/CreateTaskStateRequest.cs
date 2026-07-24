using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Commands.CreateTaskState
{
    public record CreateTaskStateRequest(
        string Name,
        string Description
    ): IRequest<Unit>;
}
