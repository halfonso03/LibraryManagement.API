using LibraryManagement.API.RequestParameters.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.RequestParameters;

public class PaginationParameters
{
    private const int MinimalPageNumber = 1;
    public const int DefaultPageNumber = 1;
    private const int MinimalPageSize = 1;
    private const int MaximalPageSize = 50;
    public const int DefaultPageSize = 10;
    private int _pageNumber = DefaultPageNumber;
    private int _pageSize = DefaultPageSize;

    [FromQuery(Name = "pageNumber")]
    public int PageNumber 
    {
        get => _pageNumber; 
        set => _pageNumber = value < MinimalPageNumber ? MinimalPageNumber : value; 
    }

    [FromQuery(Name = "pageSize")]
    public int PageSize 
    {
        get => _pageSize; 
        set => _pageSize = value < MinimalPageSize ? MinimalPageSize : value > MaximalPageSize ? MaximalPageSize : value; 
    }
}

public record SortingParameters<TSortBy> where TSortBy : struct, Enum
{
    [FromQuery(Name = "sortBy")]
    public TSortBy? SortBy { get; init; } = null;

    [FromQuery(Name ="sortDirection")]
    public SortDirection SortDirection { get; init; } = SortDirection.Asc;
}
