(function () {
    'use strict';

    const azHareket = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const fotolar = JSON.parse(document.getElementById('kareVerisi')?.textContent || '[]');
    const HIZ = 38; // piksel / saniye

    // ---------- Akan galeri (kesintisiz döngü) ----------
    // Şeridin içeriği en az ekran genişliği kadar olana dek çoğaltılır, sonra bir kez daha eklenir.
    // CSS animasyonu şeridi -%50 kaydırır; ikinci yarı birinciyle aynı olduğu için dikiş görünmez.
    function akisiKur() {
        document.querySelectorAll('.akis-sira').forEach((sira) => {
            const serit = sira.querySelector('.akis-serit');
            if (!serit.dataset.orijinal) {
                serit.dataset.orijinal = serit.innerHTML;
            }
            serit.innerHTML = serit.dataset.orijinal;
            serit.style.animation = 'none';

            if (azHareket) {
                return;
            }

            const orijinaller = [...serit.children];
            const hedef = window.innerWidth + 200;
            let tur = 0;
            while (serit.scrollWidth < hedef && tur < 30) {
                orijinaller.forEach((k) => serit.appendChild(kopya(k)));
                tur++;
            }
            [...serit.children].forEach((k) => serit.appendChild(kopya(k)));

            const yarim = serit.scrollWidth / 2;
            serit.style.setProperty('--akis-sure', `${Math.max(20, yarim / HIZ)}s`);
            void serit.offsetWidth; // animasyonu yeniden başlat
            serit.style.animation = '';
        });
    }

    function kopya(kare) {
        const k = kare.cloneNode(true);
        k.setAttribute('aria-hidden', 'true');
        k.tabIndex = -1;
        return k;
    }

    // ---------- Tıklayınca büyüt ----------
    document.addEventListener('click', (e) => {
        const kare = e.target.closest('.kare');
        if (kare && window.Lightbox) {
            window.Lightbox.ac(fotolar, Number(kare.dataset.index) || 0);
        }
    });
    document.addEventListener('keydown', (e) => {
        const kare = e.target.closest?.('.kare');
        if (kare && (e.key === 'Enter' || e.key === ' ')) {
            e.preventDefault();
            window.Lightbox?.ac(fotolar, Number(kare.dataset.index) || 0);
        }
    });

    // Lightbox açıkken galeri dursun
    const lightbox = document.getElementById('lightboxOverlay');
    if (lightbox) {
        new MutationObserver(() => {
            document.querySelector('.akis')?.classList.toggle('durdu', !lightbox.hidden);
        }).observe(lightbox, { attributes: true, attributeFilter: ['hidden'] });
    }

    // ---------- Karşılamada arka plan fotoğrafları ----------
    const arkaFotolar = [...document.querySelectorAll('.kahraman-foto')];
    if (arkaFotolar.length > 1 && !azHareket) {
        let aktif = 0;
        setInterval(() => {
            if (document.hidden) {
                return;
            }
            arkaFotolar[aktif].classList.remove('aktif');
            aktif = (aktif + 1) % arkaFotolar.length;
            arkaFotolar[aktif].classList.add('aktif');
        }, 6500);
    }

    // ---------- Gün sayacı yukarı sayarak gelsin ----------
    const sayi = document.querySelector('.sayac-sayi');
    if (sayi && !azHareket) {
        const hedef = Number(sayi.dataset.hedef) || 0;
        const bicim = new Intl.NumberFormat('tr-TR');
        const sure = 1800;
        const bas = performance.now();
        const kare = (t) => {
            const oran = Math.min((t - bas) / sure, 1);
            const yumusak = 1 - Math.pow(1 - oran, 3);
            sayi.textContent = bicim.format(Math.round(hedef * yumusak));
            if (oran < 1) {
                requestAnimationFrame(kare);
            }
        };
        sayi.textContent = '0';
        requestAnimationFrame(kare);
    }

    // ---------- Başlat ----------
    akisiKur(); // kare boyutları CSS'te sabit, resimlerin yüklenmesini beklemeye gerek yok
    let boyutZamanlayici;
    let sonGenislik = window.innerWidth;
    window.addEventListener('resize', () => {
        if (window.innerWidth === sonGenislik) {
            return; // mobilde adres çubuğu yüksekliği değişince yeniden kurma
        }
        sonGenislik = window.innerWidth;
        clearTimeout(boyutZamanlayici);
        boyutZamanlayici = setTimeout(akisiKur, 250);
    });
})();
