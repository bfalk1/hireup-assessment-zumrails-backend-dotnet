using ZumRailsAssessment.Middleware;
using ZumRailsAssessment.Repositories;
using ZumRailsAssessment.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register repository (singleton - simulates persistent database)
builder.Services.AddSingleton<ILegacyPaymentRepository, LegacyPaymentRepository>();

// Register reconciliation service (singleton - maintains cache)
builder.Services.AddSingleton<IReconciliationService, ReconciliationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Register reconciliation middleware
// TODO: Uncomment once middleware is implemented
// app.UseMiddleware<ReconciliationMiddleware>();

app.MapControllers();

app.Run();
