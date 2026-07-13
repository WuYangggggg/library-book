// Form submit loading state (forms without confirm modal)
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('form:not([data-confirm-message])').forEach(function (form) {
        form.addEventListener('submit', function () {
            var btn = form.querySelector('button[type="submit"]');
            if (btn && !btn.disabled) {
                btn.disabled = true;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span>处理中...';
            }
        });
    });
});
