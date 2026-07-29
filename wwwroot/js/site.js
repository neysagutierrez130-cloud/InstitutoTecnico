// JavaScript principal del Instituto Técnico 2 de Agosto
(function () {
    'use strict';

    // Auto-cerrar alertas después de 5 segundos
    setTimeout(function () {
        document.querySelectorAll('.alert.alert-dismissible').forEach(function (alert) {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            bsAlert.close();
        });
    }, 5000);

    // Confirmación de eliminación
    document.querySelectorAll('[data-confirm]').forEach(function (btn) {
        btn.addEventListener('click', function (e) {
            const msg = this.getAttribute('data-confirm') || '¿Está seguro?';
            if (!confirm(msg)) e.preventDefault();
        });
    });

    // Previsualización de imagen
    const imgInputs = document.querySelectorAll('input[type=file][data-preview]');
    imgInputs.forEach(function (input) {
        input.addEventListener('change', function (e) {
            const targetId = this.getAttribute('data-preview');
            const target = document.getElementById(targetId);
            if (target && this.files && this.files[0]) {
                const reader = new FileReader();
                reader.onload = function (ev) { target.src = ev.target.result; };
                reader.readAsDataURL(this.files[0]);
            }
        });
    });

    // Toggle password
    document.querySelectorAll('[data-toggle-pwd]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            const target = document.querySelector(this.getAttribute('data-toggle-pwd'));
            if (target.type === 'password') target.type = 'text';
            else target.type = 'password';
        });
    });

    // Buscador de estudiantes (panel admin)
    const searchEst = document.getElementById('searchEstudiantes');
    if (searchEst) {
        let to;
        searchEst.addEventListener('input', function () {
            clearTimeout(to);
            const v = this.value;
            to = setTimeout(function () {
                const url = new URL(window.location.href);
                if (v) url.searchParams.set('buscar', v); else url.searchParams.delete('buscar');
                window.location.href = url.toString();
            }, 400);
        });
    }

    console.log('%c IT 2 de Agosto ', 'background:#0d6e3a;color:#fff;padding:6px 12px;border-radius:4px;font-weight:bold;');
})();
