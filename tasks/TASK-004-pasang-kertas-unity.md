# TASK-004: Pasang gaya kertas di Unity (karakter, background, UI)

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-06
- **Status:** belum dikerjakan. Boleh dimulai dengan tuyul saja, lalu tambah karakter lain setelah TASK-003 selesai.
- **Baca dulu:** `AGENTS.md` (bagian **Gaya art: PAPERCRAFT**), `TASK-001`, `TASK-002`. Aturan game di `BattleLogic.cs` **tidak berubah**.

## Tujuan
Layar judul, battle, menang, dan kalah dari pilot (TASK-002) berganti ke gaya kertas. Acuan tampilan: `ArtSource/papercraft/dunia/battle_preview_tuyul.png`.

## 1. Karakter: ganti pose, bukan tulang
- Impor cutout ke `Assets/_Game/Art/Paper/<Nama>/` (tuyul dari `ArtSource/tuyul_papercraft/cutouts/`; Genderuwo, Buto, pahlawan dari TASK-003). Potong area transparan berlebih; import Sprite (Single), Max Size 512, kompresi Android ASTC/ETC2, pivot di kaki (bottom center). Satu **Sprite Atlas** per karakter.
- Buat komponen kecil `Scripts/PaperPuppet.cs`: menyimpan 5 sprite (`standby, serang, kena, jurus, kalah`) dan memainkan:
  - idle: napas pelan (skala Y 1.00 ke 1.02) dan goyang ±1,5 derajat, seperti kertas berdiri.
  - `Attack()`: pose serang 0,35 detik + maju sedikit, lalu standby.
  - `Hit()`: pose kena + gepeng singkat + goyang + 2 sampai 4 serpihan kertas kecil terbang, lalu standby.
  - `Special()`: pose jurus (dipanggil saat jurus musuh terjadi dan selama telegraph tersisa 1 giliran).
  - `Defeat()`: pose kalah, lalu jatuh rebah seperti kartu (rotasi X atau skala Y ke 0) dan memudar.
  - Ganti sprite dengan "kedip" kertas: skala X 1 -> 0.85 -> 1 dalam 0,08 detik supaya pergantian tidak kasar.
- **Bayangan kertas:** satu salinan sprite yang sama di belakang, warna `#5a3a1e` alpha 0,35, geser (+6, -8) piksel layar; plus elips bayangan lembut di tanah. Jangan pakai blur real-time.
- Ganti `TuyulAI.prefab` + tint/skala Genderuwo/Buto dengan prefab baru `Prefabs/Paper/Tuyul.prefab`, `Genderuwo.prefab`, `Buto.prefab`, `Hero.prefab` (pakai `PaperPuppet`). Selama TASK-003 belum selesai, Genderuwo dan Buto boleh memakai pose tuyul yang diperbesar, tanpa tint.
- Hubungkan ke `BattleGame.cs`: pahlawan pakai `Hero.prefab` (`Attack()` saat SERANG, `Hit()` saat diserang, `Special()` saat menang). Musuh: `Hit()`, `Attack()`, `Special()` (Tuyul curi huruf = pose ambil blok, Genderuwo kunci ubin, Buto kumpul tenaga lalu hantam), `Defeat()` saat HP 0.
- Cara render (RenderTexture `EnemyStudio` atau Canvas Screen Space - Camera) boleh dipertahankan; tuliskan pilihanmu di Log kerja.

## 2. Background arena: 5 layer kertas
- Impor `ArtSource/papercraft/dunia/bg_battle_layers/bg_1_langit.png` ... `bg_5_depan.png` (1080x720, transparan kecuali langit) ke `Assets/_Game/Art/Paper/Arena/`. Max Size 1024.
- Susun berurutan 1 (belakang) sampai 5 (depan) di arena, menggantikan langit/gunung/candi/pohon prosedural yang lama. Pahlawan berdiri sekitar x=26%, musuh x=74%, kaki sekitar 85% tinggi gambar (lihat preview).
- Parallax kecil: saat pahlawan menerjang atau layar bergetar, layer 2-5 bergeser 2/4/6/10 piksel. Layer 5 (pohon depan) ada di depan karakter.
- Kalau arena di layar lebih pendek dari 720:1080, potong dari atas (langit), jangan menggepengkan gambar.

## 3. UI kertas
- Latar keseluruhan: kertas krem hangat (`#efe6d4` dengan tekstur kertas halus, boleh pakai satu tile tekstur 256x256 yang dibuat sekali), ganti biru tua `#1b3a58`.
- Panel (niat musuh, baris kata, pusaka, menu): karton krem `#f4ecdc`, tepi coklat `#6a4524` tipis, kilau terang di tepi kiri atas, bayangan pendek `#5a3a1e` 35% ke kanan bawah. Teks coklat tua `#3a2414`. Boleh pakai 9-slice sprite buatan sendiri.
- Ubin huruf: kartu kertas tebal (krem, tepi potong, bayangan tumpuk). Ubin api: kertas oranye-merah dengan nyala berupa potongan kertas. Ubin sembuh: kertas hijau daun. Terkunci: ada gembok kuningan kecil. Huruf tetap pakai font Baloo 2.
- Bar HP: pita kertas (hijau `#7fb05a` pemain, merah `#c4473a` musuh) di atas pita kertas gelap.
- Tombol: SERANG hijau kertas, Acak ungu kertas, menu krem; saat ditekan, tombol "turun" (bayangan mengecil), bukan glow.
- Layar judul, menang, kalah: pakai background kertas yang sama (atau versi lebih gelap/malam untuk kalah), panel dan pita kertas. Banner judul seperti pita kertas di `peta_bab1_jawa_mockup.png`.

## Batasan
- Semua gratis, tidak ada paket berbayar, tidak ada unduhan ke C:.
- HP murah: atlas sprite, tidak ada blur atau tekstur baru per frame, tidak ada alokasi di `Update`.
- Jangan hapus aset lama (TuyulAI, Tuyul); cukup tidak dipakai lagi. Jangan ubah `BattleLogic.cs` selain yang perlu untuk memanggil animasi.
- `SelfCheck()` lulus, Console bersih.

## Di luar lingkup
Layar peta Bab 1 (nanti, acuan `peta_bab1_jawa_mockup.png`), iklan, XP, pusaka, audio.

## Selesai bila
- [ ] Battle di Editor (portrait 1080x1920) memakai background 5 layer, tuyul kertas, dan UI kertas; terlihat seperti `battle_preview_tuyul.png` + panel kertas.
- [ ] Tuyul ganti pose dengan benar: standby, serang, kena, curi ubin (jurus), kalah.
- [ ] Pahlawan, Genderuwo, Buto kertas terpasang (atau placeholder tuyul yang dicatat, kalau TASK-003 belum selesai).
- [ ] Judul, menang, kalah ikut gaya kertas.
- [ ] Screenshot: `Captures/paper_judul.png`, `paper_battle.png`, `paper_menang.png`, `paper_kalah.png`.
- [ ] Entri baru di Log kerja `AGENTS.md`: file yang diubah, cara render yang dipilih, yang belum selesai.
- [ ] Commit atau push hanya kalau Terra meminta.
