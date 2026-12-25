using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Application.Common;
using VynilServer.Data;

namespace VynilServer.Application.Auth;

public class UserDeleteHandler(
    AppDbContext dbContext
    ):IRequestHandler<UserDeleteCommand,Result<bool>>
{
    public async Task<Result<bool>> Handle(UserDeleteCommand request, CancellationToken cnt)
    {
        var existingUser = await dbContext.Users
            .Include(u => u.Reviews)
            .ThenInclude(r => r.Product)
            .FirstOrDefaultAsync(x => x.Id == request.UserId, cnt);
        if (existingUser == null)
            return Result<bool>.Failure("Не нашли цель для бана");
        // Пересчёт рейтинга
        foreach (var review in existingUser.Reviews)
        {
            var product = review.Product;
            if (product == null) continue;
            var reviewsCount = await dbContext.Reviews
                .CountAsync(r => r.ProductId == product.Id, cnt);
            if (reviewsCount <= 1)
            { product.Rating = 0; }
            else
            { product.Rating = (product.Rating * reviewsCount - review.Rate * 10) 
                               / (reviewsCount - 1); }
        }
        dbContext.Users.Remove(existingUser);
        await dbContext.SaveChangesAsync(cnt);
        return Result<bool>.Success(true);
    }
}