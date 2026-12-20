# TASK-008: Run Banten 6 stage, kotak bumbu efek, hadiah, item, tas pusaka (logika)

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-13
- **Status:** belum dikerjakan. Kerjakan sebelum TASK-009 (layar). Boleh pakai placeholder art sampai TASK-007 selesai.
- **Baca dulu:** `AGENTS.md`, dokumen desain https://claude.ai/artifact/1RYGLc3W2NFEJZcRRGSTot, simulasi `tools/balance_banten.py`.

## Keputusan Terra (2026-12-13)
- 1 run = 1 provinsi = 6 stage: stage 1-4 hewan biasa (2 jenis bergantian), stage 5 elite (hewan sama + 1 buff), stage 6 penjaga provinsi (legenda). Kalah = ulang provinsi dari stage 1. Menang = pusaka provinsi masuk tas **permanen**.
- Pilot = Banten. Pusaka awal **hanya Keris Aksara**. Lontar Anti-Lowbat dan Gasing Turbo **tidak lagi** pusaka awal (biarkan kodenya, jangan ditawarkan di pilot).
- Setelah menang di stage 1-5: **pilih 1 dari 3** (campuran berkah dan item). Berkah hanya berlaku sampai run selesai. Item disimpan **selamanya** di sabuk (maks 3); kalau penuh pemain harus buang 1 untuk ambil yang baru. Memakai item **tidak** menghabiskan giliran, maks 1 item per giliran.
- Tidak ada XP, level, mata uang, atau Jurus untuk pemain.
- Musuh **dibebaskan**, bukan dibunuh: HP musuh = bar **Topeng Senyap**. Semua teks: "Bebaskan", "Topeng robek!", bukan "Kalahkan/Mati".

## 1. Kotak bumbu (`BattleLogic.cs`, tetap tanpa UnityEngine)
Ganti `EnemyAction` tetap jadi efek data. Tiap musuh = serangan dasar + 1 debuff (diberi tanda dulu, tiap `every` giliran; giliran itu musuh tidak menyerang biasa) + 0-2 buff pasif. Kode **12 efek** sekali, walau pilot hanya memakai sebagian:

| Efek | Jenis | Aturan (angka awal, simpan di tabel konstanta) |
|---|---|---|
| Curi huruf | debuff | 1 ubin jadi kosong (Tuyul lama) |
| Kunci ubin | debuff | 2 ubin terkunci sampai kata 5+ huruf |
| Racun | debuff | 3 damage tiap giliran selama 3 giliran |
| Bisu | debuff | **1 ubin vokal** hilang (kosong) |
| Kabut | debuff | 3 ubin tertutup (huruf tak terlihat, tidak bisa dipilih) selama 2 giliran |
| Retak | debuff | 3 ubin retak; kata yang memakai ubin retak damage x0,6; ubin retak hilang saat dipakai |
| Acak paksa | debuff | papan dikocok (ubin terkunci tetap) |
| Perisai | buff | awal pertarungan musuh punya perisai 12 yang menyerap damage dulu |
| Regenerasi | buff | musuh pulih 3 HP tiap giliran |
| Amuk | buff | serangan x1,5 saat HP musuh < 50% |
| Kebal kata pendek | buff | kata 3-4 huruf damage 0 |
| Panggil teman | buff | tiap debuff dipakai, teman kecil ikut menyerang 2 damage selama 3 giliran |

Kumpul tenaga + Hantam (Buto) tetap ada sebagai debuff khusus. `Damage()`/`Submit()` harus menampilkan alasan damage turun (retak, perisai, kebal) supaya UI bisa memberi tahu pemain.

## 2. Data musuh dan provinsi (JSON, bukan hardcode)
`Resources/provinsi/banten.json`, dibaca `JsonUtility`. Provinsi lain nanti cukup tambah file.
```json
{ "id":"banten", "nama":"Banten", "region":"Jawa", "ibukota":"Serang",
  "pusaka":"GolokCiomas",
  "stages":["badak","banteng","badak","banteng","badak_elite","kapuk_kumbang"],
  "musuh":[
    {"id":"badak","nama":"Badak Jawa","hp":50,"atk":7,"debuff":"Retak","namaDebuff":"Seruduk Cula","every":3,"buff":["Perisai"],"namaBuff":["Kulit Baja"]},
    {"id":"banteng","nama":"Banteng","hp":45,"atk":8,"debuff":"KunciUbin","namaDebuff":"Hentakan Kuku","every":3,"buff":["PanggilTeman"],"namaBuff":["Kawanan"]},
    {"id":"badak_elite","nama":"Badak Jawa Bertopeng Tebal","hp":75,"atk":8,"debuff":"Retak","namaDebuff":"Seruduk Cula","every":2,"buff":["Perisai","Amuk"],"namaBuff":["Kulit Baja","Amuk"],"elite":true},
    {"id":"kapuk_kumbang","nama":"Si Kapuk & Si Kumbang","hp":110,"atk":9,"debuff":"Bisu|Kabut","namaDebuff":"Auman Senyap|Bayang Hitam","every":2,"buff":["Amuk"],"namaBuff":["Amuk"],"penjaga":true}
  ] }
```
`"Bisu|Kabut"` = bergantian setiap kali debuff dipakai. Angka ini hasil `tools/balance_banten.py` (pemain "manusia" + Keris menang 71%, pemula yang hanya kata 3-4 huruf hampir selalu kalah, mahir ~100%). Kalau angka diubah, ubah juga di skrip itu.

## 3. Pusaka
- Tambah `PusakaId.GolokCiomas`: **kebal Retak** (kata dengan ubin retak tidak berkurang) + kata 5+ huruf damage x1,10. Teks kartu: "Golok Ciomas: ubin retak tak mempan, kata 5+ huruf lebih tajam."
- Keris Aksara tetap (kata 5+ huruf x1,25).
- Tas pusaka (permanen): daftar pusaka yang dimiliki. Awal = [KerisAksara]. Loadout = maks 3 dipilih sebelum run.

## 4. Hadiah setelah stage 1-5
Tiap kemenangan tampilkan 3 pilihan: **2 berkah acak** (yang belum dimiliki di run ini) + **1 item acak**.

| Berkah | Efek (sampai run selesai) |
|---|---|
| Huruf Emas | 1 huruf langka acak (nilai >= 4) bernilai x2 |
| Api Pembuka | tiap pertarungan mulai dengan 1 ubin Api |
| Tameng Daun | serangan musuh pertama tiap pertarungan ditahan |
| Napas Panjang | +15 HP maksimum (dan +15 HP sekarang) |
| Jamu Kunyit | +5 HP setiap kata 5+ huruf |
| Mata Elang | kebal Kabut |
| Lidah Tajam | kata 4 huruf +20% damage |
| Kocok Gratis | 1 kocok gratis tiap pertarungan |
| Air Kelapa | langsung pulih 30 HP (boleh muncul berulang) |

| Item (sabuk, maks 3, permanen) | Efek |
|---|---|
| Jamu Sehat | pulih 30 HP |
| Daun Sirih | Purify: hapus semua debuff, ubin retak/kabut/terkunci/kosong kembali normal |
| Sambal Pedas | kata berikutnya damage x2 |

- Antar stage juga pulih otomatis **+10 HP** (ganti `IntermissionHeal` 25 untuk run Banten). Simulasi memakai +20 sebagai perkiraan (+10 + hadiah pulih); setelah fitur jalan, Claude akan menyetel ulang.
- Sabuk penuh: layar hadiah meminta pilih item yang dibuang (atau batal ambil).

## 5. Tingkat serangan Jek (reaksi, bukan sistem baru)
`BattleGame.cs`: serangan pemain beda per panjang kata, pakai pose `serang` yang ada + efek kertas dari kode:
- 3-4 huruf **Sentil**: huruf kecil dilempar, musuh tersentak.
- 5 huruf **Tebas**: huruf jadi pedang kertas, getar layar ringan.
- 6-7 huruf **Hantam**: tornado kertas, musuh terpental, ubin spesial muncul.
- 8+ huruf **Rapal!**: tulisan "RAPAL!" besar, jeda singkat (hit-stop ~0,15 dtk), konfeti kertas.
- Ada huruf langka (Q, X, Z, V, F, J, W, C) di kata: serangan diberi warna kilat ungu.
- Setiap serangan merobek sedikit Topeng Senyap; saat HP 0 tampilkan potongan topeng (`topeng_robek_*`) jatuh, lalu pose `05_bebas` dan hewan berlari keluar layar.

## 6. Simpan progres
`PlayerPrefs` + JSON (satu kunci `rapal_save_v1`): pusaka dimiliki, isi sabuk item, provinsi yang sudah bebas, kartu provinsi, sudah lihat komik pembuka. Tulis atomik (bangun string dulu, baru `SetString` + `Save`). Ada versi `v` untuk migrasi nanti.

## Batasan
- Logika di `BattleLogic.cs` (atau file murni baru tanpa UnityEngine, mis. `RunLogic.cs`), UI di `BattleGame.cs`/`MapScreen.cs`.
- Run Jawa 3 node lama boleh tetap ada di kode tapi **tidak** ditampilkan di pilot.
- `SelfCheck()` diperluas: tiap efek dites minimal 1 kali (retak menurunkan damage, golok membatalkan retak, perisai menyerap, bisu menghapus vokal, sabuk tidak bisa > 3, simpan lalu muat menghasilkan data yang sama).

## Di luar lingkup
Layar peta Banten, layar Tas Pusaka, Kartu Provinsi, komik (TASK-009). Provinsi lain, iklan, audio.

## Selesai bila
- [ ] Run Banten 6 stage jalan dari awal sampai Golok Ciomas masuk tas; kalah mengulang dari stage 1; item tetap tersimpan.
- [ ] 12 efek ada di kode, 7 dipakai musuh Banten; telegraph debuff tampil dengan nama lorenya.
- [ ] Layar hadiah 3 pilihan + buang item saat sabuk penuh; item dipakai tanpa makan giliran.
- [ ] 4 tingkat serangan + warna huruf langka + animasi topeng robek dan hewan bebas.
- [ ] Simpan/muat jalan setelah aplikasi ditutup.
- [ ] `SelfCheck()` lulus, Console bersih, screenshot `Captures/banten_battle.png`, `Captures/banten_hadiah.png`, `Captures/banten_bebas.png`.
- [ ] Entri Log kerja di `AGENTS.md`. Commit/push hanya kalau Terra meminta (branch `gemini/task-008`).
