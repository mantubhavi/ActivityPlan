using Application.Abstractions;
using Application.Features.Activities.CompleteActivity;
using Application.Features.Activities.CreateActivity;
using Application.Features.Activities.GetActivities;
using Application.Features.Planning.GeneratePlan;
using Google.GenAI;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default"));
});

builder.Services.AddScoped<CreateActivityHandler>();
builder.Services.AddScoped<GetActivitiesHandler>();
builder.Services.AddScoped<CompleteActivityHandler>();

builder.Services.AddScoped<GeneratePlanHandler>();

// builder.Services.AddSingleton<ChatClient>(_ =>
// {
//     var apiKey = builder.Configuration["OpenAI:ApiKey"];
//     return new ChatClient(model: "gpt-5", apiKey: apiKey);
// });

// builder.Services.AddScoped<IActivityPlannerAI, OpenAiService>();

builder.Services.AddSingleton<Client>(_ =>
{
    var apiKey = builder.Configuration["Gemini:ApiKey"];
    return new Client(apiKey: apiKey);
});

builder.Services.AddScoped<IActivityPlannerAI, GeminiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
