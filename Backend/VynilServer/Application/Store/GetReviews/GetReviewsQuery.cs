using MediatR;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public record GetReviewsQuery(
    ReviewFilterType FilterType,
    Guid FilterId, 
    SortDirection? SortDirection, 
    int Page = 1, 
    int PageSize = 5
    ):IRequest<List<Review>?>;

public enum ReviewFilterType
{
    prod,
    user
}