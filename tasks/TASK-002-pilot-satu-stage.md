# TASK-002: Pilot satu stage yang bisa dimainkan dari awal sampai akhir

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-05
- **Status:** SELESAI oleh Gemini 2026-12-05 (lihat Log kerja `AGENTS.md`).

> **Catatan 2026-12-06:** gaya art diganti ke **papercraft** (lihat `AGENTS.md`). Isi task ini tentang gaya vektor toon, `TuyulAI.prefab` dan `TuyulRig` sudah **usang** untuk visual. Susunan layar, alur, dan animasinya tetap berlaku. Pekerjaan visual baru ada di `TASK-003-karakter-kertas.md` dan `TASK-004-pasang-kertas-unity.md`.

- **Baca dulu:** `AGENTS.md` (aturan kerja, gaya art, batasan teknis) dan `tasks/TASK-001-layar-battle-toon.md`. Jangan ubah desain game.
- **Acuan:** dokumen desain https://claude.ai/artifact/3kn7HeiBEdNFWNzxXsGp9U, layar (judul, battle, menang, kalah) https://claude.ai/artifact/CUVxjwW8HE5oGua4BeWTK8

## Tujuan
Satu **stage pilot** yang lengkap dan bisa dimainkan di Editor (dan di HP Android kalau sempat):

**Layar judul -> 3 pertarungan berturut-turut -> layar menang atau kalah -> main lagi.**

Ini untuk menguji apakah game-nya seru sebelum art final dibuat (Krita belum dipakai). Art boleh placeholder.

## Hubungan dengan TASK-001
- TASK-002 **dibangun di atas** layar pertarungan TASK-001.
- Kalau TASK-001 belum selesai, **gabungkan** ke sesi ini, tapi cukup bagian intinya: susunan layar (bar atas, arena, panel niat, baris kata, grid, tombol), tuyul prefab tampil di arena dan bereaksi (`Hit()` / `Attack()`), dan minimal animasi 3, 4, 6 dari TASK-001 (musuh kena, angka damage, ubin baru jatuh).
- Sisa TASK-001 (pahlawan art baru, gelembung reaksi, baris pusaka, pemandangan arena yang detail) **boleh ditunda**. Pakai placeholder yang rapi dan catat di Log kerja.

## Alur stage
1. **Layar judul**: nama sementara "Game Word Block", tombol besar "MAIN". Gaya mengikuti layar judul di artifact layar (latar gradasi, panel bulat, outline tebal `#2a1d3a`). Tidak perlu animasi rumit.
2. **Pertarungan 1/3, 2/3, 3/3** memakai daftar musuh yang **sudah ada** di `Battle` (`BattleLogic.cs`): Tuyul (40 HP, curi huruf), Genderuwo (70 HP, kunci ubin), Buto (110 HP, kumpul tenaga lalu hantam). Buto = boss stage ini.
   - Genderuwo dan Buto belum punya art: pakai `Tuyul.prefab` dengan warna lain (tint) dan skala lebih besar (Buto paling besar). Nama di bar atas tetap nama musuh aslinya.
   - Bar atas menunjukkan "BAB 1 JAWA" dan "1 / 3", "2 / 3", "3 / 3".
   - HP pemain **terbawa** antar pertarungan (sudah begitu di `Battle`). Boleh tambahkan sembuh kecil di antara pertarungan (mis. +20 HP) kalau terlalu sulit; tulis angkanya di Log kerja.
3. **Jeda antar pertarungan** (sekitar 1 detik): teks "Tuyul kalah!" lalu musuh berikutnya masuk dari kanan. Tidak perlu layar terpisah.
4. **Layar menang** (setelah Buto kalah): "Menang!", statistik singkat: jumlah kata, kata terpanjang, damage terbesar, jumlah giliran. Tombol "Main lagi" (kembali ke pertarungan 1) dan "Ke judul".
5. **Layar kalah** (HP pemain 0): "Kalah...", sampai musuh ke berapa, statistik yang sama, tombol "Coba lagi" dan "Ke judul".
6. **Rekor**: simpan hanya **skor terbaik** (mis. total damage atau jumlah giliran tersingkat) di `PlayerPrefs`, tampilkan di layar judul dan layar akhir. Tidak ada save lain.

## Teknis
- Aturan pertarungan tetap di `BattleLogic.cs` (tanpa UnityEngine). Statistik (jumlah kata, kata terpanjang, damage terbesar, giliran) boleh ditambahkan ke `Battle` sebagai field biasa, plus cek di `SelfCheck()`.
- Pindah layar cukup dengan mengaktifkan/menonaktifkan panel di satu Canvas di `Main.unity` (boleh satu skrip kecil `StageFlow.cs` atau langsung di `BattleGame.cs`). **Tidak perlu** scene baru atau sistem scene manager.
- Kamus tetap `Resources/kata.txt`, dimuat sekali saja (jangan dimuat ulang setiap "Main lagi").
- Tombol Android Back: dari pertarungan kembali ke judul, dari judul keluar aplikasi.
- Layar portrait, referensi 1080x1920, harus tetap rapi di rasio 9:20 (HP modern) dengan Safe Area.

## Di luar lingkup (jangan dikerjakan)
- Iklan, IAP / Remove Ads, peta kampanye, XP / level, sistem pusaka, toko, pengaturan, audio (boleh SFX gratis sederhana kalau sangat mudah, catat lisensinya).
- Art final pahlawan, Genderuwo, Buto. Krita / AI art pipeline.
- Filter kata kasar / nama diri di `kata.txt`.
- Akun, cloud save, analytics.

## Batasan
- Semua gratis, tidak ada paket/aset berbayar, tidak ada unduhan ke C:.
- Jaga performa HP murah: hindari alokasi di `Update`, jangan buat tekstur baru per frame.
- Jangan hapus atau ganti nama file/aset yang ada.

## Selesai bila
- [ ] Proyek compile tanpa error, Console bersih, `SelfCheck` lulus.
- [ ] Di Editor (Game view portrait 1080x1920): judul -> MAIN -> Tuyul -> Genderuwo -> Buto -> layar menang, tanpa error dan tanpa macet.
- [ ] Kalah di tengah stage memunculkan layar kalah; "Coba lagi" memulai dari pertarungan 1 dengan HP penuh dan papan baru.
- [ ] Jurus musuh (curi huruf, kunci ubin, kumpul tenaga/hantam) terlihat dan diberi tanda dulu di panel niat.
- [ ] Skor terbaik tersimpan setelah Play dihentikan lalu dijalankan lagi.
- [ ] Screenshot di `Captures/`: `pilot_judul.png`, `pilot_battle.png`, `pilot_menang.png`, `pilot_kalah.png`.
- [ ] (Opsional) Build APK Android jalan di HP Terra; catat ukuran APK dan HP yang dipakai. Gradle tetap di `H:\Unity\gradle`.
- [ ] Entri baru di Log kerja `AGENTS.md`: apa yang diubah, file mana, angka balance yang dipakai, apa yang masih placeholder/belum selesai, dan catatan rasa main (terlalu mudah/sulit?) untuk Claude.
- [ ] Commit atau push hanya kalau Terra meminta.
