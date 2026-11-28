using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Application.Common;
using VynilServer.Data;

namespace VynilServer.Application.Auth;

public class GetInfoAboutMeHandler(
    AppDbContext dbContext
    ):IRequestHandler<GetInfoAboutMeQuerry,Result<(string email, string login, int sessionsCount)>>
{
    public async Task<
            Result<(string email, string login, int sessionsCount)>>
        Handle(GetInfoAboutMeQuerry request, CancellationToken cnt)
    {
        var existingUser = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == request.UserId, cnt);
        if (existingUser == null)
            return Result<(string, string, int)>.Failure("Извините, вас не существует");

        var usersSessions = existingUser.RefreshTokens.Count;
        
        await dbContext.SaveChangesAsync(cnt);
        return Result<(string email, string login, int sessionsCount)>
            .Success((existingUser.Email, existingUser.Login,usersSessions));
    }
}