using Microsoft.AspNetCore.Mvc;
using QuotesProject.Data;
using QuotesProject.Mapper;
using QuotesProject.Models;

namespace QuotesProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuotesController(IQuotesRepository repository) : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var quote = repository.GetQuote(id);
        if (quote == null) return NotFound();
        
        return Ok(QuoteMapper.ToQuote(quote));
    }

    [HttpGet("ids")]
    public IActionResult GetAllIds()
    {
        var allIds = repository.GetAllIds();
        return Ok(allIds);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddQuote(CreateQuoteDto quote)
    {
        var newQuote = await repository.Create(QuoteMapper.ToEntity(quote));
        return CreatedAtAction(
            nameof(GetById),
            new { id = newQuote.Id },
            QuoteMapper.ToQuote(newQuote));
    }

    [HttpPut("{id}")]
    public IActionResult UpdateQuote(int id)
    {
        return Ok("Hello World!");
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuote(int id)
    {
        var deleted = await repository.Delete(id);
        return deleted ? NoContent() : NotFound();
    }
    
}
