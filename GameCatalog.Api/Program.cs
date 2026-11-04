using System.Text;
using GameCatalog.Api.Contexts;
using GameCatalog.Api.Interfaces.Queries;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Services;
using GameCatalog.Api.Interfaces.Utility;
using GameCatalog.Api.Queries;
using GameCatalog.Api.Repository;
using GameCatalog.Api.Services;
using GameCatalog.Api.Utility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
/*
var telegram = new TelegramReaderService(builder.Configuration);

await telegram.StartAsync();

await Task.Delay(Timeout.Infinite);
*/
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!
                )
            ),

            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true
        };
    });

builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DBConnection")));

builder.Services.AddAuthorization();


// Add services to the container.
builder.Services.AddScoped<TokenService>();

builder.Services.AddSingleton<IGameCacheService, GameCacheService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddHostedService<CurrencyBackgroundService>();
builder.Services.AddScoped<ITelegramReaderService, TelegramReaderService>();

builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IDiagramService, DiagramService>();
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IOwnershipService, OwnershipService>();
builder.Services.AddScoped<IGOTYService, GOTYService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IChangeService, ChangeService>();
builder.Services.AddScoped<IReplayService, ReplayService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IOwnershipService, OwnershipService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IDetailsService, DetailsService>();

builder.Services.AddScoped<IDiagramFuncModel, DiagramFuncModel>();

builder.Services.AddScoped<IGet_Count_Repository, Get_Count_Repository>();
builder.Services.AddScoped<IDelete_From_Repository, Delete_From_Repository>();
builder.Services.AddScoped<IGet_List_Repository, Get_List_Repository>();
builder.Services.AddScoped<IGet_One_Repository, Get_One_Repository>();
builder.Services.AddScoped<IAdd_To_DataBase, Add_To_DataBase>();
builder.Services.AddScoped<IUpdate_Repository, Update_Repository>();
builder.Services.AddScoped<IUpdate_Many_Repository, Update_Many_Repository>();
builder.Services.AddScoped<ISum_Repository, Sum_Repository>();
builder.Services.AddScoped<IGenericTableRepository, GenericTableRepository>();


builder.Services.AddScoped<IGroupBy_func, GroupBy_func>();
builder.Services.AddScoped<ISelect_func, Select_func>();
builder.Services.AddScoped<IWhere_func, Where_func>();
builder.Services.AddScoped<IJoin_func, Join_func>();

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddDbContext<DBContext>();
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
/*builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // 👈 Разрешаем Angular
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});*/

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontends",
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:4200", // Angular
                "http://localhost:3000"  // React
            )
            .AllowAnyMethod()
            .AllowAnyHeader();
        });
});


builder.Services.AddOutputCache();


var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
// Настройка для обслуживания статических файлов из директории "StaticFiles"
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "StaticFiles")),
    RequestPath = "/static"
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/*app.UseCors(x => x
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
*/


app.UseCors("AllowFrontends");

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseOutputCache();

app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();
