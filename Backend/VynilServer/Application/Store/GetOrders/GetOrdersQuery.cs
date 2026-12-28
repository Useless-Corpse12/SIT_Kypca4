using MediatR;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public record GetOrdersQuery(FilterType FilterType, Guid TargetId,SortDirection? SortDirection, int Page = 1, int PageSize = 5):IRequest<List<(Order Order,List<OrderItem> Items)>>;