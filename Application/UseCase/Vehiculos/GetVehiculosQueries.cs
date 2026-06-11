using Domain.Entities.Taller;
using MediatR;

namespace Application.UseCase.Vehiculos;

public sealed record GetVehiculosPaged(int Page, int PageSize, string? Vin = null,
string? Marca = null, string? Modelo = null, int? AnioDesde = null, int? AnioHasta = null)
    : IRequest<(IReadOnlyList<Vehiculo> Items, int Total)>;

public sealed record GetVehiculosByCliente(int ClienteId) : IRequest<IReadOnlyList<Vehiculo>>;
