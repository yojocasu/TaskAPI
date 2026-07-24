using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Commands.UpdateTask
{
    public record UpdateTaskRequest(
                                    int Id,
                                    string Name,
                                    string Description,
                                    int Priority,
                                    DateTime StartDate,
                                    DateTime EndDate,
                                    int UserId,
                                    int TaskTypeId,
                                    int TaskStateId,
                                    int? ParentTaskId
                                ) : IRequest<Unit>;
}
