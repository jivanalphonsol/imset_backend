using BusinessAccessLayer;
using BusinessAccessLayer.Helpers;
using DataAccessLayer.Log;
using DataObject;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;

const long MaxRequestBytes = 12582912; // 12 MB, same as IMSET web.config

var builder = WebApplication.CreateBuilder(args);

// Static initialisation, like Cryptohelper.Initialize in Health_360.
var webRoot = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(webRoot);
FileStorageHelper.Initialize(webRoot);
LoggerDAL.Initialize(Path.Combine(builder.Environment.ContentRootPath, "ErrorFile"));
AuthTokenBAL.EnsureConfigured();

// IMSET pages sent "Access-Control-Allow-Origin: *". Restrict with Cors:AllowedOrigins in production.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebsite", policy =>
    {
        if (allowedOrigins.Length == 0) policy.AllowAnyOrigin();
        else policy.WithOrigins(allowedOrigins);
        policy.AllowAnyHeader().AllowAnyMethod();
    });
});

builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = MaxRequestBytes);
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = MaxRequestBytes);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Imset API", Version = "v1" });
    // [ValidateToken] reads the Authorization header itself; this just lets Swagger UI send it.
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Replaces Global.asax Application_Error: log, then return a generic 500.
app.UseExceptionHandler(errorApp => errorApp.Run(async ctx =>
{
    var ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
    LoggerDAL.FnStoreErrorLog("Application_Error", ctx.Request.Path, "Unhandled exception", ex?.StackTrace, ex?.Message);
    ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await ctx.Response.WriteAsJsonAsync(ApiResponse<object>.FailureResponse("An unexpected error occurred."));
}));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowWebsite");

// Local development runs on plain http://localhost:5080; redirecting to https breaks cross-origin POSTs from the website.
if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();

// Serves uploaded files: /Blogimage/<file> and /ProductCatalogues/<file> (the paths stored in the database).
app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(webRoot) });

app.UseAuthorization();

app.MapControllers();

app.Run();
