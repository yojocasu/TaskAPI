using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Task.DTOs
{
    public record TaskDto(
                        int id,
                        string Name,
                        string Description,
                        int Priority,
                        DateTime StartDate,
                        DateTime? EndDate,
                        int UserId,
                        int TaskTypeId,
                        int TaskStateId,
                        int? ParentTaskId,
                        DateTime CreatedAt,
                        DateTime? UpdatedAt
                      );



}
