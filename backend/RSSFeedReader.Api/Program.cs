using RSSFeedReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<SubscriptionService>();

var frontendOrigins = builder.Configuration.GetSection("FrontendOrigins").Get<string[]>()
    ?? throw new InvalidOperationException("FrontendOrigins must be configured.");
if (frontendOrigins.Length == 0)
{
    throw new InvalidOperationException("At least one FrontendOrigins entry must be configured.");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(frontendOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("Frontend");
app.MapControllers();

app.Run();

public partial class Program
{
}
