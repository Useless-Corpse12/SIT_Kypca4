using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public class GetProductReviewsHandler(
    AppDbContext dbContext
    ):IRequestHandler<GetProductReviewsQuery,List<Review>?>
{
    public async Task<List<Review>?> Handle(GetProductReviewsQuery request, CancellationToken cnt)
    {
        var thatProd = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == request.ProductId, cnt);
        if (thatProd == null)
            return null;
        
    }
}