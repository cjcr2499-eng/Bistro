(() => {
    const lista = document.getElementById('cocina-lista');
    const estado = document.getElementById('cocina-status');
    const boton = document.getElementById('cocina-refresh');
    let ocupado = false, enviando = false, anterior = null;
    document.getElementById('cocina-form').addEventListener('submit', () => { enviando = true; });
    async function actualizar(manual = false) {
        if (ocupado || enviando || document.hidden || (!manual && lista.contains(document.activeElement))) return;
        ocupado = true;
        try {
            const respuesta = await fetch(lista.dataset.url, {cache: 'no-store', credentials: 'same-origin', headers: {'X-Requested-With': 'XMLHttpRequest'}});
            if (respuesta.redirected) { estado.textContent = 'Sesión o permisos cambiaron. Recarga la página.'; return; }
            if (!respuesta.ok) throw new Error('HTTP ' + respuesta.status);
            const html = await respuesta.text();
            if (enviando || (!manual && lista.contains(document.activeElement))) return;
            if (html !== anterior) { lista.innerHTML = html; anterior = html; }
            estado.textContent = 'Última actualización: ' + new Date().toLocaleTimeString('es-CR');
        } catch { estado.textContent = 'No se pudo actualizar. Se reintentará automáticamente.'; }
        finally { ocupado = false; }
    }
    boton.addEventListener('click', () => actualizar(true));
    setInterval(actualizar, 8000);
})();
