
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 3. THE ENDPOINT
// Route: GET /api/fields
// Response: JSON array exactly matching AVAILABLE_GROUPS structure
app.MapGet("/api/fields", () =>
{
    return Results.Ok(FieldRegistry.GetAvailableGroups());
})
.WithName("GetFieldGroups")
.WithOpenApi();

// 4. GENERATION ENDPOINT (Bonus)
// Route: POST /api/generate
// Request: { fields: [{type, field}], count: 10 }
app.MapPost("/api/generate", (RequestData request) =>
{
    try
    {
        // Generate the Excel file bytes (pass through FieldSelection which may include ColumnName)
        var fileBytes = FieldRegistry.GenerateExcelFile(request.Fields, request.Count);

        // Return the file with correct headers for download
        return Results.File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"GeneratedData_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    catch (Exception ex)
    {
        // Return error details
        return Results.Problem($"Error generating file: {ex.Message}", statusCode: 500);
    }
})
.WithName("GenerateData")
.WithOpenApi();

app.UseCors();
app.Run();