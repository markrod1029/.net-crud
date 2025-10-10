using backendApi.Data;
using backendApi.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySQLConnection"),
        new MySqlServerVersion(new Version(8, 0, 21))
    ));

builder.Services.AddScoped<ProductRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Laptop", Category = "Electronics", Price = 45000, Stock = 15, Sales = 120 },
            new Product { Name = "Mouse", Category = "Electronics", Price = 500, Stock = 50, Sales = 200 },
            new Product { Name = "Keyboard", Category = "Electronics", Price = 1200, Stock = 30, Sales = 150 },
            new Product { Name = "Monitor", Category = "Electronics", Price = 8000, Stock = 20, Sales = 80 },
            new Product { Name = "Desk Chair", Category = "Furniture", Price = 3500, Stock = 25, Sales = 60 }
        );
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
//if (app.Environment.IsDevelopment() )
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();