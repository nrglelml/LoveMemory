(function () {
    const tabs = document.querySelectorAll('.memories-tab');
    const panels = document.querySelectorAll('.memories-panel');
    const loadedPanels = new Set();

    const panelLoaders = {
        harita: null,
        sayaclar: null,
        mektuplar: null,
        galeri: null
    };

    function calistirYukleyici(tabName) {
        if (!loadedPanels.has(tabName) && typeof panelLoaders[tabName] === 'function') {
            loadedPanels.add(tabName);
            panelLoaders[tabName]();
        }
    }

    function activate(tabName) {
        tabs.forEach((tab) => {
            const isActive = tab.dataset.tab === tabName;
            tab.classList.toggle('active', isActive);
            tab.setAttribute('aria-selected', isActive ? 'true' : 'false');
        });

        panels.forEach((panel) => {
            const isActive = panel.dataset.panel === tabName;
            panel.hidden = !isActive;
            panel.classList.toggle('active', isActive);
        });

        calistirYukleyici(tabName);
    }

    tabs.forEach((tab) => {
        tab.addEventListener('click', () => activate(tab.dataset.tab));
    });

    window.AnilarSayfasi = {
        panelLoaders,
        activate
    };

    const baslangicSekmesi = document.querySelector('.memories-tab.active');
    if (baslangicSekmesi) {
        document.addEventListener('DOMContentLoaded', () => calistirYukleyici(baslangicSekmesi.dataset.tab));
    }
})();

(function () {
    const toggle = document.getElementById('musicToggle');
    const playlist = document.getElementById('musicPlaylist');

    toggle.addEventListener('click', () => {
        playlist.hidden = !playlist.hidden;
    });
})();
