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
5. Kampanye se-Indonesia: **7 region, 38 provinsi**, 1 provinsi = 6 stage (lihat "Desain se-Indonesia" di bawah). **Peta memakai bentuk asli** (garis pantai nyata, tempat nyata sebagai node). Pilot sekarang: **Banten saja** (2026-12-13, menggantikan pilot Jawa 3 node).
6. **Tidak ada XP/level/Jurus pemain.** Roguelike: 1 run = 1 provinsi. Pusaka provinsi didapat saat provinsi bebas dan **permanen** di Tas Pusaka; bawa maks 3 per run (diperbarui 2026-12-13).
7. Kata valid: kata dasar + berimbuhan baku; tolak nama diri, singkatan, kata kasar.
8. Uang: rewarded ads utama, interstitial jarang hanya di antara pertarungan, Remove Ads murah. Tidak ada pay-to-win, pusaka tidak dijual.
9. Musuh: serangan biasa + 1 debuff yang diberi tanda dulu (telegraph) + buff pasif, dari "kotak bumbu" 12 efek (TASK-008). Tuyul mencuri huruf, Genderuwo mengunci 2 ubin, Buto mengumpulkan tenaga lalu menghantam.

## Desain se-Indonesia (keputusan Terra, 2026-12-13)
Dokumen lengkap: https://claude.ai/artifact/1RYGLc3W2NFEJZcRRGSTot
- Cerita: entitas orisinal **Sang Senyap** (nama sementara) memakan kata dan bahasa Nusantara; hewan khas dan urban legend jadi liar. Jek (dari Jawa) membebaskan 7 region, lalu melawan Sang Senyap di pertarungan terakhir. Cerita disampaikan lewat **komik bisu** (panel tanpa tulisan; kata kembali ke panel saat region bebas).
- Stage per provinsi: 1-4 dua hewan khas provinsi, 5 elite (hewan sama + buff), 6 penjaga = urban legend provinsi (latar rumah adat, atau situs sejarah bila rumah adatnya milik komunitas beradat ketat), bos region di provinsi terakhir tiap region.
- **Topeng Senyap:** hewan tidak pernah dilukai. Kata pemain merobek topeng; menang = hewan **bebas**. Pakai kata "bebaskan", bukan "kalahkan".
- Hadiah stage 1-5: pilih 1 dari 3 (berkah run + item). Item di sabuk maks 3, permanen. Pusaka = benda budaya asli provinsi, pusaka awal hanya Keris Aksara.
- Edukasi: Kartu Provinsi (rumah adat, ibu kota, hewan + status konservasi, legenda, pusaka, 1 kata daerah) di Album Nusantara 7 halaman.
- Hak cipta dan budaya: cek lisensi semua aset/lore; jangan tiru desain film/game modern; gambar tempat dan benda budaya **terinspirasi**, tidak persis, tidak merusak citra Indonesia; hindari roh/tempat yang masih sakral (mis. roh adat Papua).

## Gaya art: PAPERCRAFT (FINAL, 2026-12-06, menggantikan "soft 2D vector")
Terra memutuskan **semua** visual pakai gaya **papercraft**: karakter, musuh, background, peta, dan UI terlihat seperti diorama kertas karton yang digunting dan ditumpuk. Mesin gambar: `paperkit-2d.js` dari github.com/xikhar/papercraft (MIT, gratis).
- **Acuan resmi:** tuyul kertas 5 pose buatan Gemini, `ArtSource/tuyul_papercraft/` (`cutouts/tuyul_01..05_*.png`, `tuyul_papercraft_sheet.png`, sumber `tuyul_papercraft.js`). Karakter lain harus terlihat satu keluarga dengannya.
- **Konsep musuh dan dunia** (buatan Claude): `ArtSource/papercraft/konsep/` (Genderuwo, Buto), `ArtSource/papercraft/dunia/` (background battle 5 layer, mockup peta Bab 1). Sumber di `ArtSource/papercraft/source/`.
- **Aturan karakter:**
  1. Satu kartu kertas per pose (die-cut), garis potong coklat tua tipis + kilau tepi terang di sisi kiri atas, tekstur serat kertas halus, bayangan tumpukan kertas pendek ke kanan bawah. Cahaya dari kiri atas.
  2. **5 pose per karakter**, ganti gambar per kejadian (bukan tulang/rig): `01_standby`, `02_serang`, `03_kena`, `04_jurus`, `05_kalah`. Gerak halus (napas, gepeng, goyang, terbang kertas) dibuat dengan kode/tween.
  3. PNG transparan 1024x1024, kaki di garis dasar yang sama, ukuran badan konsisten antar pose.
  4. Bentuk bulat, lucu, ramah semua umur. Pipi merah muda, mata besar. Musuh tidak seram.
  5. Orisinal: motif Nusantara umum (batik kawung/parang, kotak sarung, candi, joglo), bukan karakter dari game/film lain.
- **Palet:** kertas krem `#f4ecdc` (dasar), garis potong `#4a2812`-ish (coklat hangat, tidak pernah hitam), bayangan `#5a3a1e` 35-45%. Tuyul kulit `#e5c8b2` + sarung biru `#33435c`. Genderuwo bulu `#6e5a4c`, muka `#cfae8c`, mata amber `#f2b33d`, sarung kotak merah `#7b3a46`, gembok kuningan. Buto kulit hijau giok `#8fb26e`, rambut ikal ungu tua `#3b3350`, mahkota/emas `#e2ae45`, kain merah `#a8392e`, hidung merah, gada kayu. Langit `#9fc9dc` ke `#f3e2bd`, rumput `#a9b06e`/`#9cb866`, jalan pasir `#e3cd98`, gunung biru keabu `#7f8db0`.
- **UI** juga kertas: panel karton krem dengan tepi potong dan bayangan pendek, ubin huruf seperti kartu kertas tebal. Font Baloo 2 (OFL) tetap.
- **Tidak** pixel art, **tidak** 3D sungguhan, **tidak** gaya vektor mengkilap lama. Style board lama (https://claude.ai/artifact/CUVxjwW8HE5oGua4BeWTK8) hanya acuan susunan layar, bukan gaya.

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
- `Editor/TuyulAIBuilder.cs` — menu **Game Word Block > Buat Prefab Tuyul AI**: ambil `Art/TuyulAI/tuyul.psb`, pasang pivot per bagian, simpan `Prefabs/TuyulAI.prefab` (pakai `TuyulRig`). **Tuyul yang dipakai sekarang.**
- `Art/TuyulAI/tuyul.psb` — tuyul baru Krita AI, 11 layer (ear_L/R, leg_L/R, body, head, eye_L/R, tile, hand_L/R). Sumber di `ArtSource/tuyul/` (`parts/`, `tuyul.psd`, `tuyul_final_full.png`).
- `ArtSource/tuyul_papercraft/` — **tuyul resmi** (5 pose kertas, Gemini). `ArtSource/papercraft/` — konsep Genderuwo/Buto, background battle 5 layer, mockup peta Bab 1 (Claude).
- `Art/Tuyul/`, `Art/TuyulAI/`, `Prefabs/Tuyul*.prefab`, `TuyulRig.cs`, `Tuyul*Builder.cs` — gaya lama (vektor / Krita AI). Masih dipakai sampai TASK-004 selesai, sesudah itu jangan dipakai lagi (jangan dihapus tanpa izin Terra).
- `Resources/kata.txt` — 78.058 kata (huruf a-z, 3-16 huruf), dari za/id-wordlist (Public Domain). Belum difilter kata kasar/nama diri.
- `Scenes/Main.unity` — scene utama.
- `ArtSource/papercraft/dunia/peta_jawa/` — peta Bab 1 dari garis pantai Jawa asli (Natural Earth, public domain): 3 lembar dasar 1440x1920, `peta_jawa_data.json` (node + posisi), mockup HP. Sumber `ArtSource/papercraft/source/java_map.js` + `j.html`.
- `tools/balance_banten.py` — simulasi run Banten 6 stage + efek kotak bumbu (memakai `balance_sim.py`). Angka musuh Banten di TASK-008 berasal dari sini.
- `tools/balance_sim.py` — simulasi balancing (Python + numpy, di luar Unity) yang meniru aturan `BattleLogic.cs` dengan kamus asli. Kalau angka di `BattleLogic.cs` berubah, ubah juga di sini.

## Langkah berikutnya
Pilot Banten (2026-12-13), urutan:
1. **TASK-007** (`tasks/TASK-007-art-banten.md`): art Banten (badak, banteng, Si Kapuk & Si Kumbang, Topeng Senyap, latar, ikon, peta, komik bisu).
2. **TASK-008** (`tasks/TASK-008-run-banten-kotak-bumbu.md`): logika run 6 stage, 12 efek, hadiah, item, tas pusaka, simpan progres, tingkat serangan. Boleh paralel dengan TASK-007 memakai placeholder.
3. **TASK-009** (`tasks/TASK-009-layar-banten.md`): komik bisu, peta Banten, Tas Pusaka, Kartu Provinsi + Album.

Sebelumnya:
Pilot Bab 1 Tanah Jawa (TASK-003 s.d. TASK-006) sudah selesai! Menunggu arahan / review Terra & Claude untuk tahap berikutnya (mis. filter daftar kata, audio kertas, build APK uji coba, atau fitur roguelike lanjutan).

Selesai sebelumnya:
- **TASK-006** (`tasks/TASK-006-peta-pilot-jawa.md`): layar peta Jawa asli (3 lembar 1440x1920 + JSON) + alur run pilot lengkap.
- **TASK-005** (`tasks/TASK-005-balancing-pusaka.md`): angka balancing baru + 3 pusaka + layar Pilih Pusaka.
1. **TASK-003** (`tasks/TASK-003-karakter-kertas.md`): Genderuwo, Buto, dan pahlawan dalam 5 pose kertas, cara sama dengan tuyul.
2. **TASK-004** (`tasks/TASK-004-pasang-kertas-unity.md`): pasang semua karakter kertas, background 5 layer, dan UI kertas di Unity.
3. Setelah itu: tuning balance, layar peta Bab 1 (acuan `ArtSource/papercraft/dunia/peta_bab1_jawa_mockup.png`).

## Aturan kerja bersama
- **Jangan bekerja bersamaan dengan Claude.** Satu agen saja per sesi; Terra yang menentukan giliran.
- **Mulai: `git pull`** dari `origin` (repo `TerraRome/bookworm-indo`, branch `main`), lalu **buat branch sendiri** untuk setiap implementasi fitur/task baru (mis. `gemini/<nama-task>` atau `claude/<nama-task>`), jangan commit langsung ke `main`. Selesai: tulis catatan di Log kerja di bawah.
- Commit kecil dan sering, pesan jelas. **Commit/push hanya kalau Terra meminta.**
- Jangan commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj` (sudah di `.gitignore`).
- PNG di `Art/Tuyul/` disimpan sebagai blob git biasa (bukan LFS), karena Claude di cloud tidak bisa mengakses LFS. Pakai pola yang sama untuk art kecil baru (tambahkan `.gitattributes` serupa di foldernya).
- Jangan hapus atau ganti nama file/aset tanpa alasan; Unity bergantung pada file `.meta`.
- Pastikan tidak ada error di Console dan `SelfCheck` lulus sebelum menyelesaikan sesi.

## Status git (per 2026-12-05)
`origin/main` = `ffc66b0` (3 Des). Di laptop, perubahan sesudahnya **belum di-commit**: `BattleGame.cs` versi uGUI, `Art/Tuyul/`, `TuyulBuilder.cs`, `TuyulRig.cs`, `Prefabs/Tuyul.prefab`. Branch `claude/project-thread-qbgp9u` berisi sumber tuyul yang sama. Minta Terra commit dulu sebelum pull/push pertama supaya tidak bentrok.

## Log kerja

- 2026-12-13 — Claude: wawancara desain dengan Terra untuk game penuh se-Indonesia (7 region, 38 provinsi). Bagian "Desain yang sudah dikunci" 5, 6, 9 diperbarui, ditambah "Desain se-Indonesia". Pilot diganti jadi Banten. Ditambah `tasks/TASK-007..009` dan `tools/balance_banten.py`. Tidak ada perubahan kode Unity.
Tambahkan entri paling baru di atas: tanggal, agen, apa yang diubah, file, apa yang belum selesai.

- 2026-12-20 — Claude (orkestrator) + Gemini (coder via agy): **TASK-008** run Banten di branch `gemini/task-008` (belum push/merge).
  - **Logika murni** `Scripts/BattleLogic.cs`: kotak bumbu 12 efek + KumpulTenaga (`Effect`), `EnemyAction {Attack, Debuff, Smash}`, ubin `Cracked`/`Fog`, `DamagePreview()` dengan alasan (retak/perisai/kebal), `PusakaId.GolokCiomas`, 9 `Berkah`, 3 `ItemId` (`UseItem` tanpa makan giliran, maks 1/giliran). Semua angka di tabel konstanta. Pilot Jawa lama tetap jalan (tidak ditampilkan).
  - **Baru**: `Scripts/RunLogic.cs` (ProvinsiData/MusuhData, SaveData + sabuk maks 3, `RollRewards`, `BantenRun`), `Scripts/SaveStore.cs` (PlayerPrefs `rapal_save_v1` + JsonUtility), `Resources/provinsi/banten.json`.
  - **UI** `Scripts/BattleGame.cs`: tombol MAIN memulai run Banten 6 stage; layar hadiah 3 pilihan + buang item saat sabuk penuh; sabuk 3 slot di battle; overlay retak/kabut; telegraph nama lore + chip buff; 4 tingkat serangan (Sentil/Tebas/Hantam/RAPAL!) + kilat ungu huruf langka; Topeng Senyap placeholder robek + hewan lari bebas; layar BANTEN BEBAS + Golok. `Scripts/PaperPuppet.cs`: `RunOff`, `SetBaseTint`, opsi `Hit`.
  - **Keputusan Terra**: item sabuk habis saat dipakai, tetap tersimpan antar run (`SaveData.ItemsConsumedOnUse`). Loadout otomatis membawa semua pusaka (maks 3); layar pilih loadout di TASK-009.
  - **Verifikasi**: compile bersih (hanya warning lama `LetterGrid.cs:20`), SelfCheck lulus ("... Banten (12 efek + run + simpan) lulus."). Uji Play: bebaskan musuh -> layar hadiah -> item tersimpan di save; menang stage 6 -> save berisi GolokCiomas dan banten di provinsiBebas/kartu. Screenshot `Captures/banten_battle.png`, `banten_hadiah.png`, `banten_bebas.png`.
  - **Belum**: musuh masih placeholder (badak/elite = Genderuwo, banteng = Tuyul, Kapuk & Kumbang = Buto, topeng prosedural) sampai art TASK-007. Heal antar stage Banten (10) belum disetel ulang di `tools/balance_banten.py` (tugas Claude). Mode debug masih menulis rekor damage lama ke PlayerPrefs.

- 2026-12-06 — Gemini (Antigravity): Menyelesaikan **TASK-006 (`tasks/TASK-006-peta-pilot-jawa.md`)**: layar peta pilot "Bab 1: Tanah Jawa" (bentuk pulau Jawa asli) dan alur run pilot roguelike lengkap. Belum commit/push sesuai instruksi Terra.
  - **Aset diimpor**:
    - `Assets/_Game/Art/Paper/Peta/peta_jawa_dasar_1..3.png` (3 lembar terpisah 1440x1920, Sprite Single, Max Size `2048`, Android `ASTC_6x6`, tanpa mipmap, blob git biasa mengikuti `Art/Paper/.gitattributes`).
    - `Assets/_Game/Resources/peta_jawa_data.json` (salinan langsung dari `ArtSource/papercraft/dunia/peta_jawa/peta_jawa_data.json`, dibaca lewat `JsonUtility` tanpa hardcode posisi node).
    - `Assets/_Game/Editor/PaperAssetBuilder.cs`: ditambah menu **Game Word Block > Impor Peta Jawa (TASK-006)** dan penyambungan otomatis `mapTileSprites` ke `BattleGame` di `Assets/_Game/Scenes/Main.unity`.
  - **Kode ditambah / diubah**:
    - `Assets/_Game/Scripts/MapScreen.cs` (baru): layar peta papercraft pada Canvas yang sama — `ScrollRect` horizontal elastis (3 lembar peta berjajar, skala ikut tinggi layar, auto-scroll halus 0,4 dtk ke node aktif), 11 node dari JSON (node pilot 1/2 krem besar & 3 merah BOS berkilau pita emas berdenyut saat aktif, selesai = emas `#e2ae45` + centang kertas, terkunci = abu krem + gembok kuningan dengan toast kertas `"Segera hadir"`), pita nama tempat di bawah node, musuh `PaperPuppet` idle di dekat node pilotnya (hilang dengan `Defeat()` setelah kalah), Jaka "Jek" berdiri di node aktif dan melompat 0,8 dtk ke node berikutnya saat terbuka, pita judul tetap `"Bab 1: Tanah Jawa"`, tombol menu jeda peta (`Lanjut`, `Ulang run`, `Ke Judul`), peta mini interaktif dengan kotak merah penunjuk viewport (ketuk/geser untuk loncat; sembunyi otomatis di layar pendek), dan strip HUD bawah (HP Jek + 3 slot pusaka ringkas). Zero-alloc di `Update()`.
    - `Assets/_Game/Scripts/BattleLogic.cs`: ditambah `PrepareForBattle()` untuk mereset papan 4x4 dan kocok gratis Gasing Turbo saat memulai pertarungan baru dari peta tanpa menghapus HP/pusaka run.
    - `Assets/_Game/Scripts/BattleGame.cs`: alur run pilot penuh `Judul -> Peta -> Battle Tuyul -> Pilih Pusaka -> Peta (node 1 selesai, Jaka lompat ke Borobudur) -> Battle Genderuwo -> Pilih Pusaka -> Peta -> Battle Buto -> Layar Menang ("Main lagi" / "Ke Peta")`; kalah di mana pun -> `"Coba lagi"` mulai run baru dari node 1 (HP penuh, pusaka kosong); Android Back di Battle = menu jeda, di Peta = kembali ke Judul. `SelfCheck()` ditambah validasi `peta_jawa_data.json` (4320x1920, 11 node, 3 node pilot). `DebugShowScreen` ditambah mode `peta_awal` dan `peta_boss`.
  - **Verifikasi** (Unity 6000.6.11f1, Play Mode): compile bersih, Console 0 error/warning, `SelfCheck()` lulus (`RAPAL! siap: 63724 kata dimuat, cek aturan, balancing baru, 3 pusaka, dan peta Jawa lulus.`). Interaksi diuji langsung di Play Mode: ketuk node terkunci -> toast `"Segera hadir"`, ketuk node 1 -> masuk battle Tuyul, ketuk minimap -> scroll loncat ke Jawa Timur, kalah + run baru -> HP 100/100, pusaka 0, stage 1. Screenshot `Captures/peta_awal.png` dan `Captures/peta_boss.png` diinspeksi visual.
  - **Catatan**: Aset di `ArtSource/papercraft/dunia/peta_jawa/` tidak diubah. Tidak ada commit/push.

- 2026-12-06 — Gemini (Antigravity): Menyelesaikan **TASK-005 (`tasks/TASK-005-balancing-pusaka.md`)**: angka balancing baru, 3 pusaka, layar Pilih Pusaka. Belum commit/push sesuai instruksi Terra.
  - **`Assets/_Game/Scripts/BattleLogic.cs`** (tetap tanpa UnityEngine): semua angka di tabel konstanta di atas kelas (`IntermissionHeal=25`, `FireMultiplier`, `HealTileAmount`, `SmashMultiplier`, `KerisDamageMultiplier`, dst.) + `PilotEnemies` (Tuyul 45/4/Nyolong Dikit tiap 2, Genderuwo 80/6/Ghosting tiap 3, Buto 130/7/kumpul tiap 4, Full Smash 3x=21). `LengthBonus` baru (5:2.0 6:2.5 7:3.0 8:3.5, +0.5/huruf). Ditambah `PusakaId`, `Battle.Pusaka`, `PlayerMaxHp` jadi field instance (`BasePlayerMaxHp=100`; konstanta lama `PlayerMaxHp` dihapus), `AddPusaka()`, `AvailablePusaka()`, `FreeShufflesLeft`, `LastShuffleWasFree`, `PusakaName/Description`. Keris x1.25 setelah api (kata 5+). Lontar HP maks +20 dan sembuh 20. Gasing: 2 kocok gratis per pertarungan (direset tiap musuh baru, musuh tidak bergerak).
  - **`Assets/_Game/Scripts/BattleGame.cs`**: baris pusaka 3 slot asli (ikon + nama; ketuk slot = tooltip kertas, tutup otomatis 3,8 dtk), layar **Pilih Pusaka** (`ShowPusakaPicker(subtitle, callback)`, dipanggil setelah Tuyul dan Genderuwo kalah, tanpa tombol lewati; bisa dipakai ulang TASK-006), badge angka sisa kocok gratis + tulisan GRATIS di tombol Acak, 3 ikon prosedural baru (keris diperbarui, Lontar, Gasing; ikon gong lama dihapus), rumus damage menampilkan `x1.25` saat Keris aktif, HP bar memakai `PlayerMaxHp`. Teks: judul layar "RAPAL!", label "JEK x/y", telegraph "Nyolong Dikit!" / "Ghosting!" / "Siap-siap Full Smash..." / "AWAS: Full Smash! (21)", log musuh pakai nama baru, tip kalah di Buto kalau kata terpanjang <= 4 huruf: "Buto cuma takut kata 5+ huruf!". Pusaka hilang karena `StartStage()` membuat `Battle` baru. `DebugShowScreen` ditambah mode `pusaka_pilih` dan `pusaka_battle`.
  - **SelfCheck()** diperbarui: angka musuh, `LengthBonus(3..8)`, Lontar (60 -> max 120, HP 80), Keris (5 huruf = round(x*1.25), 4 huruf tetap), Gasing (2 kocok gratis tidak ubah HP/giliran musuh, ke-3 memajukan), tidak ada pusaka ganda dan maks 3.
  - **Verifikasi** (Unity 6000.6.11f1, Play Mode): compile bersih, Console 0 error/warning, `SelfCheck` lulus ("RAPAL! siap: 63724 kata dimuat, ..."). Alur nyata diuji: kata MAKAN membunuh Tuyul lewat `OnAttack` -> Pilih Pusaka muncul -> pilih Lontar -> HP 120/120, lanjut ke Genderuwo. Tip Buto di layar kalah terverifikasi. Screenshot `Captures/pusaka_pilih.png` dan `Captures/pusaka_battle.png` (Keris + Gasing terisi, badge kocok `2`) diinspeksi visual. `tools/balance_sim.py` sudah cocok dengan angka ini, tidak diubah.
  - **Catatan untuk Claude/Terra**: (1) Jumlah kata kamus di SelfCheck kini 63.724 (bukan 78.035) karena `Resources/kata.txt` sudah berubah di luar task ini; tidak disentuh di sini. (2) Damage Keris memakai `Math.Round` bawaan (pembulatan ke genap, mis. 12,5 -> 12). (3) Ganti nama di UI hanya yang disebut task (judul, label Jek, jurus, pusaka); tombol "SERANG!"/"Acak" dan ubin belum diganti. (4) Rasa main Gasing belum dinilai (simulasi memang menganggapnya lemah); angka tidak diubah. (5) Pilot masih memakai satu kali `StartStage()` untuk seluruh run; alur peta (TASK-006) belum ada.

- 2026-12-06 — Claude: Keputusan Terra: **tanpa XP/level**, progres hanya pusaka, nanti roguelike; peta Bab 1 ikut **bentuk Jawa asli**, pilot 3 node. Desain #5 dan #6 di atas diperbarui. Ditambah `tasks/TASK-005-balancing-pusaka.md` (angka baru dari simulasi + 3 pusaka + layar Pilih Pusaka), `tasks/TASK-006-peta-pilot-jawa.md`, `tools/balance_sim.py`, `ArtSource/papercraft/dunia/peta_jawa/` (peta dasar 3 lembar, data node, mockup), `ArtSource/papercraft/source/java_map.js` + `j.html`. Nama kerja dari Terra dipakai di task: RAPAL!, Jaka "Jek", Nyolong Dikit / Ghosting / Full Smash, Keris Aksara / Lontar Anti-Lowbat / Gasing Turbo. Tidak ada perubahan kode Unity.

- 2026-12-06 — Gemini (Antigravity): Menyelesaikan **TASK-004 (`tasks/TASK-004-pasang-kertas-unity.md`)**: mengganti seluruh visual pilot (Layar Judul, Battle, Menang, Kalah, dan Jeda) di Unity ke **gaya papercraft** penuh dengan 4 karakter kertas (5 pose), background arena 5 lapis parallax, dan UI karton kertas.
  - **File ditambah / diubah**:
    - `Assets/_Game/Art/Paper/` (`.gitattributes` blob git biasa non-LFS):
      - `Tuyul/`, `Genderuwo/`, `Buto/`, `Hero/`: 20 PNG cutout (`standby`, `serang`, `kena`, `jurus`, `kalah`) hasil symmetric union-crop (margin transparan dipangkas, pivot bottom-center `0.5, 0.015`, Max Size `512`, Android `ASTC_6x6`) + 4 Sprite Atlas (`TuyulAtlas.spriteatlasv2`, `GenderuwoAtlas.spriteatlasv2`, `ButoAtlas.spriteatlasv2`, `HeroAtlas.spriteatlasv2`).
      - `Arena/`: 5 layer background (`bg_1_langit.png` s.d. `bg_5_depan.png`, Max Size `1024`, Android `ASTC_6x6`).
    - `Assets/_Game/Scripts/PaperPuppet.cs`: komponen ganti 5 pose (`Standby, Serang, Kena, Jurus, Kalah`) dengan "kedip" kartu kertas (`scaleX 1 -> 0.85 -> 1` dalam `0,08` dtk), bayangan kertas (`#5a3a1e` alpha `35%`, offset `(+6, -8)` px, tanpa blur real-time) + bayangan elips tanah, idle napas (`1.00–1.02`) & goyang `±1,5°`, `Attack()`, `Hit()` (gepeng + goyang + pool 4 serpihan kertas terbang zero-alloc), `Special()`, `Defeat()` (pose kalah lalu rebah seperti kartu dan memudar), dan `SetTelegraphPose()`.
    - `Assets/_Game/Scripts/PaperButtonPress.cs`: efek tombol kertas turun saat ditekan dan bayangan mengecil (bukan glow), zero-alloc.
    - `Assets/_Game/Editor/PaperAssetBuilder.cs`: menu **Game Word Block > Bangun Aset & Prefab Kertas** (impor sprite, bangun 4 SpriteAtlas, bangun 4 prefab, sambungkan referensi ke `Main.unity`).
    - `Assets/_Game/Prefabs/Paper/`: `Tuyul.prefab`, `Genderuwo.prefab`, `Buto.prefab`, `Hero.prefab`.
    - `Assets/_Game/Scripts/BattleGame.cs` & `Assets/_Game/Scenes/Main.unity`: background 5 lapis (crop dari atas langit tanpa gepeng, parallax 2/4/6/10 px saat serang/getar, Layer 5 pohon kelapa di depan karakter), pemasangan 4 prefab `PaperPuppet` (Pahlawan `x=26%`, Musuh `x=74%`, pergantian pose saat serang/kena/jurus/telegraph/kalah/menang), latar kertas krem `#efe6d4` bertekstur tile `256×256` dibuat sekali, panel karton `#f4ecdc` 9-slice tepi `#6a4524` + kilau kiri atas + bayangan pendek, pita judul kertas berekor merah gaya `peta_bab1_jawa_mockup.png`, pita HP hijau `#7fb05a` & merah `#c4473a`, ubin kartu kertas (api berpotongan nyala, sembuh hijau daun, terkunci bergembok kuningan), dan layar kalah bertema kertas malam + bulan sabit.
    - Screenshot verifikasi `1080×1920`: `Captures/paper_judul.png`, `Captures/paper_battle.png`, `Captures/paper_menang.png`, `Captures/paper_kalah.png`.
  - **Cara render karakter yang dipilih**: **uGUI `Image` langsung di dalam Canvas `ScreenSpaceOverlay`** (menggantikan kamera kedua & `RenderTexture EnemyStudio`). Alasan: Layer 5 (`bg_5_depan.png`, pohon depan) bisa langsung berada di depan karakter hanya lewat urutan hierarki UI, piksel 1:1 tajam tanpa blur sampling RenderTexture, hemat memori & draw call (nol kamera tambahan) untuk HP Android murah, dan bayangan kertas `#5a3a1e` selalu sinkron per pose tanpa blur real-time.
  - **Verifikasi**: Compile bersih, Console 0 error, `SelfCheck()` lulus (`78035 kata dimuat, cek aturan dan statistik lulus`), 7 instance `PaperPuppet` terverifikasi memiliki 5 sprite lengkap dan semua metode (`Attack/Hit/Special/Defeat`) jalan tanpa exception, serta ke-4 screenshot `paper_*.png` (plus pratinjau Genderuwo & Buto jurus) diinspeksi visual. `BattleLogic.cs` dan aset gaya lama (`TuyulAI`, `Tuyul`) tidak diubah/dihapus.
  - **Di luar lingkup / belum dikerjakan**: Peta Bab 1, pusaka aktif, XP/level, audio, iklan, dan build APK. Belum commit/push sesuai instruksi Terra.

- 2026-12-06 — Gemini (Antigravity): Menyelesaikan **TASK-003 (`tasks/TASK-003-karakter-kertas.md`)**: membuat **Genderuwo**, **Buto (boss Bab 1)**, dan **Pahlawan (Penjaga Kata)** masing-masing 5 pose papercraft (`01_standby`, `02_serang`, `03_kena`, `04_jurus`, `05_kalah`) dengan `paperkit-2d.js` mengikuti gaya & palet `tuyul_papercraft.js` serta konsep Claude di `ArtSource/papercraft/konsep/`.
  - **File ditambah**:
    - `ArtSource/genderuwo_papercraft/`: `genderuwo_papercraft.js`, `index.html`, `export_assets.mjs`, `cutouts/genderuwo_01_standby.png` s.d. `genderuwo_05_kalah.png` (5 PNG transparan 1024×1024), `genderuwo_papercraft_sheet.png`.
    - `ArtSource/buto_papercraft/`: `buto_papercraft.js`, `index.html`, `export_assets.mjs`, `cutouts/buto_01_standby.png` s.d. `buto_05_kalah.png` (5 PNG transparan 1024×1024), `buto_papercraft_sheet.png`.
    - `ArtSource/hero_papercraft/`: `hero_papercraft.js`, `index.html`, `export_assets.mjs`, `cutouts/hero_01_standby.png` s.d. `hero_05_kalah.png` (5 PNG transparan 1024×1024, menghadap kanan), `hero_papercraft_sheet.png`.
    - `ArtSource/papercraft/build_keluarga_kertas.mjs` dan `Captures/keluarga_kertas.png` (Tuyul, Pahlawan, Genderuwo, Buto standby berjajar pada garis dasar yang sama sesuai proporsi tinggi `1,0x / ~1,12x / ~1,4x / ~1,7x`).
  - **Catatan skala untuk TASK-004 (Unity)**: Semua 15 PNG baru berukuran 1024×1024 transparan dengan garis dasar kaki konsisten di sekitar `y ≈ 936–948 px` (seragam dengan Tuyul resmi `y = 936 px`) dan tanpa potongan tepi (`0 warning`). Rasio `worldFrame` per 1024 px: Tuyul `5.25`, Pahlawan `6.50`, Genderuwo `8.10`, Buto `10.20` — sehingga saat dipasang di Unity cukup memakai rasio tinggi tampilan tersebut (misal skala `1.00 / 1.24 / 1.54 / 1.94` pada rect 1024×1024) agar tinggi figur tepat `1,0x / ~1,12x / ~1,4x / ~1,7x` dan ketebalan garis potong identik.
  - **Belum diubah / belum selesai**: Tidak mengubah file tuyul resmi maupun kode Unity (`BattleGame.cs` baru akan dipasang di TASK-004). Belum commit/push sesuai instruksi Terra.

- 2026-12-06 — Claude: **Gaya art diganti ke papercraft untuk semua visual** (keputusan Terra). Tuyul kertas 5 pose buatan Gemini dipilih Terra sebagai tuyul resmi. Bagian "Gaya art", "Struktur", "Langkah berikutnya" di file ini diperbarui. Ditambah `ArtSource/papercraft/` (konsep Genderuwo + Buto, background battle 5 layer `dunia/bg_battle_layers/`, `dunia/bg_battle_full.png`, `dunia/battle_preview_tuyul.png`, `dunia/peta_bab1_jawa_mockup.png`, sumber). TASK-001/002 ditandai selesai (gaya lama); task baru TASK-003 dan TASK-004. Tidak ada perubahan kode Unity.

- 2026-12-06 — Gemini (Antigravity): Instal skill `xikhar/papercraft` (di `H:\agent-skills\papercraft`, terdaftar global via `~/.gemini/config/plugins.json`) dan membuat eksperimen 5 aset pose Tuyul bergaya **die-cut cardstock papercraft** memakai mesin prosedural `paperkit-2d.js` (terinspirasi proporsi/palet `ArtSource/tuyul/tuyul_final_full.png` + referensi acuan `raw/tuyul_01_standby.jpg`).
  - **File ditambah**: `ArtSource/tuyul_papercraft/cutouts/tuyul_01_standby.png` s.d. `tuyul_05_kalah.png` (5 PNG transparan 1024×1024 dengan skala & garis dasar seragam), `ArtSource/tuyul_papercraft/tuyul_papercraft_sheet.png` (lembar pratinjau 5 pose), `ArtSource/tuyul_papercraft/tuyul_papercraft.js`, `index.html`, `export_assets.mjs`, `raw/tuyul_01_standby.jpg`.
  - **Catatan untuk Claude**: Hanya aset sumber eksperimen di `ArtSource/tuyul_papercraft/`; aset aktif Unity (`Assets/_Game/Prefabs/TuyulAI.prefab` dan gaya art final di `AGENTS.md`) tidak diubah. Belum commit/push.
- 2026-12-05 — Gemini (Antigravity): Menyelesaikan seluruh checklist **TASK-001 (Layar Battle 2D Vektor Toon)** dengan **`Prefabs/TuyulAI.prefab`**.
  - **File diubah / ditambah**:
    - `Assets/_Game/Scripts/BattleGame.cs`: mengganti prefab musuh dari `Tuyul.prefab` ke **`Prefabs/TuyulAI.prefab`** (mempertahankan skala dasar `0.45` prefab saat scaling Genderuwo/Buto, menaikkan `RenderTexture` off-screen ke `448x448` depth 16-bit agar detail Krita AI tajam dan posisi kaki pas di atas bayangan tanah); melengkapi baris pusaka statis 3 slot sesuai mockup (ikon **Keris** + **Gong** prosedural ringan bertanda `Segera` dan slot **Pusaka 3** bergaris putus-putus); menambahkan cahaya halo berdenyut pada ubin api (`TileKind.Fire`), denyut halus pada teks telegraph jurus musuh, dan efek kedip putih + gepeng singkat (`EnemyHitFlashRoutine`) saat `TuyulAI` terkena damage; memperbaiki tinggi `GridHolder`/`Board4x4` (`176x162`, gap `22`) agar tidak pernah tumpang tindih dengan baris pusaka.
    - `Assets/_Game/Scenes/Main.unity`: memperbarui referensi `BattleGame.enemyPrefab` ke `Assets/_Game/Prefabs/TuyulAI.prefab`.
    - `Captures/battle_toon.png` (screenshot wajib TASK-001), serta pembaruan `Captures/pilot_judul.png` dan `Captures/pilot_battle.png` memakai `TuyulAI.prefab`.
  - **Integrasi `TuyulAI.prefab` di Canvas Overlay**: tetap memakai **RenderTexture (`448x448`, depth 16-bit, AA 2x) + kamera ortografik off-screen (`EnemyStudio`) -> `RawImage`** di arena uGUI. Alasan: sprite 2D cutout dengan 11 layer PSB tidak tertutup `ScreenSpaceOverlay`, tidak bentrok sorting order dengan efek huruf terbang/floating damage/popup, posisi kaki selalu akurat di semua rasio layar portrait (9:16 hingga 9:20), dan hemat performa di HP Android murah.
  - **Verifikasi**: Compile bersih, Console tanpa error, `SelfCheck()` lulus (`78035 kata dimuat, cek aturan dan statistik lulus`), seluruh 7 animasi TASK-001 diuji langsung saat Play Mode (memainkan kata 6 huruf `EBENUM` -> pahlawan menerjang, 6 huruf terbang, `TuyulAI` `Hit()` + kedip putih + percikan, damage `-22` melompat, gelembung reaksi, ubin baru jatuh + ubin api menyala berdenyut muncul, `TuyulAI` `Attack()` mengurangi HP pemain ke `95/100`), screenshot diinspeksi visual.
  - **Belum selesai / masih placeholder**: Pahlawan masih prosedural vektor 2D toon di kode (belum PNG terpotong + `HeroRig` di `Art/Hero/`); Genderuwo & Buto masih memakai `TuyulAI.prefab` dengan tint & skala; baris pusaka masih statis (`Segera`) karena sistem pusaka belum masuk lingkup TASK-001. Belum commit/push.
- 2026-12-05 — Claude: tuyul baru dari Krita AI (Terra pilih a1, kulit krem). Bagian di `ArtSource/tuyul/parts/`, `Art/TuyulAI/tuyul.psb` (PSD dari Krita, diganti nama), `Editor/TuyulAIBuilder.cs` (menu Buat Prefab Tuyul AI), `Prefabs/TuyulAI.prefab`; `TuyulRig.cs` lengan jadi opsional. Rig pivot + animasi kode, dites di Play (Captures/tuyulAI_*). Belum: pasang di layar battle (TASK-001), belum commit. Server AI Krita ada di C: (~9 GB).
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
