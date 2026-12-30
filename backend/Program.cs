using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using GectorSale.Api.Data;
using GectorSale.Api.Domain;
using GectorSale.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Host=localhost;Port=5432;Database=gector_sale;Username=gector;Password=gector_demo_password";

builder.Services
    .AddOptions<DemoOptions>()
    .Bind(builder.Configuration.GetSection("Demo"));
builder.Services
    .AddOptions<StaffOptions>()
    .Bind(builder.Configuration.GetSection("Staff"));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<OrderAccessService>();
builder.Services.AddScoped<StaffAuthService>();
builder.Services.AddScoped<OrderViewMapper>();
builder.Services.AddScoped<IdempotencyService>();
builder.Services.AddScoped<OrderWorkflowService>();
builder.Services.AddSingleton<InvoicePdfService>();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gector Sale API",
        Version = "v1",
        Description = "Учебный API кабинета покупателя Gector Sale: демо-заявки, подтверждение и учебная оплата, счёт PDF на лету, служебные операции персонала.",
    });

    options.AddSecurityDefinition("StaffToken", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Name = "X-Staff-Token",
        Description = "Токен персонала для /api/staff/* (заголовок X-Staff-Token).",
    });
    options.AddSecurityDefinition("OrderToken", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Name = "X-Order-Token",
        Description = "Токен доступа к не-демо заявке (или query-параметр ?token=). Для демо-заявок при Demo:PublicAccess=true не требуется.",
    });

    var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Применяем миграции и создаём/проверяем демо-заказы при старте.
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    const int maxAttempts = 12;
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            await db.Database.MigrateAsync();
            await DemoSeeder.EnsureSeededAsync(db);
            break;
        }
        catch (Exception ex) when (attempt < maxAttempts &&
                                   ex is NpgsqlException or TimeoutException or InvalidOperationException)
        {
            app.Logger.LogWarning(ex, "Database startup attempt {Attempt}/{MaxAttempts} failed; retrying in 2s.", attempt, maxAttempts);
            await Task.Delay(TimeSpan.FromSeconds(2));
            db.ChangeTracker.Clear();
        }
    }
}

// Единый формат ошибок API (ProblemDetails) и запрет кэширования динамических ответов.
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.Headers.CacheControl = "no-store";
    }

    try
    {
        await next();
    }
    catch (ApiException ex) when (!context.Response.HasStarted)
    {
        context.Response.StatusCode = ex.StatusCode;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = ex.StatusCode,
            Title = ex.Title,
            Detail = ex.Detail,
            Instance = context.Request.Path,
        }, options: null, contentType: "application/problem+json", cancellationToken: context.RequestAborted);
    }
    catch (Exception ex) when (!context.Response.HasStarted)
    {
        app.Logger.LogError(ex, "Unhandled API error for {Method} {Path}.", context.Request.Method, context.Request.Path);
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Internal server error",
            Detail = "An unexpected error occurred while processing the request.",
            Instance = context.Request.Path,
        }, options: null, contentType: "application/problem+json", cancellationToken: context.RequestAborted);
    }
});

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "swagger";
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Gector Sale API v1");
    options.DocumentTitle = "Gector Sale API — Swagger";
});

app.MapGet("/health", async (AppDbContext db, CancellationToken ct) =>
{
    try
    {
        var ok = await db.Database.CanConnectAsync(ct);
        return ok
            ? Results.Ok(new { status = "ok", database = "ok" })
            : Results.Json(new { status = "degraded", database = "unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch
    {
        return Results.Json(new { status = "degraded", database = "unavailable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapControllers();

app.Run();
