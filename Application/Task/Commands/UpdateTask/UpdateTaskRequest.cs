using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
                                ) : IRequest<Unit>, IValidatableObject
                                    {
                                        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
                                        {
                                            if (string.IsNullOrWhiteSpace(Name))
                                            {
                                                yield return new ValidationResult("Name is required.", new[] { nameof(Name) });
                                            }
                                            if (string.IsNullOrWhiteSpace(Description))
                                            {
                                                yield return new ValidationResult("Description is required.", new[] { nameof(Description) });
                                            }
                                            if (Priority < 1 || Priority > 5)
                                            {
                                                yield return new ValidationResult("Priority must be between 1 and 5.", new[] { nameof(Priority) });
                                            }
                                            if (StartDate > DateTime.Now)
                                            {
                                                yield return new ValidationResult("Start date cannot be in the future.", new[] { nameof(StartDate) });
                                            }
                                        }
                                    }
}
