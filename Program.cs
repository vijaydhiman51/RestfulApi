using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();

var app = builder.Build();

// Middleware
app.UseExceptionHandler();
app.MapOpenApi();
app.MapScalarApiReference();
app.MapControllers();

app.MapGet("/", () => Results.Content(
    """
    <!doctype html>
    <html lang="en">
    <head>
      <meta charset="utf-8" />
      <meta name="viewport" content="width=device-width, initial-scale=1" />
      <title>RestfulApi Launch</title>
      <style>
        body { font-family: "Segoe UI", Tahoma, Arial, sans-serif; margin: 2rem; color: #1f2937; }
        h1 { margin-bottom: 0.25rem; }
        p { margin-top: 0; color: #4b5563; }
        ul { padding-left: 1.25rem; }
        li { margin: 0.5rem 0; }
        a { color: #1d4ed8; text-decoration: none; }
        a:hover { text-decoration: underline; }
        .path { font-family: Consolas, "Courier New", monospace; }
      </style>
    </head>
    <body>
      <h1>RestfulApi Launch</h1>
      <p>Quick links for API exploration and documentation.</p>
      <ul>
        <li>
          <a class="path" href="/openapi/v1.json">/openapi/v1.json</a>
          - OpenAPI v1 document (JSON).
        </li>
        <li>
          <a class="path" href="/scalar/v1">/scalar/v1</a>
          - Scalar API reference UI for the v1 document.
        </li>
      </ul>
    </body>
    </html>
    """,
    "text/html"))
.WithName("Launch");

// API Routes - Version 1
var api = app.MapGroup("/api/v1");

// GET /api/v1/products - Get all products (paginated)
api.MapGet("/products", async (
    int page = 1,
    int pageSize = 20,
    string? category = null,
    string? sort = "id",
    string order = "asc",
    IProductService service = default!) =>
{
    pageSize = Math.Clamp(pageSize, 1, 100);
    var (products, totalCount) = await service.GetPagedAsync(page, pageSize, category, sort, order == "desc");
    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

    return Results.Ok(new PagedResponse<ProductResponse>(
        products.Select(p => p.ToResponse()),
        new PaginationMeta(page, pageSize, totalPages, totalCount, page < totalPages, page > 1)
    ));
})
.WithName("GetProducts")
.WithSummary("Get all products with pagination, filtering, and sorting")
.WithDescription("Returns a paginated list of products. Supports filtering by category and sorting by id, name, price, or createdAt.")
.Produces<PagedResponse<ProductResponse>>(StatusCodes.Status200OK)
.WithTags("Products");

// PUT /api/v1/products/{id} - Update a product (full replacement)
api.MapPut("/products/{id:int}", async (int id, UpdateProductRequest request, IProductService service) =>
{
    var product = await service.UpdateAsync(id, request);
    return product is null
        ? Results.NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Product Not Found",
            Detail = $"Product with ID {id} was not found.",
            Instance = $"/api/v1/products/{id}"
        })
        : Results.NoContent();
})
.WithName("UpdateProduct")
.WithSummary("Update an existing product (full replacement)")
.WithDescription("Replaces all fields of an existing product. All fields must be provided.")
.Produces(StatusCodes.Status204NoContent)
.Produces<ProblemDetails>(StatusCodes.Status404NotFound)
.WithTags("Products");

app.Run();
