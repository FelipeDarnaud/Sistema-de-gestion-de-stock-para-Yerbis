(() => {
    const buscador = document.querySelector('[data-buscar-clientes]');
    if (!buscador) return;
    const campo = buscador.querySelector('input[type="text"]');
    const elegido = buscador.querySelector('input[type="hidden"]');
    const seleccionar = buscador.querySelector('[data-seleccionar-cliente]');
    const resultados = buscador.querySelector('[data-clientes-resultados]');
    const aviso = buscador.querySelector('[data-clientes-aviso]');
    let temporizador;
    let peticion;

    function programar() {
        window.clearTimeout(temporizador);
        peticion?.abort();
        resultados.replaceChildren();
        const texto = campo.value.trim();
        aviso.textContent = texto.length === 1 ? 'Ingresá al menos dos caracteres.' : '';
        if (texto.length < 2) return;
        temporizador = window.setTimeout(() => buscar(texto), 250);
    }

    async function buscar(texto) {
        const actual = new AbortController();
        peticion = actual;
        aviso.textContent = 'Buscando clientes…';
        try {
            const respuesta = await fetch(buscador.dataset.buscarClientes, {
                method: 'POST',
                body: new URLSearchParams({ q: texto }),
                credentials: 'same-origin',
                cache: 'no-store',
                signal: actual.signal
            });
            if (!respuesta.ok || respuesta.redirected || !respuesta.headers.get('content-type')?.includes('application/json'))
                throw new Error('Respuesta de búsqueda no disponible');

            const datos = await respuesta.json();
            if (actual.signal.aborted || campo.value.trim() !== texto) return;
            for (const cliente of datos.Clientes) {
                const boton = document.createElement('button');
                boton.type = 'button';
                boton.className = 'list-group-item list-group-item-action d-flex justify-content-between gap-2';
                const nombre = document.createElement('span');
                nombre.textContent = cliente.Nombre;
                boton.append(nombre);
                if (cliente.Documento) {
                    const documento = document.createElement('small');
                    documento.className = 'text-secondary';
                    documento.textContent = cliente.Documento;
                    boton.append(documento);
                }
                boton.addEventListener('click', () => {
                    elegido.value = cliente.IdCliente;
                    seleccionar.click();
                });
                resultados.append(boton);
            }
            aviso.textContent = datos.Clientes.length === 0 ? 'No hay clientes activos que coincidan.' :
                datos.HayMas ? 'Se muestran 10 coincidencias. Escribí más para acotar la búsqueda.' : '';
        } catch (error) {
            if (!actual.signal.aborted)
                aviso.textContent = 'No se pudo buscar. Volvé a escribir para reintentar.';
        }
    }

    campo.addEventListener('input', event => { if (!event.isComposing) programar(); });
    campo.addEventListener('compositionend', programar);
    campo.addEventListener('keydown', event => {
        if (event.key !== 'Enter' || event.isComposing) return;
        event.preventDefault();
        if (resultados.children.length === 1) resultados.firstElementChild.click();
    });
    if (campo.value.trim().length >= 2) programar();
})();
