using LibraryManagement.API.DTOs.Authors;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace LibrayManagement.IntegrationTests.Utils;

public class TestDataFactory (HttpClient _client)
{
    public async Task<ReadAuthorDetailDto> CreateAuthorAsync()
    {
        var createAuthorDto = new CreateAuthorDto { FirstName = "John", LastName = "Doe", YearOfBirth = 1980 };
        var createdAuthorResponse = await _client.PostAsJsonAsync("/api/authors", createAuthorDto);
        var createdAuthor = await createdAuthorResponse.ReadPayloadAsync<ReadAuthorDetailDto>();
        await createdAuthorResponse.EnsureSuccessStatusCodeWithDetailsAsync();
        return createdAuthor;
    }



}
