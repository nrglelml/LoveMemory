(function () {
    const VARSAYILAN_MERKEZ = [39.0, 35.0]; // Türkiye
    const azHareket = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    let harita = null;
    let tumNoktalar = [];
    let aktifMarker = null;
    let sonIstekId = 0;

    const kart = document.getElementById('yerKart');

    // Snapchat haritasındaki gibi: yuvarlak baloncuk (kapak fotoğrafı ya da emoji), köşede emoji rozeti, altında isim
    function yerIkonu(yer) {
        const kok = document.createElement('div');
        kok.className = 'yer-pin';

        const baloncuk = document.createElement('div');
        baloncuk.className = 'yer-pin-baloncuk';

        const emoji = yer.emoji?.trim() || '💗';

        if (yer.coverUrl) {
            const img = document.createElement('img');
            img.src = yer.coverUrl;
            img.alt = '';
            img.loading = 'lazy';
            baloncuk.appendChild(img);

            const rozet = document.createElement('span');
            rozet.className = 'yer-pin-rozet';
            rozet.textContent = emoji;
            baloncuk.appendChild(rozet);
        } else {
            baloncuk.classList.add('yer-pin-baloncuk-emoji');
            baloncuk.textContent = emoji;
        }

        const etiket = document.createElement('span');
        etiket.className = 'yer-pin-etiket';
        etiket.textContent = yer.name;

        kok.appendChild(baloncuk);
        kok.appendChild(etiket);

        return L.divIcon({
            className: 'yer-pin-kapsayici',
            html: kok,
            iconSize: [64, 84],
            iconAnchor: [32, 64]
        });
    }

    function tarihYaz(tarih) {
        if (!tarih) {
            return '';
        }
        const [y, m, d] = tarih.split('-').map(Number);
        return new Date(y, m - 1, d).toLocaleDateString('tr-TR', { day: 'numeric', month: 'long', year: 'numeric' });
    }

    function hepsiniGoster() {
        if (!harita) {
            return;
        }
        kartKapat();
        if (tumNoktalar.length === 0) {
            harita.setView(VARSAYILAN_MERKEZ, 5);
        } else {
            harita.fitBounds(tumNoktalar, { padding: [70, 70], maxZoom: 14, animate: !azHareket });
        }
    }

    function kartKapat() {
        kart.hidden = true;
        kart.classList.remove('acik');
        aktifMarker?.getElement()?.classList.remove('secili');
        aktifMarker = null;
    }

    function fotograflariCiz(fotolar) {
        const kutu = document.getElementById('yerKartFotolar');
        kutu.innerHTML = '';

        if (fotolar.length === 0) {
            const bos = document.createElement('p');
            bos.className = 'yer-kart-foto-bos';
            bos.textContent = 'Bu anının fotoğrafı henüz yok 📷';
            kutu.appendChild(bos);
            return;
        }

        fotolar.forEach((foto, i) => {
            const btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'yer-kart-foto';
            btn.setAttribute('aria-label', foto.caption || `Fotoğraf ${i + 1}`);

            const img = document.createElement('img');
            img.src = foto.url;
            img.alt = foto.caption || '';
            img.loading = 'lazy';
            btn.appendChild(img);

            btn.addEventListener('click', () => window.Lightbox?.ac(fotolar, i));
            kutu.appendChild(btn);
        });
    }

    async function yerAc(yer, marker) {
        aktifMarker?.getElement()?.classList.remove('secili');
        aktifMarker = marker;
        marker.getElement()?.classList.add('secili');

        // Kart yüklenirken hızlıca temel bilgileri göster
        document.getElementById('yerKartEmoji').textContent = yer.emoji?.trim() || '💗';
        document.getElementById('yerKartAd').textContent = yer.name;
        document.getElementById('yerKartTarih').textContent = tarihYaz(yer.visitDate);
        document.getElementById('yerKartNot').textContent = '';
        document.getElementById('yerKartFotolar').innerHTML = '<p class="yer-kart-foto-bos">Yükleniyor… 💗</p>';

        kart.hidden = false;
        requestAnimationFrame(() => kart.classList.add('acik'));

        // İşaretçiyi kartın üstünde kalacak şekilde ortala
        const hedefZoom = Math.max(harita.getZoom(), 13);
        const kartYuksekligi = kart.offsetHeight || 0;
        const nokta = harita.project([yer.latitude, yer.longitude], hedefZoom).add([0, kartYuksekligi / 2]);
        harita.flyTo(harita.unproject(nokta, hedefZoom), hedefZoom, { animate: !azHareket, duration: 0.8 });

        const istekId = ++sonIstekId;
        try {
            const res = await fetch(`/api/places/${yer.id}`);
            if (!res.ok || istekId !== sonIstekId) {
                return;
            }
            const detay = await res.json();
            if (istekId !== sonIstekId) {
                return;
            }
            document.getElementById('yerKartNot').textContent = detay.note ?? '';
            fotograflariCiz(detay.photos ?? []);
        } catch {
            if (istekId === sonIstekId) {
                document.getElementById('yerKartFotolar').innerHTML = '<p class="yer-kart-foto-bos">Fotoğraflar yüklenemedi 😢</p>';
            }
        }
    }

    async function init() {
        const bosDurum = document.getElementById('haritaBosDurum');
        const sayac = document.getElementById('haritaSayac');

        harita = L.map('haritaKutusu', {
            zoomControl: false,
            worldCopyJump: true,
            minZoom: 3
        });
        L.control.zoom({ position: 'bottomright' }).addTo(harita);

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> katkıda bulunanlar',
            maxZoom: 19
        }).addTo(harita);

        harita.on('click', kartKapat);

        // Panel boyutu değişince (sekme değişimi, ekran döndürme) haritayı yeniden ölç
        new ResizeObserver(() => harita.invalidateSize()).observe(document.getElementById('haritaKutusu'));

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
            harita.setView(VARSAYILAN_MERKEZ, 5);
            bosDurum.hidden = false;
            sayac.textContent = '💗 Henüz anı yok';
            return;
        }

        sayac.textContent = `💗 ${yerler.length} anı`;

        // Tarih sırasına göre kesikli "yolculuk çizgisi"
        const yolculukNoktalari = yerler
            .filter((yer) => yer.visitDate)
            .sort((a, b) => a.visitDate.localeCompare(b.visitDate))
            .map((yer) => [yer.latitude, yer.longitude]);

        if (yolculukNoktalari.length > 1) {
            L.polyline(yolculukNoktalari, {
                color: '#8a2846',
                weight: 3,
                dashArray: '2 10',
                lineCap: 'round',
                opacity: 0.6,
                interactive: false
            }).addTo(harita);
        }

        yerler.forEach((yer) => {
            const marker = L.marker([yer.latitude, yer.longitude], {
                icon: yerIkonu(yer),
                title: yer.name,
                riseOnHover: true,
                keyboard: true
            }).addTo(harita);

            marker.on('click', () => yerAc(yer, marker));

            tumNoktalar.push([yer.latitude, yer.longitude]);
        });

        hepsiniGoster();
    }

    document.getElementById('yerKartKapat')?.addEventListener('click', kartKapat);
    document.getElementById('haritaHepsiniGoster')?.addEventListener('click', hepsiniGoster);

    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && !kart.hidden && !window.Lightbox?.acikMi()) {
            kartKapat();
        }
    });

    if (window.AnilarSayfasi) {
        window.AnilarSayfasi.panelLoaders.harita = init;
    }
})();
