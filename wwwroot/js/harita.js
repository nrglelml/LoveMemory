(function () {
    let harita = null;
    let aktifFotograflar = [];
    let aktifFotoIndex = 0;

    function kalpIcon() {
        return L.divIcon({
            className: 'kalp-marker',
            html: '<span>💗</span>',
            iconSize: [34, 34],
            iconAnchor: [17, 30]
        });
    }

    async function init() {
        const bosDurum = document.getElementById('haritaBosDurum');

        harita = L.map('haritaKutusu');
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '&copy; OpenStreetMap katkıda bulunanlar'
        }).addTo(harita);

        let yerler = [];
        try {
            const res = await fetch('/api/places');
            if (res.ok) {
                yerler = await res.json();
            }
        } catch {
            yerler = [];
        }

        if (yerler.length === 0) {
            harita.setView([41.0082, 28.9784], 6);
            bosDurum.hidden = false;
            return;
        }

        const noktalar = [];
        yerler.forEach((yer) => {
            const marker = L.marker([yer.latitude, yer.longitude], { icon: kalpIcon() }).addTo(harita);
            marker.on('click', () => yerDetayAc(yer.id));
            noktalar.push([yer.latitude, yer.longitude]);
        });

        const yolculukNoktalari = yerler
            .filter((yer) => yer.visitDate)
            .sort((a, b) => a.visitDate.localeCompare(b.visitDate))
            .map((yer) => [yer.latitude, yer.longitude]);

        if (yolculukNoktalari.length > 1) {
            L.polyline(yolculukNoktalari, {
                color: '#8a2846',
                weight: 2,
                dashArray: '6 8',
                opacity: 0.7
            }).addTo(harita);
        }

        harita.fitBounds(noktalar, { padding: [30, 30] });
    }

    function fotoGuncelle() {
        const img = document.getElementById('yerFotoGoster');
        const sayac = document.getElementById('yerFotoSayac');
        const nav = document.getElementById('yerModalPhotos');

        if (aktifFotograflar.length === 0) {
            nav.hidden = true;
            sayac.textContent = 'Bu yerde henüz fotoğraf yok.';
            return;
        }

        nav.hidden = false;
        const foto = aktifFotograflar[aktifFotoIndex];
        img.src = foto.url;
        img.alt = foto.caption || '';
        sayac.textContent = `${aktifFotoIndex + 1} / ${aktifFotograflar.length}` + (foto.caption ? ` — ${foto.caption}` : '');
    }

    async function yerDetayAc(id) {
        const overlay = document.getElementById('yerModalOverlay');
        const baslik = document.getElementById('yerModalBaslik');
        const tarih = document.getElementById('yerModalTarih');
        const not = document.getElementById('yerModalNot');

        try {
            const res = await fetch(`/api/places/${id}`);
            if (!res.ok) {
                return;
            }
            const yer = await res.json();

            baslik.textContent = `${yer.emoji ?? ''} ${yer.name}`.trim();
            tarih.textContent = yer.visitDate ? new Date(yer.visitDate).toLocaleDateString('tr-TR') : '';
            not.textContent = yer.note ?? '';

            aktifFotograflar = yer.photos ?? [];
            aktifFotoIndex = 0;
            fotoGuncelle();

            overlay.hidden = false;
        } catch {
            // sessizce geç
        }
    }

    document.getElementById('yerFotoOnceki')?.addEventListener('click', () => {
        if (aktifFotograflar.length === 0) {
            return;
        }
        aktifFotoIndex = (aktifFotoIndex - 1 + aktifFotograflar.length) % aktifFotograflar.length;
        fotoGuncelle();
    });

    document.getElementById('yerFotoSonraki')?.addEventListener('click', () => {
        if (aktifFotograflar.length === 0) {
            return;
        }
        aktifFotoIndex = (aktifFotoIndex + 1) % aktifFotograflar.length;
        fotoGuncelle();
    });

    document.getElementById('yerModalClose')?.addEventListener('click', () => {
        document.getElementById('yerModalOverlay').hidden = true;
    });

    document.getElementById('yerModalOverlay')?.addEventListener('click', (e) => {
        if (e.target.id === 'yerModalOverlay') {
            e.currentTarget.hidden = true;
        }
    });

    if (window.AnilarSayfasi) {
        window.AnilarSayfasi.panelLoaders.harita = init;
    }
})();
