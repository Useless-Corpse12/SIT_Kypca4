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
        IQueryable<Review> query = dbContext.Reviews.Where(r => r.ProductId == request.ProductId);

        if (request.SortDirection.HasValue)
        {
            query = request.SortDirection.Value switch
            {
                SortDirection.Asc => query.OrderBy(r => r.Rate),
                SortDirection.Desc => query.OrderByDescending(r => r.Rate),
                _ => query
            };
        }
        
        return await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cnt);
    }
}