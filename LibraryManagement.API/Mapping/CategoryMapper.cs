using LibraryManagement.API.DTOs.Categories;
using LibraryManagement.API.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.API.Mapping;

[Mapper]
public partial class CategoryMapper
{
    public partial ReadCategoryDto ToReadDto(Category source);

    [MapperIgnoreTarget(nameof(Category.Id))]
    public partial Category ToEntity(CreateCategoryDto source);

    [MapperIgnoreTarget(nameof(Category.Id))]
    public partial void UpdateEntity(UpdateCategoryDto source, [MappingTarget] Category target);
}
