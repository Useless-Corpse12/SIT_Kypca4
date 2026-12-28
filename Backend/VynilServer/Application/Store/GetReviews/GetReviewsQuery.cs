using MediatR;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public record GetReviewsQuery(
    FilterType FilterType,
    Guid FilterId, 
    SortDirection? SortDirection, 
    int Page = 1, 
    int PageSize = 5
    ):IRequest<List<Review>?>;

