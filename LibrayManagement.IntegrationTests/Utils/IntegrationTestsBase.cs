using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Categories;
using LibraryManagement.API.DTOs.Users;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Services.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace LibraryManagement.IntegrationTests.Utils;

public abstract class IntegrationTestsBase
{
    protected WebApplicationFactory<Program> Factory;
    protected HttpClient Client;
    protected TestDataFactory TestDataFactory;
    protected abstract string DatabaseName { get;  }
    protected virtual string BaseUrl { get; } = string.Empty;
    protected string LibrarianEmail = "admin@library.com";
    protected string LibrarianPassword = "Pa$$word#1";

    [OneTimeSetUp]
    public void Setup()
    {
        Factory = new WebApplicationFactory<Program>().
            WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IDbContextOptionsConfiguration<LibraryDbContext>>();
                    services.RemoveAll<LibraryDbContext>();
                    services.AddDbContext<LibraryDbContext>(options =>
                        options.UseInMemoryDatabase(DatabaseName).ConfigureWarnings(
                                warning => warning.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
                    services.Configure<PasswordHasherOptions>(options => options.IterationCount = 1);
                });

                builder.UseSetting(
                    "JwtSettings:Key",
                    "integraton-test-signing-key-at-least-32-bytes-long");
            });

        Client = Factory.CreateClient();
        TestDataFactory = new TestDataFactory(Client);

    }

    [SetUp]
    public async Task SetUp()
    {
        using var scope = Factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();

        await CreateLibrarianAsync();
        var librarianToken = await LoginAsync(LibrarianEmail, LibrarianPassword);

        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", librarianToken);
    }

    private async Task<string?> LoginAsync(string librarianEmail, string librarianPassword)
    {
        var loginDto = new LoginDto() { Email = librarianEmail, Password = librarianPassword };

        using var scope = Factory.Services.CreateScope();
        var authenticationService = scope.ServiceProvider.GetRequiredService<IAuthenticationService>();

        var result = await authenticationService.LoginAsync(loginDto);
        return result.Value;
    }

    protected async Task<HttpClient> CreateAuthenticatedClientAsync(string email, string password)
    {
        var token = await LoginAsync(email, password);
        var authenticatedClient = Factory.CreateClient();
        authenticatedClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return authenticatedClient;
    }

    private async Task CreateLibrarianAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();


        if (!await userManager.Users.AnyAsync(x => x.UserName == LibrarianEmail))
        {
            var librarian = new ApplicationUser
            {
                Email = LibrarianEmail,
                UserName = LibrarianEmail
            };

            await roleManager.CreateAsync(new IdentityRole(Roles.Librarian));
            await roleManager.CreateAsync(new IdentityRole(Roles.Member));

            await userManager.CreateAsync(librarian, LibrarianPassword);
            await userManager.AddToRoleAsync(librarian, Roles.Librarian);
        }
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        Client.Dispose();
        Factory.Dispose();
    }

    protected async Task<HttpResponseMessage> PostAsync<T>(T createDto)
    {
        return await Client.PostAsJsonAsync(BaseUrl, createDto);
    }

    protected async Task<HttpResponseMessage> GetByIdAsync(int id)
    {
        return await Client.GetAsync($"{BaseUrl}/{id}");
    }

    protected async Task<HttpResponseMessage> GetAllAsync()
    {
        return await Client.GetAsync(BaseUrl);
    }

    protected async Task<HttpResponseMessage> PutAsync<T>(T updateDto, int id)
    {
        return await Client.PutAsJsonAsync($"{BaseUrl}/{id}", updateDto);
    }
    //protected async Task<ReadCategoryDto> CreateAsync<CreateCategoryDto, ReadCategoryDto>(CreateCategoryDto createDto)
    //{
    //    var createResponse = await PostAsync(createDto);

    //    await createResponse.EnsureSuccessStatusCodeWithDetailsAsync();

    //    return (await createResponse.ReadPayloadAsync<ReadCategoryDto>())!;
    //}

    protected async Task<TReadDto> CreateAsync<TCreateDto, TReadDto>(
    TCreateDto createDto)
    {
        var createResponse = await PostAsync(createDto);

        await createResponse.EnsureSuccessStatusCodeWitDetailsAsync();

        return (await createResponse.ReadPayloadAsync<TReadDto>())!;
    }

    protected async Task<HttpResponseMessage> PatchWithoutBodyAsync(string uri)
    {
        return await Client.PatchAsync(uri, null);
    }

    protected async Task<HttpResponseMessage> DeleteAsync(int id)
    {
        return await Client.DeleteAsync($"{BaseUrl}/{id}");
    }

    protected async Task AssertCategoryExistsInTheDatabase(int id, string categoryName)
    {
        var getCategoryResponse = await GetByIdAsync(id);
        Assert.That(getCategoryResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var categoryFromGetResponse = await getCategoryResponse.ReadPayloadAsync<ReadCategoryDto>();
        Assert.That(categoryFromGetResponse, Is.Not.Null);
        Assert.That(categoryFromGetResponse.Name, Is.EqualTo(categoryName));
    }

    protected async Task<HttpResponseMessage> GetWithQuery(
                                string uri,
                                Dictionary<string, string?> queryParameters)
    {
        var url = QueryHelpers.AddQueryString(uri, queryParameters);

        return await Client.GetAsync(url);
    }


}
