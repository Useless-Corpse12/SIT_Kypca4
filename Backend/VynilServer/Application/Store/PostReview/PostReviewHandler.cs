using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Application.Common;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store.PostReview;

public class PostReviewHandler(AppDbContext dbContext) : IRequestHandler<PostReviewCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(PostReviewCommand request, CancellationToken cnt)
    {
        var hasOrdered = await dbContext.Orders
            .AnyAsync(o => o.UserId == request.UserId && 
                           o.OrderItems.Any(oi => oi.ProductId == request.ProductId), cnt);

        if (!hasOrdered)
            return Result<bool>.Failure("Вы не покупали этот товар. Оставить отзыв могут только покупатели.");

        var product = await dbContext.Products.FirstAsync(p => p.Id == request.ProductId, cnt);
        var existingReview = await dbContext.Reviews
            .FirstOrDefaultAsync(r => r.UserId == request.UserId && r.ProductId == request.ProductId, cnt);

        if (existingReview != null)
        {
            var reviewsCount = await dbContext.Reviews.CountAsync(r => r.ProductId == product.Id, cnt);
            
            product.Rating = (product.Rating * reviewsCount - existingReview.Rate * 10 + request.Rate * 10) / reviewsCount;
            
            existingReview.Rate = request.Rate;
            existingReview.Body = request.Body;
            
            await dbContext.SaveChangesAsync(cnt);
            return Result<bool>.Success(false);
        }

        var newReviewsCount = await dbContext.Reviews.CountAsync(r => r.ProductId == product.Id, cnt);
        
        if (newReviewsCount == 0)
        {
            product.Rating = request.Rate * 10;
        }
        else
        {
            product.Rating = (product.Rating * newReviewsCount + request.Rate * 10) / (newReviewsCount + 1);
        }

        var newReview = new Review 
        (
            request.UserId,
            request.ProductId,
            request.Body,
            request.Rate
        );

        dbContext.Reviews.Add(newReview);
        await dbContext.SaveChangesAsync(cnt);
        return Result<bool>.Success(true);
    }
}