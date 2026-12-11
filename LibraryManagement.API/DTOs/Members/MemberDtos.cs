namespace LibraryManagement.API.DTOs.Members;

public record CreateMemberDto
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
}

public record UpdateMemberDto
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
}

public record ReadMemberDto
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public bool IsActive { get; init; }
}
