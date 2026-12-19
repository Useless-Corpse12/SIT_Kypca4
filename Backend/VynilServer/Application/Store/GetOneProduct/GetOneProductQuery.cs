using MediatR;
using VynilServer.Application.Common;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public record GetOneProductQuery(Guid Id):IRequest<Result<Product>>;