using LibraryManagement.API.DTOs.Authors;
using LibraryManagement.API.DTOs.Books;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace LibrayManagement.IntegrationTests.Utils;

public class TestDataFactory (HttpClient _client)
{
    public async Task<ReadAuthorDetailDto> CreateAuthorAsync(
        string firstName = "John",
        string lastName = "Doe",
        int yearOfBirth = 1980)
    {
        var createAuthorDto = new CreateAuthorDto { FirstName = firstName, LastName = lastName, YearOfBirth = yearOfBirth };
        var createdAuthorResponse = await _client.PostAsJsonAsync("/api/authors", createAuthorDto);
        var createdAuthor = await createdAuthorResponse.ReadPayloadAsync<ReadAuthorDetailDto>();
        await createdAuthorResponse.EnsureSuccessStatusCodeWithDetailsAsync();
        return createdAuthor;
    }

    public async Task<ReadBookDto> CreateBookAsync(
        int[] authorIds,
        int categoryId ,
        string title = "Some Title",
        int totalCopies = 3)
    {
        var createBookDto = new CreateBookDto {
            AuthorIds = authorIds, 
            Title = title,
            CategoryId = categoryId, 
            TotalCopies = totalCopies
        };

        var createBookResponse = await _client.PostAsJsonAsync("/api/books", createBookDto);

        await createBookResponse.EnsureSuccessStatusCodeWithDetailsAsync();

        var createdBook = await createBookResponse.ReadPayloadAsync<ReadBookDto>();

        return createdBook;
    }

    public async Task<ReadBookDto> CreateBookAsync(
      int categoryId,
      string title = "Some Title",
      int totalCopies = 3)
    {
        var author = await CreateAuthorAsync();
        return await CreateBookAsync([author.Id], categoryId, title, totalCopies);
    }
}
