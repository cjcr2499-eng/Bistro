(() => {
  const form = document.getElementById('caja-form');
  if (form) {
    const metodo = document.getElementById('metodo');
    const recibido = document.getElementById('recibido');
    const campos = document.getElementById('efectivo-campos');
    const cambio = document.getElementById('cambio');
    const total = Math.round(Number(form.dataset.total) * 100);
    const moneda = new Intl.NumberFormat('es-CR', {style:'currency',currency:'CRC'});
    function actualizar() {
      const efectivo = metodo.value === 'Efectivo';
      campos.hidden = !efectivo;
      recibido.disabled = !efectivo;
      recibido.required = efectivo;
      const monto = Math.round(recibido.valueAsNumber * 100);
      cambio.textContent = Number.isFinite(monto) && monto >= total ? moneda.format((monto-total)/100) : '—';
    }
    metodo.addEventListener('change', actualizar);
    recibido.addEventListener('input', actualizar);
    form.addEventListener('submit', e => { if (!window.confirm('¿Confirmar el cobro de este pedido?')) e.preventDefault(); });
    actualizar();
  }
  document.getElementById('imprimir')?.addEventListener('click', () => window.print());
})();
