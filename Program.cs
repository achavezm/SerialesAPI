using Microsoft.EntityFrameworkCore;
using SerialesAPI.Data;
using SerialesAPI.Interface;

var builder = WebApplication.CreateBuilder(args);
//builder.WebHost.UseUrls("http://192.168.55.101:4002");
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<ISerialService, SerialService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();