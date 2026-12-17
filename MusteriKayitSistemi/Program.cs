using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusteriKayitSistemi.Repositories;
using MusteriKayitSistemi.Veri;

// Swagger'da 201/204/400/404 yanıtlarını otomatik belgeler
[assembly: ApiConventionType(typeof(DefaultApiConventions))]

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Doğrulama hatalarını diğer hatalarla aynı biçimde döndür: { "mesaj": "...", "hatalar": [...] }
        options.InvalidModelStateResponseFactory = context =>
        {
            var hatalar = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Gönderilen veri geçersiz." : e.ErrorMessage)
                .Distinct()
                .ToList();

            return new BadRequestObjectResult(new
            {
                mesaj = hatalar.FirstOrDefault() ?? "Gönderilen veri geçersiz.",
                hatalar
            });
        };
    });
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


