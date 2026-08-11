using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using WAB.Backend.Domain.Interfaces;
using WAB.Backend.Hubs;
using WAB.Backend.Infrastructure.Data;
using WAB.Backend.Infrastructure.Repositories;
using WAB.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSignalR();

// DbContext — terdaftar tapi WabDbContext masih kosong (belum ada DbSet).
// Siap dipakai migrasi Phase 2 tanpa perlu ubah registrasi ini.
var wabConnectionString = builder.Configuration.GetConnectionString("WabDb");
if (!string.IsNullOrWhiteSpace(wabConnectionString)
    && !wabConnectionString.StartsWith("GANTI_INI")
    && !wabConnectionString.Contains("<SERVER>"))
{
    builder.Services.AddDbContext<WabDbContext>(options =>
        options.UseSqlServer(wabConnectionString, sqlOptions =>
        {
            var dbOpts = builder.Configuration.GetSection("DbConnection").Get<DbConnectionOptions>()
                         ?? new DbConnectionOptions();
            sqlOptions.CommandTimeout(dbOpts.CommandTimeoutSeconds);
            sqlOptions.EnableRetryOnFailure(dbOpts.MaxRetryCount, TimeSpan.FromSeconds(dbOpts.MaxRetryDelaySeconds), null);
        }));
}

// Strongly-typed options untuk connection string
builder.Services.Configure<DbConnectionOptions>(
    builder.Configuration.GetSection("DbConnection"));

// Repository: InMemoryTicketRepository AKTIF. SqlTicketRepository belum dipakai.
builder.Services.AddSingleton<ITicketRepository, InMemoryTicketRepository>();

// Service: masih pakai in-memory langsung — TIDAK diubah di sesi ini.
builder.Services.AddSingleton<ITicketService, TicketService>();

// CORS Configuration for React Frontend & Mobile App
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

var webPublicPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "web", "public"));
if (Directory.Exists(webPublicPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(webPublicPath),
        RequestPath = ""
    });
}

app.UseAuthorization();

app.MapControllers();
app.MapHub<ServiceWorkflowHub>("/hubs/service-workflow");

app.Run();
