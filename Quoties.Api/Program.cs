using QuotesProject.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IQuotesRepository, QuotesRepository>();
builder.Services.AddDbContext<QuotesDbContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("QuotiesDb")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseDefaultFiles(); //serves wwwroot/index
app.UseStaticFiles(); // serves files from wwwroot

app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
