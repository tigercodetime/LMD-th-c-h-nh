using MongoDB.Driver;
using ProductShop.Models;

namespace ProductShop.Services;

public interface IProductRepository
{
    Task<List<Product>> GetFilteredAsync(ProductListFilter filter);
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}

public class ProductRepository : IProductRepository
{
    private readonly IMongoCollection<Product> _collection;

    public ProductRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Product>("products");
    }

    public async Task<List<Product>> GetFilteredAsync(ProductListFilter filter)
    {
        var builder = Builders<Product>.Filter;
        var f = builder.Empty;

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var rx = new MongoDB.Bson.BsonRegularExpression(filter.Name.Trim(), "i");
            f &= builder.Regex(p => p.Name, rx);
        }

        if (filter.ManufacturerId is int mid && mid > 0)
            f &= builder.Eq(p => p.ManufacturerId, mid);

        if (!string.IsNullOrWhiteSpace(filter.Size))
            f &= builder.Eq(p => p.Size, filter.Size!.Trim().ToUpperInvariant());

        if (filter.Status is bool st)
            f &= builder.Eq(p => p.Status, st);

        if (filter.MinPrice is decimal min)
            f &= builder.Gte(p => p.Price, min);

        if (filter.MaxPrice is decimal max)
            f &= builder.Lte(p => p.Price, max);

        if (filter.ExpireBefore is DateTime exp)
            f &= builder.Lt(p => p.ExpirationDate, exp.Date.AddDays(1));

        return await _collection.Find(f).SortBy(p => p.Name).ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task AddAsync(Product product)
    {
        var max = await _collection.Find(_ => true).SortByDescending(p => p.Id).Limit(1).FirstOrDefaultAsync();
        product.Id = max == null ? 1 : max.Id + 1;
        product.Size = product.Size.ToUpperInvariant();
        await _collection.InsertOneAsync(product);
    }

    public async Task UpdateAsync(Product product)
    {
        product.Size = product.Size.ToUpperInvariant();
        await _collection.ReplaceOneAsync(p => p.Id == product.Id, product);
    }

    public async Task DeleteAsync(int id)
    {
        await _collection.DeleteOneAsync(p => p.Id == id);
    }
}
