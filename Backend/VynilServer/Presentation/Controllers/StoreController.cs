using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VynilServer.Application.Store;
using VynilServer.Domain.Entities;

namespace VynilServer.Presentation.Controllers;

public class StoreController(IMediator mediator) : ApiController
{
    //anon
    //Получить все товары(фильтры в запросе)
    [HttpGet("vynil")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllProducts([FromQuery] GetAllProductsQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(result);
    }
    //Получить все новости(фильтры в запросе)
    [HttpGet("news")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllNews([FromQuery] GetAllNewsQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(result);
    }
    //получить полную инфу о товаре
    [HttpGet("vynil/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetOneProduct([FromRoute] GetOneProductQuery query)
    {
        var result = await mediator.Send(query);
        if (!result.IsSuccess)
            return NotFound(new { message = result.Error });
        return Ok(result.Value);
    }
    //получить полуню инфу о новосте
    [HttpGet("news/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetOneNews([FromRoute] GetOneNewsQuery query)
    {
        var result = await mediator.Send(query);
        if (!result.IsSuccess)
            return NotFound(new { message = result.Error });
        return Ok(result.Value);
    }
    //получить все отзывы на товар
    [HttpGet("vynil/{id}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> ProductReview([FromRoute] GetProductReviewsQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(result);
    }
    
    //auth
    //Добавить в корзину(план такой: так как корзину на беке держать дорого - просто проверяем токен и наличие, пусть по одному добавляет, кому пластинки оптом нужны?
    [HttpPost("add-to-cart/{id}")]
    [Authorize]
    public async Task<IActionResult> AddToCartChecker([FromRoute] Guid id,[FromQuery] int count)
    {
        var result = await mediator.Send(new AddToCartCheckerQuery(id, count));
        if (!result.IsSuccess)
            return NotFound(new { message = result.Error });
        return Ok(result.Value);
    }
    
    //Покупка
    [HttpPost("order")]
    [Authorize]
    public async Task<IActionResult> TakeOrder(){}
    
    //Мои отзывы
    [HttpGet("my-reviews")]
    [Authorize]
    public async Task<IActionResult> GetUserReviews() {}
    
    //мои заказы
    [HttpGet("my-orders")]
    [Authorize]
    public async Task<IActionResult> GetUserOrders() {}
    
    //Написать оценку(пока затея передавать возможно айдишник ревью, чтобы редачить и создавать можно было одним эндпоинтов
    [HttpPost("post-review")]
    [Authorize]
    public async Task<IActionResult> PostReview() {}
    
    //удалить оценку
    [HttpDelete("delete-review/{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview() {}
    
    //Админ действия
}