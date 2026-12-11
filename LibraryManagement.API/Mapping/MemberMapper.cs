using LibraryManagement.API.DTOs.Members;
using LibraryManagement.API.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.API.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MemberMapper
{
    public partial ReadMemberDto ToReadDto(Member source);

    [MapperIgnoreTarget(nameof(Member.Id))]
    [MapperIgnoreTarget(nameof(Member.IsActive))]
    [MapperIgnoreTarget(nameof(Member.Loans))]
    public partial Member ToEntity(CreateMemberDto source);

    [MapperIgnoreTarget(nameof(Member.Id))]
    [MapperIgnoreTarget(nameof(Member.IsActive))]
    [MapperIgnoreTarget(nameof(Member.Loans))]
    public partial void UpdateEntity(UpdateMemberDto source, [MappingTarget] Member target);
}
