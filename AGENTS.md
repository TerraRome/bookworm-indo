# AGENTS.md — Game Word Block

Panduan untuk agen AI (Gemini di Antigravity, Claude) yang bekerja di proyek ini. Baca seluruhnya sebelum mulai.

## Pemilik & bahasa
- Pemilik: Terra. Balas Terra dalam **Bahasa Indonesia**, singkat dan jelas.
- Dua agen bergantian di proyek yang sama: **Gemini** = coding iteratif dan aset berat di Unity. **Claude** = desain, review, keputusan. Kalau ragu soal desain, tanya Terra atau tinggalkan catatan untuk Claude di Log kerja, jangan ubah desain sendiri.

## Game
RPG puzzle kata mobile (Android dulu), kamus Bahasa Indonesia. Game **orisinal**: jangan pakai nama, karakter, art, atau level dari game lain (mis. Bookworm Adventures). Dokumen desain: https://claude.ai/artifact/3kn7HeiBEdNFWNzxXsGp9U

Desain yang sudah dikunci (jangan diubah tanpa Terra):
1. Tema fantasi Nusantara; penjaga kata vs makhluk folklor yang lucu (tuyul, genderuwo, buto).
2. Papan 4x4, ketuk ubin dalam urutan bebas (tidak harus bersebelahan), isi ulang berbobot frekuensi huruf Indonesia.
3. Giliran tanpa timer: kata -> damage -> musuh menyerang sekali. Acak papan memakan giliran.
4. Damage = nilai huruf (huruf langka tinggi) x bonus panjang (naik tajam dari 5 huruf). Kata 6+ huruf memunculkan ubin spesial (api, sembuh).
5. Kampanye peta per wilayah Nusantara, tiap bab ~10 pertarungan + boss. Bab 1 = Jawa.
6. Level XP menambah HP; 3 slot "pusaka" dengan efek pasif.
7. Kata valid: kata dasar + berimbuhan baku; tolak nama diri, singkatan, kata kasar.
8. Uang: rewarded ads utama, interstitial jarang hanya di antara pertarungan, Remove Ads murah. Tidak ada pay-to-win, pusaka tidak dijual.
9. Musuh: serangan biasa + 1 jurus yang diberi tanda dulu (telegraph). Tuyul mencuri huruf, Genderuwo mengunci 2 ubin sampai ada kata 5+ huruf, Buto mengumpulkan tenaga lalu menghantam.

## Gaya art (FINAL, 2026-12-05)
- **Soft 2D vector "3D toon"**: bentuk bulat, gradasi lembut, outline tebal gelap `#2a1d3a`, cahaya dari kiri atas, ramah semua umur. Style board: https://claude.ai/artifact/CUVxjwW8HE5oGua4BeWTK8
- Karakter dipotong per bagian (kepala, badan, lengan, dst) dan dianimasikan per bagian / tulang (Unity 2D Animation atau kode seperti `TuyulRig.cs`).
- **Tidak** pixel art, **tidak** 3D sungguhan.

## Teknis
- Unity **6000.6.11f1**, 2D URP, layar portrait. Paket penting: 2D Animation, uGUI, Input System, unity-mcp CoplayDev (gratis, bridge port 6400).
- **Semua harus gratis** (Unity Personal, tool/aset gratis, lisensi jelas). Jangan tambah aset/paket berbayar.
- Laptop lemah: Win10, i7-7700HQ, 16 GB, GTX 1060. Drive C: dan D: penuh: **semua di H:** (proyek `H:\Unity\GameWordBlock`, `GRADLE_USER_HOME=H:\Unity\gradle`). Jangan unduh/instal apa pun ke C:.
- Target: Android murah. Jaga draw call, ukuran tekstur, dan alokasi per frame tetap kecil.
- Play di Editor hanya jalan saat jendela Unity fokus.

## Struktur proyek (`Assets/_Game/`)
- `Scripts/BattleLogic.cs` — aturan murni satu pertarungan (`Battle`, `Tile`, `Enemy`, `EnemyAction`). **Tanpa UnityEngine**, supaya bisa dites di luar Unity. Logika game baru masuk sini.
- `Scripts/BattleGame.cs` — layar pertarungan uGUI dibangun dari kode (Canvas ScreenSpaceOverlay), boot otomatis saat Play lewat `RuntimeInitializeOnLoadMethod`. Ada `SelfCheck()` yang menulis error ke Console bila aturan rusak. Musuh masih placeholder lingkaran (`BuildFace`).
- `Scripts/TuyulRig.cs` — animasi tuyul dari kode: idle (napas, telinga, kedip), `Hit()`, `Attack()`.
- `Scripts/LetterGrid.cs` — grid lama, tidak dipakai (objeknya dinonaktifkan di `Main.unity`).
- `Editor/TuyulBuilder.cs` — menu **Game Word Block > Buat Prefab Tuyul**: impor PNG bagian tuyul dengan pivot, susun rig, simpan `Prefabs/Tuyul.prefab`.
- `Editor/SkeletonSetup.cs`, `Editor/McpStdioSetup.cs` — utilitas setup awal.
- `Art/Tuyul/*.png` — 10 bagian tuyul (body, head, ear_L/R, eye_L/R, arm_L/R, leg_L/R).
- `Resources/kata.txt` — 78.058 kata (huruf a-z, 3-16 huruf), dari za/id-wordlist (Public Domain). Belum difilter kata kasar/nama diri.
- `Scenes/Main.unity` — scene utama.

## Langkah berikutnya
1. **Pasang `Prefabs/Tuyul.prefab` di slot musuh layar pertarungan**, ganti lingkaran placeholder. Masalah: Canvas ScreenSpaceOverlay menutupi sprite dunia. Pilihan: ubah Canvas ke Screen Space - Camera dengan sorting yang benar, atau render tuyul ke RenderTexture lalu tampilkan di `RawImage`. Panggil `TuyulRig.Hit()` saat musuh kena damage dan `Attack()` saat musuh menyerang.
2. Art + rig Genderuwo dan Buto dengan gaya yang sama.
3. Setelah itu: tuning balance, lalu Bab 1 Jawa.

## Aturan kerja bersama
- **Jangan bekerja bersamaan dengan Claude.** Satu agen saja per sesi; Terra yang menentukan giliran.
- **Mulai: `git pull`** dari `origin` (repo `TerraRome/bookworm-indo`, branch `main`). Selesai: tulis catatan di Log kerja di bawah.
- Commit kecil dan sering, pesan jelas. **Commit/push hanya kalau Terra meminta.**
- Jangan commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj` (sudah di `.gitignore`).
- PNG di `Art/Tuyul/` disimpan sebagai blob git biasa (bukan LFS), karena Claude di cloud tidak bisa mengakses LFS. Pakai pola yang sama untuk art kecil baru (tambahkan `.gitattributes` serupa di foldernya).
- Jangan hapus atau ganti nama file/aset tanpa alasan; Unity bergantung pada file `.meta`.
- Pastikan tidak ada error di Console dan `SelfCheck` lulus sebelum menyelesaikan sesi.

## Status git (per 2026-12-05)
`origin/main` = `ffc66b0` (3 Des). Di laptop, perubahan sesudahnya **belum di-commit**: `BattleGame.cs` versi uGUI, `Art/Tuyul/`, `TuyulBuilder.cs`, `TuyulRig.cs`, `Prefabs/Tuyul.prefab`. Branch `claude/project-thread-qbgp9u` berisi sumber tuyul yang sama. Minta Terra commit dulu sebelum pull/push pertama supaya tidak bentrok.

## Log kerja
Tambahkan entri paling baru di atas: tanggal, agen, apa yang diubah, file, apa yang belum selesai.

- 2026-12-05 — Gemini (Antigravity): Poles visual **TASK-002 + TASK-001** mendekati Style Board 2D Vektor Toon (Halaman 1, 3, 5, 6).
  - **File diubah / ditambah**: `Assets/_Game/Resources/Fonts/Baloo2-ExtraBold.ttf`, `Baloo2-SemiBold.ttf`, dan `OFL.txt` (font bulat gratis **Baloo 2**, lisensi SIL OFL 1.1 dari Google Fonts); `Assets/_Game/Scripts/BattleGame.cs` (Layar Judul langit siang + matahari + candi ber-outline + Pahlawan + Tuyul.prefab hidup + banner judul kuning bulat "Penjaga Kata Nusantara"; Arena battle dengan pohon poligonal kiri-kanan, asap gunung, candi 3D bertingkat, jalan trapesium, batu kecil, Pahlawan toon lebih detail, ubin gradasi vertikal & ubin api/sembuh gradasi radial; Layar Menang dengan banner kuning + 3 bintang + sinar sunburst radial + tabel statistik 2 kolom; Layar Kalah langit malam ungu + bulan sabit + bintang + kotak `TIPS` kontekstual per musuh).
  - **Masih placeholder / belum selesai**: Pahlawan masih prosedural vektor (belum PNG terpotong di `Art/Hero/`); Genderuwo & Buto masih `Tuyul.prefab` dengan tint & skala; baris pusaka masih 3 slot statis bertanda `(Segera)`; layar Peta Bab 1, Pusaka, Pengaturan, iklan, XP/level, dan build APK masih di luar lingkup pilot.
  - **Verifikasi**: Compile bersih, Console bersih, `SelfCheck()` lulus, keempat screenshot di `Captures/` (`pilot_judul.png`, `pilot_battle.png`, `pilot_menang.png`, `pilot_kalah.png`) diperbarui dan diinspeksi visual.
- 2026-12-05 — Gemini (Antigravity): Menyelesaikan **TASK-002 (Pilot 1 Stage)** + inti **TASK-001 (Layar Battle 2D Vektor Toon)**.
  - **File diubah**: `Assets/_Game/Scripts/BattleLogic.cs` (statistik `WordsPlayed`, `LongestWord`, `BestHit`, `TotalDamage`, `Turns`, helper niat/rumus, sembuh antar pertarungan), `Assets/_Game/Scripts/TuyulRig.cs` (`baseTint`, `SetBasePosition`, `ResetPose`), `Assets/_Game/Scripts/BattleGame.cs` (UI toon portrait 1080x1920 + Safe Area 9:20, alur Judul -> 3 pertarungan -> Menang/Kalah, jeda antar pertarungan, menu jeda & Android Back, rekor `PlayerPrefs`, animasi serang/huruf terbang/musuh kena + percikan/damage melompat/gelembung reaksi/ubin jatuh/napas), `Assets/_Game/Scenes/Main.unity` (assign `Tuyul.prefab` pada `BattleGame.enemyPrefab` agar aman di Editor & build Android).
  - **Integrasi Tuyul.prefab**: Memilih **RenderTexture (`320x320`, depth 16-bit) + kamera ortografik off-screen (`EnemyStudio`) -> `RawImage`** di arena UI. Alasan: posisi karakter selalu akurat di atas tanah arena pada semua rasio layar (9:16 hingga 9:20) tanpa bentrok sorting order dengan panel popup atau efek floating damage, hemat draw call dan kamera dimatikan saat di luar layar battle.
  - **Angka balance**: Tetap memakai nilai musuh asli di `BattleLogic.cs` (Tuyul 40 HP / atk 5 / curi tiap 3, Genderuwo 70 HP / atk 7 / kunci 2 ubin tiap 3, Buto 110 HP / atk 8 / kumpul tenaga -> hantam 24). Ditambahkan **`IntermissionHeal = +20 HP`** di antara pertarungan agar pemain tidak langsung kehabisan HP di Buto.
  - **Catatan rasa main untuk Claude**: Dengan kata rata-rata 4–5 huruf, 3 pertarungan selesai dalam ~18–24 giliran; Tuyul terasa pas sebagai pemanasan, Genderuwo memaksa pemain mencari kata 5 huruf untuk membuka kunci, dan Buto cukup menegangkan karena Hantam 24 mengambil ~1/4 HP. `+20 HP` antar pertarungan terasa adil untuk pilot, namun kalau pemain hanya membuat kata 3–4 huruf masih bisa kalah di Buto (terutama bila kena 2x Smash).
  - **Masih placeholder / belum selesai**: Pahlawan memakai placeholder 2D vektor toon prosedural di kode (belum PNG terpotong di `Art/Hero/`); Genderuwo & Buto masih memakai `Tuyul.prefab` dengan tint warna (ungu `#9b7bc4` skala `1.18`, terakota `#e67c66` skala `1.32`); pemandangan arena (langit, gunung, candi, bukit) masih vektor prosedural ringan; baris pusaka masih 3 slot statis bertanda `(Segera)`; font masih bawaan Unity (`LegacyRuntime.ttf`); build APK opsional belum dilakukan.
  - **Verifikasi**: Compile bersih, Console bersih, `SelfCheck()` lulus, alur penuh Judul -> Tuyul -> Genderuwo -> Buto -> Menang & Kalah -> Coba lagi & rekor `PlayerPrefs` terverifikasi. Screenshot tersimpan di `Captures/pilot_judul.png`, `Captures/pilot_battle.png`, `Captures/pilot_menang.png`, `Captures/pilot_kalah.png`.
- 2026-12-05 — Claude: membuat AGENTS.md ini. Belum ada perubahan kode.
