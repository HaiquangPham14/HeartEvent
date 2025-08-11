using Microsoft.Extensions.Configuration;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Services
{
    public interface ITokenService
    {
        string CreateToken(User user, IConfiguration config);
    }
}
