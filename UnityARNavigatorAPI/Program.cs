using Microsoft.EntityFrameworkCore;
using UnityARNavigatorAPI.Data;
using UnityARNavigatorAPI.Services; // 네임스페이스 추가

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 추가한 부분
builder.WebHost.UseUrls("http://0.0.0.0:5000");  // 모든 IPv4 주소에서 포트 5000을 듣게 함


// 추가한 부분
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 추가한 부분
builder.Services.AddScoped<IRouteService, RouteService>(); 



 
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
