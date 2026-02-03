using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/v1/products")]
[Tags("Products")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }

    // GET /api/v1/products/{id}
    [HttpGet("{id:int}", Name = "GetProductById")]
    [EndpointSummary("Get a product by ID")]
    [EndpointDescription("Returns a single product based on its unique identifier. Returns 404 if the product doesn't exist.")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Product Not Found",
                Detail = $"Product with ID {id} was not found.",
                Instance = $"/api/v1/products/{id}"
            });
        }

        return Ok(product.ToResponse());
    }

    // POST /api/v1/products
    [HttpPost(Name = "CreateProduct")]
    [EndpointSummary("Create a new product")]
    [EndpointDescription("Creates a new product and returns it with a 201 Created status and Location header.")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(HttpValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(request.Name))
            errors["name"] = ["Name is required."];
        if (request.Name?.Length > 200)
            errors["name"] = ["Name must be 200 characters or less."];
        if (string.IsNullOrWhiteSpace(request.Description))
            errors["description"] = ["Description is required."];
        if (request.Price <= 0)
            errors["price"] = ["Price must be greater than 0."];
        if (request.Stock < 0)
            errors["stock"] = ["Stock cannot be negative."];

        if (errors.Count > 0)
            return BadRequest(new ValidationProblemDetails(errors));

        var product = await _service.CreateAsync(request);
        return Created($"/api/v1/products/{product.Id}", product.ToResponse());
    }

    // PATCH /api/v1/products/{id}
    [HttpPatch("{id:int}", Name = "PatchProduct")]
    [EndpointSummary("Partially update a product")]
    [EndpointDescription("Updates only the provided fields of a product. Omitted fields remain unchanged.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchProductRequest request)
    {
        var product = await _service.PatchAsync(id, request);
        if (product is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Product Not Found",
                Detail = $"Product with ID {id} was not found.",
                Instance = $"/api/v1/products/{id}"
            });
        }

        return NoContent();
    }

    // DELETE /api/v1/products/{id}
    [HttpDelete("{id:int}", Name = "DeleteProduct")]
    [EndpointSummary("Delete a product")]
    [EndpointDescription("Removes a product from the system. Returns 204 on success, 404 if not found.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Product Not Found",
                Detail = $"Product with ID {id} was not found.",
                Instance = $"/api/v1/products/{id}"
            });
        }

        return NoContent();
    }

    // GET /api/v1/products/{id}/reviews
    [HttpGet("{productId:int}/reviews", Name = "GetProductReviews")]
    [EndpointSummary("Get reviews for a product")]
    [EndpointDescription("Returns all reviews for a specific product. Demonstrates nested resource pattern.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReviews(int productId)
    {
        var product = await _service.GetByIdAsync(productId);
        if (product is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Product Not Found",
                Detail = $"Product with ID {productId} was not found.",
                Instance = $"/api/v1/products/{productId}/reviews"
            });
        }

        var reviews = new[]
        {
            new { Id = 1, ProductId = productId, Rating = 5, Comment = "Excellent product!", Author = "John Doe", CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new { Id = 2, ProductId = productId, Rating = 4, Comment = "Good value for money.", Author = "Jane Smith", CreatedAt = DateTime.UtcNow.AddDays(-5) }
        };

        return Ok(reviews);
    }
}
