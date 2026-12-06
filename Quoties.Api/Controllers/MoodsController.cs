using Microsoft.AspNetCore.Mvc;
using QuotesProject.Mapper;
using QuotesProject.Models;
using QuotesProject.Services;

namespace QuotesProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoodsController(IQuotesService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MoodResponse>>> GetAll()
    {
        var moods = await service.GetMoodsAsync();
        return Ok(moods.Select(m => m.ToResponse()));
    }
}