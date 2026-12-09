using ErrorOr;
using LibraryManagement.API.CustomResults;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.Errors;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.RequestParameters.Enums;
using LibraryManagement.API.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Services
{
    public class BooksService(
        LibraryDbContext dbContext, 
        BookMapper mapper) : IBookService
    {

        public async Task<ErrorOr<PagedResults<ReadBookDto>>> GetAllAsync(
            PaginationParameters pagination,
            BookFilteringParameters filteringParameters,
            SortingParameters<BookSortBy> sortingParameters)
        {

            var query = dbContext.Books
                .Include(x => x.Category)
                .Include(x => x.Authors)
                .AsQueryable();

            if (filteringParameters.Title is not null)
            {
                query = query.Where(b => b.Title.Contains(filteringParameters.Title));
            }

            if (filteringParameters.AuthorId is not null)
            {
                query = query.Where(b => b.Authors.Any(a => a.Id == filteringParameters.AuthorId));
            }

            if (filteringParameters.CategoryId is not null)
            {
                query = query.Where(b => b.CategoryId == filteringParameters.CategoryId);
            }


            var totalCount = await query.CountAsync();

            var books = await query
                .OrderBy(b => b.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            query = sortingParameters.SortBy switch
            {
                BookSortBy.Title => sortingParameters.SortDirection == SortDirection.Asc
                    ? query.OrderBy(b => b.Title)
                    : query.OrderByDescending(b => b.Title),
                BookSortBy.AvailableCopies => sortingParameters.SortDirection == SortDirection.Asc
                    ? query.OrderBy(b => b.AvailableCopies)
                    : query.OrderByDescending(b => b.AvailableCopies),
                _ => query.OrderBy(b => b.Id)
            };

            var results = new PagedResults<ReadBookDto>(
                books.Select(mapper.ToReadDto).ToList(), 
                totalCount,
                pagination);

            return results;
        }


        public async Task<ErrorOr<ReadBookDto>> CreateAsync(CreateBookDto bookDto)
        {
            var category = await dbContext.Categories.FindAsync(bookDto.CategoryId);

            if (category is null)
            {
                return BookErrors.CategoryNotFound(bookDto.CategoryId);
            }

            var uniqueAuthorsIds = bookDto.AuthorIds.Distinct().ToList();
            var authors = await dbContext.Authors
                    .Where(a => uniqueAuthorsIds.Contains(a.Id)).ToListAsync();

            if (authors.Count != uniqueAuthorsIds.Count)
            {
                return BookErrors.AuthorsNotFound();
            }

            var book = mapper.ToEntity(bookDto);
            book.AvailableCopies = book.TotalCopies;
            book.Category = category;
            book.Authors = authors;

            dbContext.Books.Add(book);
            await dbContext.SaveChangesAsync();

            return  mapper.ToReadDto(book);
        }
    }
}
