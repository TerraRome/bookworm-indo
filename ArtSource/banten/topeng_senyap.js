// Topeng Senyap (kertas hitam arang #2b2630, retak tipis ungu kusam #6b5a7a, mata lengkung kosong)
// + 3 potongan robekan untuk animasi robek di Unity & pose 05_bebas.

import { printPapercraftCard } from './karakter_common.js';

const MASK_PAL = {
  base: '#2b2630',
  rimLayer: '#3a3440',
  innerLayer: '#322c38',
  eyeVoid: '#16131a',
  eyeEdge: '#4b4157',
  crack: '#6b5a7a',
  crackSoft: '#544663',
  mouth: '#1c1822',
};

function traceMaskOutline(g, s) {
  // Bentuk daun / almond bulat-lonjong lebar (lebar ~2*s, tinggi ~1.76*s, lucu tidak seram)
  g.beginPath();
  g.moveTo(0, 0.88 * s);
  g.bezierCurveTo(0.54 * s, 0.86 * s, 1.04 * s, 0.48 * s, 0.99 * s, -0.02 * s);
  g.bezierCurveTo(0.95 * s, -0.46 * s, 0.46 * s, -0.82 * s, 0, -0.88 * s);
  g.bezierCurveTo(-0.46 * s, -0.82 * s, -0.95 * s, -0.46 * s, -0.99 * s, -0.02 * s);
  g.bezierCurveTo(-1.04 * s, 0.48 * s, -0.54 * s, 0.86 * s, 0, 0.88 * s);
  g.closePath();
}

function drawCrescentEye(g, ink, ex, ey, s, side) {
  // Lubang mata kosong berbentuk lengkung (bulan sabit menghadap bawah, warna #16131a)
  g.save();
  g.translate(ex, ey);
  g.rotate(side * 0.08);

  // Lubang mata gelap pekat dengan bukaan sabit ke bawah
  g.fillStyle = ink(MASK_PAL.eyeVoid, 'print');
  g.beginPath();
  g.moveTo(-0.28 * s, 0.10 * s);
  g.bezierCurveTo(-0.14 * s, -0.04 * s, 0.14 * s, -0.04 * s, 0.28 * s, 0.10 * s);
  g.bezierCurveTo(0.22 * s, -0.22 * s, -0.22 * s, -0.22 * s, -0.28 * s, 0.10 * s);
  g.closePath();
  g.fill();

  // Garis tepi tipis di bibir lubang mata agar terbaca jelas di atas arang gelap
  g.strokeStyle = ink(MASK_PAL.eyeEdge, 'print');
  g.lineWidth = 0.028 * s;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.27 * s, 0.09 * s);
  g.bezierCurveTo(-0.18 * s, -0.20 * s, 0.18 * s, -0.20 * s, 0.27 * s, 0.09 * s);
  g.stroke();

  g.restore();
}

/**
 * Menggambar Topeng Senyap dalam koordinat unit dunia (sumbu y ke atas), lebar ~2*s.
 * @param {CanvasRenderingContext2D} g
 * @param {(color: string, how?: string) => string} ink
 * @param {number} cx
 * @param {number} cy
 * @param {number} s - Setengah lebar topeng dalam unit dunia.
 * @param {{ rot?: number, crack?: number }} [opts] - crack 0..1 menambah retakan & serpih tepi.
 */
export function drawTopeng(g, ink, cx, cy, s, { rot = 0, crack = 0 } = {}) {
  const c = Math.max(0, Math.min(1, crack));
  g.save();
  g.translate(cx, cy);
  if (rot) g.rotate(rot);

  // Serpih kertas mencuat di tepi saat crack > 0.15 (pose 03_kena)
  if (c > 0.15) {
    const k = (c - 0.15) / 0.85;
    g.fillStyle = ink(MASK_PAL.rimLayer);
    g.beginPath();
    g.moveTo(0.76 * s, 0.44 * s);
    g.lineTo((0.94 + 0.18 * k) * s, (0.58 + 0.10 * k) * s);
    g.lineTo(0.88 * s, 0.24 * s);
    g.closePath();
    g.fill();

    g.fillStyle = ink(MASK_PAL.base);
    g.beginPath();
    g.moveTo(-0.84 * s, -0.24 * s);
    g.lineTo((-1.02 - 0.15 * k) * s, (-0.34 - 0.08 * k) * s);
    g.lineTo(-0.74 * s, -0.48 * s);
    g.closePath();
    g.fill();

    if (c > 0.5) {
      g.fillStyle = ink(MASK_PAL.rimLayer);
      g.beginPath();
      g.moveTo(0.18 * s, 0.84 * s);
      g.lineTo(0.32 * s, (1.02 + 0.12 * k) * s);
      g.lineTo(0.42 * s, 0.78 * s);
      g.closePath();
      g.fill();
    }
  }

  // Lapisan dasar tepi sedikit lebih terang (#3a3440) agar siluet berlapis kertas
  g.fillStyle = ink(MASK_PAL.rimLayer);
  traceMaskOutline(g, s);
  g.fill();

  // Lapisan utama kertas hitam arang (#2b2630)
  g.fillStyle = ink(MASK_PAL.base);
  traceMaskOutline(g, s * 0.91);
  g.fill();

  // Dua lubang mata kosong berbentuk lengkung (bulan sabit menghadap bawah)
  drawCrescentEye(g, ink, -0.37 * s, 0.08 * s, s, -1);
  drawCrescentEye(g, ink, 0.37 * s, 0.08 * s, s, 1);

  // Garis mulut datar sangat tipis (tenang/senyap)
  g.strokeStyle = ink(MASK_PAL.eyeEdge, 'print');
  g.lineWidth = 0.024 * s;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.18 * s, -0.44 * s);
  g.quadraticCurveTo(0, -0.46 * s, 0.18 * s, -0.44 * s);
  g.stroke();

  // Retakan tipis ungu kusam (#6b5a7a) — ciri khas Topeng Senyap
  g.strokeStyle = ink(MASK_PAL.crack, 'print');
  g.lineWidth = (0.032 + 0.016 * c) * s;
  g.lineCap = 'round';
  g.lineJoin = 'round';

  // Retak bawaan kanan-atas
  g.beginPath();
  g.moveTo(0.56 * s, 0.70 * s);
  g.lineTo(0.42 * s, 0.48 * s);
  g.lineTo(0.50 * s, 0.32 * s);
  g.lineTo(0.36 * s, 0.22 * s);
  g.stroke();

  // Retak bawaan kiri-bawah
  g.beginPath();
  g.moveTo(-0.68 * s, -0.42 * s);
  g.lineTo(-0.46 * s, -0.32 * s);
  g.lineTo(-0.34 * s, -0.40 * s);
  g.stroke();

  // Cabang halus di dahi
  g.strokeStyle = ink(MASK_PAL.crackSoft, 'print');
  g.lineWidth = 0.022 * s;
  g.beginPath();
  g.moveTo(0.42 * s, 0.48 * s);
  g.lineTo(0.24 * s, 0.44 * s);
  g.stroke();

  // Retakan tambahan sesuai parameter crack (0..1)
  if (c > 0.05) {
    g.strokeStyle = ink(MASK_PAL.crack, 'print');
    g.lineWidth = (0.030 + 0.018 * c) * s;

    // Retak tengah dahi turun ke hidung
    g.beginPath();
    g.moveTo(-0.08 * s, 0.88 * s);
    g.lineTo(-0.02 * s, (0.88 - 0.34 * c) * s);
    g.lineTo(-0.10 * s, (0.88 - 0.62 * c) * s);
    if (c > 0.45) g.lineTo(0.04 * s, (0.88 - 0.96 * c) * s);
    g.stroke();

    // Retak pipi kanan menjalar ke dagu
    g.beginPath();
    g.moveTo(0.84 * s, -0.14 * s);
    g.lineTo((0.84 - 0.28 * c) * s, -0.22 * s);
    g.lineTo((0.84 - 0.46 * c) * s, (-0.22 - 0.24 * c) * s);
    g.stroke();

    // Retak pipi kiri atas
    if (c > 0.35) {
      g.beginPath();
      g.moveTo(-0.74 * s, 0.44 * s);
      g.lineTo(-0.52 * s, 0.30 * s);
      g.lineTo(-0.44 * s, 0.16 * s);
      g.stroke();
    }
  }

  g.restore();
}

/**
 * Menggambar satu potongan robekan Topeng Senyap (i = 1..3) dengan tepi sobek bergerigi.
 * Potongan 1 memuat sebagian lubang mata lengkung.
 * @param {CanvasRenderingContext2D} g
 * @param {(color: string, how?: string) => string} ink
 * @param {number} i - Indeks potongan (1, 2, atau 3).
 * @param {number} x
 * @param {number} y
 * @param {number} s - Skala ukuran potongan dalam unit dunia.
 * @param {number} [rot=0]
 */
export function drawTopengFragment(g, ink, i, x, y, s, rot = 0) {
  const idx = ((Math.round(i) - 1) % 3 + 3) % 3 + 1;
  g.save();
  g.translate(x, y);
  if (rot) g.rotate(rot);

  if (idx === 1) {
    // Potongan 1: sisi kiri-atas topeng, memuat sebagian lubang mata lengkung!
    const outer = (k) => {
      g.beginPath();
      g.moveTo(-0.78 * s * k, 0.46 * s * k);
      g.bezierCurveTo(-0.44 * s * k, 0.84 * s * k, 0.14 * s * k, 0.90 * s * k, 0.56 * s * k, 0.72 * s * k);
      // Tepi sobek bergerigi kanan & bawah
      g.lineTo(0.42 * s * k, 0.40 * s * k);
      g.lineTo(0.62 * s * k, 0.18 * s * k);
      g.lineTo(0.30 * s * k, -0.06 * s * k);
      g.lineTo(0.44 * s * k, -0.34 * s * k);
      g.lineTo(0.06 * s * k, -0.52 * s * k);
      g.lineTo(-0.18 * s * k, -0.36 * s * k);
      g.lineTo(-0.52 * s * k, -0.62 * s * k);
      g.bezierCurveTo(-0.88 * s * k, -0.30 * s * k, -0.96 * s * k, 0.14 * s * k, -0.78 * s * k, 0.46 * s * k);
      g.closePath();
    };
    g.fillStyle = ink(MASK_PAL.rimLayer);
    outer(1.0);
    g.fill();

    g.fillStyle = ink(MASK_PAL.base);
    outer(0.88);
    g.fill();

    // Sebagian lubang mata lengkung menghadap bawah (terpotong di tepi sobekan)
    g.fillStyle = ink(MASK_PAL.eyeVoid, 'print');
    g.beginPath();
    g.moveTo(-0.56 * s, 0.16 * s);
    g.bezierCurveTo(-0.32 * s, 0.02 * s, -0.02 * s, 0.02 * s, 0.20 * s, 0.14 * s);
    g.lineTo(0.14 * s, -0.06 * s);
    g.bezierCurveTo(-0.08 * s, -0.26 * s, -0.46 * s, -0.22 * s, -0.56 * s, 0.16 * s);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(MASK_PAL.eyeEdge, 'print');
    g.lineWidth = 0.036 * s;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.54 * s, 0.14 * s);
    g.bezierCurveTo(-0.42 * s, -0.20 * s, -0.06 * s, -0.22 * s, 0.14 * s, -0.06 * s);
    g.stroke();

    // Retak ungu kusam
    g.strokeStyle = ink(MASK_PAL.crack, 'print');
    g.lineWidth = 0.045 * s;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.beginPath();
    g.moveTo(-0.18 * s, 0.72 * s);
    g.lineTo(-0.08 * s, 0.42 * s);
    g.lineTo(0.14 * s, 0.28 * s);
    g.stroke();
  } else if (idx === 2) {
    // Potongan 2: kepingan sisi kanan memanjang dengan tepi sobek tajam
    const outer = (k) => {
      g.beginPath();
      g.moveTo(-0.22 * s * k, 0.74 * s * k);
      g.bezierCurveTo(0.32 * s * k, 0.70 * s * k, 0.76 * s * k, 0.24 * s * k, 0.68 * s * k, -0.44 * s * k);
      g.lineTo(0.30 * s * k, -0.76 * s * k);
      // Tepi sobek bergerigi kiri
      g.lineTo(0.08 * s * k, -0.44 * s * k);
      g.lineTo(-0.28 * s * k, -0.52 * s * k);
      g.lineTo(-0.16 * s * k, -0.14 * s * k);
      g.lineTo(-0.52 * s * k, 0.08 * s * k);
      g.lineTo(-0.26 * s * k, 0.36 * s * k);
      g.lineTo(-0.44 * s * k, 0.58 * s * k);
      g.closePath();
    };
    g.fillStyle = ink(MASK_PAL.rimLayer);
    outer(1.0);
    g.fill();

    g.fillStyle = ink(MASK_PAL.base);
    outer(0.87);
    g.fill();

    // Retak ungu kusam bercabang
    g.strokeStyle = ink(MASK_PAL.crack, 'print');
    g.lineWidth = 0.045 * s;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.beginPath();
    g.moveTo(0.44 * s, 0.30 * s);
    g.lineTo(0.16 * s, 0.14 * s);
    g.lineTo(0.24 * s, -0.18 * s);
    g.lineTo(-0.04 * s, -0.34 * s);
    g.stroke();

    g.strokeStyle = ink(MASK_PAL.crackSoft, 'print');
    g.lineWidth = 0.032 * s;
    g.beginPath();
    g.moveTo(0.16 * s, 0.14 * s);
    g.lineTo(-0.12 * s, 0.22 * s);
    g.stroke();
  } else {
    // Potongan 3: kepingan dagu bawah yang melengkung lebar dengan tepi sobek atas bergerigi
    const outer = (k) => {
      g.beginPath();
      g.moveTo(-0.76 * s * k, 0.18 * s * k);
      // Tepi sobek atas bergerigi
      g.lineTo(-0.40 * s * k, 0.44 * s * k);
      g.lineTo(-0.16 * s * k, 0.16 * s * k);
      g.lineTo(0.18 * s * k, 0.48 * s * k);
      g.lineTo(0.46 * s * k, 0.20 * s * k);
      g.lineTo(0.78 * s * k, 0.30 * s * k);
      // Lengkung dagu bawah
      g.bezierCurveTo(0.66 * s * k, -0.36 * s * k, 0.24 * s * k, -0.66 * s * k, -0.06 * s * k, -0.64 * s * k);
      g.bezierCurveTo(-0.46 * s * k, -0.62 * s * k, -0.74 * s * k, -0.26 * s * k, -0.76 * s * k, 0.18 * s * k);
      g.closePath();
    };
    g.fillStyle = ink(MASK_PAL.rimLayer);
    outer(1.0);
    g.fill();

    g.fillStyle = ink(MASK_PAL.base);
    outer(0.87);
    g.fill();

    // Sisa garis mulut datar tipis
    g.strokeStyle = ink(MASK_PAL.eyeEdge, 'print');
    g.lineWidth = 0.036 * s;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.26 * s, -0.12 * s);
    g.quadraticCurveTo(0.02 * s, -0.15 * s, 0.26 * s, -0.10 * s);
    g.stroke();

    // Retak ungu kusam
    g.strokeStyle = ink(MASK_PAL.crack, 'print');
    g.lineWidth = 0.044 * s;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.beginPath();
    g.moveTo(-0.34 * s, -0.44 * s);
    g.lineTo(-0.12 * s, -0.26 * s);
    g.lineTo(0.06 * s, -0.34 * s);
    g.stroke();
  }

  g.restore();
}

function centerCardOnCanvas(card, targetMaxPx, outSize = 1024) {
  const out = document.createElement('canvas');
  out.width = outSize;
  out.height = outSize;
  const g = out.getContext('2d');
  g.imageSmoothingEnabled = true;
  g.imageSmoothingQuality = 'high';

  const scale = targetMaxPx / Math.max(card.box.w, card.box.h);
  const drawW = card.box.w * scale;
  const drawH = card.box.h * scale;
  const dx = (outSize - drawW) * 0.5;
  const dy = (outSize - drawH) * 0.5;
  g.drawImage(card.canvas, dx, dy, drawW, drawH);
  return out;
}

/**
 * Merender Topeng Senyap terpisah ke canvas 1024x1024 transparan (di tengah, lebar ~700 px).
 * @returns {HTMLCanvasElement}
 */
export function renderTopeng() {
  const card = printPapercraftCard(
    (g, ink) => drawTopeng(g, ink, 0, 2.0, 1.5, { rot: 0, crack: 0.12 }),
    { w: 4.2, h: 4.2, seed: 701, name: 'topeng_senyap' },
  );
  return centerCardOnCanvas(card, 700, 1024);
}

/**
 * Merender satu potongan robekan Topeng Senyap (i = 1..3) ke canvas 1024x1024 transparan (~340-380 px).
 * @param {number} i - 1, 2, atau 3.
 * @returns {HTMLCanvasElement}
 */
export function renderRobek(i) {
  const idx = ((Math.round(i) - 1) % 3 + 3) % 3 + 1;
  const sizes = { 1: 380, 2: 350, 3: 360 };
  const card = printPapercraftCard(
    (g, ink) => drawTopengFragment(g, ink, idx, 0, 1.6, 1.15, 0),
    { w: 3.4, h: 3.4, seed: 710 + idx * 17, name: `topeng_robek_${idx}` },
  );
  return centerCardOnCanvas(card, sizes[idx], 1024);
}
