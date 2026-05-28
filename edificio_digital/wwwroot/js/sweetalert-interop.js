// Puente JS para alertas modales (SweetAlert2). Lo consume UiAlertService en Blazor Client.
window.edSweetAlert = {
  confirm: async (options) => {
    const result = await Swal.fire({
      title: options.title || '¿Confirmar?',
      text: options.text || '',
      icon: options.icon || 'warning',
      showCancelButton: true,
      confirmButtonText: options.confirmText || 'Sí, continuar',
      cancelButtonText: options.cancelText || 'Cancelar',
      confirmButtonColor: '#c62828',
      cancelButtonColor: '#64748b',
      reverseButtons: true,
      focusCancel: true
    });
    return result.isConfirmed === true;
  },

  success: async (title, text) => {
    await Swal.fire({
      icon: 'success',
      title: title || 'Listo',
      text: text || '',
      confirmButtonColor: '#7c5cbf',
      timer: text ? undefined : 2200,
      showConfirmButton: !!text
    });
  },

  error: async (title, text) => {
    await Swal.fire({
      icon: 'error',
      title: title || 'Error',
      text: text || 'Ocurrió un problema.',
      confirmButtonColor: '#c62828'
    });
  },

  toastSuccess: async (message) => {
    await Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: message,
      showConfirmButton: false,
      timer: 2800,
      timerProgressBar: true
    });
  },

  toastError: async (message) => {
    await Swal.fire({
      toast: true,
      position: 'top-end',
      icon: 'error',
      title: message,
      showConfirmButton: false,
      timer: 3500,
      timerProgressBar: true
    });
  }
};
