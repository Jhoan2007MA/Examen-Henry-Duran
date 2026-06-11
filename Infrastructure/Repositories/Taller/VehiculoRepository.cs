using Application.Abstractions.Taller;
using Domain.Entities.Taller;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Taller;

public sealed class VehiculoRepository : IVehiculoRepository
{
    private readonly AppDbContext _db;
    public VehiculoRepository(AppDbContext db) => _db = db;

    public async Task<Vehiculo?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Vehiculos.Include(v => v.Cliente).FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, ct);

    public async Task<Vehiculo?> GetByPlacaAsync(string placa, CancellationToken ct = default)
        => await _db.Vehiculos.FirstOrDefaultAsync(v => v.Placa == placa && !v.IsDeleted, ct);

    public async Task<Vehiculo?> GetByVinAsync(string vin, CancellationToken ct = default)
        => await _db.Vehiculos.FirstOrDefaultAsync(v => v.Vin == vin && !v.IsDeleted, ct);

    public async Task<IReadOnlyList<Vehiculo>> GetByClienteIdAsync(int clienteId, CancellationToken ct = default)
        => await _db.Vehiculos.Where(v => v.ClienteId == clienteId && !v.IsDeleted).ToListAsync(ct);

    public async Task<IReadOnlyList<Vehiculo>> GetPagedAsync(int page, int pageSize, string? Vin = null, string? Marca = null, string? Modelo = null, int? AnioDesde = null, int? AnioHasta = null, CancellationToken ct = default)
    {
        IQueryable<Vehiculo> q = _db.Vehiculos.Where(v => !v.IsDeleted).Include(v => v.Cliente);

        if (!string.IsNullOrWhiteSpace(Vin))
            q = q.Where(v => v.Vin == vin);
        
        if (!string.IsNullOrWhiteSpace(Marca))
            q = q.Where(v => v.Marca.Contains(Marca));
        
        if (!string.IsNullOrWhiteSpace(Modelo))
            q = q.Where(v => v.Modelo.Contains(Modelo));

        if (AnioDesde.HasValue)
            q = q.Where(v => v.Anio <= AnioDesde);

        if (AnioHasta.HasValue)
            q = q.Where(v => v.Anio <= AnioHasta);

        return await q
            .OrderBy(c => c.Marca)
            .ThenBy(v => v.Modelo)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> CountAsync(string? search = null, CancellationToken ct = default)
    {
        IQueryable<Vehiculo> q = _db.Vehiculos.Where(v => !v.IsDeleted).Include(v => v.Cliente);

        if (!string.IsNullOrWhiteSpace(Vin))
            q = q.Where(v => v.Vin == vin);
        
        if (!string.IsNullOrWhiteSpace(Marca))
            q = q.Where(v => v.Marca.Contains(Marca));
        
        if (!string.IsNullOrWhiteSpace(Modelo))
            q = q.Where(v => v.Modelo.Contains(Modelo));

        if (AnioDesde.HasValue)
            q = q.Where(v => v.Anio <= AnioDesde);

        if (AnioHasta.HasValue)
            q = q.Where(v => v.Anio <= AnioHasta);
            
        return await q.CountAsync(ct);
    }

    public async Task AddAsync(Vehiculo vehiculo, CancellationToken ct = default)
        => await _db.Vehiculos.AddAsync(vehiculo, ct);

    public Task UpdateAsync(Vehiculo vehiculo, CancellationToken ct = default)
    { _db.Vehiculos.Update(vehiculo); return Task.CompletedTask; }

    public Task RemoveAsync(Vehiculo vehiculo, CancellationToken ct = default)
    { _db.Vehiculos.Remove(vehiculo); return Task.CompletedTask; }
}
