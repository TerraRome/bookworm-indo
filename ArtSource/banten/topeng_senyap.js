// Topeng Senyap (kertas hitam arang #2b2630, retak tipis ungu kusam #6b5a7a, mata lengkung kosong)
// + 3 potongan robekan yang dipotong langsung dari topeng generik baru.

import { printPapercraftCard } from './karakter_common.js';

const MASK_PAL = {
  base: '#2b2630',
  rimLayer: '#3a3440',
  eyeVoid: '#16131a',
  eyeEdge: '#4f445c',
  crack: '#6b5a7a',
  crackSoft: '#544663',
  crackBright: '#857099',
  topSheen: '#5d536b',
};

function mulberry32(seed) {
  let a = (seed >>> 0) || 1;
  return () => {
    a |= 0;
    a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

// Mengukur bbox & titik kontur dari traceOutline(g) tanpa bergantung pada DOM/canvas
function sampleOutline(traceOutline) {
  const pts = [];
  let cx = 0;
  let cy = 0;
  let sx = 0;
  let sy = 0;

  const pushPt = (x, y) => {
    pts.push([x, y]);
    cx = x;
    cy = y;
  };

  const mock = {
    beginPath() {},
    moveTo(x, y) {
      sx = x;
      sy = y;
      pushPt(x, y);
    },
    lineTo(x, y) {
      const x0 = cx;
      const y0 = cy;
      for (let i = 1; i <= 4; i++) {
        const t = i / 4;
        pushPt(x0 + (x - x0) * t, y0 + (y - y0) * t);
      }
    },
    quadraticCurveTo(cpx, cpy, x, y) {
      const x0 = cx;
      const y0 = cy;
      for (let i = 1; i <= 8; i++) {
        const t = i / 8;
        const mt = 1 - t;
        pushPt(
          mt * mt * x0 + 2 * mt * t * cpx + t * t * x,
          mt * mt * y0 + 2 * mt * t * cpy + t * t * y,
        );
      }
    },
    bezierCurveTo(cp1x, cp1y, cp2x, cp2y, x, y) {
      const x0 = cx;
      const y0 = cy;
      for (let i = 1; i <= 12; i++) {
        const t = i / 12;
        const mt = 1 - t;
        pushPt(
          mt * mt * mt * x0 + 3 * mt * mt * t * cp1x + 3 * mt * t * t * cp2x + t * t * t * x,
          mt * mt * mt * y0 + 3 * mt * mt * t * cp1y + 3 * mt * t * t * cp2y + t * t * t * y,
        );
      }
    },
    ellipse(ex, ey, rx, ry, rot = 0, a0 = 0, a1 = Math.PI * 2) {
      const steps = 24;
      const cosR = Math.cos(rot);
      const sinR = Math.sin(rot);
      for (let i = 0; i <= steps; i++) {
        const a = a0 + ((a1 - a0) * i) / steps;
        const lx = Math.cos(a) * rx;
        const ly = Math.sin(a) * ry;
        pushPt(ex + lx * cosR - ly * sinR, ey + lx * sinR + ly * cosR);
      }
    },
    arc(ex, ey, r, a0 = 0, a1 = Math.PI * 2) {
      mock.ellipse(ex, ey, r, r, 0, a0, a1);
    },
    closePath() {
      if (pts.length > 0 && Math.hypot(cx - sx, cy - sy) > 1e-4) {
        mock.lineTo(sx, sy);
      }
    },
  };

  traceOutline(mock);

  let minX = Infinity;
  let maxX = -Infinity;
  let minY = Infinity;
  let maxY = -Infinity;
  let area2 = 0;

  for (let i = 0; i < pts.length; i++) {
    const [x, y] = pts[i];
    if (x < minX) minX = x;
    if (x > maxX) maxX = x;
    if (y < minY) minY = y;
    if (y > maxY) maxY = y;
    const [nx, ny] = pts[(i + 1) % pts.length];
    area2 += x * ny - nx * y;
  }

  if (!pts.length) {
    return { pts: [], minX: -1, maxX: 1, minY: -1, maxY: 1, cx: 0, cy: 0, w: 2, h: 2, sgn: 1 };
  }

  return {
    pts,
    minX,
    maxX,
    minY,
    maxY,
    cx: (minX + maxX) * 0.5,
    cy: (minY + maxY) * 0.5,
    w: Math.max(0.01, maxX - minX),
    h: Math.max(0.01, maxY - minY),
    sgn: area2 >= 0 ? 1 : -1,
  };
}

function drawCrescentEye(g, ink, ex, ey, r) {
  // Lubang mata kosong berbentuk lengkung (bulan sabit menghadap bawah, #16131a)
  g.save();
  g.translate(ex, ey);

  g.fillStyle = ink(MASK_PAL.eyeVoid, 'print');
  g.beginPath();
  g.moveTo(-1.05 * r, 0.34 * r);
  g.bezierCurveTo(-0.52 * r, -0.14 * r, 0.52 * r, -0.14 * r, 1.05 * r, 0.34 * r);
  g.bezierCurveTo(0.84 * r, -0.78 * r, -0.84 * r, -0.78 * r, -1.05 * r, 0.34 * r);
  g.closePath();
  g.fill();

  // Garis tepi tipis di bibir lubang mata agar terbaca jelas di atas arang gelap
  g.strokeStyle = ink(MASK_PAL.eyeEdge, 'print');
  g.lineWidth = Math.max(0.022, 0.11 * r);
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-1.00 * r, 0.31 * r);
  g.bezierCurveTo(-0.70 * r, -0.70 * r, 0.70 * r, -0.70 * r, 1.00 * r, 0.31 * r);
  g.stroke();

  g.restore();
}

/**
 * Menggambar Topeng Senyap muka-penuh mengikuti path outline karakter (koordinat dunia, y ke atas).
 * @param {CanvasRenderingContext2D} g
 * @param {(color: string, how?: string) => string} ink
 * @param {(g: CanvasRenderingContext2D) => void} traceOutline - Path tertutup bentuk topeng.
 * @param {{
 *   eyes?: Array<[number, number, number]>,
 *   crack?: number,
 *   seed?: number,
 *   rot?: number,
 *   rimColor?: string,
 *   rimInset?: number,
 *   rimHighlight?: string|null,
 * }} [opts]
 */
export function drawFaceMask(
  g,
  ink,
  traceOutline,
  {
    eyes = [],
    crack = 0,
    seed = 1,
    rot = 0,
    rimColor = MASK_PAL.rimLayer,
    rimInset = 0.085,
    rimHighlight = null,
  } = {},
) {
  const c = Math.max(0, Math.min(1, crack));
  const info = sampleOutline(traceOutline);
  const { pts, cx, cy, w, h, sgn } = info;
  const refScale = Math.min(w, h) * 0.5;
  const rand = mulberry32(seed * 97 + 13);

  g.save();
  if (rot) {
    g.translate(cx, cy);
    g.rotate(rot);
    g.translate(-cx, -cy);
  }

  // Serpih kertas hitam mencuat di tepi saat crack tinggi (pose 03_kena, crack 0.75-1.0)
  if (c >= 0.65 && pts.length > 12) {
    const k = (c - 0.65) / 0.35;
    const splinterCount = c >= 0.85 ? 3 : 2;
    const baseIdx = Math.floor(rand() * pts.length);
    for (let si = 0; si < splinterCount; si++) {
      const idx = (baseIdx + Math.floor((si * pts.length) / splinterCount)) % pts.length;
      const pPrev = pts[(idx - 2 + pts.length) % pts.length];
      const pCur = pts[idx];
      const pNext = pts[(idx + 2) % pts.length];

      const tx = pNext[0] - pPrev[0];
      const ty = pNext[1] - pPrev[1];
      const tLen = Math.hypot(tx, ty) || 1;
      // Normal mengarah keluar dari kontur
      const nx = (sgn * ty) / tLen;
      const ny = (-sgn * tx) / tLen;

      const jut = refScale * (0.18 + 0.14 * k);
      const halfBase = refScale * 0.14;
      const bx1 = pCur[0] - (tx / tLen) * halfBase - nx * refScale * 0.08;
      const by1 = pCur[1] - (ty / tLen) * halfBase - ny * refScale * 0.08;
      const bx2 = pCur[0] + (tx / tLen) * halfBase - nx * refScale * 0.08;
      const by2 = pCur[1] + (ty / tLen) * halfBase - ny * refScale * 0.08;
      const tipX = pCur[0] + nx * jut + (tx / tLen) * halfBase * 0.25;
      const tipY = pCur[1] + ny * jut + (ty / tLen) * halfBase * 0.25;

      g.fillStyle = ink(si % 2 === 0 ? rimColor : MASK_PAL.base);
      g.beginPath();
      g.moveTo(bx1, by1);
      g.lineTo(tipX, tipY);
      g.lineTo(bx2, by2);
      g.closePath();
      g.fill();
    }
  }

  // 1. Lapisan tepi penuh (#3a3440 atau #4a4458 untuk Kumbang) — memberi siluet & ketebalan kartu
  g.fillStyle = ink(rimColor);
  traceOutline(g);
  g.fill();

  // Kilau tepi tipis ekstra di sisi kiri-atas bila diminta (untuk Kumbang di atas bulu gelap)
  if (rimHighlight) {
    g.save();
    traceOutline(g);
    g.clip();
    g.strokeStyle = ink(rimHighlight, 'print');
    g.lineWidth = Math.max(0.036, rimInset * 0.65);
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.translate(-rimInset * 0.28, rimInset * 0.28);
    traceOutline(g);
    g.stroke();
    g.restore();
  }

  // 2. Lapisan utama kertas hitam arang (#2b2630), menyusut halus ke dalam
  const sx = Math.max(0.76, 1 - (rimInset * 2) / w);
  const sy = Math.max(0.76, 1 - (rimInset * 2) / h);
  g.save();
  g.translate(cx, cy);
  g.scale(sx, sy);
  g.translate(-cx, -cy);
  g.fillStyle = ink(MASK_PAL.base);
  traceOutline(g);
  g.fill();
  g.restore();

  // Kilau lembut sangat tipis di sisi kiri-atas lapisan utama agar bentuk muka 3D kertas terbaca
  g.save();
  traceOutline(g);
  g.clip();
  g.strokeStyle = ink(MASK_PAL.topSheen, 'print');
  g.lineWidth = Math.max(0.022, refScale * 0.024);
  g.globalAlpha = 0.55;
  g.translate(-rimInset * 0.45, rimInset * 0.45);
  traceOutline(g);
  g.stroke();
  g.restore();

  // 3. Lubang mata kosong berbentuk lengkung (bulan sabit menghadap bawah, #16131a)
  for (const [ex, ey, er] of eyes) {
    drawCrescentEye(g, ink, ex, ey, er);
  }

  // 4. Retakan tipis ungu kusam (#6b5a7a, print) dari seed — di-clip di dalam outline topeng
  if (pts.length > 8) {
    g.save();
    traceOutline(g);
    g.clip();

    const crackCount = c >= 0.75 ? 7 : c >= 0.35 ? 5 : 4;
    const startOffset = Math.floor(rand() * pts.length);

    for (let ci = 0; ci < crackCount; ci++) {
      // Sebar titik awal di sekeliling kontur agar retak merata di dahi, pipi, dan moncong
      const frac = (ci + 0.15 + rand() * 0.45) / crackCount;
      const idx = (startOffset + Math.floor(frac * pts.length)) % pts.length;
      const [px0, py0] = pts[idx];

      // Arah menuju bagian dalam topeng
      const toCx = cx - px0;
      const toCy = cy - py0;
      const distC = Math.hypot(toCx, toCy) || 1;
      let dirX = toCx / distC;
      let dirY = toCy / distC;

      const segs = c >= 0.75 ? 4 : 3;
      const totalLen = refScale * (0.34 + 0.56 * c) * (0.72 + rand() * 0.45);
      const stepLen = totalLen / segs;

      const chain = [[px0, py0]];
      let curX = px0;
      let curY = py0;
      for (let si = 0; si < segs; si++) {
        const turn = (rand() - 0.5) * 1.05;
        const cosT = Math.cos(turn);
        const sinT = Math.sin(turn);
        const ndx = dirX * cosT - dirY * sinT;
        const ndy = dirX * sinT + dirY * cosT;
        dirX = ndx;
        dirY = ndy;
        curX += dirX * stepLen;
        curY += dirY * stepLen;
        chain.push([curX, curY]);
      }

      // Garis retak utama
      g.strokeStyle = ink(c >= 0.75 && ci % 2 === 0 ? MASK_PAL.crackBright : MASK_PAL.crack, 'print');
      g.lineWidth = Math.max(0.024, refScale * (0.026 + 0.016 * c));
      g.lineCap = 'round';
      g.lineJoin = 'round';
      g.beginPath();
      g.moveTo(chain[0][0], chain[0][1]);
      for (let si = 1; si < chain.length; si++) {
        g.lineTo(chain[si][0], chain[si][1]);
      }
      g.stroke();

      // Cabang retak halus dari simpul tengah
      if (chain.length >= 3 && (c >= 0.4 || ci % 2 === 0)) {
        const [bx, by] = chain[1];
        const bAngle = (rand() > 0.5 ? 1 : -1) * (0.55 + rand() * 0.55);
        const bdx = dirX * Math.cos(bAngle) - dirY * Math.sin(bAngle);
        const bdy = dirX * Math.sin(bAngle) + dirY * Math.cos(bAngle);
        const bLen = stepLen * (0.65 + 0.45 * c);

        g.strokeStyle = ink(MASK_PAL.crackSoft, 'print');
        g.lineWidth = Math.max(0.018, refScale * (0.019 + 0.010 * c));
        g.beginPath();
        g.moveTo(bx, by);
        g.lineTo(bx + bdx * bLen, by + bdy * bLen);
        g.stroke();
      }
    }

    g.restore();
  }

  g.restore();
}

// ---------------------------------------------------------------------------
// Topeng muka-penuh generik (untuk cutouts/topeng_senyap.png & potongan robekan)
// Bentuk wajah hewan: dahi lebar + 2 lekuk telinga di atas, pipi bulat, meruncing ke moncong membulat.
// ---------------------------------------------------------------------------

function traceGenericMaskOutline(g, s = 1) {
  g.beginPath();
  // Tengah dahi atas
  g.moveTo(0, 0.96 * s);
  // Lekuk telinga kanan-atas
  g.bezierCurveTo(0.28 * s, 0.96 * s, 0.44 * s, 0.80 * s, 0.62 * s, 0.78 * s);
  // Puncak pelipis kanan & pipi lebar
  g.bezierCurveTo(0.86 * s, 0.76 * s, 1.04 * s, 0.48 * s, 1.00 * s, 0.06 * s);
  g.bezierCurveTo(0.96 * s, -0.32 * s, 0.70 * s, -0.56 * s, 0.50 * s, -0.78 * s);
  // Meruncing ke moncong membulat di bawah
  g.bezierCurveTo(0.36 * s, -0.96 * s, 0.22 * s, -1.06 * s, 0, -1.06 * s);
  g.bezierCurveTo(-0.22 * s, -1.06 * s, -0.36 * s, -0.96 * s, -0.50 * s, -0.78 * s);
  // Pipi kiri lebar
  g.bezierCurveTo(-0.70 * s, -0.56 * s, -0.96 * s, -0.32 * s, -1.00 * s, 0.06 * s);
  g.bezierCurveTo(-1.04 * s, 0.48 * s, -0.86 * s, 0.76 * s, -0.62 * s, 0.78 * s);
  // Lekuk telinga kiri-atas kembali ke tengah dahi
  g.bezierCurveTo(-0.44 * s, 0.80 * s, -0.28 * s, 0.96 * s, 0, 0.96 * s);
  g.closePath();
}

function drawGenericMask(g, ink, s = 1, { crack = 0.16, seed = 701 } = {}) {
  drawFaceMask(g, ink, (ctx) => traceGenericMaskOutline(ctx, s), {
    eyes: [
      [-0.40 * s, 0.20 * s, 0.23 * s],
      [0.40 * s, 0.20 * s, 0.23 * s],
    ],
    crack,
    seed,
    rimInset: 0.078 * s,
  });
}

// Poligon sobek bergerigi untuk 3 potongan dari topeng generik (dalam koordinat topeng generik)
const FRAGMENT_SPECS = {
  // Robekan 1: bagian dahi kiri dengan satu lubang mata lengkung
  1: {
    cx: -0.44,
    cy: 0.34,
    poly: [
      [-1.18, 1.12],
      [0.10, 1.12],
      [0.02, 0.68],
      [0.14, 0.46],
      [-0.04, 0.22],
      [0.08, -0.02],
      [-0.20, -0.22],
      [-0.46, -0.08],
      [-0.74, -0.26],
      [-1.18, -0.10],
    ],
  },
  // Robekan 2: bagian pipi kanan dengan retak ungu
  2: {
    cx: 0.56,
    cy: -0.14,
    poly: [
      [0.12, 0.52],
      [0.46, 0.34],
      [0.74, 0.54],
      [1.18, 0.38],
      [1.16, -0.78],
      [0.34, -0.84],
      [0.24, -0.52],
      [0.02, -0.34],
      [0.20, -0.04],
      [0.04, 0.22],
    ],
  },
  // Robekan 3: bagian bawah / moncong membulat
  3: {
    cx: 0.0,
    cy: -0.66,
    poly: [
      [-0.84, -0.26],
      [-0.46, -0.10],
      [-0.18, -0.32],
      [0.14, -0.12],
      [0.44, -0.34],
      [0.84, -0.20],
      [0.86, -1.20],
      [-0.86, -1.20],
    ],
  },
};

/**
 * Menggambar satu potongan robekan Topeng Senyap (i = 1..3) dengan memotong (clip)
 * topeng generik yang sama memakai poligon sobek bergerigi.
 * @param {CanvasRenderingContext2D} g
 * @param {(color: string, how?: string) => string} ink
 * @param {number} i - Indeks potongan (1, 2, atau 3).
 * @param {number} x
 * @param {number} y
 * @param {number} s - Skala potongan dalam unit dunia.
 * @param {number} [rot=0]
 */
export function drawTopengFragment(g, ink, i, x, y, s, rot = 0) {
  const idx = (((Math.round(i) - 1) % 3) + 3) % 3 + 1;
  const spec = FRAGMENT_SPECS[idx];
  // Perbesar skala topeng generik agar potongan ter-clip punya ukuran setara s
  const ms = s * 1.45;

  g.save();
  g.translate(x, y);
  if (rot) g.rotate(rot);

  // Clip poligon sobek bergerigi (digeser agar berpusat di (0, 0))
  g.beginPath();
  for (let pi = 0; pi < spec.poly.length; pi++) {
    const px = (spec.poly[pi][0] - spec.cx) * ms;
    const py = (spec.poly[pi][1] - spec.cy) * ms;
    if (pi === 0) g.moveTo(px, py);
    else g.lineTo(px, py);
  }
  g.closePath();
  g.clip();

  // Gambar topeng generik yang sama sehingga robekan jelas berasal dari topeng baru
  g.translate(-spec.cx * ms, -spec.cy * ms);
  drawGenericMask(g, ink, ms, { crack: 0.42, seed: 701 });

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
 * Merender Topeng Senyap muka-penuh generik ke canvas 1024x1024 transparan (lebar ~680 px).
 * @returns {HTMLCanvasElement}
 */
export function renderTopeng() {
  const card = printPapercraftCard(
    (g, ink) => {
      g.save();
      g.translate(0, 2.05);
      drawGenericMask(g, ink, 1.52, { crack: 0.16, seed: 701 });
      g.restore();
    },
    { w: 4.4, h: 4.4, seed: 701, name: 'topeng_senyap' },
  );
  return centerCardOnCanvas(card, 720, 1024);
}

/**
 * Merender satu potongan robekan Topeng Senyap (i = 1..3) ke canvas 1024x1024 transparan (~320-380 px).
 * @param {number} i - 1, 2, atau 3.
 * @returns {HTMLCanvasElement}
 */
export function renderRobek(i) {
  const idx = (((Math.round(i) - 1) % 3) + 3) % 3 + 1;
  const sizes = { 1: 380, 2: 330, 3: 360 };
  const card = printPapercraftCard(
    (g, ink) => drawTopengFragment(g, ink, idx, 0, 1.7, 1.12, 0),
    { w: 3.6, h: 3.6, seed: 710 + idx * 17, name: `topeng_robek_${idx}` },
  );
  return centerCardOnCanvas(card, sizes[idx], 1024);
}
