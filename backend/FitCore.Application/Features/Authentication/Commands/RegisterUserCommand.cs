using FitCore.Application.Features.Authentication.Dtos;
using MediatR;

namespace FitCore.Application.Features.Authentication.Commands
{
    public record RegisterUserCommand(string FirstName, string LastName, string Email, string Password, string Role, Guid GymId, Guid BranchId) : IRequest<AuthResponse>;
}
