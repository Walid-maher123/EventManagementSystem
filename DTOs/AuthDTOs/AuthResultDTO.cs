using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.AuthDTOs
{
    public class AuthResultDTO
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? Email { get; set; }

        public int UserId {get; set;}
        public string? UserName { get; set; }
        public IEnumerable<string>? Roles { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
