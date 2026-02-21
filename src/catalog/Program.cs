using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var useInMemory = Environment.GetEnvironmentVariable("USE_INMEMORY") == "true" || builder.Configuration.GetValue<bool?>("UseInMemory") == true;

if(useInMemory) builder.Services.AddDbContext(catalog.Infrastructure.AppDbContext>(o => o.UseInMemoryDatabase("catalog-dev"));
else builder.Services.AddDbContext<catalog.Infrastructure.AppDbContext>(o => o.UseInMemoryDatabase("catalog-dev")); // Replace with SQL in prod

builder.Services.AddScoped(catalog.Infrastructure.Repositories.CatalogRepository>();
builder.Services.AddScoped(catalog.Domain.Repositories.ICatalogRepository, catalog.Infrastructure.Repositories.CatalogRepository>();

builder.Services.AddAutoMapper(typeof(catalog.Application.Mapping.MappingProfile));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<catalog.Application.Validators.CreateCatalogValidator>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "dev-key-should-be-32chars-minimum!!!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c=>{
    c.SwaggerDoc("v1", new OpenApiInfo{{ Title = "Catalog API", Version = "v1" }});
});

var app = builder.Build();
if(app.Environment.IsDevelopment()){{ app.UseSwagger(); app.UseSwaggerUI(); }}
app.UseAuthentication(); app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new {{ service = "Catalog", status = "ok" }}));

app.MapGet("/catalog", async (catalog.Domain.Repositories.ICatalogRepository repo) => Results.Ok(await repo.GetAllAsync()));
app.MapPost("/catalog", async (catalog.Domain.Models.CreateCatalogDto dto, catalog.Domain.Repositories.ICatalogRepository repo, catalog.Infrastructure.AppDbContext db) => {
    var entity = dto.ToEntity();
    await repo.AddAsync(entity);
    await db.SaveChangesAsync();
    return Results.Created($"/catalog/{{entity.Id}}", entity);
});

app.Run();
public partial class Program {{ }}