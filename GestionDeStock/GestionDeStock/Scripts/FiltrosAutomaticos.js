(() => {
    const panel = document.querySelector('[data-filtro-automatico]');
    if (!panel) return;

    const aplicar = panel.querySelector('[data-aplicar-filtro]');
    if (!aplicar) return;
    aplicar.classList.add('d-none');

    const clave = 'yerbis-filtro-foco:' + window.location.pathname;
    let temporizador = 0;
    let enviando = false;

    function enviar(campo) {
        if (enviando || !campo.isConnected) return;
        if (campo.matches('input[type="text"]')) {
            try {
                sessionStorage.setItem(clave, JSON.stringify({ id: campo.id, posicion: campo.selectionStart }));
            } catch {}
        }
        enviando = true;
        aplicar.click();
    }

    function programar(campo, demora) {
        window.clearTimeout(temporizador);
        temporizador = window.setTimeout(() => enviar(campo), demora);
    }

    panel.addEventListener('input', event => {
        if (!event.isComposing && event.target.matches('input[type="text"]')) programar(event.target, 450);
    });
    panel.addEventListener('compositionend', event => {
        if (event.target.matches('input[type="text"]')) programar(event.target, 450);
    });
    panel.addEventListener('change', event => {
        if (event.target.matches('select, input[type="date"]') && event.target.validity.valid)
            programar(event.target, event.target.type === 'date' ? 250 : 0);
    });
    panel.closest('form').addEventListener('submit', () => window.clearTimeout(temporizador));

    try {
        const anterior = JSON.parse(sessionStorage.getItem(clave) || 'null');
        sessionStorage.removeItem(clave);
        const campo = anterior && document.getElementById(anterior.id);
        if (campo && panel.contains(campo)) {
            campo.focus({ preventScroll: true });
            campo.setSelectionRange(anterior.posicion, anterior.posicion);
        }
    } catch {}
})();
