using DotNetEnv;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

// Load .env
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// ── Load Ocelot Config ────────────────────────────────
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// ── Ocelot ────────────────────────────────────────────
builder.Services.AddOcelot(builder.Configuration);

// ── CORS ──────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────────────
app.UseCors("AllowAll");

await app.UseOcelot();

app.Run();