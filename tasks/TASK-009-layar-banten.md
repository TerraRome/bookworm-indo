# TASK-009: Layar pilot Banten: komik bisu, peta Banten, Tas Pusaka, Kartu Provinsi

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-13
- **Status:** belum dikerjakan. Kerjakan sesudah TASK-007 (art) dan TASK-008 (logika).
- **Baca dulu:** `AGENTS.md`, `TASK-007-art-banten.md`, `TASK-008-run-banten-kotak-bumbu.md`.

## Alur pilot
Judul -> (pertama kali saja) **Komik bisu** -> **Peta Banten** -> **Tas Pusaka** (atur maks 3) -> stage 1 ... stage 6 (dengan layar hadiah di antaranya) -> Banten bebas: potongan topeng beterbangan, panel komik akhir (huruf kembali), **Kartu Provinsi Banten** didapat, Golok Ciomas masuk tas -> Peta Banten (semua node selesai, provinsi lain "Segera hadir").
Kalah -> layar kalah -> "Coba lagi" = Tas Pusaka -> stage 1.

## 1. Komik bisu
- 4-6 panel dari TASK-007, satu per layar, geser atau ketuk untuk lanjut, tombol Lewati kecil. **Tanpa teks** di panel; tombol boleh berteks.
- Setelah Banten bebas tampilkan `komik_akhir_banten.png` dengan animasi huruf terbang masuk ke balon kata.
- Simpan "sudah lihat" di save (TASK-008). Menu Judul punya tombol "Komik" untuk melihat ulang.

## 2. Peta Banten (ganti peta pilot Jawa di `MapScreen.cs`)
- Pakai `peta_banten.png` + `peta_banten_data.json` (TASK-007). Satu layar potret, tidak perlu scroll horizontal; boleh zoom/geser kecil.
- 6 node: biasa = cakram krem, stage 5 = cakram ungu "ELITE", stage 6 = cakram merah "PENJAGA" dengan ikon macan kecil. Selesai = cakram emas + centang. Jek melompat ke node aktif seperti peta lama.
- Penanda provinsi: `rumah_sulah_nyanda.png` kecil + pita "Banten".
- Tombol kecil "Indonesia" di pojok: peta Indonesia sederhana dengan 7 region; Jawa aktif, region lain abu-abu "Segera hadir". Ini untuk menunjukkan bahwa game mencakup 7 region dan 38 provinsi.
- Baris bawah: HP, 3 slot pusaka, sabuk 3 item.

## 3. Tas Pusaka
- `tas_pusaka.png` sebagai latar; tiap pusaka yang dimiliki tampil di kantong, kantong kosong = siluet tanda tanya (pusaka belum didapat). Di pilot: Keris (awal), Golok (setelah Banten), sisanya kosong.
- Ketuk pusaka = masuk/keluar dari 3 slot loadout di bawah. Tombol "Berangkat!".
- Juga tampilkan sabuk item (bisa buang item dari sini).

## 4. Kartu Provinsi dan Album Nusantara
- Kartu kertas Banten: gambar utama `rumah_sulah_nyanda.png`, ibu kota **Serang**, peta kecil Banten, 2 hewan + status konservasi (**Badak jawa: Kritis/terancam punah**, **Banteng: terancam punah**), legenda **Si Kapuk & Si Kumbang** (1-2 kalimat: "Dua macan penjaga dari kisah Kesultanan Banten, putih dan hitam."), pusaka **Golok Ciomas** ("Golok khas Ciomas, Banten"), kata daerah **"batur" = teman (bahasa Sunda Banten)**.
- Album: 7 halaman region (Jawa, Sumatra, Kalimantan, Sulawesi, Bali & Nusa Tenggara, Maluku, Papua), tiap halaman berisi slot kartu sebanyak jumlah provinsinya (6, 10, 5, 6, 3, 2, 6 = 38). Slot kosong = siluet. Tombol "Album" di Judul dan Peta.
- Data kartu dari `Resources/provinsi/banten.json` (tambah field `kartu`), bukan hardcode.

## Batasan
Gratis, uGUI kertas yang ada, font Baloo 2, HP murah (tekstur <= 2048, tidak ada alokasi di `Update`). Android Back: komik = lewati, tas/album = kembali ke peta.

## Selesai bila
- [ ] Alur pilot lengkap seperti di atas, termasuk ulang setelah kalah.
- [ ] Komik bisu tampil sekali di awal, bisa diulang dari Judul; panel akhir tampil setelah Banten bebas.
- [ ] Peta Banten 6 node + peta Indonesia 7 region "Segera hadir".
- [ ] Tas Pusaka dengan kantong kosong, loadout 3, sabuk item.
- [ ] Kartu Banten + Album 7 halaman / 38 slot.
- [ ] `SelfCheck()` lulus, Console bersih, screenshot `Captures/komik_1.png`, `Captures/peta_banten.png`, `Captures/tas_pusaka.png`, `Captures/kartu_banten.png`, `Captures/album.png`.
- [ ] Entri Log kerja di `AGENTS.md`. Commit/push hanya kalau Terra meminta (branch `gemini/task-009`).
