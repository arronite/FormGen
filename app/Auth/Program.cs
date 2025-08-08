using Auth.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.RegisterServices();

var app = builder.Build();
app.RegisterApllication();

// Configure the HTTP request pipeline.

app.Run();
