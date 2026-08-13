using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.TastState.DTOs
{
    public record TaskStateDto(
        int Id,
        string Name,
        string Description,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
