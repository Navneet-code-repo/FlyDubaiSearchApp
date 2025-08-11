using FlyDubaiSearchApp.Application.Features.Auth.Responses;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace FlyDubaiSearchApp.Application.Features.Auth.Commands
{
    public class LoginRequest : IRequest<LoginResponse>
    {
        [Required(ErrorMessage = "Username name is required")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters")]
        public string Password { get; set; }
    }
}
