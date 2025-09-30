using Microsoft.Extensions.FileProviders;
using SiteServer.Contexts;
using SiteServer.Controllers.Authentication;
using SiteServer.Controllers.Diagram;
using SiteServer.Controllers.Table;
using SiteServer.Controllers.Catalog;
using SiteServer.Controllers.Details;
using SiteServer.Utility;
using SiteServer.Repository.Get_List_Repository;
using SiteServer.Repository.Get_One_Repository;
using SiteServer.Repository.Add_To_DataBase;
using SiteServer.Repository.Update_Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IDiagramService, DiagramService>();
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IDetailsService, DetailsService>();
builder.Services.AddScoped<IGOTYService, GOTYService>();

builder.Services.AddScoped<IDiagramFuncModel, DiagramFuncModel>();

builder.Services.AddScoped<IGet_Count_Repository, Get_Count_Repository>();
builder.Services.AddScoped<IGet_List_Repository, Get_List_Repository>();
builder.Services.AddScoped<IGet_One_Repository, Get_One_Repository>();
builder.Services.AddScoped<IAdd_To_DataBase, Add_To_DataBase>();
builder.Services.AddScoped<IUpdate_Repository, Update_Repository>();

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddDbContext<DBContext>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // 👈 Разрешаем Angular
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
// Настройка для обслуживания статических файлов из директории "StaticFiles"
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "StaticFiles")),
    RequestPath = "/static"
});

app.UseCors(x => x
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());

app.UseHttpsRedirection();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");



app.Run();
