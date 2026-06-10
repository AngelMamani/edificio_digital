using edificio_digital.Models.Usuarios;

namespace edificio_digital.Client.Services.Usuarios;

public interface IUsuarioApiClient
{
    Task<IReadOnlyList<UsuarioListItemDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<UsuarioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UsuarioApiResult> CreateAsync(CrearUsuarioRequestDto request, CancellationToken cancellationToken = default);

    Task<UsuarioApiResult> UpdateAsync(
        Guid id,
        ActualizarUsuarioRequestDto request,
        CancellationToken cancellationToken = default);

    Task<UsuarioApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default);
}
