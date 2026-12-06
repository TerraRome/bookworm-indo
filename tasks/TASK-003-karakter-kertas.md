# TASK-003: Genderuwo, Buto, dan pahlawan versi kertas (5 pose)

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-06
- **Status:** belum dikerjakan
- **Baca dulu:** `AGENTS.md`, terutama bagian **Gaya art: PAPERCRAFT**. Jangan ubah desain game.

## Tujuan
Buat tiga karakter baru dengan **cara yang sama persis** seperti tuyul kertas kamu (`ArtSource/tuyul_papercraft/tuyul_papercraft.js` + `paperkit-2d.js`), supaya keempatnya terlihat satu keluarga:

| Karakter | Folder baru | Desain acuan |
|---|---|---|
| Genderuwo | `ArtSource/genderuwo_papercraft/` | `ArtSource/papercraft/konsep/genderuwo_konsep.png` |
| Buto (boss Bab 1) | `ArtSource/buto_papercraft/` | `ArtSource/papercraft/konsep/buto_konsep.png` |
| Pahlawan | `ArtSource/hero_papercraft/` | pahlawan di mockup `tasks/mockup-battle-toon.html` |

Lembar perbandingan ukuran: `ArtSource/papercraft/konsep/konsep_musuh_bab1.png` (tuyul kamu, Genderuwo, Buto).

## Desain
Konsep Claude adalah acuan bentuk, warna, dan sifat. Gambar ulang dengan gaya garis dan tekstur tuyul kamu (garis potong coklat, kertas halus), jangan menempel PNG konsep.

- **Genderuwo:** raksasa berbulu yang mengantuk dan baik hati. Bulu coklat keabuan dengan tepi bergelombang (gumpalan bulat, bukan duri), muka terang berbentuk oval, mata amber besar dengan kelopak berat, alis tebal, hidung lebar, gigi bawah kecil mencuat 2. Lengan panjang sampai dekat lutut, kepalan besar. Sarung kotak-kotak merah dengan sabuk emas, daun beringin di rambut. Membawa **gembok kuningan** (jurusnya mengunci ubin). Tinggi sekitar 1,4x tuyul.
- **Buto:** raksasa hijau giok yang gemuk dan lucu. Rambut ikal ungu tua mengembang, mahkota emas kecil dengan permata merah, mata bulat besar, hidung bulat merah, senyum lebar dengan 2 taring melengkung ke atas, telinga dengan anting emas. Perut besar, kalung emas, gelang emas di lengan dan kaki, kain merah bermotif garis miring emas. Membawa **gada kayu** dengan pita besi. Tinggi sekitar 1,7x tuyul.
- **Pahlawan (penjaga kata):** anak muda Jawa yang ceria. Udeng (ikat kepala) merah, baju putih, sabuk coklat dengan gesper emas, sarung hijau, membawa **keris**. Tinggi sedikit di atas tuyul. Menghadap ke kanan (ke musuh).

Musuh menghadap ke kiri (ke pahlawan) atau ke depan, sama seperti tuyul.

## 5 pose per karakter
Nama file: `cutouts/<nama>_01_standby.png` sampai `_05_kalah.png`, PNG transparan 1024x1024, kaki di garis dasar yang sama dengan tuyul, plus `<nama>_papercraft_sheet.png`.

| Pose | Genderuwo | Buto | Pahlawan |
|---|---|---|---|
| 01_standby | berdiri, gembok di tangan | berdiri, gada di bahu | berdiri, keris di tangan |
| 02_serang | memukul dengan kepalan | mengayun gada | menerjang dengan keris |
| 03_kena | kesakitan, bulu berdiri | kesakitan, mahkota miring | kesakitan, mundur |
| 04_jurus | mengangkat gembok tinggi (kunci 2 ubin) | mengumpulkan tenaga, gada di atas kepala, pipi menggembung | senang/menang (angkat keris) |
| 05_kalah | duduk lemas, mata berputar | jatuh terduduk, mahkota lepas | jatuh terduduk |

## Batasan
- Semua gratis; kode di laptop, keluaran di H:. Jangan unduh ke C:.
- Orisinal: jangan meniru karakter dari game, film, atau wayang tertentu.
- Jangan ubah file tuyul resmi.

## Selesai bila
- [ ] 15 PNG pose (3 karakter x 5) + 3 lembar pratinjau, ukuran dan garis dasar konsisten dengan tuyul.
- [ ] Satu gambar `Captures/keluarga_kertas.png`: tuyul, pahlawan, Genderuwo, Buto standby berjajar, untuk dicek Terra.
- [ ] Entri baru di Log kerja `AGENTS.md`.
- [ ] Commit atau push hanya kalau Terra meminta.
