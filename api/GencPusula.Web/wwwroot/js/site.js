(() => {
    const yukariCik = document.getElementById('yukariCik');
    if (yukariCik) {
        const guncelle = () => yukariCik.classList.toggle('goster', window.scrollY > 300);
        window.addEventListener('scroll', guncelle, { passive: true });
        guncelle();
        yukariCik.addEventListener('click', () => window.scrollTo({ top: 0, behavior: 'smooth' }));
    }

    const temaButon = document.getElementById('temaDegistir');
    if (temaButon) {
        temaButon.addEventListener('click', () => {
            const kok = document.documentElement;
            const yeniTema = kok.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
            kok.setAttribute('data-bs-theme', yeniTema);
            try {
                localStorage.setItem('tema', yeniTema);
            } catch (e) { }
        });
    }

    document.querySelectorAll('input[data-date-mask]').forEach((alan) => {
        alan.addEventListener('input', () => {
            const rakamlar = alan.value.replace(/\D/g, '').slice(0, 8);
            if (rakamlar.length > 4) {
                alan.value = `${rakamlar.slice(0, 2)}.${rakamlar.slice(2, 4)}.${rakamlar.slice(4)}`;
            } else if (rakamlar.length > 2) {
                alan.value = `${rakamlar.slice(0, 2)}.${rakamlar.slice(2)}`;
            } else {
                alan.value = rakamlar;
            }
        });
    });

    document.querySelectorAll('textarea[data-auto-grow]').forEach((alan) => {
        const boyutlandir = () => {
            alan.style.height = 'auto';
            alan.style.height = `${alan.scrollHeight}px`;
        };
        alan.addEventListener('input', boyutlandir);
        boyutlandir();
    });
})();
