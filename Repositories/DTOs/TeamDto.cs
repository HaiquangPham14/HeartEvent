using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.DTOs
{
    public record TeamDto(int Id, string Name, string? Description, int? HeartCount);

}
