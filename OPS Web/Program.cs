using Google.Api;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.DataProtection;
using OPS.Controladores.Controllers;
using OPS_Web.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<WeatherForecastService>();
builder.Services.AddControllers();
builder.Services.AddControllersWithViews()
        .AddApplicationPart(typeof(AlgoritmoController).Assembly);

builder.Services.AddDataProtection()
       .PersistKeysToFileSystem(new DirectoryInfo(@"C:\Llaves\"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAnyOrigin",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseCors(x => x
          .AllowAnyMethod()
          .AllowAnyHeader()
          .SetIsOriginAllowed(origin => true) // allow any origin
          .AllowCredentials()); // allow credentials
app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapDefaultControllerRoute();
    endpoints.MapControllers();
    // Agregar una ruta personalizada "/SVG" que no se asocie a un controlador
    endpoints.MapGet("/SVG/{*path}", async context =>
    {
        var path = context.Request.RouteValues["path"] as string;
        if (!string.IsNullOrEmpty(path))
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "SVG", path);
            if (File.Exists(filePath))
            {
                // Establecer el tipo MIME en "image/svg+xml"
                context.Response.ContentType = "image/svg+xml";
                await context.Response.SendFileAsync(filePath);
                return;
            }
        }
        context.Response.StatusCode = StatusCodes.Status404NotFound;
    });
});
app.Run();
