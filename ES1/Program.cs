using ES1.Services;
using ES1.Services.Github;
using ES1.Services.News;
using ES1.Services.Weather;
using Microsoft.OpenApi;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ES1 API", Version = "v1" });
});


builder.Services.AddScoped<IAggregationService, AggregationService>();

builder.Services.AddHttpClient<WeatherService>();
builder.Services.AddHttpClient<GithubService>();
builder.Services.AddHttpClient<NewsService>();

builder.Services.AddSingleton<StatsService>();

builder.Services.AddMemoryCache();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);

    options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ES1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
