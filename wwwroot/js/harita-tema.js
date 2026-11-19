// Ortak harita teması: MapLibre GL + OpenFreeMap (OpenStreetMap verisi, API anahtarı gerektirmez).
// OpenFreeMap'in sade "positron" stilini alıp sitenin pudra pembe / krem / şarap paletine boyar.
(function () {
    const STIL_URL = 'https://tiles.openfreemap.org/styles/positron';

    const RENK = {
        zemin: '#fbf2ec',
        yerlesim: '#f8ebe4',
        park: '#eef0df',
        orman: '#e6ebd6',
        su: '#eec9d6',
        suYazi: '#a2486a',
        bina: '#f1dcd5',
        binaKenar: '#ead0c8',
        bina3d: '#f0d3d4',
        yolAna: '#ffffff',
        yolAnaKenar: '#efd3da',
        otoyol: '#fde4eb',
        otoyolKenar: '#e8b5c5',
        yolTali: '#fbecef',
        demiryolu: '#e9d3d9',
        sinir: '#d59ab0',
        yazi: '#5c1830',
        yaziIkincil: '#8a6a73',
        hale: '#fff8f4'
    };

    // Yer adları önce Türkçe, yoksa yerel ad
    const TURKCE_AD = ['coalesce', ['get', 'name:tr'], ['get', 'name:latin'], ['get', 'name']];

    function boya(map, id, ozellik, deger) {
        if (map.getLayer(id)) {
            try {
                map.setPaintProperty(id, ozellik, deger);
            } catch {
                // stil değişirse sessizce geç
            }
        }
    }

    function uygula(map) {
        const katmanlar = map.getStyle().layers;

        katmanlar.forEach((k) => {
            const id = k.id;

            if (k.type === 'background') {
                boya(map, id, 'background-color', RENK.zemin);
            } else if (id === 'water') {
                boya(map, id, 'fill-color', RENK.su);
            } else if (id === 'waterway') {
                boya(map, id, 'line-color', RENK.su);
            } else if (id === 'park') {
                boya(map, id, 'fill-color', RENK.park);
            } else if (id === 'landcover_wood') {
                boya(map, id, 'fill-color', RENK.orman);
            } else if (id === 'landuse_residential') {
                boya(map, id, 'fill-color', RENK.yerlesim);
            } else if (id === 'building') {
                boya(map, id, 'fill-color', RENK.bina);
                boya(map, id, 'fill-outline-color', RENK.binaKenar);
            } else if (id === 'road_area_pier' || id === 'road_pier') {
                boya(map, id, k.type === 'fill' ? 'fill-color' : 'line-color', RENK.zemin);
            } else if (/motorway.*casing/.test(id)) {
                boya(map, id, 'line-color', RENK.otoyolKenar);
            } else if (/motorway.*inner/.test(id)) {
                boya(map, id, 'line-color', RENK.otoyol);
            } else if (/motorway_subtle|major_subtle/.test(id)) {
                boya(map, id, 'line-color', 'rgba(232, 181, 197, 0.55)');
            } else if (id === 'highway_major_casing') {
                boya(map, id, 'line-color', RENK.yolAnaKenar);
            } else if (id === 'highway_major_inner') {
                boya(map, id, 'line-color', RENK.yolAna);
            } else if (id === 'highway_minor' || id === 'highway_path') {
                boya(map, id, 'line-color', RENK.yolTali);
            } else if (/^railway/.test(id) && !/dashline/.test(id)) {
                boya(map, id, 'line-color', RENK.demiryolu);
            } else if (/^boundary/.test(id)) {
                boya(map, id, 'line-color', RENK.sinir);
            } else if (k.type === 'symbol') {
                const suYazisi = /water/.test(id);
                boya(map, id, 'text-color', suYazisi ? RENK.suYazi : (/label_(other|village|state)|highway-name/.test(id) ? RENK.yaziIkincil : RENK.yazi));
                boya(map, id, 'text-halo-color', RENK.hale);
                boya(map, id, 'text-halo-width', 1.4);

                if (map.getLayoutProperty(id, 'text-field') && !/shield/.test(id)) {
                    try {
                        map.setLayoutProperty(id, 'text-field', TURKCE_AD);
                    } catch {
                        // geç
                    }
                }
            }
        });

        // Yakınlaşınca 3D binalar
        if (!map.getLayer('bina-3d') && map.getSource('openmaptiles')) {
            const ilkYazi = katmanlar.find((k) => k.type === 'symbol')?.id;
            map.addLayer({
                id: 'bina-3d',
                type: 'fill-extrusion',
                source: 'openmaptiles',
                'source-layer': 'building',
                minzoom: 14.5,
                paint: {
                    'fill-extrusion-color': RENK.bina3d,
                    'fill-extrusion-height': ['coalesce', ['get', 'render_height'], 8],
                    'fill-extrusion-base': ['coalesce', ['get', 'render_min_height'], 0],
                    'fill-extrusion-opacity': ['interpolate', ['linear'], ['zoom'], 14.5, 0, 15.5, 0.75]
                }
            }, ilkYazi);
        }
    }

    window.AniHaritaTema = { STIL_URL, RENK, uygula };
})();
