
using FlyDubaiSearchApp.Application.Common.Enum;
using FlyDubaiSearchApp.Application.Common.Extensions;
using FlyDubaiSearchApp.Application.Exceptions;
using FlyDubaiSearchApp.Application.Features.Auth.Responses;
using FlyDubaiSearchApp.Application.Interfaces;
using FlyDubaiSearchApp.DomainModel.Entities;
using MediatR;
namespace FlyDubaiSearchApp.Application.Features.Auth.Commands
{
    public class LoginHandler : IRequestHandler<LoginRequest, LoginResponse>
    {
        private readonly IUserRepository _repo;
        private readonly IJwtService _jwt;

        public LoginHandler(IUserRepository repo, IJwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<LoginResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _repo.GetByUsernameAsync(request.Username);

                if (user == null)
                {
                    // 🔐 Auto-register new user
                    user = new User
                    {
                        Id = Guid.NewGuid(),
                        Username = request.Username,
                        Password = request.Password,
                        AccessToken = _jwt.GenerateToken(new User { Id = Guid.NewGuid(), Username = request.Username }) // temp token
                    };

                    await _repo.CreateUserAsync(user);
                }
                else if (user.Password != request.Password)
                {
                    throw new ApiException(401, ResponseMessageEnum.InvalidCredential.GetDescription());
                }
                else
                {
                    // 🔁 Existing user: update token
                    user.AccessToken = _jwt.GenerateToken(user);
                    await _repo.UpdateTokenAsync(user);
                }

                return new LoginResponse
                {
                    AccessToken = user.AccessToken,
                    UserId = user.Id
                };
            }
            catch (Exception ex)
            {
                throw new ApiException(500, ResponseMessageEnum.ServerError.GetDescription()  + ex.Message);
            }
        }

    }

}
