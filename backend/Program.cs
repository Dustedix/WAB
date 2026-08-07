using System.Text.Json.Serialization;
using WAB.Backend.Hubs;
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

// Configure the HTTP request pipeline.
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
