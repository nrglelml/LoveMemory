(function () {
    'use strict';

    const TURKIYE = [35.2, 39.0]; // [boylam, enlem]
    const SLAYT_SURESI = 4500;
    const azHareket = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const tema = window.AniHaritaTema;

    const el = (id) => document.getElementById(id);
    const sahne = el('haritaSahne');
    const karsilama = el('haritaKarsilama');
    const seritKutu = el('aniSeridi');
    const hikaye = el('hikaye');
    const yolculukBtn = el('haritaYolculuk');

    let harita = null;
    let yerler = [];
    let pinler = [];
    let seciliIndex = -1;
    let secimSayaci = 0;
    let popup = null;
    let aktifSlayt = null;
    let yolculukId = 0;
    const detayOnbellek = new Map();

    // ---------- Yardımcılar ----------

    function gecerliMi(yer) {
        const { latitude: lat, longitude: lng } = yer;
        return Number.isFinite(lat) && Number.isFinite(lng)
            && Math.abs(lat) <= 90 && Math.abs(lng) <= 180
            && !(lat === 0 && lng === 0);
    }

    function tarihNesnesi(iso) {
        if (!iso) {
            return null;
        }
        const [y, m, d] = iso.split('-').map(Number);
        return new Date(y, m - 1, d);
    }

    function tarihYaz(iso, secenek = { day: 'numeric', month: 'long', year: 'numeric' }) {
        const t = tarihNesnesi(iso);
        return t ? t.toLocaleDateString('tr-TR', secenek) : '';
    }

    function neKadarOnce(iso) {
        const t = tarihNesnesi(iso);
        if (!t) {
            return '';
        }
        const bugun = new Date();
        bugun.setHours(0, 0, 0, 0);
        const gun = Math.round((bugun - t) / 86400000);
        if (gun < 0) {
            return `${-gun} gün sonra`;
        }
        if (gun === 0) {
            return 'bugün';
        }
        if (gun < 31) {
            return `${gun} gün önce`;
        }
        const ay = Math.floor(gun / 30.44);
        if (ay < 12) {
            return `${ay} ay önce`;
        }
        const yil = Math.floor(ay / 12);
        const kalanAy = ay % 12;
        return kalanAy ? `${yil} yıl ${kalanAy} ay önce` : `${yil} yıl önce`;
    }

    function emojiOf(yer) {
        return yer.emoji?.trim() || '💗';
    }

    function bekle(ms) {
        return new Promise((r) => setTimeout(r, ms));
    }

    function olustur(etiket, sinif, metin) {
        const d = document.createElement(etiket);
        if (sinif) {
            d.className = sinif;
        }
        if (metin != null) {
            d.textContent = metin;
        }
        return d;
    }

    async function detayGetir(id) {
        if (detayOnbellek.has(id)) {
            return detayOnbellek.get(id);
        }
        const res = await fetch(`/api/places/${id}`);
        if (!res.ok) {
            throw new Error('Detay alınamadı');
        }
        const detay = await res.json();
        detay.photos = detay.photos ?? [];
        detayOnbellek.set(id, detay);
        return detay;
    }

    // ---------- İğneler ----------

    function pinOlustur(yer, index) {
        const kok = olustur('button', 'yer-pin');
        kok.type = 'button';
        kok.setAttribute('aria-label', `${yer.name} anısını aç`);

        const ic = olustur('span', 'yer-pin-ic');
        ic.style.setProperty('--gecikme', `${Math.min(index * 90, 900)}ms`);

        ic.appendChild(olustur('span', 'yer-pin-halka'));

        const baloncuk = olustur('span', 'yer-pin-baloncuk');
        if (yer.coverUrl) {
            const img = olustur('img');
            img.src = yer.coverUrl;
            img.alt = '';
            img.decoding = 'async';
            baloncuk.appendChild(img);
            ic.appendChild(baloncuk);
            ic.appendChild(olustur('span', 'yer-pin-rozet', emojiOf(yer)));
        } else {
            baloncuk.classList.add('sadece-emoji');
            baloncuk.textContent = emojiOf(yer);
            ic.appendChild(baloncuk);
        }

        if (yer.photoCount > 1) {
            ic.appendChild(olustur('span', 'yer-pin-sayi', String(yer.photoCount)));
        }

        ic.appendChild(olustur('span', 'yer-pin-etiket', yer.name));
        kok.appendChild(ic);

        kok.addEventListener('click', (e) => {
            e.stopPropagation();
            yolculuguDurdur();
            sec(index);
        });

        return kok;
    }

    // ---------- Anı şeridi ----------

    function seritOlustur() {
        seritKutu.innerHTML = '';
        yerler.forEach((yer, i) => {
            const kart = olustur('button', 'serit-kart');
            kart.type = 'button';
            kart.setAttribute('role', 'listitem');

            const gorsel = olustur('span', 'serit-gorsel');
            if (yer.coverUrl) {
                const img = olustur('img');
                img.src = yer.coverUrl;
                img.alt = '';
                img.loading = 'lazy';
                gorsel.appendChild(img);
            } else {
                gorsel.textContent = emojiOf(yer);
            }

            const yazi = olustur('span', 'serit-yazi');
            yazi.appendChild(olustur('strong', null, yer.name));
            yazi.appendChild(olustur('small', null, yer.visitDate ? tarihYaz(yer.visitDate, { month: 'long', year: 'numeric' }) : emojiOf(yer)));

            kart.appendChild(gorsel);
            kart.appendChild(yazi);
            kart.addEventListener('click', () => {
                yolculuguDurdur();
                sec(i);
            });
            seritKutu.appendChild(kart);
        });
    }

    function seritGuncelle() {
        [...seritKutu.children].forEach((kart, i) => {
            const aktif = i === seciliIndex;
            kart.classList.toggle('aktif', aktif);
            if (aktif) {
                kart.scrollIntoView({ behavior: azHareket ? 'auto' : 'smooth', inline: 'center', block: 'nearest' });
            }
        });
    }

    // ---------- Harita üzerindeki slayt gösterisi ----------

    function slaytOlustur(yer, detay) {
        const fotolar = detay.photos;
        const kok = olustur('div', 'slayt');
        let index = 0;
        let gecen = 0;
        let sonZaman = null;
        let duraklatildi = azHareket;
        let rafId = null;
        let baslat = () => {};

        const kapat = olustur('button', 'slayt-kapat');
        kapat.type = 'button';
        kapat.setAttribute('aria-label', 'Kapat');
        kapat.innerHTML = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M6 6l12 12M18 6 6 18"/></svg>';
        kapat.addEventListener('click', (e) => {
            e.stopPropagation();
            secimiKapat();
        });
        kok.appendChild(kapat);

        const sahneEl = olustur('div', 'slayt-sahne');
        kok.appendChild(sahneEl);

        let cubuklar = [];
        let resimler = [];

        if (fotolar.length > 0) {
            const cubukKutu = olustur('div', 'slayt-cubuklar');
            fotolar.forEach(() => {
                const c = olustur('span', 'slayt-cubuk');
                c.appendChild(olustur('span', 'slayt-cubuk-dolgu'));
                cubukKutu.appendChild(c);
                cubuklar.push(c);
            });
            if (fotolar.length > 1) {
                sahneEl.appendChild(cubukKutu);
            }

            fotolar.forEach((foto, i) => {
                const img = olustur('img', 'slayt-resim');
                img.src = foto.url;
                img.alt = foto.caption || yer.name;
                img.decoding = 'async';
                if (i > 1) {
                    img.loading = 'lazy';
                }
                sahneEl.appendChild(img);
                resimler.push(img);
            });

            const altyazi = olustur('p', 'slayt-altyazi');
            sahneEl.appendChild(altyazi);

            if (fotolar.length > 1) {
                const sol = olustur('button', 'slayt-dokun sol');
                sol.type = 'button';
                sol.setAttribute('aria-label', 'Önceki fotoğraf');
                sol.addEventListener('click', (e) => {
                    e.stopPropagation();
                    git(index - 1);
                });
                const sag = olustur('button', 'slayt-dokun sag');
                sag.type = 'button';
                sag.setAttribute('aria-label', 'Sonraki fotoğraf');
                sag.addEventListener('click', (e) => {
                    e.stopPropagation();
                    git(index + 1);
                });
                sahneEl.appendChild(sol);
                sahneEl.appendChild(sag);
            }

            const buyut = olustur('button', 'slayt-buyut');
            buyut.type = 'button';
            buyut.setAttribute('aria-label', 'Fotoğrafı büyüt');
            buyut.innerHTML = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M14 4h6v6M10 20H4v-6M20 4l-7 7M4 20l7-7"/></svg>';
            buyut.addEventListener('click', (e) => {
                e.stopPropagation();
                window.Lightbox?.ac(fotolar, index);
            });
            sahneEl.appendChild(buyut);

            function git(yeni) {
                index = (yeni + fotolar.length) % fotolar.length;
                gecen = 0;
                resimler.forEach((r, i) => r.classList.toggle('aktif', i === index));
                cubuklar.forEach((c, i) => {
                    c.classList.toggle('dolu', i < index);
                    c.firstChild.style.transform = i < index ? 'scaleX(1)' : 'scaleX(0)';
                });
                altyazi.textContent = fotolar[index].caption || '';
                altyazi.hidden = !fotolar[index].caption;
            }

            function kare(zaman) {
                if (!kok.isConnected) {
                    return;
                }
                if (sonZaman != null && !duraklatildi && !document.hidden && !window.Lightbox?.acikMi()) {
                    gecen += zaman - sonZaman;
                    const oran = Math.min(gecen / SLAYT_SURESI, 1);
                    if (cubuklar[index]) {
                        cubuklar[index].firstChild.style.transform = `scaleX(${oran})`;
                    }
                    if (oran >= 1 && fotolar.length > 1) {
                        git(index + 1);
                    }
                }
                sonZaman = zaman;
                rafId = requestAnimationFrame(kare);
            }

            git(0);
            if (fotolar.length > 1) {
                baslat = () => {
                    sonZaman = null;
                    rafId = requestAnimationFrame(kare);
                };
                kok.addEventListener('pointerenter', (e) => {
                    if (e.pointerType === 'mouse') {
                        duraklatildi = true;
                    }
                });
                kok.addEventListener('pointerleave', (e) => {
                    if (e.pointerType === 'mouse') {
                        duraklatildi = azHareket;
                    }
                });
            }
        } else {
            sahneEl.classList.add('bos');
            const bos = olustur('div', 'slayt-bos');
            bos.appendChild(olustur('span', 'slayt-bos-emoji', emojiOf(yer)));
            bos.appendChild(olustur('span', 'slayt-bos-yazi', 'Bu anının fotoğrafı henüz yok'));
            sahneEl.appendChild(bos);
        }

        const alt = olustur('div', 'slayt-alt');
        const baslik = olustur('div', 'slayt-baslik');
        baslik.appendChild(olustur('span', 'slayt-emoji', emojiOf(yer)));
        const baslikYazi = olustur('div');
        baslikYazi.appendChild(olustur('h3', null, yer.name));
        if (yer.visitDate) {
            baslikYazi.appendChild(olustur('p', 'slayt-tarih', tarihYaz(yer.visitDate)));
        }
        baslik.appendChild(baslikYazi);
        alt.appendChild(baslik);

        const oku = olustur('button', 'slayt-oku');
        oku.type = 'button';
        oku.innerHTML = '<span>Hikâyemizi oku</span><svg viewBox="0 0 24 24" aria-hidden="true"><path d="m6 9 6 6 6-6"/></svg>';
        oku.addEventListener('click', (e) => {
            e.stopPropagation();
            hikayeyeKaydir();
        });
        alt.appendChild(oku);
        kok.appendChild(alt);

        // Popup üzerindeki tıklamalar haritaya geçmesin (haritaya tıklamak seçimi kapatıyor)
        ['click', 'dblclick', 'wheel', 'touchstart', 'mousedown'].forEach((olay) => {
            kok.addEventListener(olay, (e) => e.stopPropagation(), { passive: true });
        });

        return {
            el: kok,
            baslat: () => baslat(),
            durdur() {
                if (rafId) {
                    cancelAnimationFrame(rafId);
                }
            }
        };
    }

    function popupKapat() {
        aktifSlayt?.durdur();
        aktifSlayt = null;
        popup?.remove();
        popup = null;
    }

    function popupAc(yer, slayt) {
        popupKapat();
        aktifSlayt = slayt;
        popup = new maplibregl.Popup({
            anchor: 'bottom',
            offset: [0, -92],
            closeButton: false,
            closeOnClick: false,
            closeOnMove: false,
            maxWidth: 'none',
            className: 'ani-popup',
            focusAfterOpen: false
        })
            .setLngLat([yer.longitude, yer.latitude])
            .setDOMContent(aktifSlayt.el)
            .addTo(harita);
        aktifSlayt.baslat();

        // Güvenlik ağı: slaytın üstü menünün altında kaldıysa haritayı biraz aşağı kaydır
        requestAnimationFrame(() => {
            const ust = popup?.getElement()?.getBoundingClientRect().top;
            const sinir = menuAlti() + 12;
            if (ust != null && ust < sinir) {
                harita.panBy([0, -(sinir - ust)], { duration: azHareket ? 0 : 500 });
            }
        });
    }

    function menuAlti() {
        return document.querySelector('.ust-menu')?.getBoundingClientRect().bottom ?? 0;
    }

    // Slaytı görünmez şekilde sayfaya koyup gerçek yüksekliğini ölç
    function slaytYuksekligi(slayt) {
        const olcum = document.createElement('div');
        olcum.style.cssText = 'position:absolute;left:-9999px;top:0;visibility:hidden;pointer-events:none;';
        olcum.appendChild(slayt.el);
        document.body.appendChild(olcum);
        const h = slayt.el.offsetHeight;
        olcum.remove();
        return h;
    }

    // ---------- Haritanın altındaki hikâye ----------

    const belirGozlemci = 'IntersectionObserver' in window
        ? new IntersectionObserver((girdiler) => {
            girdiler.forEach((g) => {
                if (g.isIntersecting) {
                    g.target.classList.add('gorundu');
                    belirGozlemci.unobserve(g.target);
                }
            });
        }, { threshold: 0.12 })
        : null;

    function belirt(kapsam) {
        kapsam.querySelectorAll('.belir').forEach((d) => {
            d.classList.remove('gorundu');
            if (belirGozlemci && !azHareket) {
                belirGozlemci.observe(d);
            } else {
                d.classList.add('gorundu');
            }
        });
    }

    function hikayeDoldur(yer, detay) {
        const sira = yerler.indexOf(yer);
        el('hikayeSira').textContent = `Anı ${sira + 1} / ${yerler.length}` + (yer.visitDate ? ` · ${neKadarOnce(yer.visitDate)}` : '');
        el('hikayeEmoji').textContent = emojiOf(yer);
        el('hikayeBaslik').textContent = yer.name;
        el('hikayeTarih').textContent = yer.visitDate ? tarihYaz(yer.visitDate, { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' }) : '';
        el('hikayeTarih').hidden = !yer.visitDate;

        const notKutu = el('hikayeNot');
        notKutu.innerHTML = '';
        const not = (detay.note ?? '').trim();
        if (not) {
            not.split(/\n\s*\n/).forEach((paragraf, i) => {
                const p = olustur('p', 'belir', paragraf);
                p.style.setProperty('--gecikme', `${i * 120}ms`);
                notKutu.appendChild(p);
            });
        } else {
            notKutu.appendChild(olustur('p', 'hikaye-not-bos belir', 'Bu anının notu henüz yazılmadı… ama kalbimizde yeri hep ayrı 💗'));
        }

        const polaroidKutu = el('hikayePolaroidler');
        polaroidKutu.innerHTML = '';
        const egimler = [-3, 2.2, -1.4, 3, -2.4, 1.6];
        detay.photos.forEach((foto, i) => {
            const fig = olustur('figure', 'polaroid belir');
            fig.style.setProperty('--egim', `${egimler[i % egimler.length]}deg`);
            fig.style.setProperty('--gecikme', `${(i % 3) * 110}ms`);
            fig.tabIndex = 0;
            fig.setAttribute('role', 'button');
            fig.setAttribute('aria-label', foto.caption || `Fotoğraf ${i + 1}`);

            const img = olustur('img');
            img.src = foto.url;
            img.alt = foto.caption || '';
            img.loading = 'lazy';
            fig.appendChild(img);
            if (foto.caption) {
                fig.appendChild(olustur('figcaption', null, foto.caption));
            }

            const ac = () => window.Lightbox?.ac(detay.photos, i);
            fig.addEventListener('click', ac);
            fig.addEventListener('keydown', (e) => {
                if (e.key === 'Enter' || e.key === ' ') {
                    e.preventDefault();
                    ac();
                }
            });
            polaroidKutu.appendChild(fig);
        });
        polaroidKutu.hidden = detay.photos.length === 0;

        const onceki = yerler[sira - 1];
        const sonraki = yerler[sira + 1];
        el('hikayeOnceki').hidden = !onceki;
        el('hikayeSonraki').hidden = !sonraki;
        el('hikayeOncekiAd').textContent = onceki ? `${emojiOf(onceki)} ${onceki.name}` : '';
        el('hikayeSonrakiAd').textContent = sonraki ? `${emojiOf(sonraki)} ${sonraki.name}` : '';

        hikaye.hidden = false;
        belirt(hikaye);
    }

    function hikayeyeKaydir() {
        if (hikaye.hidden) {
            return;
        }
        hikaye.scrollIntoView({ behavior: azHareket ? 'auto' : 'smooth', block: 'start' });
    }

    // ---------- Seçim ----------

    function ucusDolgusu(slaytH) {
        const h = sahne.clientHeight;
        const mobil = sahne.clientWidth < 600;
        const ust = slaytH + 92 + menuAlti() + 16;
        let alt = mobil ? 150 : 170;
        if (ust + alt > h - 20) {
            alt = Math.max(30, h - ust - 20);
        }
        return { top: Math.min(ust, h - alt - 20), bottom: alt, left: 30, right: 30 };
    }

    async function sec(index) {
        const yer = yerler[index];
        if (!yer) {
            return;
        }
        const benimSecimim = ++secimSayaci;
        seciliIndex = index;

        pinler.forEach((p, i) => p.getElement().classList.toggle('secili', i === index));
        seritGuncelle();
        karsilama.classList.add('gizli');
        sahne.classList.add('secim-var');
        popupKapat();

        let detay;
        try {
            detay = await detayGetir(yer.id);
        } catch {
            detay = { note: '', photos: [] };
        }
        if (benimSecimim !== secimSayaci) {
            return;
        }

        const slayt = slaytOlustur(yer, detay);
        const slaytH = slaytYuksekligi(slayt);

        harita.flyTo({
            center: [yer.longitude, yer.latitude],
            zoom: Math.max(15.3, Math.min(harita.getZoom(), 16.5)),
            pitch: 52,
            bearing: -14,
            padding: ucusDolgusu(slaytH),
            duration: azHareket ? 0 : 2600,
            curve: 1.5,
            essential: true
        });

        hikayeDoldur(yer, detay);

        // Uçuş bitince fotoğraflar haritanın üzerinde belirsin
        const ac = () => {
            if (benimSecimim === secimSayaci) {
                popupAc(yer, slayt);
            }
        };
        if (harita.isMoving()) {
            harita.once('moveend', ac);
        } else {
            ac();
        }
    }

    function secimiKapat() {
        secimSayaci++;
        seciliIndex = -1;
        popupKapat();
        pinler.forEach((p) => p.getElement().classList.remove('secili'));
        seritGuncelle();
        karsilama.classList.remove('gizli');
        sahne.classList.remove('secim-var');
        hikaye.hidden = true;
    }

    function hepsiniGoster({ sure = 1800 } = {}) {
        if (!harita) {
            return;
        }
        secimiKapat();
        const noktalar = yerler.map((y) => [y.longitude, y.latitude]);
        if (noktalar.length === 0) {
            harita.easeTo({ center: TURKIYE, zoom: 4.6, pitch: 0, bearing: 0, duration: azHareket ? 0 : sure });
            return;
        }
        const sinir = noktalar.reduce((b, n) => b.extend(n), new maplibregl.LngLatBounds(noktalar[0], noktalar[0]));
        const mobil = sahne.clientWidth < 600;
        harita.fitBounds(sinir, {
            padding: { top: mobil ? 190 : 210, bottom: mobil ? 170 : 190, left: 60, right: 60 },
            maxZoom: 12.5,
            pitch: 0,
            bearing: 0,
            duration: azHareket ? 0 : sure
        });
    }

    // ---------- Yolculuğu oynat ----------

    function yolculuguDurdur() {
        yolculukId++;
        yolculukBtn.classList.remove('oynuyor');
        yolculukBtn.setAttribute('aria-label', 'Yolculuğumuzu oynat');
    }

    async function yolculuguOynat() {
        if (yolculukBtn.classList.contains('oynuyor')) {
            yolculuguDurdur();
            return;
        }
        if (yerler.length === 0) {
            return;
        }
        const benimYolculugum = ++yolculukId;
        yolculukBtn.classList.add('oynuyor');
        yolculukBtn.setAttribute('aria-label', 'Yolculuğu durdur');

        for (let i = 0; i < yerler.length; i++) {
            if (benimYolculugum !== yolculukId) {
                return;
            }
            sec(i);
            const fotoSayisi = Math.max(1, yerler[i].photoCount || 1);
            await bekle((azHareket ? 0 : 2600) + Math.min(fotoSayisi, 4) * SLAYT_SURESI);
        }
        if (benimYolculugum === yolculukId) {
            yolculuguDurdur();
            hepsiniGoster({ sure: 2400 });
        }
    }

    // ---------- Yolculuk çizgisi ----------

    function yolculukCizgisiEkle() {
        const noktalar = yerler.filter((y) => y.visitDate).map((y) => [y.longitude, y.latitude]);
        if (noktalar.length < 2) {
            return;
        }
        harita.addSource('yolculuk', {
            type: 'geojson',
            data: { type: 'Feature', geometry: { type: 'LineString', coordinates: noktalar } }
        });
        harita.addLayer({
            id: 'yolculuk-parilti',
            type: 'line',
            source: 'yolculuk',
            layout: { 'line-cap': 'round', 'line-join': 'round' },
            paint: { 'line-color': '#e7708f', 'line-width': 9, 'line-blur': 7, 'line-opacity': 0.35 }
        });
        harita.addLayer({
            id: 'yolculuk-cizgi',
            type: 'line',
            source: 'yolculuk',
            layout: { 'line-cap': 'round', 'line-join': 'round' },
            paint: { 'line-color': '#8a2846', 'line-width': 2.6, 'line-opacity': 0.75, 'line-dasharray': [0.2, 2.2] }
        });
    }

    // ---------- Başlatma ----------

    async function yerleriGetir() {
        try {
            const res = await fetch('/api/places');
            if (!res.ok) {
                return [];
            }
            const liste = await res.json();
            const gecerli = liste.filter(gecerliMi);
            // Tarihliler kronolojik, tarihsizler sonda
            return gecerli.sort((a, b) => {
                if (a.visitDate && b.visitDate) {
                    return a.visitDate.localeCompare(b.visitDate);
                }
                return a.visitDate ? -1 : b.visitDate ? 1 : 0;
            });
        } catch {
            return [];
        }
    }

    function ozetYaz() {
        const ozet = el('haritaOzet');
        if (yerler.length === 0) {
            ozet.textContent = 'İlk anımızı bekliyoruz';
            return;
        }
        const foto = yerler.reduce((t, y) => t + (y.photoCount || 0), 0);
        ozet.textContent = `${yerler.length} yer` + (foto ? `, ${foto} fotoğraf` : '');
    }

    async function init() {
        if (!window.maplibregl || !tema) {
            el('haritaYukleniyor').innerHTML = '<span>Harita yüklenemedi 😢 İnternet bağlantını kontrol edip sayfayı yenile.</span>';
            return;
        }

        harita = new maplibregl.Map({
            container: 'haritaKutusu',
            style: tema.STIL_URL,
            center: TURKIYE,
            zoom: 1.8,
            minZoom: 1.5,
            maxPitch: 65,
            attributionControl: false,
            fadeDuration: azHareket ? 0 : 300
        });
        harita.addControl(new maplibregl.NavigationControl({ visualizePitch: true }), 'bottom-right');
        harita.addControl(new maplibregl.AttributionControl({ compact: true }), 'top-left');

        const zamanAsimi = setTimeout(() => {
            el('haritaYukleniyor').innerHTML = '<span>Harita yavaş yükleniyor… bağlantını kontrol eder misin? 💭</span>';
        }, 12000);

        const [liste] = await Promise.all([
            yerleriGetir(),
            new Promise((r) => (harita.loaded() ? r() : harita.once('load', r)))
        ]);
        clearTimeout(zamanAsimi);

        tema.uygula(harita);
        sahne.classList.add('hazir');
        sahne.querySelector('.maplibregl-ctrl-attrib')?.classList.remove('maplibregl-compact-show');

        yerler = liste;
        ozetYaz();

        if (yerler.length === 0) {
            el('haritaBosDurum').hidden = false;
            harita.easeTo({ center: TURKIYE, zoom: 4.6, duration: azHareket ? 0 : 2200 });
            return;
        }

        yolculukCizgisiEkle();

        pinler = yerler.map((yer, i) =>
            new maplibregl.Marker({ element: pinOlustur(yer, i), anchor: 'bottom' })
                .setLngLat([yer.longitude, yer.latitude])
                .addTo(harita)
        );

        seritOlustur();
        sahne.classList.add('seritli');

        // Uzaklaştırınca iğneler küçülsün, etiketler gizlensin (üst üste binmesinler)
        const olcekGuncelle = () => {
            const z = harita.getZoom();
            sahne.style.setProperty('--pin-olcek', z < 4.5 ? 0.62 : z < 7 ? 0.78 : 1);
            sahne.classList.toggle('uzak', z < 5.5);
        };
        harita.on('zoom', olcekGuncelle);
        olcekGuncelle();

        // Açılışta dünyadan anılarımıza doğru süzülerek in
        hepsiniGoster({ sure: 3200 });

        harita.on('click', () => {
            if (seciliIndex >= 0) {
                yolculuguDurdur();
                secimiKapat();
            }
        });
        harita.on('dragstart', () => {
            if (yolculukBtn.classList.contains('oynuyor')) {
                yolculuguDurdur();
            }
        });
    }

    // ---------- Olaylar ----------

    el('haritaHepsiniGoster').addEventListener('click', () => {
        yolculuguDurdur();
        hepsiniGoster();
    });
    yolculukBtn.addEventListener('click', yolculuguOynat);
    el('hikayeHaritayaDon').addEventListener('click', () => {
        window.scrollTo({ top: 0, behavior: azHareket ? 'auto' : 'smooth' });
    });
    el('hikayeOnceki').addEventListener('click', () => {
        window.scrollTo({ top: 0, behavior: azHareket ? 'auto' : 'smooth' });
        sec(seciliIndex - 1);
    });
    el('hikayeSonraki').addEventListener('click', () => {
        window.scrollTo({ top: 0, behavior: azHareket ? 'auto' : 'smooth' });
        sec(seciliIndex + 1);
    });

    document.addEventListener('keydown', (e) => {
        if (!harita || window.Lightbox?.acikMi() || document.getElementById('anilarApp').dataset.aktifSekme !== 'harita') {
            return;
        }
        if (e.target.closest('input, textarea')) {
            return;
        }
        if (e.key === 'Escape' && seciliIndex >= 0) {
            yolculuguDurdur();
            secimiKapat();
        } else if (e.key === 'ArrowRight' && seciliIndex >= 0 && seciliIndex < yerler.length - 1) {
            yolculuguDurdur();
            sec(seciliIndex + 1);
        } else if (e.key === 'ArrowLeft' && seciliIndex > 0) {
            yolculuguDurdur();
            sec(seciliIndex - 1);
        }
    });

    document.addEventListener('anilar:sekme', (e) => {
        if (e.detail === 'harita') {
            harita?.resize();
        } else {
            yolculuguDurdur();
        }
    });

    if (window.AnilarSayfasi) {
        window.AnilarSayfasi.panelLoaders.harita = init;
    }
})();
