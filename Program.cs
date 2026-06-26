using AspNetWeek5.Mvc.Data;
using AspNetWeek5.Mvc.HealthChecks;
using AspNetWeek5.Mvc.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using AspNetWeek5.Mvc.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy("App đang chạy."), tags: ["live"])
    .AddCheck<DatabaseHealthCheck>("database", tags: ["ready"]);

builder.Services.AddProblemDetails();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
    ResponseWriter = CustomHealthCheckResponseWriter.WriteResponse
});

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "text/html; charset=utf-8";

        var rows = string.Join("", report.Entries.Select(e => $"""
            <tr>
                <td>{e.Key}</td>
                <td><span class="badge {(e.Value.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy ? "bg-success" : "bg-danger")}">{e.Value.Status}</span></td>
                <td>{e.Value.Description}</td>
            </tr>
        """));

        var html = $"""
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset="utf-8"/>
                <link rel="stylesheet" href="/lib/bootstrap/dist/css/bootstrap.min.css"/>
            </head>
            <body class="container mt-4">
                <h2 class="mb-4">Health Check - /health/ready</h2>
                <table class="table table-bordered align-middle">
                    <thead class="table-dark">
                        <tr><th>Check</th><th>Status</th><th>Description</th></tr>
                    </thead>
                    <tbody>
                        {rows}
                        <tr>
                            <td><strong>Overall Status</strong></td>
                            <td><span class="badge {(report.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy ? "bg-success" : "bg-danger")}">{report.Status}</span></td>
                            <td>All checks are healthy.</td>
                        </tr>
                    </tbody>
                </table>
            </body>
            </html>
        """;

        await context.Response.WriteAsync(html);
    }
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();