# TASK-001: Layar pertarungan gaya 2D vektor toon

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-05
- **Status:** SELESAI oleh Gemini 2026-12-05 (lihat Log kerja `AGENTS.md`).

> **Catatan 2026-12-06:** gaya art diganti ke **papercraft** (lihat `AGENTS.md`). Isi task ini tentang gaya vektor toon, `TuyulAI.prefab` dan `TuyulRig` sudah **usang** untuk visual. Susunan layar, alur, dan animasinya tetap berlaku. Pekerjaan visual baru ada di `TASK-003-karakter-kertas.md` dan `TASK-004-pasang-kertas-unity.md`.

- **Baca dulu:** `AGENTS.md` (aturan kerja, gaya art, batasan teknis). Jangan ubah desain game.

## Tujuan
Ubah tampilan `Assets/_Game/Scripts/BattleGame.cs` supaya sama dengan mockup yang dipilih Terra:
- File acuan: `tasks/mockup-battle-toon.html` (buka di browser, ukuran 390x844, ada animasi 3,2 detik).
- Online: https://claude.ai/artifact/CUVxjwW8HE5oGua4BeWTK8, layar "2D vektor toon (dipilih)".

Aturan game di `BattleLogic.cs` **tidak berubah**. Ini pekerjaan tampilan dan rasa (juice) saja.

## Susunan layar (atas ke bawah, portrait)
Mockup memakai 390x844. Canvas sekarang memakai skala yang lebih besar, jadi kalikan ukuran sesuai `CanvasScaler.referenceResolution`.

1. **Bar atas (tinggi 44, warna `#10263d`)**: kiri "KAMU 95/100" + bar HP hijau (`#9cf5a8` ke `#36b856`). Tengah "BAB 1 JAWA" + "3 / 10" (`#ffc94a`). Kanan "TUYUL 16/40" + bar HP merah (`#ffa0a0` ke `#e03c3c`) yang terisi dari kanan. Latar bar `#06121f`.
2. **Arena (tinggi 276)**: langit gradasi (`#5fb8f0`, `#b8e4ff`, `#ffe2b4`), matahari, awan, gunung, bukit hijau, candi kecil di tengah, pohon kelapa, jalan tanah. Pahlawan di kiri, musuh di kanan, masing-masing dengan bayangan elips di tanah.
3. **Panel niat musuh**: "TUYUL · Cakar 5", dan di kanan "Curi huruf dalam 2" (`#ffc94a`, berdenyut). Ambil datanya dari `Enemy.Next`, `Enemy.Attack` dan sisa giliran sebelum jurus.
4. **Baris kata**: kata yang sedang disusun (besar, spasi huruf lebar) + rumus "8 x1.5 =" (`#a9d4ff`) + damage (`#ffe14a`). Pakai `LetterValue`, `LengthBonus` dan `Damage`.
5. **Baris pusaka**: 3 slot (Keris, Gong, slot kosong bergaris putus-putus). Untuk sekarang hanya tampilan statis karena sistem pusaka belum ada.
6. **Grid 4x4 (294x290, jarak 10)**: ubin krem (`#fff8e6` ke `#f0d6a0`) dengan sudut bulat 14, bayangan bawah `#b8874a`, huruf besar `#3a2414`, nilai huruf kecil di kanan bawah. Ubin api: gradasi radial `#ffe08a` ke `#ff6a2a` dengan cahaya berdenyut. Ubin sembuh, terkunci dan kosong mengikuti logika yang sudah ada, dengan warna yang menyesuaikan palet ini.
7. **Tombol bawah**: "Acak" (ungu `#9a6ae0` ke `#6a3fb0`), "SERANG!" (hijau `#7ee88a` ke `#2fa84a`, paling lebar), dan tombol menu ikon tiga garis.

Latar keseluruhan: gradasi `#1b3a58` ke `#0f2238`. Panel: `#24496b`, sudut 16, bayangan bawah `#0c1f33`. Ganti palet coklat/maroon yang lama di bagian atas `BattleGame.cs`.

## Animasi yang wajib ada (lihat mockup)
1. Saat SERANG: pahlawan mundur sedikit lalu maju menerjang.
2. Huruf dari kata terbang satu per satu dari grid ke musuh, berputar dan memantul.
3. Musuh kena: berkedip putih, gepeng sesaat, bergetar, dan percikan kecil keluar.
4. Angka damage melompat di atas musuh (kuning `#ffe14a`, outline `#7a1a1a`), lalu naik dan memudar.
5. Gelembung reaksi di atas pahlawan ("Mantap!", "Luar biasa!" untuk kata panjang).
6. Ubin baru jatuh memantul masuk ke grid.
7. Pahlawan dan musuh terus "bernapas" saat diam.

Durasi pendek (0,2 sampai 0,5 detik per efek) dan easing memantul. Jangan sampai pemain menunggu lebih dari sekitar 1,5 detik per giliran.

## Karakter
- **Musuh (diperbarui 2026-12-05):** pakai `Prefabs/TuyulAI.prefab` (tuyul baru hasil Krita AI, dibuat lewat menu Game Word Block > Buat Prefab Tuyul AI dari `Art/TuyulAI/tuyul.psb`) + `TuyulRig`. Jangan pakai `Prefabs/Tuyul.prefab` lama (panggil `Hit()` saat kena, `Attack()` saat menyerang). Selesaikan masalah Canvas ScreenSpaceOverlay yang menutupi sprite dunia, misalnya dengan Canvas Screen Space - Camera dan sorting yang benar, atau RenderTexture di `RawImage`. Jelaskan pilihanmu di Log kerja.
- **Pahlawan:** belum ada art-nya. Buat bagian-bagian PNG dengan gaya yang sama seperti tuyul (lihat SVG pahlawan di mockup: udeng merah, baju putih, sarung hijau, keris), lalu rig sederhana seperti `TuyulRig` (`HeroRig`: idle, `Lunge()`, `Hurt()`). Simpan di `Art/Hero/` sebagai blob git biasa (bukan LFS). Kalau ini terlalu besar untuk satu sesi, pakai dulu gambar placeholder yang rapi, lalu catat sisanya di Log kerja.
- Genderuwo dan Buto **tidak** termasuk task ini. Musuh ke-2 dan ke-3 boleh tetap memakai tuyul dengan warna lain.

## Batasan
- Teks tetap pakai font di kode, bukan gambar. Kalau mau mengganti font (mockup memakai Baloo 2), pastikan lisensinya OFL atau gratis dan catat sumbernya.
- Semua gratis. Tidak boleh ada paket atau aset berbayar, dan tidak ada unduhan ke C:.
- Jaga performa untuk HP murah: atlas atau sprite kecil, jangan membuat tekstur baru tiap frame, dan hindari alokasi di `Update`.
- `SelfCheck()` harus tetap lulus dan Console bersih.

## Selesai bila
- [ ] Layar Play di Editor (portrait 1080x1920) terlihat seperti mockup: bar atas, arena, panel niat, baris kata, pusaka, grid dan tombol.
- [ ] Ketujuh animasi di atas berjalan saat bermain.
- [ ] Tuyul prefab tampil di arena dan bereaksi saat kena dan saat menyerang.
- [ ] Pahlawan tampil (art baru, atau placeholder yang dicatat).
- [ ] Tidak ada error di Console, `SelfCheck` lulus.
- [ ] Screenshot disimpan di `Captures/battle_toon.png`.
- [ ] Entri baru di Log kerja `AGENTS.md`: apa yang diubah, file mana, dan apa yang belum selesai.
- [ ] Commit atau push hanya kalau Terra meminta.
