(function () {
    const root = document.documentElement;
    const saved = localStorage.getItem('pf-theme') || 'light';
    root.setAttribute('data-bs-theme', saved);

    document.addEventListener('DOMContentLoaded', function () {
        const btn = document.getElementById('themeToggle');
        btn.addEventListener('click', function () {
            const next = root.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
            root.setAttribute('data-bs-theme', next);
            localStorage.setItem('pf-theme', next);
        });
    });
})();