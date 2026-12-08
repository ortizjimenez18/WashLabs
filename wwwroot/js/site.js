const washLabsTextos = JSON.parse(document.getElementById('washlabs-textos')?.textContent ?? '{}');
const washLabsTexto = texto => Object.hasOwn(washLabsTextos, texto) ? washLabsTextos[texto] : texto;

for (const formulario of document.querySelectorAll('[data-washpoints-choice]')) {
    const modo = formulario.elements.namedItem('modo');
    const premios = [...formulario.querySelectorAll('[data-washpoints-opcion]')];
    const acciones = [...formulario.querySelectorAll('[data-washpoints-accion]')];
    const actualizar = () => {
        const seleccionado = modo.value;
        premios.forEach(opcion => {
            const activa = opcion.dataset.washpointsOpcion === seleccionado;
            opcion.hidden = !activa;
            const select = opcion.querySelector('select');
            select.disabled = !activa;
            select.required = activa;
        });
        acciones.forEach(accion => { accion.hidden = accion.dataset.washpointsAccion !== seleccionado; });
    };
    formulario.addEventListener('change', actualizar);
    actualizar();
}

const camposConMensajeLocalizado = new WeakSet();
document.addEventListener('invalid', event => {
    const campo = event.target;
    const validez = campo.validity;
    if (!validez || validez.customError) return;
    const mensaje = validez.valueMissing ? campo.dataset.valRequired || washLabsTexto('Completa este campo.')
        : validez.typeMismatch && campo.type === 'email' ? campo.dataset.valEmail || washLabsTexto('Indica un correo válido.')
        : validez.tooLong || validez.tooShort ? campo.dataset.valLength
        : validez.rangeOverflow || validez.rangeUnderflow ? campo.dataset.valRange
        : null;
    campo.setCustomValidity(mensaje || washLabsTexto('Revisa el valor de este campo.'));
    camposConMensajeLocalizado.add(campo);
}, true);

for (const evento of ['input', 'change']) {
    document.addEventListener(evento, ({ target }) => {
        if (!camposConMensajeLocalizado.delete(target)) return;
        target.setCustomValidity('');
    }, true);
}

(() => {
    document.documentElement.classList.add('js-ready');
    const selectorIdioma = document.querySelector('.nav-idioma form');
    selectorIdioma?.addEventListener('submit', () => {
        const retorno = selectorIdioma.elements.namedItem('retorno');
        retorno.value = location.pathname + location.search + location.hash;
    });
    const menuButton = document.querySelector('.menu-toggle');
    const navigation = document.querySelector('.site-navigation');
    const dropdowns = [...document.querySelectorAll('.nav-dropdown')];
    function closeMenus() {
        dropdowns.forEach(item => item.open = false);
        navigation?.classList.remove('is-open');
        menuButton?.setAttribute('aria-expanded', 'false');
    }
    menuButton?.addEventListener('click', () => {
        const open = navigation.classList.toggle('is-open');
        menuButton.setAttribute('aria-expanded', String(open));
    });
    document.addEventListener('click', event => {
        if (!event.target.closest('.site-header')) closeMenus();
    });
    navigation?.addEventListener('click', event => {
        if (event.target.closest('a')) closeMenus();
    });
    document.querySelectorAll('[data-rail]').forEach(button => button.addEventListener('click', () => {
        const rail = document.getElementById(button.dataset.rail);
        rail?.scrollBy({ left: Number(button.dataset.direction) * rail.clientWidth * .8,
            behavior: matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth' });
    }));
    const widget = document.querySelector('.assistant-widget');
    if (!widget) return;
    const launcher = widget.querySelector('.assistant-launcher');
    const panel = widget.querySelector('.assistant-panel');
    const thread = widget.querySelector('.assistant-thread');
    const options = widget.querySelector('.assistant-options');
    const restart = widget.querySelector('.assistant-restart');
    let initialized = false;
    let requestId = 0;
    let busy = false;
    const header = widget.querySelector('.assistant-header');
    let position = null;
    let drag = null;
    let launcherDrag = null;
    let suppressLauncherClick = false;
    launcher.title = washLabsTexto('Arrastra para mover; haz clic para abrir');
    launcher.addEventListener('pointerdown', event => {
        if (event.button !== 0 || !event.isPrimary) return;
        suppressLauncherClick = false;
        const bounds = widget.getBoundingClientRect();
        launcherDrag = {
            x: event.clientX, y: event.clientY, left: bounds.left,
            top: position?.top ?? (panel.hidden ? bounds.top : panel.getBoundingClientRect().top),
            pointerId: event.pointerId, moved: false
        };
        launcher.setPointerCapture(event.pointerId);
    });
    launcher.addEventListener('pointermove', event => {
        if (!launcherDrag || event.pointerId !== launcherDrag.pointerId) return;
        const dx = event.clientX - launcherDrag.x;
        const dy = event.clientY - launcherDrag.y;
        if (!launcherDrag.moved && Math.hypot(dx, dy) < 6) return;
        launcherDrag.moved = true;
        suppressLauncherClick = true;
        widget.classList.add('is-dragging');
        place(launcherDrag.left + dx, launcherDrag.top + dy);
    });
    function endLauncherDrag() {
        launcherDrag = null;
        widget.classList.remove('is-dragging');
    }
    launcher.addEventListener('pointerup', endLauncherDrag);
    launcher.addEventListener('pointercancel', endLauncherDrag);
    launcher.addEventListener('lostpointercapture', endLauncherDrag);
    function place(left, top) {
        const width = Math.max(launcher.offsetWidth, panel.hidden ? 0 : panel.offsetWidth);
        const height = launcher.offsetHeight + (panel.hidden ? 0 : panel.offsetHeight + 16);
        position = {
            left: Math.max(8, Math.min(left, window.innerWidth - width - 8)),
            top: Math.max(8, Math.min(top, window.innerHeight - height - 8))
        };
        widget.classList.add('is-positioned');
        widget.style.left = position.left + 'px';
        widget.style.top = position.top + 'px';
    }
    panel.addEventListener('pointerdown', event => {
        if (event.button !== 0 || event.target.closest('button, a, input, select')) return;
        if (event.target !== panel && !header.contains(event.target)) return;
        const bounds = widget.getBoundingClientRect();
        place(bounds.left, panel.getBoundingClientRect().top);
        drag = { x: event.clientX, y: event.clientY, ...position };
        panel.setPointerCapture(event.pointerId);
        event.preventDefault();
    });
    panel.addEventListener('pointermove', event => {
        if (drag) place(drag.left + event.clientX - drag.x, drag.top + event.clientY - drag.y);
    });
    panel.addEventListener('lostpointercapture', () => { drag = null; });
    panel.addEventListener('pointerup', () => { drag = null; });
    panel.addEventListener('pointercancel', () => { drag = null; });
    panel.addEventListener('keydown', event => {
        if (event.target !== panel) return;
        const steps = { ArrowLeft: [-20, 0], ArrowRight: [20, 0], ArrowUp: [0, -20], ArrowDown: [0, 20] };
        if (!steps[event.key]) return;
        event.preventDefault();
        const bounds = widget.getBoundingClientRect();
        const top = position?.top ?? panel.getBoundingClientRect().top;
        place(bounds.left + steps[event.key][0], top + steps[event.key][1]);
    });
    window.addEventListener('resize', () => { if (position) place(position.left, position.top); });
    function message(text, user = false) {
        const bubble = document.createElement('p');
        bubble.className = 'chat-message' + (user ? ' user' : '');
        bubble.textContent = text;
        thread.append(bubble);
        thread.scrollTop = thread.scrollHeight;
    }
    function setBusy(value) {
        busy = value;
        options.querySelectorAll('button').forEach(button => button.disabled = value);
        options.setAttribute('aria-busy', String(value));
    }
    function choice(label, callback) {
        const button = document.createElement('button');
        button.type = 'button';
        button.className = 'assistant-choice';
        button.textContent = label;
        button.addEventListener('click', () => { if (!busy) callback(); });
        options.append(button);
    }
    async function read(url) {
        const controller = new AbortController();
        const timeout = setTimeout(() => controller.abort(), 12000);
        try {
            const response = await fetch(url, { headers: { Accept: 'application/json' }, credentials: 'same-origin', signal: controller.signal });
            if (!response.ok) throw new Error('Consulta no disponible');
            return await response.json();
        } finally { clearTimeout(timeout); }
    }
    function failed(retry) {
        options.replaceChildren();
        message(washLabsTexto('No pudimos cargar la consulta. Intenta nuevamente.'));
        choice(washLabsTexto('Reintentar'), retry);
    }
    async function categories() {
        const current = ++requestId;
        thread.replaceChildren();
        options.replaceChildren();
        message(washLabsTexto('¿En qué podemos ayudarte? Selecciona un tema.'));
        setBusy(true);
        try {
            const data = await read(widget.dataset.categoriesUrl);
            if (current !== requestId) return;
            data.forEach(category => {
                if (category.preguntaInicialId) choice(category.nombre, () => question(category.preguntaInicialId, category.nombre));
            });
            if (!options.childElementCount) message(washLabsTexto('No hay temas disponibles en este momento.'));
        } catch (_) { if (current === requestId) failed(categories); }
        finally { if (current === requestId) setBusy(false); }
    }
    async function question(id, selectedLabel) {
        const current = ++requestId;
        if (selectedLabel) message(selectedLabel, true);
        options.replaceChildren();
        setBusy(true);
        try {
            const url = new URL(widget.dataset.questionUrl, location.origin);
            url.searchParams.set('id', String(id));
            const data = await read(url);
            if (current !== requestId) return;
            message(data.pregunta);
            data.opciones.forEach(option => choice(option.texto, () => {
                message(option.texto, true);
                options.replaceChildren();
                if (option.respuesta) message(option.respuesta);
                if (option.siguientePreguntaId) {
                    choice(washLabsTexto('Continuar'), () => question(option.siguientePreguntaId));
                } else {
                    choice(washLabsTexto('Consultar otro tema'), categories);
                }
            }));
            if (!data.opciones.length) { message(washLabsTexto('Esta pregunta no tiene opciones disponibles.')); choice(washLabsTexto('Volver a los temas'), categories); }
        } catch (_) { if (current === requestId) failed(() => question(id)); }
        finally { if (current === requestId) setBusy(false); }
    }
    function closeAssistant() {
        panel.hidden = true;
        launcher.setAttribute('aria-expanded', 'false');
        launcher.focus();
    }
    launcher.addEventListener('click', event => {
        if (suppressLauncherClick && event.detail !== 0) {
            suppressLauncherClick = false;
            event.preventDefault();
            return;
        }
        if (!panel.hidden) return closeAssistant();
        panel.hidden = false;
        if (position) place(position.left, position.top);
        launcher.setAttribute('aria-expanded', 'true');
        widget.querySelector('.assistant-close').focus();
        if (!initialized) { initialized = true; categories(); }
    });
    widget.querySelector('.assistant-close').addEventListener('click', closeAssistant);
    widget.querySelector('.assistant-minimize').addEventListener('click', closeAssistant);
    restart.addEventListener('click', categories);
    document.addEventListener('keydown', event => {
        if (event.key !== 'Escape') return;
        const activeDropdown = document.activeElement?.closest('.nav-dropdown');
        if (!panel.hidden) closeAssistant();
        closeMenus();
        activeDropdown?.querySelector('summary').focus();
    });
})();

(() => {
    document.querySelectorAll('input[type="date"], input[type="time"]').forEach(input => {
        if (typeof input.showPicker !== 'function') return;
        function abrirSelector() {
            if (input.disabled || input.readOnly) return;
            try {
                input.showPicker();
            } catch (_) {
                // El control nativo sigue disponible si el navegador no permite abrirlo.
            }
        }
        input.addEventListener('click', abrirSelector);
        document.querySelectorAll('[data-open-picker]').forEach(button => {
            if (button.dataset.openPicker !== input.id) return;
            button.hidden = false;
            button.addEventListener('click', abrirSelector);
        });
        input.addEventListener('keydown', event => {
            if (event.key !== ' ' || event.ctrlKey || event.altKey || event.metaKey) return;
            event.preventDefault();
            abrirSelector();
        });
    });
})();

(() => {
    const form = document.querySelector('[data-booking-form]');
    if (!form) return;
    const client = form.querySelector('[name="Reserva.ClienteId"]');
    const vehicle = form.querySelector('[name="Reserva.VehiculoId"]');
    const service = form.querySelector('[name="Reserva.ServicioId"]');
    const date = form.querySelector('[name="Reserva.Fecha"]');
    const time = form.querySelector('[name="Reserva.HoraInicio"]');
    const slots = form.querySelector('.booking-slots');
    const status = form.querySelector('#booking-availability-status');
    let version = 0;
    function clientDetails() {
        const option = client.selectedOptions[0];
        const output = form.querySelector('[data-booking-client]');
        if (output) output.textContent = option?.value ? [option.textContent, option.dataset.email].filter(Boolean).join(' · ') : '';
    }
    function serviceDetails() {
        const option = service.selectedOptions[0];
        const duration = form.querySelector('[data-booking-duration]');
        const price = form.querySelector('[data-booking-price]');
        if (duration) duration.textContent = option?.dataset.duration ? `${option.dataset.duration} min` : '';
        if (price) price.textContent = option?.dataset.price || '';
        const resumen = form.querySelector('[data-booking-reward-total]');
        if (!resumen) return;
        const recompensa = form.querySelector('[name="Reserva.Recompensa"]').value;
        const neto = Number(option?.dataset.precioNeto);
        if (!option?.value || !Number.isFinite(neto)) { resumen.textContent = ''; return; }
        const total = neto + Math.round(neto * 13) / 100;
        const conCanje = recompensa === 'D' ? Math.max(0, total - 10000)
            : recompensa === `S:${option.value}` && neto <= 10000 ? 0 : total;
        const importe = '₡ ' + conCanje.toLocaleString('es-CR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        resumen.textContent = washLabsTexto('Total estimado con WashPoints: {0}').replace('{0}', importe);
    }
    function vehicles() {
        const current = vehicle.value;
        const available = [];
        [...vehicle.options].forEach(option => {
            if (!option.value) return;
            option.disabled = option.dataset.clientId !== client.value;
            option.hidden = option.disabled;
            if (!option.disabled) available.push(option);
        });
        if (!available.some(option => option.value === current)) vehicle.value = available.length === 1 ? available[0].value : '';
    }
    function highlightTime() {
        slots.querySelectorAll('[data-time]').forEach(button => button.setAttribute('aria-pressed', String(button.dataset.time === time.value)));
    }
    async function availability(clear = true) {
        const current = ++version;
        if (clear) time.value = '';
        slots.replaceChildren();
        if (!service.value || !date.value) {
            status.textContent = washLabsTexto('Selecciona servicio y fecha para consultar los horarios disponibles.');
            return;
        }
        status.textContent = washLabsTexto('Consultando horarios disponibles…');
        const controller = new AbortController();
        const timeout = setTimeout(() => controller.abort(), 12000);
        try {
            const url = new URL(form.dataset.availabilityUrl, location.origin);
            url.searchParams.set('servicioId', service.value);
            url.searchParams.set('sucursalId', form.querySelector('[name="Reserva.SucursalId"]').value);
            url.searchParams.set('fecha', date.value);
            const response = await fetch(url, { credentials: 'same-origin', signal: controller.signal });
            if (!response.ok) throw new Error('Disponibilidad no disponible');
            const hours = await response.json();
            if (current !== version) return;
            if (time.value && !hours.includes(time.value)) time.value = '';
            status.textContent = hours.length ? washLabsTexto('Selecciona un horario disponible.') : washLabsTexto('No hay horarios disponibles para esa fecha y servicio. Selecciona otra fecha.');
            hours.forEach(hour => {
                const button = document.createElement('button');
                button.type = 'button';
                button.className = 'booking-slot';
                button.dataset.time = hour;
                button.textContent = hour;
                button.addEventListener('click', () => { time.value = hour; highlightTime(); });
                slots.append(button);
            });
            highlightTime();
        } catch (_) {
            if (current === version) status.textContent = washLabsTexto('No se pudieron consultar los horarios. Cambia la fecha para intentar nuevamente.');
        } finally { clearTimeout(timeout); }
    }
    client.addEventListener('change', () => { vehicles(); clientDetails(); serviceDetails(); });
    vehicle.addEventListener('change', serviceDetails);
    service.addEventListener('change', () => { serviceDetails(); availability(); });
    date.addEventListener('change', () => availability());
    time.addEventListener('change', highlightTime);
    vehicles();
    clientDetails();
    serviceDetails();
    if (service.value && date.value) availability(false);
    function refreshAvailability() {
        if (!document.hidden && service.value && date.value) availability(false);
    }
    window.addEventListener('focus', refreshAvailability);
    document.addEventListener('visibilitychange', refreshAvailability);
    setInterval(refreshAvailability, 30000);
})();

(() => {
    document.querySelectorAll('[data-toggle-password]').forEach(button => button.addEventListener('click', () => {
        const input = document.getElementById(button.dataset.togglePassword);
        if (!input) return;
        const visible = input.type === 'password';
        input.type = visible ? 'text' : 'password';
        button.textContent = visible ? washLabsTexto('Ocultar') : washLabsTexto('Mostrar');
        button.setAttribute('aria-label', visible ? washLabsTexto('Ocultar contraseña') : washLabsTexto('Mostrar contraseña'));
        button.setAttribute('aria-pressed', String(visible));
    }));
})();
