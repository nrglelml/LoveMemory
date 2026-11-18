(function () {
    let fotograflar = [];
    let aktifIndex = 0;

    function goster(index) {
        if (fotograflar.length === 0) {
            return;
        }
        aktifIndex = (index + fotograflar.length) % fotograflar.length;
        const foto = fotograflar[aktifIndex];

        document.getElementById('lightboxImg').src = foto.url;
        document.getElementById('lightboxImg').alt = foto.caption || '';
        document.getElementById('lightboxCaption').textContent = foto.caption || '';
        document.getElementById('lightboxOverlay').hidden = false;
    }

    async function init() {
        const kutu = document.getElementById('galeriKutusu');
        const bosDurum = document.getElementById('galeriBosDurum');

        try {
            const res = await fetch('/api/photos');
            if (!res.ok) {
                throw new Error('Fotoğraflar alınamadı');
            }
            fotograflar = await res.json();

            if (fotograflar.length === 0) {
                bosDurum.hidden = false;
                return;
            }

            kutu.innerHTML = '';
            fotograflar.forEach((foto, i) => {
                const img = document.createElement('img');
                img.src = foto.url;
                img.alt = foto.caption || '';
                img.className = 'galeri-thumb';
                img.loading = 'lazy';
                img.addEventListener('click', () => goster(i));
                kutu.appendChild(img);
            });
        } catch {
            bosDurum.textContent = 'Fotoğraflar yüklenirken bir sorun oluştu.';
            bosDurum.hidden = false;
        }
    }

    document.getElementById('lightboxClose')?.addEventListener('click', () => {
        document.getElementById('lightboxOverlay').hidden = true;
    });

    document.getElementById('lightboxOnceki')?.addEventListener('click', () => goster(aktifIndex - 1));
    document.getElementById('lightboxSonraki')?.addEventListener('click', () => goster(aktifIndex + 1));

    document.getElementById('lightboxOverlay')?.addEventListener('click', (e) => {
        if (e.target.id === 'lightboxOverlay') {
            e.currentTarget.hidden = true;
        }
    });

    if (window.AnilarSayfasi) {
        window.AnilarSayfasi.panelLoaders.galeri = init;
    }
})();
