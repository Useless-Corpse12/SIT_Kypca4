using MediatR;
using VynilServer.Application.Common;

namespace VynilServer.Application.Auth;

public record GetInfoAboutMeQuerry(Guid UserId)
    :IRequest<Result<(string email, string login, int sessionsCount)>>;