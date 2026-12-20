# ArtSource/banten — art pilot Banten (TASK-007, papercraft)

Semua PNG di folder ini dibuat ulang oleh skrip, tidak digambar tangan:

```
node ArtSource/banten/export_assets.mjs karakter.html latar.html ikon.html peta.html komik.html
```

`export_assets.mjs` membuka tiap halaman di Microsoft Edge headless (`?export=1`); halaman menggambar dengan
`lib/paperkit-2d.js` lalu menyimpan file lewat `save()` dari `lib/page.js`. Seed tetap, jadi hasilnya sama tiap kali.
Halaman bisa membaca art lain di `ArtSource/` lewat URL `/artsource/<path>` (mis. `/artsource/hero_papercraft/cutouts/hero_01_standby.png`).
Buka tanpa `?export=1` (mis. `npx http-server` tidak perlu; cukup jalankan exporter) untuk pratinjau.

| Halaman | Sumber | Keluaran |
|---|---|---|
| `karakter.html` | `topeng_senyap.js`, `badak.js`, `banteng.js`, `macan.js`, `karakter_common.js` | `cutouts/*.png`, `banten_sheet.png` |
| `latar.html` | `latar.js` | `latar/bg_ujungkulon_1..5.png`, `latar/bg_banten_lama_1..5.png`, `latar/latar_pratinjau.png` |
| `ikon.html` | `ikon.js` | `ikon/*.png`, `ikon/ikon_pratinjau.png` |
| `peta.html` | `peta.js`, `peta/peta_banten_data.json` | `peta/peta_banten.png`, `peta/peta_banten_pratinjau.png` |
| `komik.html` | `komik.js` (memakai `cutouts/` + `hero_papercraft/cutouts/`) | `komik/komik_banten_1..N.png`, `komik/komik_akhir_banten.png`, `komik/komik_pratinjau.png` |

`peta/peta_banten_data.json` dibuat oleh `tools/extract_banten.mjs` dari Natural Earth (lihat Lisensi).

## Aturan gaya (ringkas dari AGENTS.md, wajib)
- Gaya **papercraft**: kartu karton die-cut, garis potong coklat tua tipis (`#3a2419`/`#4a2812`, tidak pernah hitam),
  kilau tepi terang (`#fff5e0`) hanya sisi kiri atas, tekstur serat kertas halus, bayangan tumpukan pendek ke kanan bawah
  (`#5a3a1e` 35-45%). Cahaya dari kiri atas. Satu keluarga dengan tuyul resmi `ArtSource/tuyul_papercraft/` (jangan diubah).
- Bulat, lucu, ramah anak. Pipi merah muda, mata besar. Tidak seram. Tidak pixel art, tidak 3D, tidak vektor mengkilap.
- Palet dasar: kertas krem `#f4ecdc`, langit `#9fc9dc` ke `#f3e2bd`, rumput `#a9b06e`/`#9cb866`, pasir `#e3cd98`, gunung `#7f8db0`.
- **Topeng Senyap**: kertas hitam arang `#2b2630`, retakan tipis ungu kusam, lubang mata kosong berbentuk lengkung.
- **Hewan tidak pernah terlihat dilukai**: tidak ada luka, darah, air mata kesakitan, mata spiral/KO. Yang "kena" adalah topengnya (retak, serpih kertas).
- Tempat dan benda budaya **terinspirasi**, tidak persis. Tidak meniru film/game modern. Tidak ada roh/tempat sakral.
- Komik bisu: **tanpa tulisan apa pun** (balon kata hanya berisi bentuk huruf abstrak, bukan kata).
- PNG transparan asli (alpha), bukan latar kotak-kotak palsu.

## Lisensi
- `lib/paperkit-2d.js`: github.com/xikhar/papercraft, MIT (`lib/LICENSE-paperkit`).
- Batas provinsi: Natural Earth 10m Admin 1 – States, Provinces (naturalearthdata.com), **public domain**.
  File asal `ne_10m_admin_1_states_provinces.geojson` dari github.com/nvkelso/natural-earth-vector; tidak disimpan di repo.
  Buat ulang data: `node ArtSource/banten/tools/extract_banten.mjs <path geojson>`.
- Semua gambar lain di folder ini orisinal, dibuat prosedural untuk proyek ini.
