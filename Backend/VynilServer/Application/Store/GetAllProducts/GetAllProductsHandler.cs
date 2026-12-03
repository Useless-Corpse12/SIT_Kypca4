using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public class GetAllProductsHandler(AppDbContext dbContext)
    : IRequestHandler<GetAllProductsQuery, List<Product>>
{
    public async Task<List<Product>> Handle(GetAllProductsQuery request, CancellationToken cnt)
    {
        IQueryable<Product> query = dbContext.Products;

        // Диапазон цены
        if (request.MinCost.HasValue)
            query = query.Where(p => p.Cost >= request.MinCost.Value);
        if (request.MaxCost.HasValue)
            query = query.Where(p => p.Cost <= request.MaxCost.Value);

        // Диапазон года
        if (request.MinYear.HasValue)
            query = query.Where(p => p.ReleaseYear >= request.MinYear.Value);
        if (request.MaxYear.HasValue)
            query = query.Where(p => p.ReleaseYear <= request.MaxYear.Value);

        // Жанры
        if (request.Genres is { Count: > 0 })
            query = query.Where(p => request.Genres.Contains(p.Genre));

        // Тип носителя (enum)
        if (request.Types is { Count: > 0 })
            query = query.Where(p => request.Types.Contains(p.Type));

        // Группы
        if (request.BandNames is { Count: > 0 })
            query = query.Where(p => request.BandNames.Contains(p.BandName));

        // Поиск по названию
        if (!string.IsNullOrWhiteSpace(request.TitleSearch))
        {
            var search = request.TitleSearch.ToLower();
            query = query.Where(p => 
                p.Title.ToLower().Contains(search) 
                ||p.Description.ToLower().Contains(search));
        }

        // Наличие (маппинг на Status)
        query = request.Availability switch
        {
            Availability.InStock      => query.Where(p => p.Status == ProductStatus.Active),
            Availability.OutOfStock   => query.Where(p => p.Status == ProductStatus.Inactive),
            Availability.Unavailable  => query.Where(p => p.Status == ProductStatus.Unavailable),
            _ => query
        };

        // Сортировка
        query = (request.SortBy, request.SortDir) switch
        {
            (SortField.Title,      SortDirection.Asc)  => query.OrderBy(p => p.Title),
            (SortField.Title,      SortDirection.Desc) => query.OrderByDescending(p => p.Title),
            (SortField.Cost,       SortDirection.Asc)  => query.OrderBy(p => p.Cost),
            (SortField.Cost,       SortDirection.Desc) => query.OrderByDescending(p => p.Cost),
            (SortField.Rating,     SortDirection.Asc)  => query.OrderBy(p => p.Rating),
            (SortField.Rating,     SortDirection.Desc) => query.OrderByDescending(p => p.Rating),
            (SortField.BandName,   SortDirection.Asc)  => query.OrderBy(p => p.BandName),
            (SortField.BandName,   SortDirection.Desc) => query.OrderByDescending(p => p.BandName),
            (SortField.ReleaseYear, SortDirection.Asc)  => query.OrderBy(p => p.ReleaseYear),
            (SortField.ReleaseYear, SortDirection.Desc) => query.OrderByDescending(p => p.ReleaseYear),
            _ => query.OrderBy(p => p.Title)
        };

        // Пагинация
        return await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cnt);
    }
}