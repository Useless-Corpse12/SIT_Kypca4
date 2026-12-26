using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public class GetReviewsHandler(
    AppDbContext dbContext
    ):IRequestHandler<GetReviewsQuery,List<Review>?>
{
    public async Task<List<Review>?> Handle(GetReviewsQuery request, CancellationToken cnt)
    {
        IQueryable<Review> query = request.FilterType switch
        {
            ReviewFilterType.prod => dbContext.Reviews.Where(r => r.ProductId == request.FilterId),
            _ => dbContext.Reviews.Where(r => r.UserId == request.FilterId)
        };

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