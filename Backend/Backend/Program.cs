using Backend;
using Backend.Data;

using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);
var startup = new Startup(builder.Configuration);

startup.ConfigureServices(builder.Services);

var app = builder.Build();

startup.Configure(app, app.Environment);

// Seed the database with the initial Admin user
await DbSeeder.SeedAsync(app.Services);

app.Run();
