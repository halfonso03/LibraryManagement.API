using LibraryManagement.API.DTOs.Authors;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.API.Mapping;

[Mapper]
public partial class BookMapper
{
    public partial ReadBookDto ToReadDto(Book source);

    [MapperIgnoreTarget(nameof(Book.Id))]
    [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
    public partial Book ToEntity(CreateBookDto source);

    [MapperIgnoreTarget(nameof(Book.Id))]
    [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
    public partial void UpdateEntity(UpdateBookDto source, [MappingTarget] Book target);

}
