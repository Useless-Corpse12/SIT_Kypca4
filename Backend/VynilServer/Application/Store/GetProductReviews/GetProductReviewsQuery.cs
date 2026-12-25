using MediatR;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public record GetProductReviewsQuery(
    Guid ProductId, 
    SortDirection? SortDirection, 
    int Page = 1, 
    int PageSize = 5
    ):IRequest<List<Review>?>;

