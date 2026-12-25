using MediatR;
using VynilServer.Application.Common;

namespace VynilServer.Application.Store;

public record OrderItemRequest(Guid ProductId, int Quantity, decimal Price);

public record TakeOrderCommand(
    Guid UserId,
    List<OrderItemRequest> Items
) : IRequest<Result<Guid>>;