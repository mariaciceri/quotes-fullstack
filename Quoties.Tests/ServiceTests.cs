using QuotesProject.Models;
using QuotesProject.Services;
using Quoties.Tests.Quoties.Tests;

namespace Quoties.Tests;

public class QuotesServiceTests
{
    private readonly QuotesRepository _repository = new();
    private readonly QuotesService _service;

    public QuotesServiceTests()
    {
        _service = new QuotesService(_repository);
    }
    
    [Fact]
    public async Task CreateAsync_QuoteLongerThan200_Throws()
    {
        var tooLong = new string('a', 201);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(tooLong, "Someone", null));

        Assert.Null(_repository.CreatedQuote); 
    }

    [Fact]
    public async Task CreateAsync_EmptyAuthor_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync("A quote", "   ", null));

        Assert.Null(_repository.CreatedQuote);
    }

}