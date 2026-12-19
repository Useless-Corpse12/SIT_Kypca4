using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Application.Common;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public class GetOneProductHandler(
    AppDbContext dbContext
    ):IRequestHandler<GetOneProductQuery, Result<Product>>
{
    public async Task<Result<Product>> Handle(GetOneProductQuery request, CancellationToken cnt)
    {
        var prod = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cnt);

        if (prod == null)
            return Result<Product>.Failure("Id not found");
        
        return Result<Product>.Success(prod);
    }
}