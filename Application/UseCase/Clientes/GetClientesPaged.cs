using Domain.Entities.Taller;
using MediatR;

namespace Application.UseCase.Clientes;

public sealed record GetClientesPaged(int Page, int PageSize, string? Nombre1 = null, string? Correo = null)
    : IRequest<(IReadOnlyList<Cliente> Items, int Total)>;
