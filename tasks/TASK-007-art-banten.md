# TASK-007: Art pilot Banten (papercraft)

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-13
- **Status:** selesai 2026-12-20 di branch `gemini/task-007` (belum merge), hasil di `ArtSource/banten/`. TASK-009 butuh hasil task ini.
- **Baca dulu:** `AGENTS.md` (bagian Gaya art + "Desain se-Indonesia"), dokumen desain https://claude.ai/artifact/1RYGLc3W2NFEJZcRRGSTot

## Keputusan Terra (2026-12-13)
- Pilot sekarang **1 provinsi: Banten**, 6 stage. Pilot Jawa 3 node (Tuyul, Genderuwo, Buto) diganti. Aset lama jangan dihapus, nanti dipakai di provinsi Jawa lain.
- **Hewan tidak boleh terlihat dilukai.** Hewan dan legenda yang dikuasai memakai **Topeng Senyap** (topeng kertas hitam milik entitas Sang Senyap). Kata pemain merobek topengnya. Saat menang, topeng robek dan hewan **bebas**, lari pulang dengan gembira. Pakai kata "bebaskan", bukan "kalahkan".
- Tempat, rumah adat, dan benda budaya digambar **terinspirasi**, tidak persis aslinya, dan tidak merusak citra Indonesia dan budayanya. Jangan menjiplak foto atau desain dari film/game lain.
- Lucu, ramah anak, satu keluarga dengan tuyul resmi (`ArtSource/tuyul_papercraft/`).

## 1. Karakter (5 pose, cara sama dengan TASK-003)
Folder baru `ArtSource/banten/`. Pose: `01_standby`, `02_serang`, `03_kena`, `04_jurus`, `05_bebas`. Pose 1-4 **memakai topeng**; pose 5 tanpa topeng, ekspresi senang/lega, potongan topeng robek jatuh.

| Karakter | Arah desain | Jurus (pose 04) |
|---|---|---|
| Badak jawa (bercula satu) | Bulat, kulit lipatan seperti lembaran karton abu kehijauan, cula kecil | "Seruduk Cula": menunduk menyeruduk |
| Banteng | Coklat kemerahan, "kaus kaki" putih di kaki, tanduk melengkung kecil | "Hentakan Kuku": menghentak tanah |
| Si Kapuk & Si Kumbang | **Satu kartu berisi dua macan**: Kapuk putih krem, Kumbang hitam kebiruan, berdiri berdampingan. Penjaga legenda Sultan Banten, jadi gagah tapi tetap lucu | "Auman Senyap" / "Bayang Hitam": dua-duanya mengaum, gelombang kertas |

- Topeng Senyap: kertas hitam arang `#2b2630` dengan retakan tipis ungu kusam, mata kosong berbentuk lengkung. Simpan juga **topeng terpisah** `topeng_senyap.png` (1024, transparan) dan 3 potongan robekan `topeng_robek_1..3.png` untuk animasi kode.
- Proporsi tinggi terhadap tuyul: badak ~1,3x, banteng ~1,4x, duo macan ~1,6x lebar.
- Elite = badak yang sama; **tidak perlu gambar baru** (warna lebih gelap + aura ungu dibuat dari kode).

## 2. Latar battle (5 lapis, 1080x720 seperti `bg_battle_layers`)
- `bg_ujungkulon_*`: hutan pantai Ujung Kulon (stage 1-5): pantai, pohon langkap/nipah, Gunung Payung samar.
- `bg_banten_lama_*`: **reruntuhan Banten Lama** untuk stage 6, malam senja. Terinspirasi: tembok bata merah rendah, gerbang, siluet menara masjid bergaya khas. Bukan salinan persis.

## 3. Ikon dan benda (512x512, transparan, gaya kartu kertas)
- Pusaka: `golok_ciomas.png` (golok bersarung kayu, ukiran sederhana), `keris_aksara.png` (kalau belum ada versi kertas).
- Item: `jamu_sehat.png` (Heal), `daun_sirih.png` (Purify), `sambal_pedas.png` (Double Damage).
- 8 ikon berkah kecil (256): `berkah_huruf_emas`, `berkah_api_pembuka`, `berkah_tameng_daun`, `berkah_napas_panjang`, `berkah_jamu_kunyit`, `berkah_mata_elang`, `berkah_lidah_tajam`, `berkah_kocok_gratis` (lihat TASK-008 untuk artinya).
- Efek ubin: `ubin_retak.png` (overlay retakan), `ubin_kabut.png` (overlay kabut kertas tisu).
- `rumah_sulah_nyanda.png`: rumah panggung beratap miring ke satu sisi, bambu dan ijuk, **terinspirasi**, untuk peta dan Kartu Provinsi saja (jangan dipakai sebagai arena pertarungan: rumah Baduy masih dihuni dan diatur adat).
- `tas_pusaka.png`: tas pengembara kain dengan banyak kantong (minimal 8 kantong terlihat), dipakai di layar Tas Pusaka.

## 4. Peta Banten
- Bentuk provinsi Banten dari garis pantai/batas asli (Natural Earth admin-1, public domain), 1 lembar 1080x1920 potret, laut, hutan, sawah, tanpa node/label.
- `peta_banten_data.json`: 6 node dengan `px`, `name`, `stage`. Usulan tempat (barat ke timur/utara): Ujung Kulon (1), Pulau Peucang (2), Tanjung Lesung (3), Pandeglang (4), Gunung Karang (5, elite), Banten Lama (6, penjaga). Rumah Sulah Nyanda kecil sebagai penanda provinsi di sekitar Lebak.

## 5. Komik bisu (4-6 panel, 1080x1350, **tanpa tulisan apa pun**)
Pesan yang harus tersampaikan: Nusantara ramai kata dan lagu, lalu Sang Senyap datang memakan kata, hewan dan legenda memakai topeng dan jadi liar, Jek menemukan huruf-huruf yang tersisa dan berangkat.
1. Desa Jawa ceria, orang bercerita, balon kata penuh huruf beterbangan.
2. Bayangan kertas hitam besar (Sang Senyap, siluet orisinal, bukan dewa/tokoh kepercayaan asli) menghisap huruf dari balon kata; balon kata jadi kosong.
3. Badak dan macan memakai Topeng Senyap, mata kosong.
4. Jek menemukan tumpukan ubin huruf yang bercahaya.
5. (opsional) Jek mengangkat ubin, huruf melindunginya.
6. (opsional) Jek berangkat menuju peta Banten.
Simpan juga **versi panel 6 berdialog** `komik_akhir_banten.png` dengan 1 balon kata berisi huruf kembali (tanpa teks bahasa; cukup simbol huruf) untuk ditampilkan saat Banten bebas.

## Batasan
Gratis, `paperkit-2d.js`, palet `AGENTS.md`. Semua PNG lewat skrip ekspor yang bisa diulang (seperti `export_assets.mjs`). Jangan ubah tuyul resmi.

## Selesai bila
- [x] 3 karakter x 5 pose + topeng terpisah + 3 robekan, ukuran dan garis dasar konsisten, lembar pratinjau `ArtSource/banten/banten_sheet.png`.
- [x] 2 latar 5 lapis, ikon pusaka/item/berkah/ubin, rumah Sulah Nyanda, tas pusaka.
- [x] Peta Banten + JSON 6 node.
- [x] 4-6 panel komik bisu + panel akhir.
- [x] Entri Log kerja di `AGENTS.md`. Commit/push hanya kalau Terra meminta (branch `gemini/task-007`).
