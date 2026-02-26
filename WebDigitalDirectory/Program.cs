using Microsoft.EntityFrameworkCore;
using WebDigitalDirectory.clsHelper;
using WebDigitalDirectory.Data;
using WebDigitalDirectory.Interfaces;
using WebDigitalDirectory.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Cake Shop API",
        Version = "v1",
        Description = "This api is based on WebDigitalDirectory"
    });
});
builder.Services.AddDbContext<DigitalDirectoryDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("CS"));
});

builder.Services.AddTransient<IServiceManager, ServiceDataMaster>();
builder.Services.AddTransient<IUserManager, UserDataService>();
builder.Services.AddTransient<IJwtHandler, JwtHandler>();
builder.Services.AddTransient<ICategoryManager, CategoryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
