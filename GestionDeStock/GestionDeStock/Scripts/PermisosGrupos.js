(() => {
    const arbol = document.querySelector('[data-permisos]');
    if (!arbol) return;

    const ramas = [...arbol.querySelectorAll('[data-rama]')];
    const hojas = [...arbol.querySelectorAll('[data-permiso]')];
    const general = arbol.querySelector('[data-todos-global]');
    const porCodigo = new Map(hojas.map(casilla => [casilla.dataset.permiso, casilla]));
    const dependencias = hoja => hoja.dataset.depende.split(/\s+/).filter(Boolean);

    function activarConAccesos(hoja) {
        hoja.checked = true;
        for (const codigo of dependencias(hoja)) {
            const acceso = porCodigo.get(codigo);
            if (acceso && !acceso.checked) activarConAccesos(acceso);
        }
    }

    function quitarConDependientes(hoja) {
        hoja.checked = false;
        for (const dependiente of hojas)
            if (dependiente.checked && dependencias(dependiente).includes(hoja.dataset.permiso))
                quitarConDependientes(dependiente);
    }

    function actualizar() {
        const totalMarcados = hojas.filter(hoja => hoja.checked).length;
        general.checked = totalMarcados > 0 && totalMarcados === hojas.length;
        general.indeterminate = totalMarcados > 0 && totalMarcados < hojas.length;
        for (const rama of ramas) {
            const permisos = [...rama.querySelectorAll('[data-permiso]')];
            const todos = rama.querySelector(':scope > .permisos-contenido > .permisos-todos [data-todos]');
            const marcados = permisos.filter(casilla => casilla.checked).length;
            rama.querySelector(':scope > summary > [data-conteo]').textContent = marcados + '/' + permisos.length;
            todos.checked = marcados > 0 && marcados === permisos.length;
            todos.indeterminate = marcados > 0 && marcados < permisos.length;
        }
    }

    arbol.addEventListener('change', event => {
        const casilla = event.target;
        if (casilla === general) {
            const marcar = general.checked;
            for (const hoja of hojas) hoja.checked = marcar;
        } else if (casilla.matches('[data-todos]')) {
            const marcar = casilla.checked;
            const rama = casilla.closest('[data-rama]');
            for (const hoja of rama.querySelectorAll('[data-permiso]')) {
                if (marcar) activarConAccesos(hoja);
                else quitarConDependientes(hoja);
            }
        } else if (casilla.matches('[data-permiso]')) {
            if (casilla.checked) activarConAccesos(casilla);
            else quitarConDependientes(casilla);
        }
        actualizar();
    });
    actualizar();
})();
