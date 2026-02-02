using SimpleWebApi.Extensions;
using SimpleWebApi.Filters;
using SimpleWebApi.Infra.ServiceRegistration;
using SimpleWebApi.Mapping.User;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<GeneralExceptionFilter>();
});

builder.Services.AddServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();





