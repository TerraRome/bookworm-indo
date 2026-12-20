// ArtSource/banten/ikon.js — Ikon pusaka, item, berkah, efek ubin, rumah Sulah Nyanda, tas pusaka (TASK-007 bag. 3)
// Gaya papercraft die-cut cardstock satu keluarga dengan ArtSource/tuyul_papercraft/tuyul_papercraft.js.
// Deterministik (seed tetap), PNG transparan asli, cahaya kiri atas, bayangan pendek #5a3a1e ~40% ke kanan bawah.

import * as P2 from '/papercraft-lib/paperkit-2d.js';

export const PAL = {
  paper: '#f4ecdc',
  paperLight: '#fcf8f0',
  paperWarm: '#e7d6b3',
  paperShade: '#d5be92',
  ink: '#3a2419',
  inkWarm: '#4a2812',
  lip: '#fff5e0',
  shadow: '#5a3a1e',
  // Keris & metal (cocok dengan hero_papercraft.js)
  blade: '#dde5ed',
  bladeLight: '#f4f8fc',
  bladeShade: '#a4b5c4',
  hilt: '#7d4d29',
  woodLight: '#a66e42',
  woodDark: '#5b351a',
  gold: '#e5b449',
  goldMid: '#e2ae45',
  goldLight: '#f6d47a',
  goldDark: '#b38122',
  // Alam & item
  turmeric: '#e9a825',
  turmericLight: '#f6cf55',
  turmericDark: '#c97c16',
  leaf: '#579c4c',
  leafLight: '#7ac068',
  leafDark: '#397032',
  chili: '#d93629',
  chiliLight: '#ef5b48',
  chiliDark: '#9e2119',
  stone: '#6f6964',
  stoneLight: '#8c8680',
  stoneDark: '#504b47',
  heart: '#e36c62',
  heartLight: '#f2928a',
  wind: '#9fc9dc',
  windLight: '#d8edf6',
  fireOuter: '#dc4e28',
  fireMid: '#f29029',
  fireInner: '#fae06b',
  teal: '#478b7e',
  tealLight: '#6cb3a4',
  tealDark: '#2e6359',
  // Rumah & Tas
  thatch: '#584539',
  thatchLight: '#735c4d',
  thatchDark: '#3f3027',
  bamboo: '#d9be88',
  bambooLight: '#ede0bd',
  bambooDark: '#ad8e57',
  bagMain: '#9e6c43',
  bagLight: '#bc885c',
  bagDark: '#734a2a',
  bagCream: '#e8d7b7',
};

let _sheet = null;
export function getCardstockSheet() {
  if (!_sheet) {
    _sheet = P2.paperSheet({
      size: 512,
      color: '#fcf8f0',
      seed: 42,
      fibres: 0.78,
      mottle: 0.032,
      grain: 0.024,
      tooth: 0.042,
      inclusions: 0.55,
      direction: 0.35,
    });
  }
  return _sheet;
}

// ---------------------------------------------------------------------------
// Primitif gambar 2D (world units, y UP)
// ---------------------------------------------------------------------------

function fillEllipse(g, cx, cy, rx, ry, rot = 0) {
  g.beginPath();
  g.ellipse(cx, cy, Math.max(0.001, rx), Math.max(0.001, ry), rot, 0, Math.PI * 2);
  g.fill();
}

function strokeEllipse(g, cx, cy, rx, ry, rot = 0) {
  g.beginPath();
  g.ellipse(cx, cy, Math.max(0.001, rx), Math.max(0.001, ry), rot, 0, Math.PI * 2);
  g.stroke();
}

function fillRoundRect(g, x, y, w, h, r) {
  g.beginPath();
  if (g.roundRect) g.roundRect(x, y, w, h, r);
  else g.rect(x, y, w, h);
  g.fill();
}

function strokeRoundRect(g, x, y, w, h, r) {
  g.beginPath();
  if (g.roundRect) g.roundRect(x, y, w, h, r);
  else g.rect(x, y, w, h);
  g.stroke();
}

function fillPoly(g, pts) {
  g.beginPath();
  pts.forEach(([x, y], i) => (i === 0 ? g.moveTo(x, y) : g.lineTo(x, y)));
  g.closePath();
  g.fill();
}

function drawSparkle(g, color, x, y, r = 0.14) {
  g.save();
  g.translate(x, y);
  g.fillStyle = color;
  g.beginPath();
  for (let i = 0; i < 8; i++) {
    const a = (i * Math.PI) / 4;
    const rad = i % 2 === 0 ? r : r * 0.28;
    const px = Math.cos(a) * rad;
    const py = Math.sin(a) * rad;
    if (i === 0) g.moveTo(px, py);
    else g.lineTo(px, py);
  }
  g.closePath();
  g.fill();
  g.restore();
}

function drawHeartPath(g, cx, cy, s) {
  g.beginPath();
  g.moveTo(cx, cy - s * 0.72);
  g.bezierCurveTo(cx - s * 0.98, cy - s * 0.08, cx - s * 0.96, cy + s * 0.78, cx, cy + s * 0.34);
  g.bezierCurveTo(cx + s * 0.96, cy + s * 0.78, cx + s * 0.98, cy - s * 0.08, cx, cy - s * 0.72);
  g.closePath();
}

// ---------------------------------------------------------------------------
// Pipeline kartu kertas die-cut (P2.drawnPiece -> roughen -> printCard + bayangan)
// ---------------------------------------------------------------------------

function renderDieCutIcon(drawFn, {
  name,
  outSize = 512,
  w = 4.2,
  h = 4.2,
  res = 136,
  seed = 101,
  marginFrac = 0.085,
  rimWidth = 0.044,
  darkWidth = 0.034,
  layerDepth = 0.56,
  groundShadow = null, // { yFrac, rxFrac, ryFrac, alpha }
  alignBottom = false,
} = {}) {
  const sheet = getCardstockSheet();
  const [pts, basePaint] = P2.drawnPiece(drawFn, {
    w,
    h,
    res,
    simplify: 0.42,
    finish: false,
    layered: true,
    layer: {
      depth: layerDepth,
      shadow: 0.88,
      lip: 0.90,
      shade: 0.58,
      shadowColor: 'rgba(90, 58, 30, 0.38)',
      lipColor: PAL.lip,
      shadeColor: '#3a2010',
      light: [-0.55, 0.83],
    },
    name,
  });

  const cutPts = P2.roughen(pts, P2.rng(seed), { amp: 0.004, step: 0.06, keepBase: false });
  const pxPerUnit = Math.max(120, Math.round(outSize / Math.max(w, h) * 1.18));

  const card = P2.printCard(cutPts, {
    pxPerUnit,
    sheet,
    seed,
    tooth: 0.22,
    paint(P) {
      basePaint(P);
      P.felt(0.16);
      P.innerShade('#4a2814', { dx: 0.014, dy: -0.020, blurPx: Math.max(6, Math.round(outSize * 0.012)), alpha: 0.18 });
      P.rim({
        width: rimWidth,
        dark: PAL.ink,
        darkWidth,
        color: PAL.lip,
        light: [-0.55, 0.83],
        wobble: 0.15,
        alpha: 0.96,
      });
    },
  });

  const out = document.createElement('canvas');
  out.width = outSize;
  out.height = outSize;
  const g = out.getContext('2d');

  // Bayangan pendek ke kanan bawah (#5a3a1e ~40%)
  const shX = Math.max(3, Math.round(outSize * 0.018));
  const shY = Math.max(4, Math.round(outSize * 0.023));
  const shBlur = Math.max(3, Math.round(outSize * 0.014));
  const shPadX = shX + Math.ceil(shBlur * 1.8);
  const shPadY = shY + Math.ceil(shBlur * 1.8);

  const margin = Math.round(outSize * marginFrac);
  const availW = outSize - margin * 2 - shPadX;
  const availH = outSize - margin * 2 - shPadY;

  const scale = Math.min(availW / card.canvas.width, availH / card.canvas.height);
  const dw = card.canvas.width * scale;
  const dh = card.canvas.height * scale;

  const dx = margin + (availW - dw) * 0.5;
  const dy = alignBottom
    ? (outSize - margin - shPadY - dh)
    : (margin + (availH - dh) * 0.5);

  if (groundShadow) {
    g.save();
    g.fillStyle = `rgba(90, 58, 30, ${groundShadow.alpha ?? 0.30})`;
    g.beginPath();
    g.ellipse(
      outSize * 0.5 + shX * 0.3,
      dy + dh * (groundShadow.yFrac ?? 0.97),
      dw * (groundShadow.rxFrac ?? 0.42),
      outSize * (groundShadow.ryFrac ?? 0.026),
      0, 0, Math.PI * 2,
    );
    g.fill();
    g.restore();
  }

  g.save();
  g.imageSmoothingEnabled = true;
  g.imageSmoothingQuality = 'high';
  g.shadowColor = 'rgba(90, 58, 30, 0.40)';
  g.shadowBlur = shBlur;
  g.shadowOffsetX = shX;
  g.shadowOffsetY = shY;
  g.drawImage(card.canvas, dx, dy, dw, dh);
  g.restore();

  return out;
}

// ---------------------------------------------------------------------------
// 1. PUSAKA (512x512)
// ---------------------------------------------------------------------------

/** golok_ciomas.png — Golok pendek melengkung lebar di ujung, sebagian bilah keluar dari sarung kayu berukir. */
export function renderGolokCiomas() {
  const draw = (g, ink) => {
    g.save();
    g.translate(0.02, 2.05);
    g.rotate(-0.62); // miring diagonal (gagang kiri-bawah, bilah/sarung ke kanan-atas)

    // --- Sarung kayu (bagian kanan/atas sedikit ditarik keluar sehingga separuh bilah baja terlihat) ---
    g.save();
    g.translate(0.56, 0.02);

    // Badan sarung kayu coklat hangat
    g.fillStyle = ink('#8d5830');
    g.beginPath();
    g.moveTo(-0.36, -0.34);
    g.quadraticCurveTo(0.45, -0.44, 1.38, -0.30);
    g.bezierCurveTo(1.52, -0.22, 1.56, 0.08, 1.40, 0.24);
    g.quadraticCurveTo(0.55, 0.42, -0.36, 0.26);
    g.closePath();
    g.fill();

    // Kilau sisi atas sarung
    g.fillStyle = ink(PAL.woodLight, 'print');
    g.beginPath();
    g.moveTo(-0.30, 0.14);
    g.quadraticCurveTo(0.52, 0.28, 1.32, 0.15);
    g.lineTo(1.34, 0.04);
    g.quadraticCurveTo(0.52, 0.14, -0.30, 0.02);
    g.closePath();
    g.fill();

    // Bayangan sisi bawah sarung
    g.fillStyle = ink(PAL.woodDark, 'print');
    g.beginPath();
    g.moveTo(-0.32, -0.30);
    g.quadraticCurveTo(0.46, -0.38, 1.36, -0.26);
    g.lineTo(1.34, -0.16);
    g.quadraticCurveTo(0.46, -0.26, -0.32, -0.18);
    g.closePath();
    g.fill();

    // Ukiran sulur & garis sederhana pada sarung
    g.strokeStyle = ink(PAL.inkWarm, 'print');
    g.lineWidth = 0.036;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0.06, -0.04);
    g.bezierCurveTo(0.24, 0.14, 0.42, -0.18, 0.64, 0.02);
    g.bezierCurveTo(0.84, 0.18, 1.02, -0.14, 1.22, -0.02);
    g.stroke();

    // Lingkaran kecil sulur
    g.lineWidth = 0.028;
    strokeEllipse(g, 0.34, 0.03, 0.07, 0.055, 0.2);
    strokeEllipse(g, 0.88, 0.02, 0.07, 0.055, -0.2);

    // Mulut sarung kayu lebih gelap (tebal)
    g.fillStyle = ink(PAL.woodDark);
    fillRoundRect(g, -0.42, -0.36, 0.16, 0.64, 0.06);

    // Tali anyaman rotan (2 pita lilitan)
    const drawWovenBand = (bx, bw, bh) => {
      g.fillStyle = ink(PAL.bamboo);
      fillRoundRect(g, bx, -bh * 0.5, bw, bh, 0.05);
      g.strokeStyle = ink(PAL.woodDark, 'print');
      g.lineWidth = 0.024;
      for (let i = -2; i <= 2; i++) {
        g.beginPath();
        g.moveTo(bx + 0.02, i * 0.11 - 0.04);
        g.lineTo(bx + bw - 0.02, i * 0.11 + 0.04);
        g.stroke();
      }
    };
    drawWovenBand(-0.20, 0.20, 0.64);
    drawWovenBand(0.96, 0.18, 0.58);

    // Ujung tali anyaman menggantung lucu
    g.strokeStyle = ink(PAL.bambooDark);
    g.lineWidth = 0.07;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.10, -0.32);
    g.quadraticCurveTo(-0.22, -0.60, -0.02, -0.74);
    g.stroke();
    g.fillStyle = ink(PAL.bamboo);
    fillEllipse(g, -0.01, -0.76, 0.08, 0.06, 0.3);
    g.restore();

    // --- Bilah golok baja pucat melengkung lebar (terlihat jelas keluar dari sarung) ---
    g.fillStyle = ink(PAL.blade);
    g.beginPath();
    g.moveTo(-0.78, -0.18);
    // Perut bilah melengkung lebar
    g.bezierCurveTo(-0.36, -0.34, 0.12, -0.44, 0.44, -0.28);
    // Ujung tajam melengkung ke punggung
    g.quadraticCurveTo(0.62, -0.14, 0.56, 0.18);
    // Punggung bilah sedikit melengkung
    g.quadraticCurveTo(0.02, 0.24, -0.78, 0.16);
    g.closePath();
    g.fill();

    // Kilau tajam sisi bawah/tepi potong & punggung bilah
    g.fillStyle = ink(PAL.bladeLight, 'print');
    g.beginPath();
    g.moveTo(-0.74, -0.14);
    g.bezierCurveTo(-0.34, -0.28, 0.10, -0.38, 0.40, -0.24);
    g.lineTo(0.36, -0.16);
    g.bezierCurveTo(0.08, -0.26, -0.34, -0.18, -0.74, -0.06);
    g.closePath();
    g.fill();

    // Bayangan punggung bilah
    g.fillStyle = ink(PAL.bladeShade, 'print');
    g.beginPath();
    g.moveTo(-0.74, 0.14);
    g.quadraticCurveTo(0.02, 0.20, 0.50, 0.14);
    g.lineTo(0.48, 0.04);
    g.quadraticCurveTo(0.02, 0.10, -0.74, 0.04);
    g.closePath();
    g.fill();

    // Garis pamor halus di bilah
    g.strokeStyle = ink(PAL.bladeShade, 'print');
    g.lineWidth = 0.028;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.56, -0.02);
    g.quadraticCurveTo(-0.08, -0.06, 0.34, 0.02);
    g.stroke();

    // --- Cincin kuningan / pengikat gagang ---
    g.fillStyle = ink(PAL.goldMid);
    fillRoundRect(g, -0.94, -0.21, 0.20, 0.40, 0.06);
    g.fillStyle = ink(PAL.goldLight, 'print');
    fillRoundRect(g, -0.92, 0.04, 0.16, 0.10, 0.04);

    // --- Gagang kayu melengkung khas golok ---
    g.fillStyle = ink(PAL.hilt);
    g.beginPath();
    g.moveTo(-0.90, 0.16);
    g.bezierCurveTo(-1.26, 0.18, -1.58, 0.06, -1.78, -0.24);
    g.bezierCurveTo(-1.88, -0.38, -1.76, -0.56, -1.58, -0.48);
    g.bezierCurveTo(-1.42, -0.40, -1.26, -0.20, -0.90, -0.18);
    g.closePath();
    g.fill();

    // Sorotan gagang kayu
    g.fillStyle = ink(PAL.woodLight, 'print');
    g.beginPath();
    g.moveTo(-0.96, 0.10);
    g.bezierCurveTo(-1.26, 0.10, -1.52, -0.02, -1.68, -0.24);
    g.lineTo(-1.60, -0.30);
    g.bezierCurveTo(-1.44, -0.10, -1.24, 0.00, -0.96, 0.00);
    g.closePath();
    g.fill();

    // Ukiran garis melingkar di pangkal gagang
    g.strokeStyle = ink(PAL.woodDark, 'print');
    g.lineWidth = 0.028;
    g.beginPath();
    g.moveTo(-1.12, 0.14); g.quadraticCurveTo(-1.16, -0.02, -1.10, -0.18);
    g.moveTo(-1.28, 0.10); g.quadraticCurveTo(-1.32, -0.06, -1.24, -0.22);
    g.stroke();

    g.restore();
  };

  return renderDieCutIcon(draw, { name: 'golok_ciomas', outSize: 512, w: 4.4, h: 4.4, seed: 201 });
}

/** keris_aksara.png — Keris kecil berluk, gagang & warangka kayu, 2-3 aksara abstrak berpendar emas. */
export function renderKerisAksara() {
  const draw = (g, ink) => {
    g.save();
    g.translate(0.04, 2.10);
    g.rotate(-0.62);

    // --- Warangka kayu (gaya gayaman / perahu lembut) menempel di separuh bawah bilah (satu siluet die-cut) ---
    g.save();
    g.translate(0.16, -0.10);
    g.rotate(0.04);
    // Badan sarung (gandar) di bagian kanan/ujung belakang bilah
    g.fillStyle = ink('#8b562e');
    g.beginPath();
    g.moveTo(0.18, 0.22);
    g.lineTo(1.34, 0.12);
    g.quadraticCurveTo(1.50, 0.00, 1.34, -0.14);
    g.lineTo(0.18, -0.22);
    g.closePath();
    g.fill();
    // Kepala warangka melengkung seperti perahu menyambung dengan bilah
    g.fillStyle = ink(PAL.hilt);
    g.beginPath();
    g.moveTo(0.08, 0.46);
    g.bezierCurveTo(0.28, 0.48, 0.44, 0.34, 0.38, 0.14);
    g.lineTo(0.38, -0.22);
    g.bezierCurveTo(0.34, -0.44, 0.10, -0.48, -0.02, -0.32);
    g.bezierCurveTo(-0.14, -0.14, -0.10, 0.38, 0.08, 0.46);
    g.closePath();
    g.fill();
    // Pendok emas di ujung warangka
    g.fillStyle = ink(PAL.gold);
    g.beginPath();
    g.moveTo(0.82, 0.15);
    g.lineTo(1.34, 0.11);
    g.quadraticCurveTo(1.50, 0.00, 1.34, -0.13);
    g.lineTo(0.82, -0.17);
    g.closePath();
    g.fill();
    // Kilau kayu warangka
    g.fillStyle = ink(PAL.woodLight, 'print');
    fillEllipse(g, 0.14, 0.08, 0.12, 0.26, 0.05);
    g.restore();

    // --- Bilah keris berluk 5 (warna sama dengan hero_papercraft.js) ---
    g.save();
    g.translate(-0.18, 0.12);

    // Pendaran emas lembut di sekitar aksara
    g.fillStyle = ink('#f6dc8a', 'print');
    fillEllipse(g, 0.38, 0.00, 0.78, 0.30, 0);

    // Gagang kayu (hulu keris) melengkung di kiri
    g.fillStyle = ink(PAL.hilt);
    g.beginPath();
    g.moveTo(-0.88, 0.14);
    g.bezierCurveTo(-1.18, 0.20, -1.48, 0.18, -1.56, -0.02);
    g.bezierCurveTo(-1.60, -0.20, -1.42, -0.34, -1.16, -0.22);
    g.lineTo(-0.88, -0.14);
    g.closePath();
    g.fill();
    g.fillStyle = ink(PAL.woodLight, 'print');
    fillEllipse(g, -1.26, 0.04, 0.20, 0.08, -0.18);

    // Cincin mendak emas & ganja asimetris
    g.fillStyle = ink(PAL.gold);
    fillRoundRect(g, -0.94, -0.16, 0.16, 0.32, 0.05);
    fillPoly(g, [
      [-0.78, 0.42],
      [-0.60, 0.18],
      [-0.64, -0.28],
      [-0.78, -0.38],
      [-0.84, 0.32],
    ]);
    g.fillStyle = ink(PAL.goldLight, 'print');
    fillEllipse(g, -0.73, 0.12, 0.05, 0.16, 0.1);

    // Bilah baja berluk (bergelombang halus)
    g.fillStyle = ink(PAL.blade);
    g.beginPath();
    g.moveTo(-0.66, 0.20);
    g.bezierCurveTo(-0.32, 0.32, -0.10, 0.04, 0.24, 0.20);
    g.bezierCurveTo(0.54, 0.34, 0.78, 0.04, 1.12, 0.16);
    g.quadraticCurveTo(1.38, 0.10, 1.58, -0.02);
    g.quadraticCurveTo(1.34, -0.14, 1.10, -0.10);
    g.bezierCurveTo(0.76, -0.24, 0.52, 0.04, 0.22, -0.12);
    g.bezierCurveTo(-0.12, -0.28, -0.34, -0.02, -0.66, -0.20);
    g.closePath();
    g.fill();

    // Bayangan pamor tengah bilah
    g.strokeStyle = ink(PAL.bladeShade, 'print');
    g.lineWidth = 0.055;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.56, 0.00);
    g.bezierCurveTo(-0.26, 0.10, -0.06, -0.10, 0.24, 0.04);
    g.bezierCurveTo(0.54, 0.14, 0.78, -0.08, 1.14, 0.02);
    g.stroke();

    // Kilau tepi atas bilah
    g.strokeStyle = ink(PAL.bladeLight, 'print');
    g.lineWidth = 0.036;
    g.beginPath();
    g.moveTo(-0.58, 0.14);
    g.bezierCurveTo(-0.28, 0.24, -0.06, 0.00, 0.24, 0.14);
    g.bezierCurveTo(0.54, 0.26, 0.80, 0.00, 1.24, 0.08);
    g.stroke();

    // 3 bentuk aksara abstrak berpendar emas (#e2ae45) di sepanjang bilah
    const drawGlyph = (gx, gy, variant) => {
      g.save();
      g.translate(gx, gy);
      // Halo pendar lembut
      g.fillStyle = ink(PAL.goldLight, 'print');
      fillEllipse(g, 0, 0, 0.17, 0.15, 0);
      // Goresan aksara abstrak emas
      g.strokeStyle = ink(PAL.goldMid, 'print');
      g.lineWidth = 0.052;
      g.lineCap = 'round';
      g.lineJoin = 'round';
      g.beginPath();
      if (variant === 0) {
        g.moveTo(-0.10, -0.06);
        g.bezierCurveTo(-0.10, 0.09, 0.02, 0.10, 0.03, -0.04);
        g.bezierCurveTo(0.04, 0.08, 0.12, 0.08, 0.11, -0.06);
      } else if (variant === 1) {
        g.moveTo(-0.09, 0.04);
        g.quadraticCurveTo(0.0, 0.12, 0.09, 0.02);
        g.quadraticCurveTo(0.0, -0.10, -0.08, -0.04);
      } else {
        g.moveTo(-0.08, -0.05);
        g.quadraticCurveTo(0.0, 0.10, 0.08, -0.05);
        g.moveTo(-0.02, 0.08);
        g.lineTo(0.06, 0.11);
      }
      g.stroke();
      g.fillStyle = ink(PAL.goldDark, 'print');
      fillEllipse(g, 0.0, -0.11, 0.026, 0.026, 0);
      g.restore();
    };
    drawGlyph(-0.22, 0.04, 0);
    drawGlyph(0.32, 0.03, 1);
    drawGlyph(0.84, 0.01, 2);

    // Kilau bintang emas kecil
    drawSparkle(g, ink(PAL.goldLight, 'print'), 0.06, 0.34, 0.13);
    drawSparkle(g, ink(PAL.goldMid, 'print'), 1.06, 0.28, 0.10);

    g.restore();
    g.restore();
  };

  return renderDieCutIcon(draw, { name: 'keris_aksara', outSize: 512, w: 4.4, h: 4.4, seed: 202 });
}

// ---------------------------------------------------------------------------
// 2. ITEM (512x512)
// ---------------------------------------------------------------------------

/** jamu_sehat.png — Botol/gelas jamu kuning kunyit dengan daun dan irisan kunyit. */
export function renderJamuSehat() {
  const draw = (g, ink) => {
    // Daun segar di belakang botol (kiri & kanan)
    const drawLeaf = (x, y, rot, s = 1, col = PAL.leaf) => {
      g.save();
      g.translate(x, y);
      g.rotate(rot);
      g.scale(s, s);
      g.fillStyle = ink(col);
      g.beginPath();
      g.moveTo(0, 0);
      g.bezierCurveTo(-0.42, 0.36, -0.44, 0.96, 0, 1.30);
      g.bezierCurveTo(0.44, 0.96, 0.42, 0.36, 0, 0);
      g.closePath();
      g.fill();
      g.strokeStyle = ink(PAL.leafDark, 'print');
      g.lineWidth = 0.038;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(0, 0.08); g.lineTo(0, 1.12);
      g.moveTo(0, 0.40); g.lineTo(-0.18, 0.56);
      g.moveTo(0, 0.46); g.lineTo(0.18, 0.62);
      g.moveTo(0, 0.74); g.lineTo(-0.14, 0.88);
      g.moveTo(0, 0.78); g.lineTo(0.14, 0.92);
      g.stroke();
      g.restore();
    };

    drawLeaf(-0.78, 1.10, 0.62, 0.98, PAL.leafDark);
    drawLeaf(0.84, 1.24, -0.58, 0.90, PAL.leaf);

    // Botol jamu kaca gendut bulat ramah
    // Badan kaca (tint krem-biru lembut)
    g.fillStyle = ink('#e7f0f2');
    g.beginPath();
    g.moveTo(-0.34, 2.74);
    g.lineTo(-0.36, 2.38);
    g.bezierCurveTo(-0.98, 2.16, -1.16, 1.48, -1.04, 0.88);
    g.bezierCurveTo(-0.94, 0.48, -0.56, 0.36, 0, 0.36);
    g.bezierCurveTo(0.56, 0.36, 0.94, 0.48, 1.04, 0.88);
    g.bezierCurveTo(1.16, 1.48, 0.98, 2.16, 0.36, 2.38);
    g.lineTo(0.34, 2.74);
    g.closePath();
    g.fill();

    // Cairan jamu kuning kunyit penuh
    g.fillStyle = ink(PAL.turmeric);
    g.beginPath();
    g.moveTo(-0.92, 1.88);
    g.bezierCurveTo(-1.04, 1.40, -1.00, 0.90, -0.88, 0.66);
    g.bezierCurveTo(-0.74, 0.46, -0.44, 0.44, 0, 0.44);
    g.bezierCurveTo(0.44, 0.44, 0.74, 0.46, 0.88, 0.66);
    g.bezierCurveTo(1.00, 0.90, 1.04, 1.40, 0.92, 1.88);
    g.quadraticCurveTo(0, 1.72, -0.92, 1.88);
    g.closePath();
    g.fill();

    // Bayangan bawah cairan & permukaan atas
    g.fillStyle = ink(PAL.turmericDark, 'print');
    g.beginPath();
    g.moveTo(-0.84, 0.92);
    g.bezierCurveTo(-0.70, 0.46, 0.70, 0.46, 0.84, 0.92);
    g.bezierCurveTo(0.58, 0.66, -0.58, 0.66, -0.84, 0.92);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.turmericLight, 'print');
    fillEllipse(g, 0, 1.88, 0.90, 0.16, 0);

    // Kilau kaca kiri atas
    g.fillStyle = ink('#ffffff', 'print');
    g.beginPath();
    g.ellipse(-0.62, 1.46, 0.13, 0.46, 0.22, 0, Math.PI * 2);
    g.fill();
    fillEllipse(g, -0.52, 2.02, 0.08, 0.09, 0);

    // Bibir botol & tutup gabus kayu
    g.fillStyle = ink('#d6e4e8');
    fillRoundRect(g, -0.44, 2.66, 0.88, 0.18, 0.08);
    g.fillStyle = ink('#b8834d');
    fillRoundRect(g, -0.30, 2.82, 0.60, 0.40, 0.09);
    g.fillStyle = ink('#916133', 'print');
    fillRoundRect(g, -0.26, 2.84, 0.52, 0.09, 0.04);

    // Pita rafia di leher botol
    g.fillStyle = ink(PAL.bamboo);
    fillRoundRect(g, -0.42, 2.40, 0.84, 0.14, 0.05);

    // Dua irisan kunyit segar di depan bawah
    const drawTurmericSlice = (x, y, rx, ry, rot) => {
      g.save();
      g.translate(x, y);
      g.rotate(rot);
      g.fillStyle = ink(PAL.turmericDark);
      fillEllipse(g, 0, 0, rx, ry, 0);
      g.fillStyle = ink(PAL.turmeric);
      fillEllipse(g, 0, 0.02, rx * 0.84, ry * 0.80, 0);
      g.fillStyle = ink(PAL.turmericLight, 'print');
      fillEllipse(g, -0.02, 0.04, rx * 0.52, ry * 0.48, 0);
      g.strokeStyle = ink(PAL.turmericDark, 'print');
      g.lineWidth = 0.022;
      strokeEllipse(g, 0, 0.02, rx * 0.66, ry * 0.62, 0);
      g.restore();
    };
    drawTurmericSlice(-0.62, 0.50, 0.40, 0.26, -0.18);
    drawTurmericSlice(0.56, 0.46, 0.36, 0.24, 0.22);

    // Kilau segar kecil
    drawSparkle(g, ink(PAL.paperLight, 'print'), 0.68, 2.52, 0.14);
  };

  return renderDieCutIcon(draw, { name: 'jamu_sehat', outSize: 512, w: 3.8, h: 3.8, seed: 203 });
}

/** daun_sirih.png — Dua-tiga daun sirih berbentuk hati, hijau segar, sedikit kilau bersih. */
export function renderDaunSirih() {
  const drawBetelLeaf = (g, ink, x, y, rot, s, baseCol, lightCol, veinCol) => {
    g.save();
    g.translate(x, y);
    g.rotate(rot);
    g.scale(s, s);

    // Tangkai kecil
    g.strokeStyle = ink(veinCol);
    g.lineWidth = 0.11;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0, -0.42);
    g.quadraticCurveTo(0.06, -0.14, 0, 0.08);
    g.stroke();

    // Daun berbentuk hati meruncing di ujung atas (khas daun sirih)
    g.fillStyle = ink(baseCol);
    g.beginPath();
    g.moveTo(0, 0.08);
    g.bezierCurveTo(-0.32, -0.18, -0.96, 0.06, -0.84, 0.68);
    g.bezierCurveTo(-0.74, 1.18, -0.24, 1.56, 0, 1.82);
    g.bezierCurveTo(0.24, 1.56, 0.74, 1.18, 0.84, 0.68);
    g.bezierCurveTo(0.96, 0.06, 0.32, -0.18, 0, 0.08);
    g.closePath();
    g.fill();

    // Sisi kiri lebih terang (cahaya kiri atas)
    g.fillStyle = ink(lightCol, 'print');
    g.beginPath();
    g.moveTo(0, 0.14);
    g.bezierCurveTo(-0.26, -0.06, -0.78, 0.14, -0.68, 0.66);
    g.bezierCurveTo(-0.60, 1.08, -0.18, 1.42, 0, 1.66);
    g.closePath();
    g.fill();

    // Tulang daun melengkung sejajar (ciri khas daun sirih!)
    g.strokeStyle = ink(veinCol, 'print');
    g.lineWidth = 0.040;
    g.lineCap = 'round';
    g.beginPath();
    // Tengah
    g.moveTo(0, 0.08); g.lineTo(0, 1.64);
    // Lengkung dalam
    g.moveTo(0, 0.24); g.bezierCurveTo(-0.36, 0.42, -0.34, 1.02, -0.04, 1.46);
    g.moveTo(0, 0.24); g.bezierCurveTo(0.36, 0.42, 0.34, 1.02, 0.04, 1.46);
    // Lengkung luar
    g.moveTo(0, 0.18); g.bezierCurveTo(-0.62, 0.26, -0.66, 0.84, -0.26, 1.24);
    g.moveTo(0, 0.18); g.bezierCurveTo(0.62, 0.26, 0.66, 0.84, 0.26, 1.24);
    g.stroke();

    g.restore();
  };

  const draw = (g, ink) => {
    // 3 daun sirih tersusun kipas harmonis
    drawBetelLeaf(g, ink, -0.44, 0.96, 0.56, 0.94, '#458340', '#5fa457', '#2f5d2c');
    drawBetelLeaf(g, ink, 0.48, 0.98, -0.52, 0.92, '#4d9146', '#6eb463', '#33652f');
    drawBetelLeaf(g, ink, 0.02, 0.86, 0.03, 1.08, PAL.leaf, PAL.leafLight, '#356b30');

    // Kilau bersih di permukaan daun (penyuci debuff, menempel di siluet agar 0% terpotong)
    drawSparkle(g, ink(PAL.paperLight, 'print'), -0.34, 1.98, 0.19);
    drawSparkle(g, ink('#e2f7eb', 'print'), 0.44, 1.72, 0.15);
    drawSparkle(g, ink(PAL.paperLight, 'print'), 0.06, 2.38, 0.13);
  };

  return renderDieCutIcon(draw, { name: 'daun_sirih', outSize: 512, w: 3.8, h: 3.8, seed: 204 });
}

/** sambal_pedas.png — Cobek batu kecil berisi sambal merah dengan cabai merah di samping. */
export function renderSambalPedas() {
  const drawChili = (g, ink, x, y, rot, s = 1) => {
    g.save();
    g.translate(x, y);
    g.rotate(rot);
    g.scale(s, s);
    // Badan cabai merah melengkung gendut
    g.fillStyle = ink(PAL.chili);
    g.beginPath();
    g.moveTo(-0.46, 0.16);
    g.bezierCurveTo(-0.36, -0.24, 0.20, -0.34, 0.72, -0.06);
    g.quadraticCurveTo(0.84, 0.02, 0.70, 0.10);
    g.bezierCurveTo(0.28, 0.04, -0.14, 0.22, -0.34, 0.26);
    g.closePath();
    g.fill();
    // Kilau cabai
    g.fillStyle = ink(PAL.chiliLight, 'print');
    fillEllipse(g, -0.02, 0.06, 0.30, 0.06, -0.12);
    // Kelopak & tangkai hijau
    g.fillStyle = ink(PAL.leaf);
    fillEllipse(g, -0.44, 0.20, 0.12, 0.14, 0.4);
    g.strokeStyle = ink(PAL.leafDark);
    g.lineWidth = 0.07;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.50, 0.24);
    g.quadraticCurveTo(-0.70, 0.36, -0.74, 0.50);
    g.stroke();
    g.restore();
  };

  const draw = (g, ink) => {
    // Ulekan batu (di belakang/kanan atas cobek)
    g.save();
    g.translate(0.68, 2.10);
    g.rotate(-0.42);
    g.fillStyle = ink(PAL.stone);
    g.beginPath();
    g.moveTo(-0.30, -0.38);
    g.bezierCurveTo(-0.42, -0.08, -0.24, 0.46, -0.18, 0.68);
    g.bezierCurveTo(-0.12, 0.90, 0.22, 0.90, 0.24, 0.64);
    g.bezierCurveTo(0.28, 0.36, 0.38, -0.12, 0.26, -0.38);
    g.closePath();
    g.fill();
    g.fillStyle = ink(PAL.stoneLight, 'print');
    fillEllipse(g, -0.06, 0.36, 0.12, 0.34, 0.08);
    g.restore();

    // Badan cobek batu bulat (3/4 view)
    g.fillStyle = ink(PAL.stoneDark);
    g.beginPath();
    g.moveTo(-1.42, 1.88);
    g.bezierCurveTo(-1.46, 0.88, -0.92, 0.58, 0, 0.58);
    g.bezierCurveTo(0.92, 0.58, 1.46, 0.88, 1.42, 1.88);
    g.closePath();
    g.fill();

    // Bibir cobek atas
    g.fillStyle = ink(PAL.stone);
    fillEllipse(g, 0, 1.86, 1.44, 0.64, 0);
    // Cekungan dalam cobek
    g.fillStyle = ink(PAL.stoneDark, 'print');
    fillEllipse(g, 0, 1.82, 1.18, 0.48, 0);

    // Tekstur bintik batu halus
    g.fillStyle = ink(PAL.stoneLight, 'print');
    const spots = [[-0.96, 1.18], [-0.48, 0.86], [0.22, 0.82], [0.86, 1.04], [1.14, 1.54], [-1.16, 1.58]];
    spots.forEach(([sx, sy]) => fillEllipse(g, sx, sy, 0.06, 0.04, 0.3));

    // Isi sambal merah menggunung gurih
    g.fillStyle = ink(PAL.chili);
    g.beginPath();
    g.moveTo(-1.04, 1.78);
    g.bezierCurveTo(-0.92, 2.26, -0.32, 2.42, 0.06, 2.38);
    g.bezierCurveTo(0.56, 2.34, 0.98, 2.12, 1.02, 1.76);
    g.bezierCurveTo(0.84, 1.40, -0.84, 1.40, -1.04, 1.78);
    g.closePath();
    g.fill();

    // Gumpalan sambal & warna cerah
    g.fillStyle = ink(PAL.chiliLight, 'print');
    fillEllipse(g, -0.32, 2.02, 0.38, 0.18, -0.14);
    fillEllipse(g, 0.28, 1.94, 0.30, 0.14, 0.18);
    g.fillStyle = ink(PAL.chiliDark, 'print');
    fillEllipse(g, 0.08, 1.66, 0.56, 0.12, 0);

    // Biji cabai krem kecil di atas sambal
    g.fillStyle = ink('#f6e2b3', 'print');
    const seeds = [[-0.46, 1.88], [-0.14, 2.12], [0.18, 1.86], [0.46, 2.02], [-0.04, 1.76], [0.34, 1.74]];
    seeds.forEach(([sx, sy], i) => fillEllipse(g, sx, sy, 0.055, 0.032, i * 0.7));

    // Dua cabai merah segar di samping depan
    drawChili(g, ink, -0.74, 0.66, -0.26, 0.98);
    drawChili(g, ink, 0.64, 0.62, 0.42, 0.88);
  };

  return renderDieCutIcon(draw, { name: 'sambal_pedas', outSize: 512, w: 4.0, h: 3.8, seed: 205 });
}

// ---------------------------------------------------------------------------
// 3. BERKAH (256x256, seragam di atas cakram kertas krem #f4ecdc bertepi emas)
// ---------------------------------------------------------------------------

function renderBerkahBadge(name, seed, innerDraw) {
  const draw = (g, ink) => {
    const cx = 0, cy = 1.60, R = 1.38;
    // Cakram luar tepi emas tipis
    g.fillStyle = ink(PAL.goldMid);
    fillEllipse(g, cx, cy, R, R, 0);
    // Cakram utama kertas krem #f4ecdc
    g.fillStyle = ink(PAL.paper);
    fillEllipse(g, cx, cy, R - 0.11, R - 0.11, 0);
    // Cincin emas halus di dalam
    g.strokeStyle = ink(PAL.goldLight, 'print');
    g.lineWidth = 0.04;
    strokeEllipse(g, cx, cy, R - 0.19, R - 0.19, 0);

    g.save();
    g.translate(cx, cy);
    innerDraw(g, ink);
    g.restore();
  };

  return renderDieCutIcon(draw, {
    name,
    outSize: 256,
    w: 3.2,
    h: 3.2,
    res: 120,
    seed,
    marginFrac: 0.085,
    rimWidth: 0.056,
    darkWidth: 0.042,
    layerDepth: 0.48,
  });
}

/** berkah_huruf_emas.png — Ubin huruf emas berkilau dengan bentuk huruf Z sederhana. */
export function renderBerkahHurufEmas() {
  return renderBerkahBadge('berkah_huruf_emas', 301, (g, ink) => {
    g.save();
    g.rotate(-0.08);
    // Ubin emas tebal
    g.fillStyle = ink(PAL.goldDark);
    fillRoundRect(g, -0.74, -0.76, 1.48, 1.48, 0.22);
    g.fillStyle = ink(PAL.gold);
    fillRoundRect(g, -0.74, -0.66, 1.48, 1.44, 0.22);
    g.fillStyle = ink(PAL.goldLight, 'print');
    fillRoundRect(g, -0.60, -0.52, 1.20, 1.16, 0.14);

    // Huruf Z sederhana tebal
    g.strokeStyle = ink('#5c3412', 'print');
    g.lineWidth = 0.22;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.beginPath();
    g.moveTo(-0.34, 0.36);
    g.lineTo(0.34, 0.36);
    g.lineTo(-0.34, -0.32);
    g.lineTo(0.36, -0.32);
    g.stroke();
    g.restore();

    drawSparkle(g, ink(PAL.paperLight, 'print'), -0.82, 0.72, 0.22);
    drawSparkle(g, ink(PAL.goldLight, 'print'), 0.80, -0.58, 0.16);
  });
}

/** berkah_api_pembuka.png — Ubin kertas dengan nyala api kertas oranye. */
export function renderBerkahApiPembuka() {
  return renderBerkahBadge('berkah_api_pembuka', 302, (g, ink) => {
    // Ubin kertas krem di bawah
    g.fillStyle = ink(PAL.bambooDark);
    fillRoundRect(g, -0.72, -0.82, 1.44, 1.06, 0.18);
    g.fillStyle = ink(PAL.paperWarm);
    fillRoundRect(g, -0.72, -0.72, 1.44, 1.02, 0.18);

    // Nyala api kertas oranye berlapis 3
    g.fillStyle = ink(PAL.fireOuter);
    g.beginPath();
    g.moveTo(0, 1.02);
    g.bezierCurveTo(0.46, 0.62, 0.78, 0.18, 0.56, -0.34);
    g.bezierCurveTo(0.42, -0.66, -0.42, -0.66, -0.56, -0.34);
    g.bezierCurveTo(-0.78, 0.16, -0.42, 0.44, -0.26, 0.62);
    g.bezierCurveTo(-0.22, 0.42, -0.06, 0.76, 0, 1.02);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.fireMid);
    g.beginPath();
    g.moveTo(0.02, 0.68);
    g.bezierCurveTo(0.36, 0.34, 0.48, -0.04, 0.34, -0.38);
    g.bezierCurveTo(0.20, -0.56, -0.20, -0.56, -0.34, -0.38);
    g.bezierCurveTo(-0.48, -0.04, -0.30, 0.32, 0.02, 0.68);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.fireInner);
    fillEllipse(g, 0, -0.18, 0.20, 0.30, 0);
  });
}

/** berkah_tameng_daun.png — Perisai dari daun lebar hijau. */
export function renderBerkahTamengDaun() {
  return renderBerkahBadge('berkah_tameng_daun', 303, (g, ink) => {
    // Tangkai kecil di atas
    g.strokeStyle = ink(PAL.leafDark);
    g.lineWidth = 0.12;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0, 0.80); g.quadraticCurveTo(0.08, 1.00, 0.22, 1.04);
    g.stroke();

    // Perisai daun lebar
    g.fillStyle = ink(PAL.leaf);
    g.beginPath();
    g.moveTo(0, 0.88);
    g.bezierCurveTo(-0.56, 0.86, -0.92, 0.56, -0.84, 0.02);
    g.bezierCurveTo(-0.76, -0.52, -0.34, -0.88, 0, -1.04);
    g.bezierCurveTo(0.34, -0.88, 0.76, -0.52, 0.84, 0.02);
    g.bezierCurveTo(0.92, 0.56, 0.56, 0.86, 0, 0.88);
    g.closePath();
    g.fill();

    // Sisi kiri lebih cerah
    g.fillStyle = ink(PAL.leafLight, 'print');
    g.beginPath();
    g.moveTo(0, 0.78);
    g.bezierCurveTo(-0.48, 0.74, -0.78, 0.48, -0.72, 0.02);
    g.bezierCurveTo(-0.64, -0.44, -0.28, -0.76, 0, -0.90);
    g.closePath();
    g.fill();

    // Tulang daun & tepi perisai
    g.strokeStyle = ink(PAL.leafDark, 'print');
    g.lineWidth = 0.065;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0, 0.76); g.lineTo(0, -0.88);
    g.moveTo(0, 0.34); g.lineTo(-0.46, 0.52);
    g.moveTo(0, 0.34); g.lineTo(0.46, 0.52);
    g.moveTo(0, -0.06); g.lineTo(-0.48, 0.14);
    g.moveTo(0, -0.06); g.lineTo(0.48, 0.14);
    g.moveTo(0, -0.44); g.lineTo(-0.34, -0.26);
    g.moveTo(0, -0.44); g.lineTo(0.34, -0.26);
    g.stroke();
  });
}

/** berkah_napas_panjang.png — Hati merah muda dengan hembusan angin kertas. */
export function renderBerkahNapasPanjang() {
  return renderBerkahBadge('berkah_napas_panjang', 304, (g, ink) => {
    // Hembusan angin kertas di belakang
    g.strokeStyle = ink(PAL.wind);
    g.lineWidth = 0.15;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.96, 0.44);
    g.bezierCurveTo(-0.36, 0.68, 0.44, 0.72, 0.88, 0.44);
    g.moveTo(-0.98, -0.42);
    g.bezierCurveTo(-0.34, -0.68, 0.48, -0.64, 0.92, -0.34);
    g.stroke();

    // Hati merah muda plump di tengah
    g.fillStyle = ink(PAL.heart);
    drawHeartPath(g, -0.02, 0.02, 0.92);
    g.fill();

    // Kilau hati kiri atas
    g.fillStyle = ink(PAL.heartLight, 'print');
    fillEllipse(g, -0.34, 0.24, 0.22, 0.14, 0.48);

    // Gelombang angin kertas melingkar di depan bawah
    g.strokeStyle = ink(PAL.windLight);
    g.lineWidth = 0.12;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.76, -0.14);
    g.bezierCurveTo(-0.20, -0.34, 0.36, -0.20, 0.78, 0.04);
    g.bezierCurveTo(0.96, 0.14, 0.92, 0.34, 0.74, 0.30);
    g.stroke();
  });
}

/** berkah_jamu_kunyit.png — Gelas jamu kecil + akar kunyit. */
export function renderBerkahJamuKunyit() {
  return renderBerkahBadge('berkah_jamu_kunyit', 305, (g, ink) => {
    // Daun kecil di belakang
    g.fillStyle = ink(PAL.leaf);
    fillEllipse(g, -0.46, 0.48, 0.26, 0.42, 0.45);

    // Gelas jamu kecil
    g.fillStyle = ink('#e6f0f2');
    fillPoly(g, [
      [-0.56, 0.66],
      [0.34, 0.66],
      [0.22, -0.58],
      [-0.44, -0.58],
    ]);
    // Isi jamu kuning kunyit
    g.fillStyle = ink(PAL.turmeric);
    fillPoly(g, [
      [-0.48, 0.40],
      [0.26, 0.40],
      [0.16, -0.50],
      [-0.38, -0.50],
    ]);
    g.fillStyle = ink(PAL.turmericLight, 'print');
    fillEllipse(g, -0.11, 0.40, 0.37, 0.09, 0);
    // Kilau gelas
    g.fillStyle = ink('#ffffff', 'print');
    fillRoundRect(g, -0.36, -0.36, 0.10, 0.64, 0.04);

    // Akar/rimpang kunyit beruas di kanan bawah
    g.save();
    g.translate(0.40, -0.40);
    g.rotate(-0.25);
    g.fillStyle = ink(PAL.turmericDark);
    fillEllipse(g, -0.16, 0.02, 0.34, 0.20, 0.1);
    fillEllipse(g, 0.20, -0.02, 0.32, 0.18, -0.15);
    fillEllipse(g, 0.44, 0.16, 0.20, 0.13, 0.55);
    g.fillStyle = ink(PAL.turmericLight, 'print');
    fillEllipse(g, -0.16, 0.06, 0.18, 0.08, 0.1);
    fillEllipse(g, 0.18, 0.02, 0.16, 0.07, -0.15);
    g.restore();
  });
}

/** berkah_mata_elang.png — Kepala elang jawa lucu bermata tajam (ramah anak). */
export function renderBerkahMataElang() {
  return renderBerkahBadge('berkah_mata_elang', 306, (g, ink) => {
    // Jambul khas Elang Jawa (2 bulu tegak lucu di puncak kepala)
    g.fillStyle = ink('#5e3b25');
    g.beginPath();
    g.moveTo(-0.18, 0.42);
    g.quadraticCurveTo(-0.50, 0.96, -0.18, 1.06);
    g.quadraticCurveTo(-0.06, 0.80, 0.02, 0.48);
    g.closePath();
    g.fill();
    g.fillStyle = ink('#7b4f33');
    g.beginPath();
    g.moveTo(-0.04, 0.46);
    g.quadraticCurveTo(-0.16, 0.92, 0.14, 0.98);
    g.quadraticCurveTo(0.20, 0.72, 0.16, 0.44);
    g.closePath();
    g.fill();

    // Kepala bulat elang coklat hangat
    g.fillStyle = ink('#825437');
    g.beginPath();
    g.arc(-0.08, -0.08, 0.74, 0, Math.PI * 2);
    g.fill();

    // Leher bulu krem di bawah
    g.fillStyle = ink(PAL.paperWarm);
    fillEllipse(g, -0.14, -0.66, 0.54, 0.28, 0);

    // Topeng wajah krem lembut
    g.fillStyle = ink(PAL.paperLight);
    fillEllipse(g, 0.08, -0.08, 0.52, 0.44, 0.1);

    // Paruh melengkung emas lucu
    g.fillStyle = ink(PAL.gold);
    g.beginPath();
    g.moveTo(0.38, 0.06);
    g.bezierCurveTo(0.84, 0.06, 1.04, -0.16, 0.90, -0.44);
    g.bezierCurveTo(0.76, -0.26, 0.58, -0.24, 0.36, -0.22);
    g.closePath();
    g.fill();
    g.fillStyle = ink(PAL.goldLight, 'print');
    fillEllipse(g, 0.62, -0.04, 0.18, 0.06, -0.22);

    // Mata tajam ramah (amber besar + pupil + kilau + alis tegas)
    g.fillStyle = ink('#f2b33d');
    fillEllipse(g, 0.10, 0.04, 0.24, 0.22, 0);
    g.fillStyle = ink(PAL.ink);
    fillEllipse(g, 0.14, 0.03, 0.13, 0.14, 0);
    g.fillStyle = ink('#ffffff', 'print');
    fillEllipse(g, 0.07, 0.10, 0.06, 0.06, 0);

    // Alis tajam elang (khas fokus, tetap lucu)
    g.strokeStyle = ink('#4a2812');
    g.lineWidth = 0.11;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.22, 0.32);
    g.lineTo(0.36, 0.16);
    g.stroke();

    // Pipi merah muda ramah anak
    g.fillStyle = ink(PAL.heartLight, 'print');
    fillEllipse(g, -0.18, -0.24, 0.14, 0.09, 0);
  });
}

/** berkah_lidah_tajam.png — Balon bicara kertas dengan kilat tajam di dalamnya (tanpa huruf). */
export function renderBerkahLidahTajam() {
  return renderBerkahBadge('berkah_lidah_tajam', 307, (g, ink) => {
    // Balon bicara kertas (badan + ekor satu jalur rapi)
    const bubblePath = () => {
      g.beginPath();
      g.moveTo(-0.56, -0.42);
      g.lineTo(-0.84, -0.88);
      g.lineTo(-0.18, -0.54);
      g.bezierCurveTo(0.56, -0.60, 0.96, -0.24, 0.94, 0.16);
      g.bezierCurveTo(0.92, 0.62, 0.44, 0.86, 0.00, 0.86);
      g.bezierCurveTo(-0.52, 0.86, -0.94, 0.56, -0.94, 0.14);
      g.bezierCurveTo(-0.94, -0.10, -0.78, -0.32, -0.56, -0.42);
      g.closePath();
    };
    g.fillStyle = ink(PAL.paperLight);
    bubblePath();
    g.fill();
    g.strokeStyle = ink(PAL.inkWarm, 'print');
    g.lineWidth = 0.065;
    g.lineJoin = 'round';
    bubblePath();
    g.stroke();

    // Kilat tajam oranye-emas di dalam balon (tanpa huruf)
    g.fillStyle = ink(PAL.fireMid);
    fillPoly(g, [
      [0.14, 0.62],
      [-0.36, 0.04],
      [0.02, 0.04],
      [-0.16, -0.44],
      [0.38, 0.18],
      [0.00, 0.18],
    ]);
    g.fillStyle = ink(PAL.fireInner, 'print');
    fillPoly(g, [
      [0.08, 0.44],
      [-0.22, 0.08],
      [0.06, 0.08],
      [-0.06, -0.26],
      [0.24, 0.16],
      [-0.02, 0.16],
    ]);
  });
}

/** berkah_kocok_gratis.png — Dua panah melingkar kertas mengelilingi ubin kecil. */
export function renderBerkahKocokGratis() {
  return renderBerkahBadge('berkah_kocok_gratis', 308, (g, ink) => {
    // Dua panah melingkar teal mengelilingi ubin
    const drawArcArrow = (startA, endA, tipA) => {
      g.strokeStyle = ink(PAL.teal);
      g.lineWidth = 0.20;
      g.lineCap = 'round';
      g.beginPath();
      g.arc(0, 0, 0.84, startA, endA, false);
      g.stroke();

      // Kepala panah segitiga
      g.save();
      g.translate(Math.cos(tipA) * 0.84, Math.sin(tipA) * 0.84);
      g.rotate(tipA + Math.PI * 0.5);
      g.fillStyle = ink(PAL.teal);
      fillPoly(g, [
        [0.26, 0],
        [-0.14, 0.24],
        [-0.14, -0.24],
      ]);
      g.restore();
    };
    drawArcArrow(0.25, 2.55, 2.65);
    drawArcArrow(Math.PI + 0.25, Math.PI + 2.55, Math.PI + 2.65);

    // Ubin kecil kertas di tengah (tanpa huruf)
    g.save();
    g.rotate(-0.10);
    g.fillStyle = ink(PAL.bambooDark);
    fillRoundRect(g, -0.40, -0.44, 0.80, 0.80, 0.14);
    g.fillStyle = ink(PAL.paperWarm);
    fillRoundRect(g, -0.40, -0.36, 0.80, 0.78, 0.14);
    g.fillStyle = ink(PAL.paperLight, 'print');
    fillRoundRect(g, -0.28, -0.24, 0.56, 0.54, 0.09);
    g.restore();
  });
}

/** berkah_air_kelapa.png — Kelapa muda terbelah dengan sedotan. */
export function renderBerkahAirKelapa() {
  return renderBerkahBadge('berkah_air_kelapa', 309, (g, ink) => {
    // Sedotan belang merah-krem menyembul dari dalam kelapa
    g.save();
    g.translate(0.18, 0.34);
    g.rotate(-0.32);
    g.fillStyle = ink(PAL.paperLight);
    fillRoundRect(g, -0.09, -0.20, 0.18, 0.92, 0.06);
    g.fillStyle = ink(PAL.heart, 'print');
    fillRoundRect(g, -0.09, 0.04, 0.18, 0.14, 0.02);
    fillRoundRect(g, -0.09, 0.34, 0.18, 0.14, 0.02);
    fillRoundRect(g, -0.09, 0.60, 0.18, 0.10, 0.02);
    g.restore();

    // Kulit kelapa muda hijau bulat
    g.fillStyle = ink(PAL.leaf);
    g.beginPath();
    g.arc(0, -0.14, 0.84, Math.PI, 0, false); // bawah bulat (y UP: PI..0 lewat bawah)
    g.lineTo(0.84, -0.02);
    g.lineTo(-0.84, -0.02);
    g.closePath();
    g.fill();

    // Bagian belakang bibir kelapa
    g.fillStyle = ink(PAL.leafLight);
    fillEllipse(g, 0, -0.02, 0.84, 0.34, 0);

    // Daging kelapa putih tebal
    g.fillStyle = ink('#fbf7ee');
    fillEllipse(g, 0, -0.02, 0.70, 0.27, 0);

    // Air kelapa segar biru muda di tengah
    g.fillStyle = ink('#bfe3ee');
    fillEllipse(g, 0, -0.04, 0.52, 0.18, 0);

    // Kilau air
    g.fillStyle = ink('#ffffff', 'print');
    fillEllipse(g, -0.18, 0.00, 0.16, 0.05, -0.1);
  });
}

// ---------------------------------------------------------------------------
// 4. EFEK UBIN (256x256, overlay murni tanpa ubin, sudut alpha=0, bbox aman)
// ---------------------------------------------------------------------------

/** ubin_retak.png — Retakan kertas coklat tua bercabang + serpih terangkat. */
export function renderUbinRetak() {
  const S = 256;
  const c = document.createElement('canvas');
  c.width = S;
  c.height = S;
  const g = c.getContext('2d');
  const r = P2.rng(401);

  // Titik pusat retakan sedikit off-center agar organik
  const ox = 114, oy = 118;

  // Cabang utama (semua titik ketat di dalam [16..240] agar bbox tak menyentuh tepi)
  const branches = [
    [[ox, oy], [96, 86], [76, 62], [44, 42], [22, 26]],
    [[ox, oy], [134, 92], [164, 72], [198, 52], [228, 34]],
    [[ox, oy], [148, 128], [186, 138], [218, 152], [238, 166]],
    [[ox, oy], [124, 154], [134, 192], [144, 224], [150, 238]],
    [[ox, oy], [86, 142], [58, 170], [34, 202], [22, 224]],
    [[ox, oy], [78, 114], [48, 108], [24, 114]],
    // Cabang sekunder
    [[76, 62], [86, 36], [96, 20]],
    [[164, 72], [174, 40], [182, 22]],
    [[186, 138], [206, 114], [226, 98]],
    [[134, 192], [106, 212], [84, 232]],
    [[58, 170], [32, 162], [18, 156]],
    [[148, 128], [168, 174], [188, 204], [204, 226]],
  ];

  const strokePath = (pts) => {
    g.beginPath();
    pts.forEach(([x, y], i) => (i === 0 ? g.moveTo(x, y) : g.lineTo(x, y)));
    g.stroke();
  };

  g.lineCap = 'round';
  g.lineJoin = 'round';

  // 1. Kilau tepi kertas robek (cahaya kiri atas)
  g.save();
  g.translate(-1.8, -1.8);
  g.strokeStyle = 'rgba(255, 245, 224, 0.72)';
  branches.forEach((pts, idx) => {
    g.lineWidth = idx < 6 ? 5.2 : 3.2;
    strokePath(pts);
  });
  g.restore();

  // 2. Bayangan hangat tipis di sisi kanan-bawah celah retak
  g.save();
  g.translate(2.2, 2.6);
  g.strokeStyle = 'rgba(90, 58, 30, 0.34)';
  branches.forEach((pts, idx) => {
    g.lineWidth = idx < 6 ? 5.6 : 3.4;
    strokePath(pts);
  });
  g.restore();

  // 3. Garis retak utama coklat tua (#3a2419) menipis ke ujung
  branches.forEach((pts, idx) => {
    const baseW = idx < 6 ? 5.4 : 3.2;
    for (let i = 0; i < pts.length - 1; i++) {
      const t = i / (pts.length - 1);
      g.strokeStyle = PAL.ink;
      g.lineWidth = Math.max(1.4, baseW * (1 - t * 0.62));
      g.beginPath();
      g.moveTo(pts[i][0], pts[i][1]);
      g.lineTo(pts[i + 1][0], pts[i + 1][1]);
      g.stroke();
    }
  });

  // 4. Serpih kertas terangkat (3 potongan kecil di dekat pusat & cabang utama)
  const shards = [
    [[ox - 4, oy - 6], [ox - 28, oy - 22], [ox - 10, oy - 34]],
    [[ox + 6, oy + 4], [ox + 34, oy + 14], [ox + 16, oy + 32]],
    [[164, 72], [186, 60], [180, 86]],
    [[64, 164], [48, 184], [74, 182]],
  ];
  shards.forEach((poly) => {
    g.save();
    g.shadowColor = 'rgba(90, 58, 30, 0.42)';
    g.shadowBlur = 4;
    g.shadowOffsetX = 3;
    g.shadowOffsetY = 4;
    g.fillStyle = PAL.paper;
    fillPoly(g, poly);
    g.restore();

    g.strokeStyle = PAL.ink;
    g.lineWidth = 1.6;
    g.beginPath();
    poly.forEach(([x, y], i) => (i === 0 ? g.moveTo(x, y) : g.lineTo(x, y)));
    g.closePath();
    g.stroke();
  });

  // 5. Lubang retak kecil di titik tumbukan
  g.fillStyle = PAL.ink;
  fillPoly(g, [
    [ox - 6, oy - 4],
    [ox + 5, oy - 7],
    [ox + 8, oy + 3],
    [ox - 2, oy + 8],
    [ox - 8, oy + 2],
  ]);

  // Titik serpih debu kertas kecil (deterministik)
  for (let i = 0; i < 8; i++) {
    const px = 42 + r() * 172;
    const py = 42 + r() * 172;
    g.fillStyle = i % 2 === 0 ? PAL.inkWarm : PAL.paperWarm;
    fillEllipse(g, px, py, 2.2 + r() * 1.8, 1.4 + r() * 1.4, r() * Math.PI);
  }

  return c;
}

/** ubin_kabut.png — Kabut kertas tisu putih keabu semi-transparan berlapis 3 lembar bergelombang (tengah 92-97%, tutup >=85%). */
export function renderUbinKabut() {
  const S = 256;
  const c = document.createElement('canvas');
  c.width = S;
  c.height = S;
  const g = c.getContext('2d');
  const sheet = getCardstockSheet();

  // Helper membuat 1 lembar kertas tisu bergelombang (alpha parsial murni)
  const makeTissueLayer = (seed, cx, cy, rx, ry, exp, lobes, amp, fillCol, edgeCol) => {
    const lc = document.createElement('canvas');
    lc.width = S;
    lc.height = S;
    const lg = lc.getContext('2d');
    const r = P2.rng(seed);
    const phase = r() * Math.PI * 2;
    const phase2 = r() * Math.PI * 2;

    const pts = [];
    const N = 84;
    for (let i = 0; i < N; i++) {
      const a = (i / N) * Math.PI * 2;
      const sq = 1 / Math.pow(Math.pow(Math.abs(Math.cos(a)), exp) + Math.pow(Math.abs(Math.sin(a)), exp), 1 / exp);
      const wave = 1 + amp * Math.sin(a * lobes + phase) + amp * 0.45 * Math.cos(a * (lobes + 3) + phase2);
      const px = cx + Math.cos(a) * rx * Math.min(1.24, sq) * wave;
      const py = cy + Math.sin(a) * ry * Math.min(1.24, sq) * wave;
      pts.push([Math.max(4, Math.min(S - 4, px)), Math.max(4, Math.min(S - 4, py))]);
    }

    lg.save();
    lg.beginPath();
    pts.forEach(([x, y], i) => (i === 0 ? lg.moveTo(x, y) : lg.lineTo(x, y)));
    lg.closePath();
    lg.fillStyle = fillCol;
    lg.fill();

    // Serat kertas tisu halus di dalam bentuk
    lg.clip();
    lg.globalCompositeOperation = 'multiply';
    lg.globalAlpha = 0.22;
    lg.drawImage(sheet, 0, 0, S, S);
    lg.restore();

    // Tepi lembut kertas tisu (garis halus bukan hitam)
    lg.strokeStyle = edgeCol;
    lg.lineWidth = 2.0;
    lg.beginPath();
    pts.forEach(([x, y], i) => (i === 0 ? lg.moveTo(x, y) : lg.lineTo(x, y)));
    lg.closePath();
    lg.stroke();

    return lc;
  };

  // 3 lembar tisu berlapis bergelombang: L1 menutup >=88% area (sudut membulat), L2+L3 menebalkan tengah ke ~94-95%
  const L1 = makeTissueLayer(501, 128, 128, 121, 121, 5.6, 8, 0.026, '#dfe5ec', 'rgba(130, 146, 162, 0.55)');
  const L2 = makeTissueLayer(502, 126, 126, 111, 108, 4.0, 6, 0.048, '#edf1f5', 'rgba(155, 168, 182, 0.52)');
  const L3 = makeTissueLayer(503, 130, 125, 96, 92, 3.4, 7, 0.062, '#f6f8fb', 'rgba(178, 190, 202, 0.48)');

  // Komposit alpha terkendali: 1 - (1-0.65)(1-0.62)(1-0.58) ≈ 0.944 (alpha tengah ~241, 0.92-0.97)
  g.save();
  g.globalAlpha = 0.65;
  g.drawImage(L1, 0, 0);
  g.globalAlpha = 0.62;
  g.drawImage(L2, 0, 0);
  g.globalAlpha = 0.58;
  g.drawImage(L3, 0, 0);

  // Goresan lipatan kertas tisu lembut
  g.globalAlpha = 0.28;
  g.strokeStyle = '#9aaaba';
  g.lineWidth = 2.4;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(52, 98); g.quadraticCurveTo(126, 82, 202, 106);
  g.moveTo(60, 154); g.quadraticCurveTo(132, 172, 200, 146);
  g.stroke();
  g.restore();

  return c;
}

// ---------------------------------------------------------------------------
// 5. LAIN-LAIN (1024x1024)
// ---------------------------------------------------------------------------

/** rumah_sulah_nyanda.png — Rumah panggung Baduy (terinspirasi), atap ijuk miring memanjang ke satu sisi. */
export function renderRumahSulahNyanda() {
  const draw = (g, ink) => {
    // --- Batu umpak & tiang kayu panggung (dasar di y = 0.08) ---
    const postXs = [-1.42, -0.58, 0.34, 1.24];
    postXs.forEach((px, i) => {
      // Batu umpak abu-coklat hangat
      g.fillStyle = ink(PAL.stone);
      fillEllipse(g, px, 0.16, 0.19, 0.11, 0);
      g.fillStyle = ink(PAL.stoneLight, 'print');
      fillEllipse(g, px - 0.04, 0.19, 0.10, 0.05, 0);

      // Tiang kayu
      g.fillStyle = ink(i % 2 === 0 ? PAL.hilt : PAL.woodDark);
      fillRoundRect(g, px - 0.08, 0.20, 0.16, 0.68, 0.03);
    });

    // Balok lantai panggung melintang
    g.fillStyle = ink(PAL.woodDark);
    fillRoundRect(g, -1.66, 0.78, 3.24, 0.16, 0.04);
    g.fillStyle = ink(PAL.bambooDark);
    fillRoundRect(g, -1.62, 0.90, 3.16, 0.10, 0.03);

    // --- Dinding anyaman bambu krem (bilik) ---
    // Ruang utama (kiri-tengah) + beranda kecil (sosoro) di kanan
    g.fillStyle = ink(PAL.paperWarm);
    fillRoundRect(g, -1.48, 0.98, 2.74, 1.32, 0.04);

    // Pola anyaman bambu halus (garis silang lembut)
    g.strokeStyle = ink(PAL.bambooDark, 'print');
    g.lineWidth = 0.022;
    for (let y = 1.12; y <= 2.20; y += 0.18) {
      g.beginPath();
      g.moveTo(-1.44, y); g.lineTo(1.22, y);
      g.stroke();
    }
    for (let x = -1.30; x <= 1.12; x += 0.22) {
      g.beginPath();
      g.moveTo(x, 1.00); g.lineTo(x, 2.26);
      g.stroke();
    }

    // Rangka kayu tegak dinding
    g.fillStyle = ink(PAL.hilt);
    [-1.48, -0.58, 0.34, 1.22].forEach((rx) => {
      fillRoundRect(g, rx - 0.05, 0.96, 0.10, 1.36, 0.02);
    });

    // Pintu kayu hangat di sisi kanan (menghadap beranda)
    g.fillStyle = ink(PAL.woodDark);
    fillRoundRect(g, 0.54, 1.00, 0.50, 0.92, 0.04);
    g.fillStyle = ink(PAL.hilt, 'print');
    fillRoundRect(g, 0.60, 1.04, 0.38, 0.84, 0.03);
    // Palang pintu bambu
    g.strokeStyle = ink(PAL.bamboo, 'print');
    g.lineWidth = 0.03;
    g.beginPath();
    g.moveTo(0.62, 1.36); g.lineTo(0.96, 1.36);
    g.moveTo(0.62, 1.62); g.lineTo(0.96, 1.62);
    g.stroke();

    // Jendela kecil berbingkai bambu di dinding kiri
    g.fillStyle = ink(PAL.woodDark);
    fillRoundRect(g, -1.16, 1.38, 0.42, 0.38, 0.04);
    g.fillStyle = ink('#473123', 'print');
    fillRoundRect(g, -1.10, 1.44, 0.30, 0.26, 0.02);
    // Kisi bambu jendela
    g.strokeStyle = ink(PAL.bamboo, 'print');
    g.lineWidth = 0.026;
    g.beginPath();
    g.moveTo(-1.00, 1.44); g.lineTo(-1.00, 1.70);
    g.moveTo(-0.90, 1.44); g.lineTo(-0.90, 1.70);
    g.stroke();

    // --- Atap ijuk/kirai miring memanjang ke satu sisi (khas Sulah Nyanda!) ---
    // Sisi belakang (kiri) lebih pendek & curam; sisi depan (kanan) memanjang landai menaungi beranda
    g.fillStyle = ink(PAL.thatchDark);
    fillPoly(g, [
      [-0.58, 3.42],   // puncak bubungan kiri
      [-0.22, 3.46],   // puncak bubungan kanan
      [2.02, 1.88],    // cucuran atap depan memanjang ke kanan!
      [1.92, 1.72],
      [-1.78, 1.94],   // cucuran atap belakang lebih pendek di kiri
      [-1.84, 2.08],
    ]);

    // Lapisan ijuk utama lebih hangat di atas
    g.fillStyle = ink(PAL.thatch);
    fillPoly(g, [
      [-0.56, 3.40],
      [-0.24, 3.44],
      [1.96, 1.94],
      [0.34, 2.12],
      [-1.74, 2.04],
    ]);

    // Sorotan sisi kiri atas atap (cahaya kiri atas)
    g.fillStyle = ink(PAL.thatchLight, 'print');
    fillPoly(g, [
      [-0.54, 3.36],
      [-0.36, 3.36],
      [-1.30, 2.10],
      [-1.66, 2.08],
    ]);

    // Lapisan tirai rumbia/ijuk bertingkat (memberi tekstur atap organik)
    g.strokeStyle = ink(PAL.thatchDark, 'print');
    g.lineWidth = 0.038;
    g.lineCap = 'round';
    const roofTiers = [
      [[-1.46, 2.34], [-0.46, 2.36], [1.56, 2.22]],
      [[-1.18, 2.68], [-0.42, 2.70], [1.06, 2.58]],
      [[-0.90, 3.02], [-0.40, 3.04], [0.56, 2.94]],
    ];
    roofTiers.forEach(([a, b, c]) => {
      g.beginPath();
      g.moveTo(a[0], a[1]); g.lineTo(b[0], b[1]); g.lineTo(c[0], c[1]);
      g.stroke();
    });

    // Garis serat vertikal ijuk
    g.lineWidth = 0.022;
    for (let i = 0; i < 11; i++) {
      const t = i / 10;
      const topX = -0.52 + t * 0.28;
      const botX = -1.56 + t * 3.24;
      g.beginPath();
      g.moveTo(topX, 3.32);
      g.lineTo(botX, 1.96);
      g.stroke();
    }

    // Batang bambu penguat bubungan atap
    g.fillStyle = ink(PAL.bamboo);
    fillRoundRect(g, -0.66, 3.36, 0.54, 0.14, 0.06);

    // --- Tangga bambu kecil bersandar di depan kanan ---
    g.save();
    g.translate(1.36, 0.10);
    // Dua rel bambu miring
    g.strokeStyle = ink(PAL.bamboo);
    g.lineWidth = 0.085;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.08, 0.88); g.lineTo(0.28, 0.02);
    g.moveTo(0.22, 0.88);  g.lineTo(0.58, 0.02);
    g.stroke();
    // 4 anak tangga bambu
    g.strokeStyle = ink(PAL.bambooDark);
    g.lineWidth = 0.065;
    for (let k = 0; k < 4; k++) {
      const f = (k + 0.6) / 4.2;
      const lx = -0.08 + f * 0.36;
      const rx = 0.22 + f * 0.36;
      const ly = 0.88 - f * 0.86;
      g.beginPath();
      g.moveTo(lx, ly); g.lineTo(rx, ly);
      g.stroke();
    }
    g.restore();
  };

  return renderDieCutIcon(draw, {
    name: 'rumah_sulah_nyanda',
    outSize: 1024,
    w: 4.4,
    h: 3.9,
    res: 150,
    seed: 601,
    marginFrac: 0.075,
    alignBottom: true,
    groundShadow: { yFrac: 0.985, rxFrac: 0.44, ryFrac: 0.024, alpha: 0.30 },
  });
}

/** tas_pusaka.png — Tas pengembara kain coklat/krem, tali bahu, minimal 8 kantong terlihat jelas, kancing kayu. */
export function renderTasPusaka() {
  const drawWoodButton = (g, ink, x, y, r = 0.085) => {
    g.fillStyle = ink(PAL.woodDark);
    fillEllipse(g, x, y, r, r, 0);
    g.fillStyle = ink(PAL.woodLight, 'print');
    fillEllipse(g, x - r * 0.16, y + r * 0.16, r * 0.55, r * 0.50, 0);
    // 2 lubang kancing
    g.fillStyle = ink(PAL.ink, 'print');
    fillEllipse(g, x - r * 0.24, y, r * 0.14, r * 0.14, 0);
    fillEllipse(g, x + r * 0.24, y, r * 0.14, r * 0.14, 0);
  };

  const draw = (g, ink) => {
    // --- Tali bahu melengkung di atas (dengan gesper kuningan) ---
    g.strokeStyle = ink(PAL.bagDark);
    g.lineWidth = 0.26;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-1.38, 2.38);
    g.bezierCurveTo(-1.44, 3.68, 1.44, 3.68, 1.38, 2.38);
    g.stroke();

    g.strokeStyle = ink(PAL.bagMain, 'print');
    g.lineWidth = 0.16;
    g.beginPath();
    g.moveTo(-1.38, 2.42);
    g.bezierCurveTo(-1.42, 3.64, 1.42, 3.64, 1.38, 2.42);
    g.stroke();

    // Gesper kuningan di tali bahu kiri
    g.fillStyle = ink(PAL.goldMid);
    fillRoundRect(g, -1.26, 2.94, 0.28, 0.22, 0.05);
    g.fillStyle = ink(PAL.bagDark, 'print');
    fillRoundRect(g, -1.20, 2.99, 0.16, 0.12, 0.03);

    // --- KANTONG SAMPING #1 (kiri) & #2 (kanan) ---
    const drawSidePocket = (side) => {
      const sx = side < 0 ? -1.84 : 1.34;
      g.fillStyle = ink(PAL.bagDark);
      fillRoundRect(g, sx, 0.62, 0.50, 1.14, 0.16);
      g.fillStyle = ink(PAL.bagLight);
      fillRoundRect(g, sx + (side < 0 ? 0.04 : 0.02), 0.72, 0.44, 0.96, 0.12);
      // Tutup kantong samping
      g.fillStyle = ink(PAL.bagCream);
      fillRoundRect(g, sx + 0.02, 1.44, 0.46, 0.34, 0.12);
      drawWoodButton(g, ink, sx + 0.25, 1.54, 0.075);
    };
    drawSidePocket(-1);
    drawSidePocket(1);

    // --- Badan utama tas pengembara (kain coklat hangat bulat ramah) ---
    g.fillStyle = ink(PAL.bagMain);
    fillRoundRect(g, -1.48, 0.26, 2.96, 2.26, 0.34);

    // Jahitan tepi krem halus di badan tas
    g.strokeStyle = ink(PAL.bagCream, 'print');
    g.lineWidth = 0.032;
    g.setLineDash([0.08, 0.08]);
    strokeRoundRect(g, -1.36, 0.38, 2.72, 2.02, 0.26);
    g.setLineDash([]);

    // --- Tutup tas utama (flap kain krem bermotif kawung samar) ---
    g.fillStyle = ink(PAL.bagCream);
    g.beginPath();
    g.moveTo(-1.46, 2.48);
    g.lineTo(1.46, 2.48);
    g.lineTo(1.42, 1.76);
    g.quadraticCurveTo(0, 1.54, -1.42, 1.76);
    g.closePath();
    g.fill();

    // Motif kawung/kotak samar di tutup tas
    g.strokeStyle = ink(PAL.bambooDark, 'print');
    g.lineWidth = 0.024;
    for (let kx = -1.04; kx <= 1.04; kx += 0.52) {
      strokeEllipse(g, kx, 2.10, 0.16, 0.09, 0.45);
      strokeEllipse(g, kx, 2.10, 0.16, 0.09, -0.45);
    }

    // --- KANTONG TUTUP #3 (kiri atas) & #4 (kanan atas) di permukaan flap ---
    const drawFlapPocket = (px) => {
      g.fillStyle = ink(PAL.bagLight);
      fillRoundRect(g, px, 1.84, 0.72, 0.46, 0.10);
      g.fillStyle = ink(PAL.bagMain, 'print');
      fillRoundRect(g, px + 0.04, 2.18, 0.64, 0.12, 0.05);
      drawWoodButton(g, ink, px + 0.36, 2.12, 0.07);
    };
    drawFlapPocket(-1.12);
    drawFlapPocket(0.40);

    // Dua sabuk pengikat flap dengan kancing kayu besar
    [-0.56, 0.56].forEach((bx) => {
      g.fillStyle = ink(PAL.bagDark);
      fillRoundRect(g, bx - 0.10, 1.48, 0.20, 0.94, 0.06);
      g.fillStyle = ink(PAL.goldMid);
      fillRoundRect(g, bx - 0.12, 1.62, 0.24, 0.16, 0.04);
      drawWoodButton(g, ink, bx, 1.54, 0.085);
    });

    // --- BARIS TENGAH: 3 KANTONG DEPAN (#5, #6, #7) ---
    const midXs = [-1.26, -0.38, 0.50];
    midXs.forEach((px, i) => {
      g.fillStyle = ink(i === 1 ? PAL.bagCream : PAL.bagLight);
      fillRoundRect(g, px, 0.92, 0.76, 0.62, 0.12);
      // Tutup kecil berkancing kayu
      g.fillStyle = ink(i === 1 ? PAL.bagLight : PAL.bagCream);
      fillRoundRect(g, px + 0.02, 1.34, 0.72, 0.22, 0.08);
      drawWoodButton(g, ink, px + 0.38, 1.40, 0.075);
    });

    // --- BARIS BAWAH: 3 KANTONG MINI (#8, #9, #10) --- (Total 10 kantong jelas terlihat!)
    const botXs = [-1.26, -0.38, 0.50];
    botXs.forEach((px, i) => {
      g.fillStyle = ink(i === 1 ? PAL.bagLight : PAL.bagCream);
      fillRoundRect(g, px, 0.38, 0.76, 0.46, 0.10);
      // Garis saku atas
      g.fillStyle = ink(PAL.bagDark, 'print');
      fillRoundRect(g, px + 0.06, 0.74, 0.64, 0.08, 0.03);
      drawWoodButton(g, ink, px + 0.38, 0.68, 0.068);
    });
  };

  return renderDieCutIcon(draw, {
    name: 'tas_pusaka',
    outSize: 1024,
    w: 4.2,
    h: 4.0,
    res: 150,
    seed: 602,
    marginFrac: 0.075,
  });
}

// ---------------------------------------------------------------------------
// Daftar lengkap & lembar pratinjau (ikon/ikon_pratinjau.png)
// ---------------------------------------------------------------------------

export const ICON_LIST = [
  // Pusaka (512)
  { file: 'golok_ciomas.png',          group: 'Pusaka (512)',     size: 512,  render: renderGolokCiomas },
  { file: 'keris_aksara.png',          group: 'Pusaka (512)',     size: 512,  render: renderKerisAksara },
  // Item (512)
  { file: 'jamu_sehat.png',            group: 'Item (512)',       size: 512,  render: renderJamuSehat },
  { file: 'daun_sirih.png',            group: 'Item (512)',       size: 512,  render: renderDaunSirih },
  { file: 'sambal_pedas.png',          group: 'Item (512)',       size: 512,  render: renderSambalPedas },
  // Berkah (256)
  { file: 'berkah_huruf_emas.png',     group: 'Berkah (256)',     size: 256,  render: renderBerkahHurufEmas },
  { file: 'berkah_api_pembuka.png',    group: 'Berkah (256)',     size: 256,  render: renderBerkahApiPembuka },
  { file: 'berkah_tameng_daun.png',    group: 'Berkah (256)',     size: 256,  render: renderBerkahTamengDaun },
  { file: 'berkah_napas_panjang.png',  group: 'Berkah (256)',     size: 256,  render: renderBerkahNapasPanjang },
  { file: 'berkah_jamu_kunyit.png',    group: 'Berkah (256)',     size: 256,  render: renderBerkahJamuKunyit },
  { file: 'berkah_mata_elang.png',     group: 'Berkah (256)',     size: 256,  render: renderBerkahMataElang },
  { file: 'berkah_lidah_tajam.png',    group: 'Berkah (256)',     size: 256,  render: renderBerkahLidahTajam },
  { file: 'berkah_kocok_gratis.png',   group: 'Berkah (256)',     size: 256,  render: renderBerkahKocokGratis },
  { file: 'berkah_air_kelapa.png',     group: 'Berkah (256)',     size: 256,  render: renderBerkahAirKelapa },
  // Efek Ubin (256)
  { file: 'ubin_retak.png',            group: 'Efek Ubin (256)',  size: 256,  render: renderUbinRetak },
  { file: 'ubin_kabut.png',            group: 'Efek Ubin (256)',  size: 256,  render: renderUbinKabut },
  // Lain-lain (1024)
  { file: 'rumah_sulah_nyanda.png',    group: 'Lain-lain (1024)', size: 1024, render: renderRumahSulahNyanda },
  { file: 'tas_pusaka.png',            group: 'Lain-lain (1024)', size: 1024, render: renderTasPusaka },
];

/** Render lembar pratinjau semua 18 ikon di atas latar biru kertas #c5d4df. */
export function renderIconPreviewSheet(renderedItems) {
  const cols = 6;
  const rows = Math.ceil(renderedItems.length / cols);
  const cellW = 290;
  const cellH = 310;
  const padX = 36;
  const headerH = 92;
  const padBot = 34;

  const W = padX * 2 + cols * cellW;
  const H = headerH + rows * cellH + padBot;

  const c = document.createElement('canvas');
  c.width = W;
  c.height = H;
  const g = c.getContext('2d');

  // Latar biru kertas #c5d4df + serat halus
  g.fillStyle = '#c5d4df';
  g.fillRect(0, 0, W, H);

  const sheet = getCardstockSheet();
  g.save();
  g.globalCompositeOperation = 'multiply';
  g.globalAlpha = 0.72;
  g.fillStyle = g.createPattern(sheet, 'repeat');
  g.fillRect(0, 0, W, H);
  g.restore();

  // Judul lembar
  g.fillStyle = '#2d2019';
  g.font = '800 30px "Segoe UI", system-ui, sans-serif';
  g.textAlign = 'center';
  g.fillText('BANTEN PAPERCRAFT — IKON PUSAKA, ITEM, BERKAH, UBIN, RUMAH & TAS', W / 2, 56);

  renderedItems.forEach(({ item, canvas }, idx) => {
    const col = idx % cols;
    const row = Math.floor(idx / cols);
    const x = padX + col * cellW;
    const y = headerH + row * cellH;
    const cx = x + cellW * 0.5;

    // Kartu slot lembut
    g.save();
    g.fillStyle = 'rgba(252, 248, 240, 0.48)';
    g.beginPath();
    if (g.roundRect) g.roundRect(x + 12, y + 10, cellW - 24, cellH - 22, 18);
    else g.rect(x + 12, y + 10, cellW - 24, cellH - 22);
    g.fill();
    g.restore();

    // Untuk efek ubin, beri contoh ubin krem samar di latar kanan-bawah atau di belakang agar overlay terbaca jelas
    const drawSize = 200;
    const ix = cx - drawSize * 0.5;
    const iy = y + 30;
    if (item.file === 'ubin_retak.png' || item.file === 'ubin_kabut.png') {
      g.save();
      g.fillStyle = '#f4e6c7';
      g.strokeStyle = '#68432b';
      g.lineWidth = 3;
      g.beginPath();
      if (g.roundRect) g.roundRect(ix + 10, iy + 10, drawSize - 20, drawSize - 20, 20);
      else g.rect(ix + 10, iy + 10, drawSize - 20, drawSize - 20);
      g.fill();
      g.stroke();
      g.fillStyle = '#5c3412';
      g.font = '800 96px "Segoe UI", system-ui, sans-serif';
      g.textAlign = 'center';
      g.textBaseline = 'middle';
      g.fillText('A', cx, iy + drawSize * 0.52);
      g.restore();
    }

    g.imageSmoothingEnabled = true;
    g.imageSmoothingQuality = 'high';
    g.drawImage(canvas, ix, iy, drawSize, drawSize);

    // Nama file kecil di bawah tiap ikon
    g.fillStyle = '#2d2019';
    g.font = '700 15px "Segoe UI", system-ui, sans-serif';
    g.textAlign = 'center';
    g.textBaseline = 'alphabetic';
    g.fillText(item.file, cx, y + cellH - 42);

    g.fillStyle = '#53453c';
    g.font = '500 13px "Segoe UI", system-ui, sans-serif';
    g.fillText(`${item.group}`, cx, y + cellH - 22);
  });

  return c;
}
