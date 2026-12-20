// Modul bersama untuk merender karakter Banten 5 pose & lembar pratinjau (papercraft / paperkit-2d.js).
// Pipeline identik dengan tuyul resmi (ArtSource/tuyul_papercraft/tuyul_papercraft.js):
// quiet matte cardstock, garis potong coklat tua tipis (#3a2419), kilau tepi kiri-atas (#fff5e0).

import * as P2 from '/papercraft-lib/paperkit-2d.js';

export const INK = '#3a2419';
export const LIP = '#fff5e0';

const BASELINE_Y = 938;
const OUT_SIZE = 1024;
const TUYUL_FRAME = 5.25;
const LAYER_CFG = {
  depth: 0.64,
  shadow: 0.92,
  lip: 0.92,
  shade: 0.62,
  shadowColor: 'rgba(50, 26, 10, 0.38)',
  lipColor: LIP,
  shadeColor: '#3a2010',
  light: [-0.55, 0.83],
};

/**
 * Kontrak modul karakter Banten (`badak.js`, `banteng.js`, `macan.js`):
 *
 * @typedef {Object} PoseExtra
 * @property {(g: CanvasRenderingContext2D, ink: (color: string, how?: string) => string) => void} draw
 *   Menggambar kartu kecil dalam unit dunia berpusat di (0, 0), sumbu y ke atas.
 * @property {number} x - Posisi x dunia (tengah figur = 0).
 * @property {number} y - Posisi y dunia (kaki figur = 0, ke atas positif).
 * @property {number} [rot=0] - Rotasi dalam radian (berlawanan jarum jam pada sumbu y-ke-atas).
 * @property {number} [w=1.6] - Lebar kotak gambar lokal extra dalam unit dunia.
 * @property {number} [h=1.6] - Tinggi kotak gambar lokal extra dalam unit dunia.
 * @property {number} [seed] - Seed opsional untuk tekstur kertas extra.
 *
 * @typedef {Object} CharacterPose
 * @property {'01_standby'|'02_serang'|'03_kena'|'04_jurus'|'05_bebas'} id
 * @property {string} title - Judul singkat pose untuk lembar pratinjau.
 * @property {string} sub - Subjudul pose untuk lembar pratinjau.
 * @property {(g: CanvasRenderingContext2D, ink: (color: string, how?: string) => string) => void} draw
 *   Menggambar figur dalam unit dunia (y ke atas, dasar kaki di y = 0, tengah horizontal di x = 0).
 * @property {Array<Array<[number, number]>>|null} [holes] - Daftar poligon lubang potong dalam unit dunia.
 * @property {PoseExtra[]} [extras] - Kartu kertas terpisah (mis. serpihan topeng di pose 05_bebas).
 *
 * @typedef {Object} CharacterSpec
 * @property {string} id - Pengenal file, mis. 'badak', 'banteng', 'macan'.
 * @property {string} name - Nama tampilan untuk lembar pratinjau.
 * @property {number} frame - Lebar/tinggi frame dunia dalam unit (tuyul resmi = 5.25).
 * @property {number} w - Lebar kanvas kerja drawnPiece dalam unit.
 * @property {number} h - Tinggi kanvas kerja drawnPiece dalam unit.
 * @property {number} seed - Seed dasar; seed tiap pose i adalah `CHARACTER.seed + i * 19`.
 * @property {CharacterPose[]} poses - Tepat 5 pose sesuai urutan id di atas.
 *
 * Setiap modul karakter mengekspor: `export const CHARACTER = { ... };`
 */

let _sheet = null;

/**
 * Mengembalikan lembar tekstur kertas karton krem yang sama persis dengan tuyul resmi (di-cache).
 * @returns {HTMLCanvasElement}
 */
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

/**
 * Mencetak satu potongan gambar lewat pipeline papercraft resmi (drawnPiece -> roughen -> printCard).
 * @param {(g: CanvasRenderingContext2D, ink: Function) => void} draw
 * @param {{ w: number, h: number, seed: number, holes?: Array<Array<[number, number]>>|null, yPad?: number, name?: string }} opts
 */
export function printPapercraftCard(draw, { w, h, seed, holes = null, yPad = 0, name = '' }) {
  const sheet = getCardstockSheet();
  const wrappedDraw = yPad
    ? (g, ink) => {
        g.save();
        g.translate(0, yPad);
        draw(g, ink);
        g.restore();
      }
    : draw;

  const shiftedHoles = holes && yPad
    ? holes.map((poly) => poly.map(([px, py]) => [px, py + yPad]))
    : holes;

  const [pts, basePaint] = P2.drawnPiece(wrappedDraw, {
    w,
    h: h + yPad,
    res: 140,
    simplify: 0.42,
    finish: false,
    layered: true,
    layer: LAYER_CFG,
    name,
  });

  const cutPts = P2.roughen(pts, P2.rng(seed), { amp: 0.004, step: 0.06, keepBase: false });

  const card = P2.printCard(cutPts, {
    pxPerUnit: 205,
    sheet,
    seed,
    tooth: 0.22,
    holes: shiftedHoles,
    paint(P) {
      basePaint(P);
      P.felt(0.16);
      P.innerShade('#4a2814', { dx: 0.014, dy: -0.020, blurPx: 12, alpha: 0.18 });
      P.rim({
        width: 0.046,
        dark: INK,
        darkWidth: 0.036,
        color: LIP,
        light: [-0.55, 0.83],
        wobble: 0.16,
        alpha: 0.96,
      });
    },
  });

  return card;
}

function findLowestAlphaRow(canvas, threshold = 8) {
  const ctx = canvas.getContext('2d', { willReadFrequently: true });
  const { width, height } = canvas;
  const data = ctx.getImageData(0, 0, width, height).data;
  for (let y = height - 1; y >= 0; y--) {
    const rowOff = y * width * 4;
    for (let x = 0; x < width; x++) {
      if (data[rowOff + x * 4 + 3] > threshold) return y;
    }
  }
  return height - 1;
}

/**
 * Merender satu pose karakter ke canvas 1024x1024 transparan.
 * Dasar kaki (piksel alpha terbawah figur utama) disejajarkan pada y = 938 px.
 *
 * @param {(g: CanvasRenderingContext2D, ink: Function) => void} draw
 * @param {{ frame: number, w: number, h: number, seed: number, holes?: Array<Array<[number, number]>>|null, extras?: PoseExtra[], name?: string }} opts
 * @returns {HTMLCanvasElement}
 */
export function renderPose(draw, { frame, w, h, seed, holes = null, extras = [], name = '' }) {
  const yPad = 0.35;
  const card = printPapercraftCard(draw, { w, h, seed, holes, yPad, name });

  const out = document.createElement('canvas');
  out.width = OUT_SIZE;
  out.height = OUT_SIZE;
  const g = out.getContext('2d');
  g.imageSmoothingEnabled = true;
  g.imageSmoothingQuality = 'high';

  const scalePx = OUT_SIZE / frame;
  const drawW = card.box.w * scalePx;
  const drawH = card.box.h * scalePx;
  const dx = OUT_SIZE * 0.5 + card.box.x0 * scalePx;

  // Kalibrasi baseline agar piksel alpha terbawah figur utama tepat di y = 938 px
  const lowestRow = findLowestAlphaRow(card.canvas);
  const lowestNorm = (lowestRow + 0.5) / card.canvas.height;
  const dy = BASELINE_Y - lowestNorm * drawH;

  g.drawImage(card.canvas, dx, dy, drawW, drawH);

  // Tempel kartu ekstra (mis. serpihan topeng jatuh) dalam koordinat dunia yang sama
  if (extras && extras.length > 0) {
    extras.forEach((ex, idx) => {
      const ew = ex.w ?? 1.6;
      const eh = ex.h ?? 1.6;
      const exSeed = ex.seed ?? (seed + 71 + idx * 17);
      const exYPad = eh * 0.5;
      const exCard = printPapercraftCard(ex.draw, {
        w: ew + 0.3,
        h: eh + exYPad,
        seed: exSeed,
        yPad: exYPad,
        name: `${name || 'pose'}_extra_${idx + 1}`,
      });

      const px = OUT_SIZE * 0.5 + (ex.x ?? 0) * scalePx;
      const py = dy + (card.box.y1 - ((ex.y ?? 0) + yPad)) * scalePx;

      g.save();
      g.translate(px, py);
      if (ex.rot) g.rotate(-ex.rot);
      const exDrawW = exCard.box.w * scalePx;
      const exDrawH = exCard.box.h * scalePx;
      const exDx = exCard.box.x0 * scalePx;
      const exDy = -(exCard.box.y1 - exYPad) * scalePx;
      g.drawImage(exCard.canvas, exDx, exDy, exDrawW, exDrawH);
      g.restore();
    });
  }

  return out;
}

function fillRoundRect(g, x, y, w, h, r) {
  g.beginPath();
  if (g.roundRect) g.roundRect(x, y, w, h, r);
  else g.rect(x, y, w, h);
  g.fill();
}

/**
 * Merender lembar pratinjau `banten_sheet.png`:
 * - 1 baris per karakter (5 pose + judul/sub)
 * - 1 baris Topeng Senyap + 3 potongan robekan
 * - 1 baris "keluarga" menjajarkan tuyul resmi (frame 5.25) dan standby tiap karakter pada satu garis tanah
 *
 * @param {CharacterSpec[]} characters
 * @param {Array<Array<{ pose: CharacterPose, canvas: HTMLCanvasElement }>>|Map<string, Array<{ pose: CharacterPose, canvas: HTMLCanvasElement }>>} rendered
 * @param {{ items?: Array<{ canvas: HTMLCanvasElement, title: string, sub?: string }>, tuyul?: HTMLCanvasElement|null }|Array<{ canvas: HTMLCanvasElement, title: string, sub?: string }>} extrasRow
 * @returns {HTMLCanvasElement}
 */
export function renderSheet(characters = [], rendered = [], extrasRow = {}) {
  const W = 2560;
  const headerH = 104;
  const charRowH = 680;
  const maskRowH = 560;
  const familyRowH = 680;
  const bottomPad = 48;

  const extraItems = Array.isArray(extrasRow) ? extrasRow : (extrasRow?.items || []);
  const tuyulCanvas = Array.isArray(extrasRow) ? null : (extrasRow?.tuyul || null);

  const getCharPoses = (ch, idx) => {
    if (rendered instanceof Map) return rendered.get(ch.id) || [];
    if (Array.isArray(rendered)) return rendered[idx] || [];
    return rendered?.[ch.id] || [];
  };

  const hasMasks = extraItems.length > 0;
  const totalH =
    headerH +
    characters.length * charRowH +
    (hasMasks ? maskRowH : 0) +
    familyRowH +
    bottomPad;

  const c = document.createElement('canvas');
  c.width = W;
  c.height = totalH;
  const g = c.getContext('2d');

  // Latar biru kertas + tekstur cardstock identik dengan contact sheet tuyul
  g.fillStyle = '#c5d4df';
  g.fillRect(0, 0, W, totalH);

  const sheet = getCardstockSheet();
  g.save();
  g.globalCompositeOperation = 'multiply';
  g.globalAlpha = 0.78;
  g.fillStyle = g.createPattern(sheet, 'repeat');
  g.fillRect(0, 0, W, totalH);
  g.restore();

  // Judul utama
  g.fillStyle = '#2d2019';
  g.font = '800 36px "Segoe UI", system-ui, sans-serif';
  g.textAlign = 'center';
  g.fillText('BANTEN PAPERCRAFT — KARAKTER & TOPENG SENYAP (DIE-CUT CARDSTOCK)', W / 2, 62);

  let curY = headerH;

  // 1. Satu baris per karakter (5 pose)
  characters.forEach((ch, ci) => {
    const poses = getCharPoses(ch, ci);
    g.fillStyle = '#2d2019';
    g.font = '800 28px "Segoe UI", system-ui, sans-serif';
    g.textAlign = 'left';
    g.fillText(`${ch.name}  (frame ${ch.frame.toFixed(2)} — ${(ch.frame / TUYUL_FRAME).toFixed(2)}x tuyul)`, 36, curY + 34);

    const cols = Math.max(5, poses.length);
    const cellW = W / cols;
    const padX = 20;
    const cardTop = curY + 52;
    const cardH = 540;
    const drawSize = 460;

    poses.forEach(({ pose, canvas }, pi) => {
      const cx = cellW * (pi + 0.5);
      g.save();
      g.fillStyle = 'rgba(252, 248, 240, 0.45)';
      fillRoundRect(g, pi * cellW + padX, cardTop, cellW - padX * 2, cardH, 20);

      g.shadowColor = 'rgba(48, 28, 16, 0.28)';
      g.shadowBlur = 16;
      g.shadowOffsetX = 8;
      g.shadowOffsetY = 10;
      g.drawImage(canvas, cx - drawSize / 2, cardTop + 40, drawSize, drawSize);
      g.restore();

      g.fillStyle = '#2d2019';
      g.font = '700 24px "Segoe UI", system-ui, sans-serif';
      g.textAlign = 'center';
      g.fillText(pose.title || pose.id, cx, cardTop + cardH + 34);

      if (pose.sub) {
        g.fillStyle = '#53453c';
        g.font = '500 17px "Segoe UI", system-ui, sans-serif';
        g.fillText(pose.sub, cx, cardTop + cardH + 60);
      }
    });

    curY += charRowH;
  });

  // 2. Baris Topeng Senyap + 3 potongan robekan
  if (hasMasks) {
    g.fillStyle = '#2d2019';
    g.font = '800 28px "Segoe UI", system-ui, sans-serif';
    g.textAlign = 'left';
    g.fillText('Topeng Senyap & Potongan Robekan', 36, curY + 34);

    const cols = extraItems.length;
    const cellW = W / cols;
    const padX = 28;
    const cardTop = curY + 52;
    const cardH = 420;
    const drawSize = 360;

    extraItems.forEach((item, i) => {
      const cx = cellW * (i + 0.5);
      g.save();
      g.fillStyle = 'rgba(252, 248, 240, 0.45)';
      fillRoundRect(g, i * cellW + padX, cardTop, cellW - padX * 2, cardH, 20);

      g.shadowColor = 'rgba(48, 28, 16, 0.28)';
      g.shadowBlur = 16;
      g.shadowOffsetX = 8;
      g.shadowOffsetY = 10;
      g.drawImage(item.canvas, cx - drawSize / 2, cardTop + 30, drawSize, drawSize);
      g.restore();

      g.fillStyle = '#2d2019';
      g.font = '700 22px "Segoe UI", system-ui, sans-serif';
      g.textAlign = 'center';
      g.fillText(item.title, cx, cardTop + cardH + 34);

      if (item.sub) {
        g.fillStyle = '#53453c';
        g.font = '500 17px "Segoe UI", system-ui, sans-serif';
        g.fillText(item.sub, cx, cardTop + cardH + 58);
      }
    });

    curY += maskRowH;
  }

  // 3. Baris "keluarga": tuyul resmi (frame 5.25) + pose standby tiap karakter di satu garis tanah
  g.fillStyle = '#2d2019';
  g.font = '800 28px "Segoe UI", system-ui, sans-serif';
  g.textAlign = 'left';
  g.fillText('Perbandingan Skala Keluarga (Garis Tanah Bersama)', 36, curY + 34);

  const panelX = 36;
  const panelY = curY + 52;
  const panelW = W - 72;
  const panelH = familyRowH - 72;
  g.fillStyle = 'rgba(252, 248, 240, 0.48)';
  fillRoundRect(g, panelX, panelY, panelW, panelH, 24);

  const familyEntries = [];
  if (tuyulCanvas) {
    familyEntries.push({
      name: 'Tuyul (Resmi)',
      frame: TUYUL_FRAME,
      canvas: tuyulCanvas,
      baselineRatio: 939 / 1024,
    });
  }
  characters.forEach((ch, ci) => {
    const poses = getCharPoses(ch, ci);
    const standby = poses.find((p) => p.pose.id === '01_standby') || poses[0];
    if (standby) {
      familyEntries.push({
        name: ch.name,
        frame: ch.frame,
        canvas: standby.canvas,
        baselineRatio: BASELINE_Y / OUT_SIZE,
      });
    }
  });

  const groundY = panelY + panelH - 86;

  // Garis tanah bersama
  g.strokeStyle = 'rgba(58, 36, 25, 0.35)';
  g.lineWidth = 3;
  g.beginPath();
  g.moveTo(panelX + 36, groundY);
  g.lineTo(panelX + panelW - 36, groundY);
  g.stroke();

  if (familyEntries.length > 0) {
    const maxRatio = Math.max(...familyEntries.map((e) => e.frame / TUYUL_FRAME));
    const maxAvailH = panelH - 120;
    const baseT = Math.min(340, maxAvailH / maxRatio);
    const slotW = (panelW - 80) / familyEntries.length;

    familyEntries.forEach((entry, i) => {
      const ratio = entry.frame / TUYUL_FRAME;
      const drawSize = baseT * ratio;
      const cx = panelX + 40 + slotW * (i + 0.5);
      const drawY = groundY - drawSize * entry.baselineRatio;

      g.save();
      g.shadowColor = 'rgba(48, 28, 16, 0.26)';
      g.shadowBlur = 14;
      g.shadowOffsetX = 7;
      g.shadowOffsetY = 9;
      g.drawImage(entry.canvas, cx - drawSize / 2, drawY, drawSize, drawSize);
      g.restore();

      g.fillStyle = '#2d2019';
      g.font = '700 22px "Segoe UI", system-ui, sans-serif';
      g.textAlign = 'center';
      g.fillText(entry.name, cx, groundY + 34);

      g.fillStyle = '#53453c';
      g.font = '500 17px "Segoe UI", system-ui, sans-serif';
      g.fillText(`frame ${entry.frame.toFixed(2)} (${ratio.toFixed(2)}x)`, cx, groundY + 58);
    });
  } else {
    g.fillStyle = '#53453c';
    g.font = '500 20px "Segoe UI", system-ui, sans-serif';
    g.textAlign = 'center';
    g.fillText('Belum ada karakter dimuat.', W / 2, groundY - 40);
  }

  return c;
}
