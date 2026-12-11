using ErrorOr;
using LibraryManagement.API.CustomResults;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Loans;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Errors;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.RequestParameters.Enums;
using LibraryManagement.API.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Services
{
    public class LoansService(LibraryDbContext dbContext,
             LoanMapper mapper) : ILoansService
    {
        public async Task<ErrorOr<PagedResult<ReadLoanDto>>> GetAllAsync(
           PaginationParameters pagination,
           LoanFilteringParameters filteringParameters,
           SortingParameters<LoanSortBy> sortingParameters)
        {

            var query = dbContext.Loans
                .Include(x => x.Member)
                .Include(x => x.Book)
                .AsQueryable();

            if (filteringParameters.BookId is not null)
            {
                query = query.Where(b => b.BookId == filteringParameters.BookId);
            }

            if (filteringParameters.MemberId is not null)
            {
                query = query.Where(b => b.MemberId == filteringParameters.MemberId);
            }

            if (filteringParameters.LoanStatus is not null)
            {
                query = filteringParameters.LoanStatus switch
                {
                    LoanStatus.Active => query.Where(b => b.ReturnDate == null),
                    LoanStatus.Overdue => query.Where(b => b.ReturnDate == null && b.DueDate < DateOnly.FromDateTime(DateTime.UtcNow)),
                    LoanStatus.Returned => query.Where(b => b.ReturnDate != null),
                    _ => query
                };
            }

            query = sortingParameters.SortBy switch
            {
                LoanSortBy.DueDate => sortingParameters.SortDirection == SortDirection.Asc
                    ? query.OrderBy(b => b.DueDate)
                    : query.OrderByDescending(b => b.DueDate),
                LoanSortBy.LoanDate => sortingParameters.SortDirection == SortDirection.Asc
                    ? query.OrderBy(b => b.LoanDate)
                    : query.OrderByDescending(b => b.LoanDate   ),
                _ => query.OrderBy(b => b.Id)
            };



            var totalCount = await query.CountAsync();

            var loans = await query
             .Skip((pagination.PageNumber - 1) * pagination.PageSize)
             .Take(pagination.PageSize)
             .ToListAsync();

            var readDtos = loans
                .Select(mapper.ToReadDto)
                .ToList();

            return new PagedResult<ReadLoanDto>(
                readDtos,
                totalCount,
                pagination);
        }

        public async Task<ErrorOr<ReadLoanDto>> GetByIdAsync(int id)
        {
            var loan = await dbContext.Loans
             .Include(x => x.Book)
             .Include(x => x.Member)
             .FirstOrDefaultAsync(loan => loan.Id == id);

            if (loan is null)
            {
                return LoanErrors.LoanNotFound(id);
            }

            return mapper.ToReadDto(loan);
        }

        public async Task<ErrorOr<ReadLoanDto>> CreateAsync(CreateLoanDto createLoanDto)
        {

            if (createLoanDto.DueDate < createLoanDto.LoanDate)
            {
                return LoanErrors.LoanDataAfterDueDate();
            }

            // check if books exists
            var book = await dbContext.Books.FindAsync(createLoanDto.BookId);
            if (book is null)
            {
                return LoanErrors.BookNotFound(createLoanDto.BookId);
            }

            var member = await dbContext.Members.FindAsync(createLoanDto.MemberId);
            if (member is null)
            {
                return LoanErrors.MemberNotFound(createLoanDto.MemberId);
            }

            if (book.AvailableCopies == 0)
            {
                return LoanErrors.NoAvailableCopies(createLoanDto.BookId);
            }

            if (!member.IsActive)
            {
                return LoanErrors.MemberInactive(createLoanDto.MemberId);
            }

            var loan = mapper.ToEntity(createLoanDto);
            book.AvailableCopies--; 
            loan.Book = book;   
            loan.Member = member;

            dbContext.Loans.Add(loan);
            await dbContext.SaveChangesAsync();

            return mapper.ToReadDto(loan);
        }

        public async Task<ErrorOr<ReadLoanDto>> ReturnAsync(int id)
        {
            var loan = await dbContext.Loans
                .Include(x => x.Book)
                .Include(x => x.Member)
                .FirstOrDefaultAsync(loan => loan.Id == id);

            if (loan is null)
            {
                return LoanErrors.LoanNotFound(id);
            }

            if (loan.ReturnDate is not null)
            {
                return LoanErrors.AlreadyReturned(id);
            }

            loan.ReturnDate = DateOnly.FromDateTime(DateTime.UtcNow);
            loan.Book!.AvailableCopies++;
            await dbContext.SaveChangesAsync();

            return mapper.ToReadDto(loan);
        }
    }
}
