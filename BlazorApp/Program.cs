using BlazorApp.Data;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Bind settings
builder.Services.Configure<ProductDatabaseSettings>(builder.Configuration.GetSection("ProductDatabaseSettings"));

var useMongo = builder.Configuration.GetValue<bool>("UseMongo", false);// Eso definir en el appsettings para utilizar mongo

// Valido si usoMongo o no como un flag si utilizo entonces la funcionalidad sera con mongo si no solo en memoria
if (useMongo)
{
    // En esta parte estoy registrando el servicio de mongo 
    builder.Services.AddSingleton<IProductService, MongoProductService>();
}
else
{
    // En esta parte estoy registrando pero el servicio de memoria 
    builder.Services.AddSingleton<IProductService, InMemoryProductService>();
}

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");
app.Run();
