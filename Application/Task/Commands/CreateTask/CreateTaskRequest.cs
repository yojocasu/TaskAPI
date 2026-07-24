using Application.Task.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.Commands.CreateTask
{
    public record CreateTaskRequest(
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
