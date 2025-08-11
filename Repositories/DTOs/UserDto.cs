using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.DTOs
{
    public record UserDto(int Id, string Username, string FullName, string? Email, string? AvatarUrl, string Role);

}
