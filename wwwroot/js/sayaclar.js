(function () {
    function gunHesapla(baslangicIso) {
        const bugun = new Date();
        bugun.setHours(0, 0, 0, 0);
        const baslangic = new Date(baslangicIso);
        baslangic.setHours(0, 0, 0, 0);
        return Math.floor((bugun - baslangic) / (1000 * 60 * 60 * 24));
    }

    function geriSayimMetni(hedefIso) {
        const hedef = new Date(hedefIso);
        let kalan = hedef - new Date();

        if (kalan <= 0) {
            return null;
        }

        const gun = Math.floor(kalan / (1000 * 60 * 60 * 24));
        kalan -= gun * 1000 * 60 * 60 * 24;
        const saat = Math.floor(kalan / (1000 * 60 * 60));
        kalan -= saat * 1000 * 60 * 60;
        const dakika = Math.floor(kalan / (1000 * 60));
        kalan -= dakika * 1000 * 60;
        const saniye = Math.floor(kalan / 1000);

        return `${gun}g ${saat}s ${dakika}d ${saniye}sn`;
    }

    function kartlariGuncelle() {
        document.querySelectorAll('.sayac-karti[data-hedef]').forEach((kart) => {
            const sayacAlani = kart.querySelector('.sayac-geri-sayim');
            const metin = geriSayimMetni(kart.dataset.hedef);
            sayacAlani.textContent = metin ?? 'Bu gün geldi! 🎉';
        });
    }

    async function init() {
        const kutu = document.getElementById('sayaclarKutusu');
        const bosDurum = document.getElementById('sayaclarBosDurum');
        const birlikteKutu = document.getElementById('birlikteGunSayaci');

        try {
            const res = await fetch('/api/special-dates');
            if (!res.ok) {
                throw new Error('Özel günler alınamadı');
            }
            const veri = await res.json();

            if (veri.relationshipStartDate) {
                birlikteKutu.textContent = `Birlikte geçirdiğimiz gün: ${gunHesapla(veri.relationshipStartDate)} 💑`;
                birlikteKutu.hidden = false;
            }

            if (!veri.specialDates || veri.specialDates.length === 0) {
                bosDurum.hidden = false;
                return;
            }

            kutu.innerHTML = '';
            veri.specialDates.forEach((ozelGun) => {
                const kart = document.createElement('div');
                kart.className = 'sayac-karti';
                kart.dataset.hedef = ozelGun.nextOccurrence;

                const baslik = document.createElement('h3');
                baslik.textContent = `${ozelGun.emoji ?? ''} ${ozelGun.name}`.trim();

                const tarih = document.createElement('p');
                tarih.className = 'sayac-tarih';
                tarih.textContent = new Date(ozelGun.nextOccurrence).toLocaleDateString('tr-TR');

                const geriSayim = document.createElement('p');
                geriSayim.className = 'sayac-geri-sayim';

                kart.append(baslik, tarih, geriSayim);
                kutu.appendChild(kart);
            });

            kartlariGuncelle();
            setInterval(kartlariGuncelle, 1000);
        } catch {
            bosDurum.textContent = 'Özel günler yüklenirken bir sorun oluştu.';
            bosDurum.hidden = false;
        }
    }

    if (window.AnilarSayfasi) {
        window.AnilarSayfasi.panelLoaders.sayaclar = init;
    }
})();
