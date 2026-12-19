using MediatR;
using VynilServer.Application.Common;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public record GetOneNewsQuery(Guid Id):IRequest<Result<News>>;