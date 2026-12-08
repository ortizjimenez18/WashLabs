(() => {
    'use strict';
    if (typeof Chart === 'undefined') {
        document.querySelectorAll('.dashboard-data').forEach(table => { table.open = true; });
        return;
    }
    const palette = ['#243b53', '#187f80', '#ad7042', '#6b5e89', '#577d9d', '#b45050'];
    const states = { Pendiente: '#ad7042', Confirmada: '#577d9d', 'En proceso': '#c47c24', Reprogramada: '#6b5e89', Completada: '#187f80', Cancelada: '#b45050', 'No asistió': '#7b8189' };
    const locale = document.documentElement.lang || 'es-CR';
    const number = new Intl.NumberFormat(locale, { maximumFractionDigits: 2 });
    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const wrapLabel = label => {
        const lines = [''];
        for (const word of label.split(' ')) {
            const last = lines.length - 1;
            if (lines[last] && (lines[last] + ' ' + word).length > 21) lines.push(word);
            else lines[last] += (lines[last] ? ' ' : '') + word;
        }
        return lines;
    };
    for (const canvas of document.querySelectorAll('[data-dashboard-chart]')) {
        const rows = JSON.parse(canvas.dataset.values);
        const doughnut = canvas.dataset.type === 'doughnut';
        const horizontal = canvas.dataset.horizontal === 'true';
        const values = rows.map(row => Number(row.cantidad));
        const total = values.reduce((sum, value) => sum + value, 0);
        const options = {
            responsive: true, maintainAspectRatio: false, locale,
            animation: reducedMotion ? false : { duration: 450 },
            plugins: {
                legend: { display: doughnut, position: 'bottom', labels: { usePointStyle: true, padding: 18, color: '#41474e', font: { size: 11 } } },
                tooltip: { backgroundColor: '#141619', padding: 12, cornerRadius: 4, callbacks: {
                    label(context) {
                        const value = values[context.dataIndex];
                        const percent = doughnut && total > 0 ? ` · ${number.format(value / total * 100)}%` : '';
                        return `${canvas.dataset.unit}: ${number.format(value)}${percent}`;
                    }
                } }
            }
        };
        if (doughnut) {
            options.cutout = '68%';
        } else {
            options.indexAxis = horizontal ? 'y' : 'x';
            options.scales = {
                x: { border: { display: false }, grid: { display: horizontal, color: '#eef0f2' }, ticks: { color: '#60656b', precision: 0 } },
                y: { border: { display: false }, grid: { display: !horizontal, color: '#eef0f2' }, ticks: { color: '#60656b', precision: 0 } }
            };
            options.scales[horizontal ? 'x' : 'y'].beginAtZero = true;
            if (horizontal) options.scales.y.ticks.callback = function(value) { return wrapLabel(this.getLabelForValue(value)); };
        }
        new Chart(canvas, {
            type: canvas.dataset.type,
            data: { labels: rows.map(row => row.nombre), datasets: [{
                label: canvas.dataset.unit, data: values,
                backgroundColor: rows.map((row, index) => states[row.estado] || palette[index % palette.length]),
                borderWidth: doughnut ? 3 : 0, borderColor: '#fff', borderRadius: doughnut ? 0 : 5,
                maxBarThickness: 46, hoverOffset: doughnut ? 5 : 0
            }] }, options
        });
    }
})();
