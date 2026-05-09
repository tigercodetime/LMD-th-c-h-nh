using MongoDB.Driver;
using ProductShop.Models;

namespace ProductShop.Services;

public interface IManufacturerRepository
{
    Task<List<Manufacturer>> GetAllAsync();
    Task<Manufacturer?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task AddAsync(Manufacturer manufacturer);
}

public class ManufacturerRepository : IManufacturerRepository
{
    private readonly IMongoCollection<Manufacturer> _collection;

    public ManufacturerRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Manufacturer>("manufacturers");
    }

    public async Task<List<Manufacturer>> GetAllAsync()
    {
        return await _collection.Find(_ => true).SortBy(m => m.Name).ToListAsync();
    }

    public async Task<Manufacturer?> GetByIdAsync(int id)
    {
        return await _collection.Find(m => m.Id == id).FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _collection.Find(m => m.Id == id).AnyAsync();
    }

    public async Task AddAsync(Manufacturer manufacturer)
    {
        var max = await _collection.Find(_ => true).SortByDescending(m => m.Id).Limit(1).FirstOrDefaultAsync();
        manufacturer.Id = max == null ? 1 : max.Id + 1;
        await _collection.InsertOneAsync(manufacturer);
    }
}
