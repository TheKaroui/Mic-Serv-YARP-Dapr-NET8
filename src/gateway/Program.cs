using Microsoft.ReverseProxy;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional:false, reloadOnChange:true);
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => { c.SwaggerDoc("v1", new OpenApiInfo{ Title = "Gateway", Version = "v1" }); });
var app = builder.Build();
if(app.Environment.IsDevelopment()){ app.UseSwagger(); app.UseSwaggerUI(); }
app.MapGet("/", () => Results.Ok(new { status = "gateway" }));
app.MapReverseProxy();
app.Run();
public partial class Program { }