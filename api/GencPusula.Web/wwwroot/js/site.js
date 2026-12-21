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

    const filtreFormlari = document.querySelectorAll('form[data-filtre-formu]');
    filtreFormlari.forEach((form) => {
        form.querySelectorAll('input[type="text"]').forEach((alan) => {
            let zaman;
            alan.addEventListener('input', () => {
                clearTimeout(zaman);
                zaman = setTimeout(() => {
                    if (alan.value.trim() === alan.defaultValue.trim()) return;
                    try {
                        sessionStorage.setItem('filtreOdak', '1');
                    } catch (e) { }
                    if (form.requestSubmit) {
                        form.requestSubmit(form.querySelector('.gp-filtre-uygula'));
                    } else {
                        form.submit();
                    }
                }, 1000);
            });
        });
    });

    try {
        if (sessionStorage.getItem('filtreOdak') === '1') {
            sessionStorage.removeItem('filtreOdak');
            const alan = document.querySelector('form[data-filtre-formu] input[type="text"]');
            if (alan) {
                alan.focus({ preventScroll: true });
                alan.setSelectionRange(alan.value.length, alan.value.length);
            }
        }
    } catch (e) { }

    document.querySelectorAll('.gp-bildirim').forEach((bildirim) => {
        const kapat = () => {
            if (bildirim.classList.contains('gp-bildirim-cikiyor')) return;
            bildirim.classList.add('gp-bildirim-cikiyor');
            setTimeout(() => bildirim.remove(), 200);
        };
        bildirim.querySelector('.gp-bildirim-kapat')?.addEventListener('click', kapat);
        setTimeout(kapat, 4000);
    });

    document.querySelectorAll('.kategori-menu').forEach((menu) => {
        document.addEventListener('click', (olay) => {
            if (menu.open && !menu.contains(olay.target)) menu.open = false;
        });
        menu.addEventListener('keydown', (olay) => {
            if (olay.key === 'Escape') {
                menu.open = false;
                menu.querySelector('summary')?.focus();
            }
        });
    });
})();
