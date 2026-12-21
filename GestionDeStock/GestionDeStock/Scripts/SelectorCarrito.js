(() => {
    document.querySelectorAll('[data-cantidad-fila]').forEach(row => {
        const input = row.querySelector('input');
        row.addEventListener('click', event => {
            const button = event.target.closest('[data-paso-cantidad]');
            if (!button) return;
            const text = input.value.trim().replace(',', '.');
            const cantidad = Number(text);
            if (!text || !Number.isFinite(cantidad) || cantidad <= 0) return;
            const nueva = cantidad + Number(button.dataset.pasoCantidad);
            if (nueva > 0) {
                input.value = Number(nueva.toFixed(3)).toString().replace('.', ',');
                input.dispatchEvent(new Event('input', { bubbles: true }));
            }
        });
    });

    const moneda = new Intl.NumberFormat('es-AR', { style: 'currency', currency: 'ARS' });
    const unidades = new Intl.NumberFormat('es-AR');
    const decimalEscalado = (valor, decimales) => {
        const texto = valor.trim().replace(',', '.');
        if (!/^\+?(?:\d+\.?\d*|\.\d+)$/.test(texto)) return null;
        const [entero, fraccion = ''] = texto.replace('+', '').split('.');
        if (fraccion.replace(/0+$/, '').length > decimales) return null;
        return BigInt((entero || '0') + fraccion.slice(0, decimales).padEnd(decimales, '0'));
    };
    const redondear = (importe, escala) => (importe + escala / 2n) / escala;
    const dinero = centavos => moneda.formatToParts(centavos / 100n).map(parte =>
        parte.type === 'fraction' ? (centavos % 100n).toString().padStart(2, '0') : parte.value).join('');
    const cantidad = miles => {
        const fraccion = (miles % 1000n).toString().padStart(3, '0').replace(/0+$/, '');
        return unidades.format(miles / 1000n) + (fraccion ? ',' + fraccion : '');
    };

    document.querySelectorAll('[data-carrito]').forEach(carrito => {
        const modo = carrito.dataset.carrito;
        const total = carrito.querySelector('[data-total-carrito]');
        const descuento = carrito.querySelector('[data-descuento]');
        const cobro = carrito.querySelector('[data-cobro-previo]');
        const entradas = '[data-cantidad], [data-costo], [data-descuento]';

        const recalcular = () => {
            let importe = 0n;
            let unidadesTotales = 0n;
            let valido = true;
            for (const campo of carrito.querySelectorAll('[data-cantidad]')) {
                const fila = campo.closest('tr');
                const subtotal = fila.querySelector('[data-subtotal]');
                const costo = fila.querySelector('[data-costo]');
                const unidadesFila = decimalEscalado(campo.value, 3);
                const precio = modo === 'venta' ? decimalEscalado(subtotal.dataset.precio, 2)
                    : modo === 'compra' ? decimalEscalado(costo.value, 2) : 0n;
                const filaValida = unidadesFila !== null && unidadesFila > 0n && precio !== null;
                if (subtotal) subtotal.textContent = filaValida ? dinero(redondear(unidadesFila * precio, 1000n)) : '—';
                if (!filaValida) {
                    valido = false;
                    continue;
                }
                unidadesTotales += unidadesFila;
                importe += modo === 'venta' ? redondear(unidadesFila * precio, 1000n) : unidadesFila * precio;
            }

            const porcentaje = descuento ? decimalEscalado(descuento.value, 2) : 0n;
            if (!valido || porcentaje === null || porcentaje > 10000n) {
                total.textContent = 'Revisá las cantidades, los costos o el descuento.';
                if (cobro) cobro.textContent = 'El saldo se actualizará cuando corrijas los datos.';
                return;
            }
            if (modo === 'venta') {
                const rebaja = redondear(importe * porcentaje, 10000n);
                const final = importe - rebaja;
                total.textContent = 'Subtotal: ' + dinero(importe) + ' · Descuento: ' + dinero(rebaja) + ' · Total: ' + dinero(final);
                if (cobro) {
                    const cobrado = decimalEscalado(carrito.dataset.cobrado || '0', 2);
                    const saldo = final - cobrado;
                    cobro.textContent = 'Cobrado: ' + dinero(cobrado) + (saldo >= 0n
                        ? ' · Saldo pendiente: ' + dinero(saldo) : ' · Importe cobrado de más: ' + dinero(-saldo));
                }
            } else if (modo === 'compra') {
                total.textContent = 'Costo total del pedido: ' + dinero(redondear(importe, 1000n));
            } else {
                total.textContent = 'Unidades a ' + modo + ': ' + cantidad(unidadesTotales);
            }
        };

        carrito.addEventListener('input', event => {
            if (event.target.matches(entradas)) recalcular();
        });
        carrito.addEventListener('keydown', event => {
            if (event.key === 'Enter' && event.target.matches(entradas)) event.preventDefault();
        });
    });

    const normalize = value => value.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase();
    document.querySelectorAll('[data-catalog-search]').forEach(search => {
        const input = search.querySelector('input[type="text"]');
        const selected = search.querySelector('input[type="hidden"]');
        const submit = search.querySelector('[data-search-submit]');
        const options = [...search.querySelectorAll('[data-catalog-id]')];
        const status = search.querySelector('[data-search-status]');

        const filter = () => {
            const terms = normalize(input.value.trim()).split(/\s+/).filter(Boolean);
            let matches = 0;
            for (const option of options) {
                const text = normalize(option.firstElementChild.textContent);
                const match = terms.length > 0 && terms.every(term => text.includes(term));
                if (match) matches++;
                option.hidden = !match || matches > 12;
                option.classList.toggle('d-none', option.hidden);
            }
            status.textContent = !terms.length ? '' : matches === 0 ? 'No hay coincidencias.' :
                matches > 12 ? 'Se muestran 12 resultados. Escribí más para acotar la búsqueda.' : '';
        };
        input.addEventListener('input', filter);
        input.addEventListener('keydown', event => {
            if (event.key !== 'Enter') return;
            event.preventDefault();
            const results = options.filter(option => !option.hidden);
            if (results.length === 1) results[0].click();
        });
        search.addEventListener('click', event => {
            const option = event.target.closest('[data-catalog-id]');
            if (!option) return;
            selected.value = option.dataset.catalogId;
            submit.click();
        });
        filter();
    });
})();
