using Microsoft.EntityFrameworkCore;
using MusteriKayitSistemi.Repositories;
using MusteriKayitSistemi.Veri;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("BaglantiCumlesi")
    ?? throw new InvalidOperationException("Connection string 'BaglantiCumlesi' bulunamadi.");

builder.Services.AddDbContext<VeritabaniContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IBiletRepository, BiletRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MusteriKayitSistemi API v1");
});

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization();

app.MapControllers();

app.Run();
// Test yorum satiri
//test satırı
//ziya hoca iyi ki varrr