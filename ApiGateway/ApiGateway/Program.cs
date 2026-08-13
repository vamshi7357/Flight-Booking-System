using Microsoft.OpenApi.Models;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("auth", new OpenApiInfo { Title = "Auth Service", Version = "v1" });
    c.SwaggerDoc("search", new OpenApiInfo { Title = "Search Service", Version = "v1" });
    c.SwaggerDoc("booking", new OpenApiInfo { Title = "Booking Service", Version = "v1" });
    c.SwaggerDoc("payment", new OpenApiInfo { Title = "Payment Service", Version = "v1" });
    c.SwaggerDoc("checkin", new OpenApiInfo { Title = "Check-In Service", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token here"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });

    c.DocumentFilter<GatewayDocumentFilter>();
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/auth/swagger.json", "Auth Service");
    c.SwaggerEndpoint("/swagger/search/swagger.json", "Search Service");
    c.SwaggerEndpoint("/swagger/booking/swagger.json", "Booking Service");
    c.SwaggerEndpoint("/swagger/payment/swagger.json", "Payment Service");
    c.SwaggerEndpoint("/swagger/checkin/swagger.json", "Check-In Service");
    c.RoutePrefix = "swagger";
});

await app.UseOcelot();

app.Run();
