(() => {
    const colores = ['#087b68', '#a66609', '#b74361', '#3f63bb', '#8456a9', '#427584', '#6f7745', '#a85530'];
    const por = new Intl.NumberFormat('es-AR', { style: 'percent', maximumFractionDigits: 1 });
    const escala = new Intl.NumberFormat('es-AR', { notation: 'compact', maximumFractionDigits: 1 });

    function elemento(etiqueta, clase, texto) {
        const nodo = document.createElement(etiqueta);
        if (clase) nodo.className = clase;
        if (texto) nodo.textContent = texto;
        return nodo;
    }

    function torta(destino, datos) {
        const total = datos.reduce((suma, dato) => suma + Math.abs(dato.valor), 0);
        if (!total) return false;
        const disco = elemento('div', 'grafico-torta');
        const segmentos = [];
        let acumulado = 0;
        datos.forEach((dato, i) => {
            const desde = acumulado;
            acumulado += Math.abs(dato.valor) / total * 100;
            segmentos.push(colores[i % colores.length] + ' ' + desde + '% ' + acumulado + '%');
            dato.fila.style.setProperty('--serie-color', colores[i % colores.length]);
            dato.fila.append(elemento('small', 'grafico-porcentaje', por.format(Math.abs(dato.valor) / total)));
        });
        disco.style.background = 'conic-gradient(' + segmentos.join(',') + ')';
        disco.setAttribute('aria-hidden', 'true');
        destino.append(disco);
        if (datos.some(dato => dato.valor < 0))
            destino.append(elemento('small', 'text-secondary', 'La torta muestra magnitudes; el signo se conserva en el detalle.'));
        return true;
    }

    function barras(destino, datos) {
        const menor = Math.min(0, ...datos.map(d => d.valor));
        const mayor = Math.max(0, ...datos.map(d => d.valor));
        if (mayor === menor) return false;
        const cero = -menor / (mayor - menor) * 100;
        const grupo = elemento('div', 'grafico-barras');
        grupo.setAttribute('aria-hidden', 'true');
        datos.forEach((dato, i) => {
            const fila = elemento('div', 'grafico-barra-fila');
            const pista = elemento('div', 'grafico-pista');
            const barra = elemento('span', 'grafico-barra');
            const extremo = (dato.valor - menor) / (mayor - menor) * 100;
            barra.style.left = Math.min(cero, extremo) + '%';
            barra.style.width = Math.abs(extremo - cero) + '%';
            barra.style.background = dato.valor < 0 ? '#b74361' : colores[i % colores.length];
            pista.style.setProperty('--cero', cero + '%');
            pista.append(barra);
            fila.append(elemento('span', 'grafico-barra-etiqueta', dato.nombre), pista,
                elemento('strong', '', dato.texto));
            grupo.append(fila);
        });
        destino.append(grupo);
        return true;
    }

    function columnas(destino, datos) {
        const lienzo = elemento('canvas', 'grafico-columnas');
        lienzo.setAttribute('aria-hidden', 'true');
        destino.append(lienzo);
        const ancho = Math.max(200, Math.floor(destino.clientWidth));
        const alto = 240;
        const dpi = window.devicePixelRatio || 1;
        lienzo.width = ancho * dpi;
        lienzo.height = alto * dpi;
        lienzo.style.height = alto + 'px';
        const ctx = lienzo.getContext('2d');
        ctx.scale(dpi, dpi);

        const margen = { izquierda: 54, derecha: 16, arriba: 16, abajo: 42 };
        const menor = Math.min(0, ...datos.map(d => d.valor));
        const mayor = Math.max(0, ...datos.map(d => d.valor)) || (menor === 0 ? 1 : 0);
        const intervalo = (ancho - margen.izquierda - margen.derecha) / datos.length;
        const anchoBarra = Math.min(42, intervalo * .68);
        const x = i => margen.izquierda + (i + .5) * intervalo;
        const y = valor => margen.arriba + (alto - margen.arriba - margen.abajo) * (mayor - valor) / (mayor - menor);
        const linea = (x1, y1, x2, y2) => {
            ctx.beginPath(); ctx.moveTo(x1, y1); ctx.lineTo(x2, y2); ctx.stroke();
        };

        ctx.font = '11px system-ui';
        ctx.fillStyle = '#52685e';
        ctx.textAlign = 'right';
        for (let n = 0; n <= 4; n++) {
            const valor = menor + (mayor - menor) * n / 4;
            ctx.strokeStyle = '#dce7e2';
            linea(margen.izquierda, y(valor), ancho - margen.derecha, y(valor));
            ctx.fillText(escala.format(valor), margen.izquierda - 6, y(valor) + 4);
        }
        const base = y(0);
        datos.forEach((d, i) => {
            const extremo = y(d.valor);
            ctx.fillStyle = d.valor < 0 ? '#b74361' : colores[i % colores.length];
            ctx.fillRect(x(i) - anchoBarra / 2, Math.min(base, extremo), anchoBarra, Math.abs(extremo - base));
        });
        ctx.strokeStyle = '#71867d';
        linea(margen.izquierda, base, ancho - margen.derecha, base);

        ctx.fillStyle = '#52685e';
        ctx.textAlign = 'center';
        const paso = Math.max(1, Math.ceil(72 / intervalo));
        datos.forEach((d, i) => {
            if (i % paso !== 0) return;
            const etiqueta = d.nombre.length > 12 ? d.nombre.slice(0, 11) + '…' : d.nombre;
            ctx.fillText(etiqueta, x(i), alto - 13, 70);
        });
        return true;
    }

    document.querySelectorAll('[data-grafico]').forEach(panel => {
        const botones = [...panel.querySelectorAll('[data-vista]')];
        const select = panel.querySelector('[data-serie]');
        const listas = [...panel.querySelectorAll('[data-datos]')];
        const destino = panel.querySelector('[data-lienzo]');
        const clave = 'yerbis-grafico-' + panel.dataset.grafico;
        let modo = panel.dataset.modo;
        try { modo = localStorage.getItem(clave) || modo; } catch {}
        if (modo === 'Cartesiano') modo = 'Columnas';
        if (!botones.some(b => b.dataset.vista === modo)) modo = 'Números';

        function dibujar() {
            const indice = select ? select.selectedIndex : 0;
            const lista = listas[indice];
            listas.forEach((l, i) => { l.hidden = i !== indice; });
            botones.forEach(b => b.setAttribute('aria-pressed', String(b.dataset.vista === modo)));
            const datos = [...lista.querySelectorAll('[data-valor]')].map(fila => {
                fila.querySelector('.grafico-porcentaje')?.remove();
                fila.style.removeProperty('--serie-color');
                return { fila, valor: Number(fila.dataset.valor),
                    nombre: fila.firstElementChild.textContent, texto: fila.querySelector('strong').textContent };
            });
            destino.replaceChildren();
            let hayGrafico = false;
            if (datos.length) {
                if (modo === 'Torta') hayGrafico = torta(destino, datos);
                if (modo === 'Barras') hayGrafico = barras(destino, datos);
                if (modo === 'Columnas') hayGrafico = columnas(destino, datos);
            }
            panel.dataset.vistaActiva = hayGrafico ? modo : 'Números';
        }

        botones.forEach(b => b.addEventListener('click', () => {
            modo = b.dataset.vista;
            try { localStorage.setItem(clave, modo); } catch {}
            dibujar();
        }));
        select?.addEventListener('change', dibujar);
        window.addEventListener('resize', () => { if (modo === 'Columnas') dibujar(); });
        dibujar();
    });
})();
