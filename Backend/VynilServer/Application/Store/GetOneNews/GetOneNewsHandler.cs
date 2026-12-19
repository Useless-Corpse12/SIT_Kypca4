using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Application.Common;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public class GetOneNewsHandler(
    AppDbContext dbContext
    ):IRequestHandler<GetOneNewsQuery,Result<News>>
{
    public async Task<Result<News>> Handle(GetOneNewsQuery request, CancellationToken cnt)
    {
        var ne = await dbContext.News.FirstOrDefaultAsync(n => n.Id == request.Id, cnt);
        if (ne == null)
            return Result<News>.Failure("Id is missing");
        return Result<News>.Success(ne);
    }
}