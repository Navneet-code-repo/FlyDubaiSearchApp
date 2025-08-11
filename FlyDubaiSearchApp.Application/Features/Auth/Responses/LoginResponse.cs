using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyDubaiSearchApp.Application.Features.Auth.Responses
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }
        public Guid UserId { get; set; }
    }
}
