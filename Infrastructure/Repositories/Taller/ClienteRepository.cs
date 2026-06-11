using Application.Abstractions.Taller;
using Domain.Entities.Taller;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Taller;

public sealed class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _db;
    public ClienteRepository(AppDbContext db) => _db = db;

    public async Task<Cliente?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Clientes.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

    public async Task<Cliente?> GetByCedulaAsync(string cedula, CancellationToken ct = default)
        => await _db.Clientes.FirstOrDefaultAsync(c => c.Cedula == cedula && !c.IsDeleted, ct);

    public async Task<IReadOnlyList<Cliente>> GetAllAsync(CancellationToken ct = default)
        => await _db.Clientes.Where(c => !c.IsDeleted).ToListAsync(ct);

    public async Task<IReadOnlyList<Cliente>> GetPagedAsync(int page, int pageSize, string? Nombre = null, string? Correo = null, CancellationToken ct = default)
    {
        IQueryable<Cliente> q = _db.Clientes
            .where(c => !c.IsDeleted);

        if(!string.IsNullOrWhiteSpace(nombre))
            q = q.Where(c =>
                c.NombreCompleto.Contains(nombre));
        
        if(!string.IsNullOrWhiteSpace(correo))
            q = q.Where(c =>
                c.Email.Contains(correo));
        
        return await q
            .OrderBy(c => c.NombreCompleto)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

    }

    public async Task<int> CountAsync(string? Nombre, string? Correo, CancellationToken ct = default)
    {
        IQueryable<Cliente> q = _db.Clientes
            .where(c => !c.IsDeleted);

        if(!string.IsNullOrWhiteSpace(nombre))
            q = q.Where(c =>
                c.NombreCompleto.Contains(nombre));
        
        if(!string.IsNullOrWhiteSpace(correo))
            q = q.Where(c =>
                c.Email.Contains(correo));
                
        return await q.CountAsync(ct);
    }

    public async Task AddAsync(Cliente cliente, CancellationToken ct = default)
        => await _db.Clientes.AddAsync(cliente, ct);

    public Task UpdateAsync(Cliente cliente, CancellationToken ct = default)
    { _db.Clientes.Update(cliente); return Task.CompletedTask; }

    public Task RemoveAsync(Cliente cliente, CancellationToken ct = default)
    { _db.Clientes.Remove(cliente); return Task.CompletedTask; }

    public async Task<bool> ExistsCedulaAsync(string cedula, CancellationToken ct = default)
        => await _db.Clientes.AnyAsync(c => c.Cedula == cedula && !c.IsDeleted, ct);
}
