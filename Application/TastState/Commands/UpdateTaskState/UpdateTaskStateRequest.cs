using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.Commands.UpdateTaskState
{
    public record UpdateTaskStateRequest(
        int Id,
        string Name,
        string Description
    ) :IRequest<Unit>, IValidatableObject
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
        }
    };
}
