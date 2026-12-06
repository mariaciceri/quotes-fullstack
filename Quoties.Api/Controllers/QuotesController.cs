using Microsoft.AspNetCore.Mvc;
using QuotesProject.Mapper;
using QuotesProject.Models;
using QuotesProject.Services;

namespace QuotesProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuotesController(IQuotesService service) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var quote = await service.GetQuoteAsync(id);
        if (quote == null) return NotFound();

        return Ok(quote.ToQuote());
    }

    [HttpGet("ids")]
    public async Task<IActionResult> GetAllIds(int? moodId)
    {
        var allIds = await service.GetQuoteIdsAsync(moodId);
        return Ok(allIds);
    }

    [HttpPost]
    public async Task<IActionResult> AddQuote(CreateQuoteRequest quote)
    {
        try
        {
            var newQuote = await service.CreateAsync(
                quote.Content,
                quote.Author,
                quote.MoodId
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = newQuote.Id },
                QuoteMapper.ToQuote(newQuote));
        }
        catch(ArgumentException e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteQuote(int id)
    {
        var deleted = await service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}