using MediatR;
using VynilServer.Application.Common;

namespace VynilServer.Application.Store.PostReview;

public record PostReviewCommand(Guid UserId,  Guid ProductId, byte Rate, string Body):IRequest<Result<bool>>;