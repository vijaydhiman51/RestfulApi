public interface IProductService
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? category = null,
        string? sortBy = "id",
        bool descending = false);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(CreateProductRequest request);
    Task<Product?> UpdateAsync(int id, UpdateProductRequest request);
    Task<Product?> PatchAsync(int id, PatchProductRequest request);
    Task<bool> DeleteAsync(int id);
}

public class ProductService : IProductService
{
    private static readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Smartphone", Description = "6.5-inch OLED, 128GB storage", Price = 699.00m, Stock = 120, Category = "Electronics" },
        new Product { Id = 2, Name = "Noise-Canceling Headphones", Description = "Over-ear, 30-hour battery", Price = 249.99m, Stock = 80, Category = "Audio" },
        new Product { Id = 3, Name = "Smartwatch", Description = "Fitness tracking and GPS", Price = 199.99m, Stock = 150, Category = "Wearables" },
        new Product { Id = 4, Name = "4K Monitor", Description = "27-inch IPS display", Price = 329.99m, Stock = 60, Category = "Computers" },
        new Product { Id = 5, Name = "Bluetooth Speaker", Description = "Portable, waterproof", Price = 89.99m, Stock = 140, Category = "Audio" },
        new Product { Id = 6, Name = "Wireless Charger", Description = "15W fast charging pad", Price = 24.99m, Stock = 300, Category = "Accessories" }
    };
    private static int _nextId = 7;    
    private static readonly object _lock = new();

    public Task<IEnumerable<Product>> GetAllAsync() => Task.FromResult<IEnumerable<Product>>(_products);

    public Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? category = null,
        string? sortBy = "id",
        bool descending = false)
    {
        var query = _products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category?.Equals(category, StringComparison.OrdinalIgnoreCase) == true);
        }

        query = sortBy?.ToLowerInvariant() switch
        {
            "name" => descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "price" => descending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "createdat" => descending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
            "stock" => descending ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
            _ => descending ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
        };

        var totalCount = query.Count();
        var items = query.Skip((page - 1) * pageSize).Take(pageSize);

        return Task.FromResult((items, totalCount));
    }

    public Task<Product?> GetByIdAsync(int id) => Task.FromResult(_products.FirstOrDefault(prod => prod.Id == id));

    public Task<Product> CreateAsync(CreateProductRequest request)
    {
        lock (_lock)
        {
            var product = new Product
            {
                Id = _nextId++,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock,
                Category = request.Category
            };

            _products.Add(product);
            return Task.FromResult(product);
        }
    }

    public Task<Product?> UpdateAsync(int id, UpdateProductRequest request)
    {
       var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return Task.FromResult<Product?>(null);

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.Category = request.Category;
        product.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult<Product?>(product);
    }

    public Task<Product?> PatchAsync(int id, PatchProductRequest request)
    {
        
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return Task.FromResult<Product?>(null);

        if (request.Name is not null) product.Name = request.Name;
        if (request.Description is not null) product.Description = request.Description;
        if (request.Price.HasValue) product.Price = request.Price.Value;
        if (request.Stock.HasValue) product.Stock = request.Stock.Value;
        if (request.Category is not null) product.Category = request.Category;
        product.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult<Product?>(product);
    }

    public Task<bool> DeleteAsync(int id)
    {
       var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null) return Task.FromResult(false);

        _products.Remove(product);
        return Task.FromResult(true);
    }
}
