using MediatR;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store.GetAllProducts;

public record GetAllProductsQuery(
    decimal? MinCost,
    decimal? MaxCost,
    int? MinYear,
    int? MaxYear,
    List<string>? Genres,
    List<ProductType>? Types,
    List<string>? BandNames,
    string? TitleSearch,
    SortField SortBy = SortField.Title,
    SortDirection SortDir = SortDirection.Asc,
    Availability Availability = Availability.All,
    int Page = 1,
    int PageSize = 20
) : IRequest<List<Product>>;

public enum SortField
{
    Title,
    Cost,
    Rating,
    BandName,
    ReleaseYear
}

public enum SortDirection
{
    Asc,
    Desc
}

public enum Availability
{
    All,
    InStock,      // Status == Active
    OutOfStock,   // Status == Inactive
    Unavailable   // Status == Unavailable
}