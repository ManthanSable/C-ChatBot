using Chatbot.Data;
using Chatbot.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------
// Controllers
// ----------------------------------------------------
builder.Services.AddControllers();

// ----------------------------------------------------
// Swagger
// ----------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----------------------------------------------------
// Database
// ----------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default"),
        b => b.MigrationsAssembly("Chatbot.Api")
    ));

// ----------------------------------------------------
// Application Services
// ----------------------------------------------------
builder.Services.AddScoped<FaqService>();
builder.Services.AddScoped<ChatLogService>();
builder.Services.AddScoped<NlpService>();   // <-- Your NLP/AI service

// ----------------------------------------------------
// CORS (IMPORTANT FOR FRONTEND)
// ----------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ----------------------------------------------------
// Development Features
// ----------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ----------------------------------------------------
// Middleware Order (Correct Order)
// ----------------------------------------------------

// REMOVE HTTPS redirection (it causes issues with frontend)
//// app.UseHttpsRedirection();

// Enable CORS BEFORE controllers
app.UseCors("AllowFrontend");

// Authorization (not used but safe to keep)
app.UseAuthorization();

// Map Controllers
app.MapControllers();

// Run App
app.Run();
