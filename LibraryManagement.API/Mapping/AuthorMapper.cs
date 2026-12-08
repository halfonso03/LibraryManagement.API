using LibraryManagement.API.DTOs.Authors;
using LibraryManagement.API.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.API.Mapping;

[Mapper]
public partial class AuthorMapper
{
    public partial ReadAuthorDetailDto ToReadDetailDto(Author source);

    public partial ReadAuthorDto ToReadDto(Author source);

    [MapperIgnoreTarget(nameof(Author.Id))]
    public partial Author ToEntity(CreateAuthorDto source);

    [MapperIgnoreTarget(nameof(Author.Id))]
    public partial void UpdateEntity(UpdateAuthorDto source, [MappingTarget] Author target);

}
