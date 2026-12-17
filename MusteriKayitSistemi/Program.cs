using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MusteriKayitSistemi.Guvenlik;
using MusteriKayitSistemi.Repositories;
using MusteriKayitSistemi.Veri;

// Swagger'da 201/204/400/404 yanıtlarını otomatik belgeler
[assembly: ApiConventionType(typeof(DefaultApiConventions))]

var builder = WebApplication.CreateBuilder(args);

// Gizli ayarlar (veritabanı bağlantısı, JWT anahtarı) Git'e eklenmeyen bu dosyadan okunur
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers(options =>
    {
        // GET dışındaki istekler (ekleme, güncelleme, silme) giriş gerektirir
        options.Conventions.Add(new YazmaIslemiGirisKurali());
    })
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
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Önce POST /api/Kullanicilar/giris ile token alın, sonra buraya yapıştırın."
    });
    c.OperationFilter<SwaggerGirisFiltresi>();
});

var connectionString = builder.Configuration.GetConnectionString("BaglantiCumlesi");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "ConnectionStrings:BaglantiCumlesi bulunamadi. appsettings.Local.json dosyasina ekleyin (ornek: appsettings.Local.example.json).");
}

builder.Services.AddDbContext<VeritabaniContext>(options =>
    options.UseSqlServer(connectionString, sql =>
        // Somee veritabanı sunucusu bağlantıları ara ara kapatıyor; geçici hatalarda otomatik yeniden dene
        sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null)));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IBiletRepository, BiletRepository>();

// JWT ile kimlik doğrulama
var jwtAyarlari = JwtAyarlari.Oku(builder.Configuration);
builder.Services.AddSingleton(jwtAyarlari);
builder.Services.AddSingleton<TokenServisi>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtAyarlari.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtAyarlari.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwtAyarlari.ImzaAnahtari(),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        // 401 yanıtını da diğer hatalarla aynı biçimde döndür
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    mesaj = "Bu işlem için giriş yapmalısınız. POST /api/Kullanicilar/giris ile token alıp 'Authorization: Bearer <token>' başlığıyla gönderin."
                });
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MusteriKayitSistemi API v1");
});

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
