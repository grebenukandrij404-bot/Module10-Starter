using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using ProductManagement.API.Data;
using ProductManagement.API.DTOs;
using ProductManagement.API.Models;

namespace ProductManagement.API.Repositories;

public class ProductRepository(AppDbContext db, IMapper mapper) : IProductRepository
{
    public async Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query)
    {
        var q = db.Products.AsNoTracking();

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderBy(p => p.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<ProductReadDto>(mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<ProductReadDto>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Product?> GetByIdAsync(int id)
        => await db.Products.FindAsync(id);

    public Task<bool> NameExistsAsync(string name, CancellationToken ct = default)
        => db.Products.AnyAsync(p => p.Name == name, ct);

    public void Add(Product product) => db.Products.Add(product);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}