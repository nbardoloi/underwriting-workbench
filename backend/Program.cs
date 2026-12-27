using Microsoft.EntityFrameworkCore;
using Underwriting.Api.Data;
using Underwriting.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<UnderwritingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")
        ?? "Host=localhost;Port=5432;Database=underwriting;Username=appuser;Password=localdev123"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

var app = builder.Build();
app.UseCors("Frontend");

// For this local learning project only. Use EF migrations in production.
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UnderwritingDbContext>();
    var attempts = 0;
    while (true)
    {
        try
        {
            await db.Database.EnsureCreatedAsync();
            if (!await db.Applications.AnyAsync())
            {
                db.Applications.AddRange(
                    new UnderwritingApplication { ApplicantName = "Asha Sharma", Product = "Commercial Property", RequestedAmount = 250000, Status = "Submitted" },
                    new UnderwritingApplication { ApplicantName = "Northwind Traders", Product = "Business Loan", RequestedAmount = 500000, Status = "In Review" }
                );
                await db.SaveChangesAsync();
            }
            break;
        }
        catch when (attempts++ < 20)
        {
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

var applications = app.MapGroup("/api/applications");

applications.MapGet("/", async (UnderwritingDbContext db) =>
    Results.Ok(await db.Applications.OrderByDescending(x => x.CreatedAt).ToListAsync()));

applications.MapGet("/{id:int}", async (int id, UnderwritingDbContext db) =>
{
    var item = await db.Applications.FindAsync(id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

applications.MapPost("/", async (CreateApplicationRequest request, UnderwritingDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.ApplicantName) ||
        string.IsNullOrWhiteSpace(request.Product) ||
        request.RequestedAmount <= 0)
        return Results.BadRequest(new { message = "Applicant, product and a positive requested amount are required." });

    var item = new UnderwritingApplication
    {
        ApplicantName = request.ApplicantName.Trim(),
        Product = request.Product.Trim(),
        RequestedAmount = request.RequestedAmount,
        Status = string.IsNullOrWhiteSpace(request.Status) ? "Submitted" : request.Status.Trim()
    };

    db.Applications.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/api/applications/{item.Id}", item);
});

applications.MapPut("/{id:int}/status", async (int id, UpdateStatusRequest request, UnderwritingDbContext db) =>
{
    var item = await db.Applications.FindAsync(id);
    if (item is null) return Results.NotFound();
    item.Status = request.Status.Trim();
    await db.SaveChangesAsync();
    return Results.Ok(item);
});

app.Run();

record CreateApplicationRequest(string ApplicantName, string Product, decimal RequestedAmount, string? Status);
record UpdateStatusRequest(string Status);
