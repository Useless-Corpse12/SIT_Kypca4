using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Application.Common;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public class AddToCartCheckerHandler(
    AppDbContext dbContext
    ):IRequestHandler<AddToCartCheckerQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(AddToCartCheckerQuery request, CancellationToken cnt)
    {
        if (request.count <= 0)
            return Result<bool>.Failure("Количество должно быть больше 0");
        var thatProd = await dbContext.Products.
            FirstOrDefaultAsync(p => p.Id == request.ProductId, cnt);
        if (thatProd == null)
            return Result<bool>.Failure("Нет такого продукта");
        if (thatProd.Status != ProductStatus.Active)
            return Result<bool>.Failure("Продукт недоступен");
        if(thatProd.Stock<request.count)
            return Result<bool>.Success(false);
        return Result<bool>.Success(true);
    }
}