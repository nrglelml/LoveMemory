(function () {
    const STORAGE_KEY = 'aniHaritasiMuzikDurumu';

    const audio = new Audio();
    let playlist = [];
    let currentIndex = 0;

    const baslikAlani = document.getElementById('musicTitle');
    const playPauseBtn = document.getElementById('musicPlayPause');
    const prevBtn = document.getElementById('musicPrev');
    const nextBtn = document.getElementById('musicNext');
    const progressBar = document.getElementById('musicProgressBar');
    const progressTrack = document.querySelector('.music-player-progress');
    const playlistKutu = document.getElementById('musicPlaylist');

    function durumKaydet() {
        if (playlist.length === 0) {
            return;
        }
        sessionStorage.setItem(STORAGE_KEY, JSON.stringify({
            songId: playlist[currentIndex].id,
            currentTime: audio.currentTime
        }));
    }

    function durumYukle() {
        try {
            return JSON.parse(sessionStorage.getItem(STORAGE_KEY) || 'null');
        } catch {
            return null;
        }
    }

    function sarkiyiYukle(index, { calistir = false, baslangicSaniye = 0 } = {}) {
        if (playlist.length === 0) {
            return;
        }
        currentIndex = (index + playlist.length) % playlist.length;
        const sarki = playlist[currentIndex];

        audio.src = sarki.url;
        audio.currentTime = baslangicSaniye || 0;
        baslikAlani.textContent = `${sarki.title} — ${sarki.artist}`;

        playlistKutu.querySelectorAll('.playlist-item').forEach((el, i) => {
            el.classList.toggle('active', i === currentIndex);
        });

        if (calistir) {
            audio.play().catch(() => {
                // Tarayıcı otomatik çalmayı engelledi, kullanıcı etkileşimi bekleniyor
            });
        }
    }

    function oynatDuraklat() {
        if (playlist.length === 0) {
            return;
        }
        if (audio.paused) {
            audio.play().catch(() => {});
        } else {
            audio.pause();
        }
    }

    function sonraki() {
        sarkiyiYukle(currentIndex + 1, { calistir: !audio.paused });
    }

    function onceki() {
        sarkiyiYukle(currentIndex - 1, { calistir: !audio.paused });
    }

    const oynatici = document.getElementById('musicPlayer');

    audio.addEventListener('play', () => {
        oynatici.classList.add('caliyor');
    });

    audio.addEventListener('pause', () => {
        oynatici.classList.remove('caliyor');
        durumKaydet();
    });

    audio.addEventListener('timeupdate', () => {
        if (audio.duration) {
            progressBar.style.width = `${(audio.currentTime / audio.duration) * 100}%`;
        }
    });

    audio.addEventListener('ended', sonraki);

    window.addEventListener('beforeunload', durumKaydet);
    setInterval(durumKaydet, 5000);

    progressTrack?.addEventListener('click', (e) => {
        if (!audio.duration) {
            return;
        }
        const rect = progressTrack.getBoundingClientRect();
        const oran = (e.clientX - rect.left) / rect.width;
        audio.currentTime = oran * audio.duration;
    });

    playPauseBtn?.addEventListener('click', oynatDuraklat);
    nextBtn?.addEventListener('click', sonraki);
    prevBtn?.addEventListener('click', onceki);

    async function init() {
        try {
            const res = await fetch('/api/songs');
            if (!res.ok) {
                throw new Error('Şarkılar alınamadı');
            }
            playlist = await res.json();
        } catch {
            playlist = [];
        }

        if (playlist.length === 0) {
            baslikAlani.textContent = 'Henüz şarkı yok';
            playlistKutu.innerHTML = '<p class="memories-placeholder">Çalma listesi yakında…</p>';
            return;
        }

        playPauseBtn.disabled = false;
        prevBtn.disabled = false;
        nextBtn.disabled = false;

        playlistKutu.innerHTML = '';
        playlist.forEach((sarki, i) => {
            const item = document.createElement('button');
            item.type = 'button';
            item.className = 'playlist-item';
            item.textContent = `${sarki.title} — ${sarki.artist}`;
            item.addEventListener('click', () => sarkiyiYukle(i, { calistir: true }));
            playlistKutu.appendChild(item);
        });

        const kayitliDurum = durumYukle();
        let baslangicIndex = 0;
        let baslangicSaniye = 0;

        if (kayitliDurum) {
            const bulunanIndex = playlist.findIndex((s) => s.id === kayitliDurum.songId);
            if (bulunanIndex >= 0) {
                baslangicIndex = bulunanIndex;
                baslangicSaniye = kayitliDurum.currentTime || 0;
            }
        }

        sarkiyiYukle(baslangicIndex, { calistir: true, baslangicSaniye });
    }

    init();
})();
