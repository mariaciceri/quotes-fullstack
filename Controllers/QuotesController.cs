using Microsoft.AspNetCore.Mvc;
using QuotesProject.Data;
using QuotesProject.Mapper;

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
    
    [HttpPost]
    public IActionResult AddQuote()
    {
        return Created();
    }

    [HttpPut("{id}")]
    public IActionResult UpdateQuote(int id)
    {
        return Ok("Hello World!");
    }
    
    [HttpDelete("{id}")]
    public IActionResult DeleteQuote(int id)
    {
        return NoContent();
    }
    
}
