using MediatR;
using VynilServer.Application.Common;

namespace VynilServer.Application.Store;

public record AddToCartCheckerQuery(Guid ProductId, int count):IRequest<Result<bool>>;