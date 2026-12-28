using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public class GetOrdersHandler(
    AppDbContext dbContext
    ): IRequestHandler<GetOrdersQuery,List<(Order,List<OrderItem>)>>
{
    public async Task<List<(Order, List<OrderItem>)>> Handle(GetOrdersQuery request, CancellationToken cnt)
    {
        IQueryable<Order> query = dbContext.Orders
            .Include(o => o.OrderItems);
        query = request.FilterType switch
        {
            FilterType.user => query.Where(o => o.UserId == request.TargetId),
            FilterType.prod => query.Where(o => o.OrderItems.Any(oi => oi.ProductId == request.TargetId)),
            _ => throw new ArgumentOutOfRangeException(nameof(request.FilterType), "Неподдерживаемый тип фильтрации")
        };
        query = request.SortDirection switch
        {
            SortDirection.Desc => query.OrderByDescending(o => o.Date),
            SortDirection.Asc => query.OrderBy(o => o.Date),
            _ => query
        };
        
        var orders = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cnt);
        return orders.Select(o => (o, o.OrderItems.ToList())).ToList();
    }
}