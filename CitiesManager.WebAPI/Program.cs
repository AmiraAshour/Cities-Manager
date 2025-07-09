using CitiesManager.WebAPI.DatabaseContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
  options.Filters.Add(new ProducesAttribute("application/json"));
  options.Filters.Add(new ConsumesAttribute("application/json"));
}).AddXmlSerializerFormatters();

builder.Services.AddApiVersioning(options =>
{
  options.ApiVersionReader=new UrlSegmentApiVersionReader();//read version from url
 
  //options.ApiVersionReader=new QueryStringApiVersionReader();//read version from query string as "api-version=1.0"
  //options.ApiVersionReader = new HeaderApiVersionReader();// read from header as "api-version: 1.0"


  options.DefaultApiVersion = new ApiVersion(1, 0);
  options.AssumeDefaultVersionWhenUnspecified = true;
});

builder.Services.AddDbContext<ApplicationDbContext>(opyions =>
{
  opyions.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

builder.Services.AddCors(options =>
{
  options.AddDefaultPolicy(policy =>
  {
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
  });
});

// swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
  options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "api.xml"));

  options.SwaggerDoc("v1", new OpenApiInfo() { Title = "Cities web api", Version = "1.0" });
  options.SwaggerDoc("v2", new OpenApiInfo() { Title = "Cities web api", Version = "2.0" });
});

builder.Services.AddVersionedApiExplorer(options =>
{
  options.GroupNameFormat = "'v'VVV";
  options.SubstituteApiVersionInUrl = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors();
app.UseHsts();
app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
  options.SwaggerEndpoint("/swagger/v1/swagger.json", "1.0");
  options.SwaggerEndpoint("/swagger/v2/swagger.json", "2.0");
});

app.UseAuthorization();

app.MapControllers();

app.Run();
