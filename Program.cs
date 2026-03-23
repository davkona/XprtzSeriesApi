using Microsoft.EntityFrameworkCore;
using XprtzSeriesApi.Clients;
using XprtzSeriesApi.Clients.Mappers;
using XprtzSeriesApi.Data;
using XprtzSeriesApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=app.db"));
builder.Services.AddScoped<IShowService, ShowService>();
// builder.Services.AddHostedService<TvMazeImportService>();
builder.Services.AddHttpClient<ITvMazeClient, TvMazeClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["TvMazeApiSettings:BaseUrl"]);
});
builder.Services.AddSingleton<IShowMapper, ShowMapper>();

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.UseHttpsRedirection();

app.Run();
