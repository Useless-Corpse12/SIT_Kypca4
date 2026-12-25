using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Application.Common;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store.CreateOrder;

public class TakeOrderHandler(AppDbContext dbContext) 
    : IRequestHandler<TakeOrderCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(TakeOrderCommand request, CancellationToken cnt)
    {
        if (!request.Items.Any())
            return Result<Guid>.Failure("Корзина пуста");

        var productIds = request.Items.Select(i => i.ProductId).ToList();
        var products = await dbContext.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cnt);

        if (products.Count != productIds.Count)
            return Result<Guid>.Failure("Некоторые товары из корзины больше не существуют");

        var order = Order.Create(request.UserId);
        decimal totalPrice = 0;

        foreach (var itemReq in request.Items)
        {
            var product = products.First(p => p.Id == itemReq.ProductId);

            if (product.Status != ProductStatus.Active)
                return Result<Guid>.Failure($"Товар '{product.Title}' больше не доступен");

            if (product.Stock < itemReq.Quantity)
                return Result<Guid>.Failure($"Недостаточно товара '{product.Title}'. В наличии: {product.Stock}");

            if (itemReq.Price != product.Cost)
                return Result<Guid>.Failure(
                    $"Цена на '{product.Title}' изменилась. Актуальная цена: {product.Cost}");

            var orderItem = OrderItem.Create(order.Id, product.Id, product.Cost, itemReq.Quantity);
            order.OrderItems.Add(orderItem);

            totalPrice += product.Cost * itemReq.Quantity;
            product.ChangeStock(-itemReq.Quantity);
        }

        order.TotalPrice = totalPrice;

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cnt);

        return Result<Guid>.Success(order.Id);
    }
}