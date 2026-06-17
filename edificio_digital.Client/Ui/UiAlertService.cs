// Servicio de UI (Presentation · Client): diálogos y toasts vía SweetAlert2.
// No referencia Application ni Entity; solo IJSRuntime + script en wwwroot del host.
using Microsoft.JSInterop;

namespace edificio_digital.Client.Ui;

public class UiAlertService(IJSRuntime jsRuntime)
{
    public Task<bool> ConfirmDesactivarAsync(string itemLabel, string? detail = null) =>
        jsRuntime.InvokeAsync<bool>("edSweetAlert.confirm", new
        {
            title = $"¿Desactivar {itemLabel}?",
            text = detail ?? "Baja lógica: quedará inactiva. Podrás reactivarla desde Editar.",
            confirmText = "Sí, desactivar",
            cancelText = "Cancelar",
            icon = "warning"
        }).AsTask();

    public Task<bool> ConfirmAsync(string title, string? text = null, string confirmText = "Confirmar") =>
        jsRuntime.InvokeAsync<bool>("edSweetAlert.confirm", new
        {
            title,
            text = text ?? string.Empty,
            confirmText,
            cancelText = "Cancelar",
            icon = "question"
        }).AsTask();

    public Task<bool> ConfirmEliminarPermanenteAsync(string itemLabel) =>
        jsRuntime.InvokeAsync<bool>("edSweetAlert.confirm", new
        {
            title = "¿Eliminar permanentemente?",
            text = $"{itemLabel} se borrará de la base de datos. Esta acción no se puede deshacer.",
            confirmText = "Eliminar",
            cancelText = "Cancelar",
            icon = "error"
        }).AsTask();

    public Task ShowSuccessAsync(string title, string? text = null) =>
        jsRuntime.InvokeVoidAsync("edSweetAlert.success", title, text ?? string.Empty).AsTask();

    public Task ShowErrorAsync(string title, string? text = null) =>
        jsRuntime.InvokeVoidAsync("edSweetAlert.error", title, text ?? string.Empty).AsTask();

    public Task ToastSuccessAsync(string message) =>
        jsRuntime.InvokeVoidAsync("edSweetAlert.toastSuccess", message).AsTask();

    public Task ToastErrorAsync(string message) =>
        jsRuntime.InvokeVoidAsync("edSweetAlert.toastError", message).AsTask();
}
