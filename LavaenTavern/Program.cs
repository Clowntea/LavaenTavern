using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TavernContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
    serverVersion: new MySqlServerVersion(new Version(8, 0, 36))));


// In production restrict origins appropriately.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMySite", policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyOrigin();
    });
});

var app = builder.Build();

app.UseCors("AllowMySite");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();