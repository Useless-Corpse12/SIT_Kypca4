using MediatR;
using Microsoft.EntityFrameworkCore;
using VynilServer.Data;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public class GetAllNewsHandler(AppDbContext dbContext)
    : IRequestHandler<GetAllNewsQuery, List<News>>
{
    public async Task<List<News>> Handle(GetAllNewsQuery request, CancellationToken cnt)
    {
        IQueryable<News> query = dbContext.News;
        
        //Дата
        if (request.FromDate.HasValue)
            query = query.Where(n => n.CreatedAt >= request.FromDate.Value);
        if (request.ToDate.HasValue)
            query = query.Where(n => n.CreatedAt <= request.ToDate.Value);
        
        //поиск по слову
        if (!string.IsNullOrWhiteSpace(request.AnySearch))
        {
            var search = request.AnySearch.ToLower();
            query = query.Where(n=> 
                n.Title.ToLower().Contains(search)
            || n.Content.ToLower().Contains(search));
        }
        
        //Сортировка по имени/дате в порядке по/против
        query = (request.SortBy, request.SortDir) switch
        {
            (NewsSortField.Title, SortDirection.Desc) => query.OrderByDescending(n => n.Title),
            (NewsSortField.Title, SortDirection.Asc) => query.OrderBy(n => n.Title),
            (NewsSortField.Date, SortDirection.Asc) => query.OrderBy(n => n.CreatedAt),
            _ => query.OrderByDescending(n => n.CreatedAt)
        };
        
        //Пагинация
        return await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cnt);
    }
}