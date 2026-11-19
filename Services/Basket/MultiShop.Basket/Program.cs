using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.Options;
using MultiShop.Basket.LoginService;
using MultiShop.Basket.Services;
using MultiShop.Basket.Settings;
using System.IdentityModel.Tokens.Jwt;

var builder = WebApplication.CreateBuilder(args);

// sistemi kullanacak kiþinin giriþ yapmýþ olmasýný zorunlu kýlar.
var requireAuthorizePolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();


// jwt yapýlandýrýlmasý
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt =>
{
    opt.Authority = builder.Configuration["IdentityServerUrl"];
    opt.Audience = "ResourceBasket";
    opt.RequireHttpsMetadata = false;
    opt.MapInboundClaims = false;
});

// http isteðine eriþim
builder.Services.AddHttpContextAccessor();

// servisleri sisteme tanýtma
builder.Services.AddScoped<ILoginService,LoginService>();
builder.Services.AddScoped<IBasketService, BasketService>();

// appsetting ayarlarýný okuma 
builder.Services.Configure<RedisSettings>(builder.Configuration.GetSection("RedisSettings"));

// redis baðlantýsý oluþturma 
builder.Services.AddSingleton<RedisService>(sp =>
{
    var redisSettings = sp.GetRequiredService<IOptions<RedisSettings>>().Value;
    var redis = new RedisService(redisSettings.Host, redisSettings.Port);
    redis.Connect();
    return redis;
});

//AuthorizeFilter kullanarak bu güvenlik politikasýný bütün Controller'lara global olarak uyguluyoruz.
//Yani her Controller'a tek tek [Authorize] yazmamýza gerek kalmýyor.
builder.Services.AddControllers(opt =>
{
    opt.Filters.Add(new AuthorizeFilter(requireAuthorizePolicy));
});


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

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
