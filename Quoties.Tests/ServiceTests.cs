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
}