using Microsoft.EntityFrameworkCore;
using BuildingManager.API.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. DODAVANJE SERVISA
builder.Services.AddControllers();
// Swagger služi za testiranje API-ja (Prioritet: Visok za razvoj)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. POVEZIVANJE SA BAZOM (Entity Framework)
// Ovde koristimo "DefaultConnection" koji smo upisali u appsettings.json
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();