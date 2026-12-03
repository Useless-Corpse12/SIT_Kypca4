using MediatR;
using VynilServer.Domain.Entities;

namespace VynilServer.Application.Store;

public record GetAllNewsQuery(
    string? AnySearch,
    DateTime? FromDate, 
    DateTime? ToDate,
    NewsSortField SortBy= NewsSortField.Date ,
    SortDirection SortDir = SortDirection.Desc,
    int Page = 1,
    int PageSize = 10
    ):IRequest<List<News>>;
    
public enum NewsSortField
{
    Title,
    Date
}