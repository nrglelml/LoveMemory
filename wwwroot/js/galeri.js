(function () {
    let galeriFotograflari = [];
    let lightboxFotograflari = [];
    let aktifIndex = 0;

    const overlay = document.getElementById('lightboxOverlay');

    function goster(index) {
        if (lightboxFotograflari.length === 0) {
            return;
        }
        aktifIndex = (index + lightboxFotograflari.length) % lightboxFotograflari.length;
        const foto = lightboxFotograflari[aktifIndex];

        const img = document.getElementById('lightboxImg');
        img.src = foto.url;
        img.alt = foto.caption || '';
        document.getElementById('lightboxCaption').textContent = foto.caption || '';

        const tekFoto = lightboxFotograflari.length < 2;
        document.getElementById('lightboxOnceki').hidden = tekFoto;
        document.getElementById('lightboxSonraki').hidden = tekFoto;

        overlay.hidden = false;
    }

    function ac(fotograflar, index) {
        lightboxFotograflari = fotograflar ?? [];
        goster(index ?? 0);
    }

    function kapat() {
        overlay.hidden = true;
        document.getElementById('lightboxImg').src = '';
    }

    async function init() {
        const kutu = document.getElementById('galeriKutusu');
        const bosDurum = document.getElementById('galeriBosDurum');

        try {
            const res = await fetch('/api/photos');
            if (!res.ok) {
                throw new Error('Fotoğraflar alınamadı');
            }
            galeriFotograflari = await res.json();

            if (galeriFotograflari.length === 0) {
                bosDurum.hidden = false;
                return;
            }

            kutu.innerHTML = '';
            galeriFotograflari.forEach((foto, i) => {
                const img = document.createElement('img');
                img.src = foto.url;
                img.alt = foto.caption || '';
                img.className = 'galeri-thumb';
                img.loading = 'lazy';
                img.addEventListener('click', () => ac(galeriFotograflari, i));
                kutu.appendChild(img);
            });
        } catch {
            bosDurum.textContent = 'Fotoğraflar yüklenirken bir sorun oluştu.';
            bosDurum.hidden = false;
        }
    }

    document.getElementById('lightboxClose')?.addEventListener('click', kapat);
    document.getElementById('lightboxOnceki')?.addEventListener('click', () => goster(aktifIndex - 1));
    document.getElementById('lightboxSonraki')?.addEventListener('click', () => goster(aktifIndex + 1));

    overlay?.addEventListener('click', (e) => {
        if (e.target === overlay) {
            kapat();
        }
    });

    document.addEventListener('keydown', (e) => {
        if (overlay.hidden) {
            return;
        }
        if (e.key === 'Escape') {
            kapat();
        } else if (e.key === 'ArrowLeft') {
            goster(aktifIndex - 1);
        } else if (e.key === 'ArrowRight') {
            goster(aktifIndex + 1);
        }
    });

    window.Lightbox = { ac, kapat, acikMi: () => !overlay.hidden };

    if (window.AnilarSayfasi) {
        window.AnilarSayfasi.panelLoaders.galeri = init;
    }
})();
