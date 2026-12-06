# TASK-006: Layar peta pilot "Bab 1: Tanah Jawa" (peta Jawa asli)

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-06
- **Status:** SELESAI (2026-12-06, Gemini). Dikerjakan **sesudah TASK-005** (layar Pilih Pusaka dipakai di alur ini).
- **Baca dulu:** `AGENTS.md`, `TASK-005-balancing-pusaka.md`.

## Keputusan Terra
- Peta harus mengikuti **bentuk pulau Jawa yang asli** (garis pantai nyata, tempat nyata), bukan pulau karangan. Mockup lama `ArtSource/papercraft/dunia/peta_bab1_jawa_mockup.png` **tidak dipakai lagi** untuk bentuk pulau (hanya acuan gaya kertas).
- Untuk sekarang **pilot saja**: 3 node yang bisa dimainkan (Tuyul -> Genderuwo -> Buto). Node lain tampil tapi terkunci ("Segera hadir").
- Tidak ada XP/level, tidak ada bintang/skor yang membuka sesuatu. Progres = pusaka selama run (TASK-005).

## Aset (sudah dibuat Claude, gaya papercraft)
Folder `ArtSource/papercraft/dunia/peta_jawa/`:
- `peta_jawa_dasar_1.png`, `_2.png`, `_3.png`: peta dasar **4320x1920** dipotong jadi 3 lembar 1440x1920 (kiri ke kanan). Isi: laut, pulau Jawa + Madura dari garis pantai **Natural Earth 10m (public domain)**, jalan pasir, dan hiasan (gunung, candi, joglo, sawah, pohon). **Tanpa** node, label, dan musuh: itu dibuat game supaya bisa berubah status.
- `peta_jawa_data.json`: data peta. `canvas` = [4320, 1920]. `nodes[]` berisi `id`, `name`, `lon`/`lat` asli, `px` (posisi piksel di peta 4320x1920), `uv` (0-1), `pilot_stage` (1, 2, 3 = bisa dimainkan; 0 = terkunci), `enemy`.
- `peta_jawa_mockup_lebar.png` (seluruh peta, dengan node) dan `peta_jawa_hp_barat.png` / `peta_jawa_hp_timur.png` (tampilan di HP 1080x1920): **acuan tampilan**, bukan untuk diimpor.
- Sumber (bisa dirender ulang): `ArtSource/papercraft/source/java_map.js`, `j.html`, `peta_jawa_data.json`. Cara render sama dengan README di folder itu: `node shot.js j.html ./out`.

Node (barat ke timur): Ujung Kulon, **Sunda Kelapa (1, Tuyul)**, Pelabuhan Ratu, Tangkuban Perahu, Cirebon, Dataran Tinggi Dieng, **Borobudur (2, Genderuwo)**, Prambanan, Gunung Lawu, Surabaya, **Gunung Bromo (BOS, Buto)**.

## 1. Impor
- Impor 3 lembar ke `Assets/_Game/Art/Paper/Peta/` sebagai Sprite (Single), **Max Size 2048**, Android ASTC 6x6 (atau 8x8 kalau memori ketat), tanpa mipmap. Jangan gabung jadi satu tekstur 4320 (melewati batas 4096 di HP murah).
- Salin `peta_jawa_data.json` ke `Assets/_Game/Resources/peta_jawa_data.json` dan baca dengan `JsonUtility` (bungkus array ke class kecil). Jangan hardcode posisi node.

## 2. Layar peta
- Layar baru di `BattleGame.cs` (atau file baru `MapScreen.cs` kalau lebih rapi), Canvas yang sama.
- **ScrollRect horizontal**: konten = 3 lembar berjajar, tinggi menyesuaikan tinggi layar (skala = tinggi layar / 1920, lebar ikut). Geser kiri-kanan dengan jari; elastis di ujung. Saat layar terbuka, auto-scroll halus (0,4 dtk) sehingga node aktif berada di tengah.
- **Node** (Button uGUI) di posisi `px` x skala:
  - `pilot_stage` 1/2: cakram kertas krem besar dengan angka; node aktif berkilau pita emas berdenyut pelan.
  - `pilot_stage` 3: cakram merah "BOS" lebih besar.
  - Sudah dikalahkan: cakram emas `#e2ae45` dengan centang kertas.
  - Terkunci (`pilot_stage` 0, atau stage pilot yang belum terbuka): cakram abu krem kecil + gembok kuningan. Ketuk = toast kertas "Segera hadir".
  - Label nama tempat di pita kertas kecil di bawah node (lihat mockup). Label node pilot lebih besar.
- **Musuh** berdiri di dekat node pilotnya memakai sprite `standby` dari `PaperPuppet` (skala kecil, napas idle). Hilang (animasi `Defeat()`) setelah dikalahkan.
- **Jaka (pahlawan)** berdiri di node aktif; saat node berikutnya terbuka, dia "melompat" menyusuri jalan ke node itu (tween posisi lurus/kurva sederhana 0,8 dtk).
- **Pita judul** di atas: "Bab 1: Tanah Jawa" (gaya pita kertas seperti layar judul), tetap di layar saat peta digeser.
- **Peta mini** di bawah: seluruh pulau kecil (pakai 3 lembar yang sama di-scale) + kotak merah posisi layar; ketuk peta mini = loncat ke posisi itu. Boleh disembunyikan kalau layar terlalu pendek.
- Baris pusaka (3 slot dari TASK-005) dan HP Jaka tampil kecil di pojok bawah peta, supaya pemain tahu kondisi run.
- Tombol menu (jeda) kertas di pojok kanan atas: Lanjut, Ulang run, Ke Judul.

## 3. Alur run pilot
Judul -> **Peta** -> ketuk node 1 -> battle Tuyul -> menang -> **Pilih Pusaka** -> Peta (node 1 selesai, node 2 terbuka, Jaka pindah) -> battle Genderuwo -> menang -> Pilih Pusaka -> Peta -> battle Buto -> menang -> layar Menang -> tombol "Main lagi" (run baru) / "Ke Peta".
- Kalah di mana pun -> layar Kalah -> "Coba lagi" = **run baru** dari node 1 (HP penuh, pusaka kosong). Ini sifat roguelike yang Terra mau.
- HP dan pusaka terbawa antar node dalam satu run; sembuh antar pertarungan +25 (TASK-005) tetap.
- Statistik + rekor (`PlayerPrefs`) tetap seperti sekarang.
- Android Back: dari battle = menu jeda; dari peta = kembali ke Judul.

## Batasan
- Gratis, gaya papercraft (palet di `AGENTS.md`), font Baloo 2.
- HP murah: 3 tekstur peta saja, node/label pakai sprite kecil atau 9-slice yang sudah ada, tidak ada alokasi di `Update`.
- `BattleLogic.cs` hanya berubah sebatas yang perlu (mis. memulai pertarungan berikutnya dari peta, bukan langsung).
- Jangan ubah aset di `ArtSource/papercraft/dunia/peta_jawa/`; kalau perlu beda, catat di Log kerja untuk Claude.

## Di luar lingkup
Node selain 3 pilot, cerita/dialog, iklan, audio, bab lain, peta acak roguelike (nanti).

## Selesai bila
- [x] Peta Jawa bisa digeser, terlihat seperti `peta_jawa_hp_barat.png` / `peta_jawa_hp_timur.png`, bentuk pulau benar.
- [x] 3 node pilot bisa dimainkan berurutan; node lain terkunci dengan toast.
- [x] Alur run lengkap termasuk Pilih Pusaka dan run baru setelah kalah.
- [x] `SelfCheck()` lulus, Console bersih.
- [x] Screenshot `Captures/peta_awal.png` (node 1 aktif), `Captures/peta_boss.png` (2 node selesai, Bromo aktif).
- [x] Entri Log kerja di `AGENTS.md`. Commit/push hanya kalau Terra meminta (branch sendiri, mis. `gemini/task-006`).
