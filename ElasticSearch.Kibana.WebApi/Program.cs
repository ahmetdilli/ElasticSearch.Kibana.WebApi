using ElasticSearch.Kibana.WebApi.ElasticSearchClientExtension;
using ElasticSearch.Kibana.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Elasticsearch Configuration
builder.Services.AddElasticSearchClient(builder.Configuration.GetSection("Elasticsearch:Url").Value ?? "http://localhost:9200");

// Dependency Injection
builder.Services.AddScoped<ProductDataService>();

builder.Services.AddSwaggerGen();

builder.Services.AddEndpointsApiExplorer();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ElasticSearch.Kibana.WebApi v1");
        c.RoutePrefix = "swagger"; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
