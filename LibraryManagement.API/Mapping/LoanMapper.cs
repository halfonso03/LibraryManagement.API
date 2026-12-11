using LibraryManagement.API.DTOs.Loans;
using LibraryManagement.API.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.API.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class LoanMapper
{
    public partial ReadLoanDto ToReadDto(Loan source);

    [MapperIgnoreTarget(nameof(Loan.Id))]
    [MapperIgnoreTarget(nameof(Loan.Book))]
    [MapperIgnoreTarget(nameof(Loan.Member))]
    [MapperIgnoreTarget(nameof(Loan.ReturnDate))]
    public partial Loan ToEntity(CreateLoanDto source);
   
}
