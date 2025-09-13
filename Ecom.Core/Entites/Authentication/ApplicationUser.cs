using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entites.Authentication
{
    public class ApplicationUser:IdentityUser
    {
        public string? ProfilePic { get; set; }
        public string Gender { get; set; } = string.Empty;
    }
}
