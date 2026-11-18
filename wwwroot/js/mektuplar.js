(function () {
    function kalanGun(openDateIso) {
        const hedef = new Date(openDateIso);
        const simdi = new Date();
        return Math.ceil((hedef - simdi) / (1000 * 60 * 60 * 24));
    }

    async function mektupAc(id, kartElement) {
        kartElement.classList.add('aciliyor');

        try {
            const res = await fetch(`/api/letters/${id}`);
            if (!res.ok) {
                kartElement.classList.remove('aciliyor');
                return;
            }
            const mektup = await res.json();

            document.getElementById('mektupModalBaslik').textContent = mektup.title;
            document.getElementById('mektupModalTarih').textContent = new Date(mektup.openDate).toLocaleDateString('tr-TR');
            document.getElementById('mektupModalIcerik').textContent = mektup.content;

            setTimeout(() => {
                document.getElementById('mektupModalOverlay').hidden = false;
                kartElement.classList.remove('aciliyor');
            }, 350);
        } catch {
            kartElement.classList.remove('aciliyor');
        }
    }

    async function init() {
        const kutu = document.getElementById('mektuplarKutusu');
        const bosDurum = document.getElementById('mektuplarBosDurum');

        try {
            const res = await fetch('/api/letters');
            if (!res.ok) {
                throw new Error('Mektuplar alınamadı');
            }
            const mektuplar = await res.json();

            if (mektuplar.length === 0) {
                bosDurum.hidden = false;
                return;
            }

            kutu.innerHTML = '';
            mektuplar.forEach((mektup) => {
                const kart = document.createElement('div');
                kart.className = 'zarf-karti' + (mektup.isLocked ? ' kilitli' : '');

                const ikon = document.createElement('span');
                ikon.className = 'zarf-ikon';
                ikon.textContent = mektup.isLocked ? '🔒' : '💌';

                const baslik = document.createElement('p');
                baslik.className = 'zarf-baslik';
                baslik.textContent = mektup.title;

                const durum = document.createElement('p');
                durum.className = 'zarf-durum';
                durum.textContent = mektup.isLocked
                    ? `${kalanGun(mektup.openDate)} gün sonra açılacak`
                    : new Date(mektup.openDate).toLocaleDateString('tr-TR');

                kart.append(ikon, baslik, durum);

                if (!mektup.isLocked) {
                    kart.addEventListener('click', () => mektupAc(mektup.id, kart));
                }

                kutu.appendChild(kart);
            });
        } catch {
            bosDurum.textContent = 'Mektuplar yüklenirken bir sorun oluştu.';
            bosDurum.hidden = false;
        }
    }

    document.getElementById('mektupModalClose')?.addEventListener('click', () => {
        document.getElementById('mektupModalOverlay').hidden = true;
    });

    document.getElementById('mektupModalOverlay')?.addEventListener('click', (e) => {
        if (e.target.id === 'mektupModalOverlay') {
            e.currentTarget.hidden = true;
        }
    });

    if (window.AnilarSayfasi) {
        window.AnilarSayfasi.panelLoaders.mektuplar = init;
    }
})();
