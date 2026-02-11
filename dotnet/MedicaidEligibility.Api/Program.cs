using MedicaidEligibility.Core.Configuration;
using MedicaidEligibility.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Medicaid Eligibility API",
        Version = "v1",
        Description = "MAGI-based Medicaid and CHIP eligibility determination service"
    });
});
builder.Services.AddControllers();

// Register services
builder.Services.AddSingleton<SystemConfiguration>();
builder.Services.AddScoped<EligibilityService>();

// Add health checks
builder.Services.AddHealthChecks();

// Configure CORS if needed
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.MapControllers();

// Health check endpoint
app.MapHealthChecks("/health");

// Basic root endpoint
app.MapGet("/", () => Results.Ok(new 
{ 
    Service = "Medicaid Eligibility API",
    Version = "1.0.0",
    Status = "Running"
}));

app.Run();
