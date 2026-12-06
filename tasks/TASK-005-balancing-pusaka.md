# TASK-005: Angka balancing baru + 3 pusaka pertama (tanpa XP)

- **Untuk:** Gemini (Antigravity)
- **Dari:** Claude, atas permintaan Terra, 2026-12-06
- **Status:** SELESAI (2026-12-06, Gemini). Dikerjakan **sebelum** TASK-006 (peta), karena peta memakai layar pilih pusaka dari task ini.
- **Baca dulu:** `AGENTS.md`. Simulasi pendukung: `tools/balance_sim.py`.

## Keputusan Terra (2026-12-06)
- **Tidak ada XP / level.** Satu-satunya progres adalah **pusaka** (efek pasif: tambah HP, damage, dll.). Nanti game jadi roguelike, jadi pusaka didapat **selama satu run** dan hilang saat kalah. Jangan menambah XP, level, atau mata uang.
- Nama kerja yang sudah disetujui Terra: game **RAPAL!**, pahlawan **Jaka "Jek"**, jurus musuh **Nyolong Dikit** (Tuyul), **Ghosting** (Genderuwo), **Full Smash** (Buto), pusaka **Keris Aksara**, **Lontar Anti-Lowbat**, **Gasing Turbo**. Pakai nama ini di teks layar yang disentuh task ini. (Ganti nama tombol/ubin di seluruh UI bukan bagian task ini kecuali ditulis di bawah.)

## 1. Angka baru di `BattleLogic.cs`
Nilai huruf (`Values`) dan bobot huruf (`Weights`) **tidak berubah**.

| Hal | Lama | Baru |
|---|---|---|
| Bonus panjang | 3:1.0 4:1.25 5:2.0 6:2.75 7:3.5, lalu +0.75/huruf | 3:1.0 4:1.25 **5:2.0 6:2.5 7:3.0**, lalu **+0.5/huruf** |
| Sembuh antar pertarungan | 20 | **25** |
| Tuyul | 40 HP, serang 5, curi tiap 3 | **45 HP, serang 4, Nyolong Dikit tiap 2 giliran** |
| Genderuwo | 70 HP, serang 7, kunci tiap 3 | **80 HP, serang 6, Ghosting (kunci 2 ubin) tiap 3** |
| Buto (boss) | 110 HP, serang 8, kumpul tenaga tiap 3, hantam 3x | **130 HP, serang 7, kumpul tenaga tiap 4, Full Smash 3x = 21** |
| HP pemain | 100 | 100 (tetap, naik hanya lewat pusaka) |

Rumus bonus baru (ganti `LengthBonus`):
```csharp
public static float LengthBonus(int len) =>
    len <= 4 ? 1f + 0.25f * (len - 3) : 2f + 0.5f * (len - 5); // 3:1.0 4:1.25 5:2.0 6:2.5 7:3.0 8:3.5
```
Ubin api (x1.5) dan ubin sembuh (+10 HP) tetap.

Kenapa: kata 7 huruf dulu bernilai 3,5x sehingga pemain jago membunuh Tuyul dalam 1-2 giliran dan jurus musuh tidak pernah muncul; Buto lama juga terlalu mematikan untuk pemain biasa (menang cuma 56%). Lihat tabel simulasi di bawah.

## 2. Pusaka (3 slot, didapat selama run)
Tambahkan ke `BattleLogic.cs` (tetap tanpa UnityEngine):
- `enum PusakaId { KerisAksara, LontarAntiLowbat, GasingTurbo }`
- `Battle.Pusaka` = `List<PusakaId>` (maks 3), `Battle.PlayerMaxHp` jadi **field instance** (bukan `const`) supaya bisa naik.
- `Battle.AddPusaka(PusakaId p)` menerapkan efeknya.

| Pusaka | Efek | Teks di kartu |
|---|---|---|
| **Keris Aksara** | Kata **5+ huruf**: damage **x1.25** (dihitung setelah api) | "Kata 5+ huruf makin tajam: damage +25%." |
| **Lontar Anti-Lowbat** | HP maks **+20** dan langsung sembuh 20 | "HP maks +20. Baterai aman." |
| **Gasing Turbo** | **2x per pertarungan**, Kocok/Acak **tidak memakan giliran** (musuh tidak bergerak). Hitungan reset tiap musuh baru. | "Kocok gratis 2x tiap pertarungan." |

Cara dapat (pilot): setelah **Tuyul** dan setelah **Genderuwo** kalah, muncul layar **Pilih Pusaka**: tampilkan pusaka yang belum dimiliki (3 lalu 2 kartu), pemain pilih 1. Jadi pemain melawan Buto dengan 2 pusaka. Tidak ada tombol lewati. Pusaka hilang saat run berakhir (menang atau kalah) dan mulai baru dari nol.

UI:
- Baris pusaka yang sekarang statis ("Keris/Gong Segera") jadi isi asli: slot terisi menampilkan ikon + nama pusaka, slot kosong tetap garis putus-putus. Ketuk slot = tooltip kertas kecil berisi teks efek.
- Gasing Turbo: tampilkan sisa kocok gratis (mis. angka kecil "2" di tombol Kocok).
- Layar Pilih Pusaka: panel karton kertas, 2-3 kartu pusaka besar (ikon, nama, teks efek), gaya papercraft seperti UI lain. Ikon boleh prosedural sederhana dulu (keris, daun lontar gulung, gasing) seperti ikon keris/gong yang sudah ada.
- Teks telegraph jurus musuh pakai nama baru: "Nyolong Dikit!", "Ghosting!", "Full Smash!" (Buto saat kumpul tenaga: "Siap-siap Full Smash...").
- Layar kalah: tambahkan tip kalau pemain kalah di Buto dan kata terpanjangnya <= 4 huruf: "Buto cuma takut kata 5+ huruf!".

## 3. SelfCheck
Perbarui `SelfCheck()` di `BattleGame.cs` supaya lulus dengan angka baru, plus tambah:
- `LengthBonus(5)==2, (6)==2.5, (7)==3, (8)==3.5`.
- Lontar: `AddPusaka(LontarAntiLowbat)` dari HP 60 -> `PlayerMaxHp==120` dan HP 80.
- Keris: kata 5 huruf yang sama memberi damage `round(x*1.25)` dibanding tanpa keris; kata 4 huruf tidak berubah.
- Gasing: `Shuffle()` dua kali tidak mengubah HP pemain dan tidak memajukan musuh; yang ketiga memajukan.
- Tidak ada pusaka ganda dan maksimal 3.

## Hasil simulasi (acuan, `python3 -I tools/balance_sim.py Assets/_Game/Resources/kata.txt`)
Simulasi meniru aturan `BattleLogic.cs` dengan kamus asli, 100-200 run per baris. "Manusia" = tiap giliran ingin kata 3/4/5/6 huruf (15/40/35/10%) dan mengambil kata terpanjang yang ada sampai panjang itu. "Pemula" = tidak pernah lebih dari 4 huruf. "Mahir" = selalu kata terbaik sampai 6 huruf.

| Pemain | Angka lama | Baru, tanpa pusaka | Baru + Keris & Lontar | Baru + Keris & Gasing | Baru + Lontar & Gasing |
|---|---|---|---|---|---|
| Manusia: menang | 56% | 55% | **97%** (sisa HP 42) | 80% | 89% |
| Manusia: giliran Tuyul / Genderuwo / Buto | 4,7 / 7,2 / 9,6 | 5,2 / 8,4 / 11,8 | 4,6 / 7,2 / 11,2 | | |
| Mahir: menang | 100% (Tuyul mati 1,4 giliran) | 100% (2,1 giliran) | 100% | | |
| Pemula: menang | 0% | 0% | 0% | | |

Artinya: tanpa pusaka Buto menang separuh waktu, dengan 2 pusaka run pilot hampir selalu bisa dimenangkan tapi Buto tetap menegangkan (HP sisa sekitar 30-40). Tuyul hidup cukup lama untuk memakai Nyolong Dikit. Pemain yang hanya memakai kata 3-4 huruf kalah di Buto: sengaja, supaya pemain terdorong mencari kata 5+ huruf (makanya ada tip di layar kalah). Gasing Turbo terlihat lemah di simulasi karena simulasi tidak mengocok untuk mencari huruf bagus; di permainan nyata lebih berguna. Kalau setelah dicoba terasa salah, catat di Log kerja, jangan ubah angka sendiri.

## Batasan
- `BattleLogic.cs` tetap tanpa UnityEngine. Semua angka di satu tempat (konstanta/tabel di atas file) supaya gampang di-tuning.
- Gratis, tanpa paket baru. Tidak ada alokasi per frame.
- Jangan sentuh daftar kata (dikerjakan task lain) dan jangan menambah XP/level/iklan.

## Selesai bila
- [x] Angka baru dan rumus bonus terpasang; `SelfCheck()` lulus, Console bersih.
- [x] 3 pusaka bekerja dan tampil di baris pusaka; layar Pilih Pusaka muncul setelah Tuyul dan Genderuwo.
- [x] Teks jurus pakai nama baru; tip Buto di layar kalah.
- [x] Screenshot `Captures/pusaka_pilih.png` dan `Captures/pusaka_battle.png` (2 slot terisi).
- [x] Entri Log kerja di `AGENTS.md`. Commit/push hanya kalau Terra meminta (pakai branch sendiri, mis. `gemini/task-005`).
