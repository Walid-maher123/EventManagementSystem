using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contract
{
    public interface IToken
    {
        Task<string> CreateToken(User user,UserManager<User> userManager);
    }
}
