using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var useInMemory = Environment.GetEnvironmentVariable("USE_INMEMORY") == "true" || builder.Configuration.GetValue<bool?>("UseInMemory") == true;

if(useInMemory) builder.Services.AddDbContext(orders.Infrastructure.AppDbContext>(o => o.UseInMemoryDatabase("orders-dev"));
else builder.Services.AddDbContext<orders.Infrastructure.AppDbContext>(o => o.UseInMemoryDatabase("orders-dev")); // Replace with SQL in prod

builder.Services.AddScoped(orders.Infrastructure.Repositories.OrdersRepository>();
builder.Services.AddScoped(orders.Domain.Repositories.IOrdersRepository, orders.Infrastructure.Repositories.OrdersRepository>();

builder.Services.AddAutoMapper(typeof(orders.Application.Mapping.MappingProfile));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<orders.Application.Validators.CreateOrdersValidator>();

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
    c.SwaggerDoc("v1", new OpenApiInfo{{ Title = "Orders API", Version = "v1" }});
});

var app = builder.Build();
if(app.Environment.IsDevelopment()){{ app.UseSwagger(); app.UseSwaggerUI(); }}
app.UseAuthentication(); app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new {{ service = "Orders", status = "ok" }}));

app.MapGet("/orders", async (orders.Domain.Repositories.IOrdersRepository repo) => Results.Ok(await repo.GetAllAsync()));
app.MapPost("/orders", async (orders.Domain.Models.CreateOrdersDto dto, orders.Domain.Repositories.IOrdersRepository repo, orders.Infrastructure.AppDbContext db) => {
    var entity = dto.ToEntity();
    await repo.AddAsync(entity);
    await db.SaveChangesAsync();
    return Results.Created($"/orders/{{entity.Id}}", entity);
});

app.Run();
public partial class Program {{ }}