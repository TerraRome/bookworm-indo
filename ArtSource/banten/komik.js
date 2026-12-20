// Komik bisu pembuka Banten (6 panel) + panel akhir Banten bebas + lembar pratinjau.
// Gaya: papercraft diorama (paperkit-2d.js), ramah anak, TANPA TULISAN APA PUN di semua panel.
// Semua huruf di balon kata & ubin adalah huruf tunggal/simbol aksara acak yang tidak membentuk kata.

import * as P2 from '/papercraft-lib/paperkit-2d.js';
import { getCardstockSheet, printPapercraftCard, INK, LIP } from './karakter_common.js';

export const PANEL_W = 1080;
export const PANEL_H = 1350;
const FRAME = 28;
const SH = '#5a3a1e';

// Huruf konsonan tunggal + simbol aksara abstrak — dipilih khusus konsonan/tunggal terpisah
// agar tidak pernah membentuk kata dalam bahasa Indonesia maupun bahasa lain.
const SAFE_GLYPHS = ['K', 'R', 'M', 'G', 'N', 'T', 'B', 'W', 'S', 'Z', 'D', 'P'];

const makeCanvas = (w, h) => {
  const c = document.createElement('canvas');
  c.width = w;
  c.height = h;
  return c;
};

const ell = (g, x, y, rx, ry, rot = 0) => {
  g.beginPath();
  g.ellipse(x, y, rx, ry, rot, 0, Math.PI * 2);
  g.fill();
};

const poly = (g, pts) => {
  g.beginPath();
  pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y)));
  g.closePath();
  g.fill();
};

const roundRectPath = (g, x, y, w, h, r) => {
  g.beginPath();
  if (g.roundRect) g.roundRect(x, y, w, h, r);
  else g.rect(x, y, w, h);
  g.closePath();
};

let _warmSheet = null;
function warmSheet() {
  if (!_warmSheet) {
    _warmSheet = P2.paperSheet({
      size: 512,
      color: '#f4ecdc',
      seed: 21,
      mottle: 0.04,
      grain: 0.028,
      tooth: 0.04,
    });
  }
  return _warmSheet;
}

const card = (pts, paint, ppu = 60, seed = 1) =>
  P2.printCard(pts, { pxPerUnit: ppu, sheet: warmSheet(), seed, paint, tooth: 0.22 });

const drawnPts = (fn, w, h, name, res = 70) =>
  P2.fromDrawing(fn, { w, h, res, simplify: 0.65, name });

// Menaruh kartu hasil printCard, pusat dasar di (x, y) px, dengan bayangan kertas kanan bawah.
function putCard(g, c, x, y, { k = 1, shadow = 0.38, dx = 7, dy = 9, blur = 6, flip = false, rot = 0 } = {}) {
  const w = c.canvas.width * k;
  const h = c.canvas.height * k;
  const ox = c.box.x0 * c.pxPerUnit * k;
  const oy = -c.box.y1 * c.pxPerUnit * k;

  const s = makeCanvas(c.canvas.width, c.canvas.height);
  const sg = s.getContext('2d');
  sg.drawImage(c.canvas, 0, 0);
  sg.globalCompositeOperation = 'source-in';
  sg.fillStyle = SH;
  sg.fillRect(0, 0, s.width, s.height);

  g.save();
  g.translate(x, y);
  if (rot) g.rotate(rot);
  if (flip) g.scale(-1, 1);

  if (shadow > 0) {
    g.save();
    g.globalAlpha = shadow;
    g.filter = `blur(${blur}px)`;
    g.drawImage(s, ox + (flip ? -dx : dx), oy + dy, w, h);
    g.restore();
  }
  g.drawImage(c.canvas, ox, oy, w, h);
  g.restore();
}

// Menaruh cutout PNG karakter yang sudah ada (dasar tengah di (x, y)), bayangan ala java_map.js stand().
function stand(g, img, x, y, k, { flip = false, rot = 0, shadow = 0.35, dx = 8, dy = 10, blur = 6, baseline = 0.916 } = {}) {
  if (!img) return;
  const w = img.width * k;
  const h = img.height * k;
  const s = makeCanvas(img.width, img.height);
  const q = s.getContext('2d');
  q.drawImage(img, 0, 0);
  q.globalCompositeOperation = 'source-in';
  q.fillStyle = SH;
  q.fillRect(0, 0, s.width, s.height);

  g.save();
  g.translate(x, y);
  if (rot) g.rotate(rot);
  if (flip) g.scale(-1, 1);

  const left = -w / 2;
  const top = -h * baseline;

  if (shadow > 0) {
    g.save();
    g.globalAlpha = shadow;
    g.filter = `blur(${blur}px)`;
    g.drawImage(s, left + (flip ? -dx : dx), top + dy, w, h);
    g.restore();
  }
  g.drawImage(img, left, top, w, h);
  g.restore();
}

function applyPaperMultiply(g, w, h, alpha = 0.48) {
  g.save();
  g.globalCompositeOperation = 'multiply';
  g.globalAlpha = alpha;
  g.fillStyle = g.createPattern(warmSheet(), 'repeat');
  g.fillRect(0, 0, w, h);
  g.restore();
}

// Memotong lapisan bukit/tanah bergelombang dengan bayangan atas dan tepi kilau kertas.
function drawHillBand(g, yPts, topColor, botColor, { seed = 11, shadow = true, rim = true } = {}) {
  const W = PANEL_W;
  const H = PANEL_H;
  const r = P2.rng(seed);
  const path = () => {
    g.beginPath();
    g.moveTo(-10, H + 10);
    g.lineTo(-10, yPts[0][1]);
    for (let i = 0; i < yPts.length - 1; i++) {
      const [x0, y0] = yPts[i];
      const [x1, y1] = yPts[i + 1];
      const mx = (x0 + x1) * 0.5;
      const my = (y0 + y1) * 0.5 + (r() - 0.5) * 14;
      g.quadraticCurveTo(x0, y0, mx, my);
    }
    const last = yPts[yPts.length - 1];
    g.lineTo(last[0], last[1]);
    g.lineTo(W + 10, last[1]);
    g.lineTo(W + 10, H + 10);
    g.closePath();
  };

  if (shadow) {
    g.save();
    g.fillStyle = 'rgba(74, 40, 18, 0.28)';
    g.filter = 'blur(8px)';
    g.translate(0, -5);
    path();
    g.fill();
    g.restore();
  }

  const minY = Math.min(...yPts.map((p) => p[1]));
  const grad = g.createLinearGradient(0, minY, 0, H);
  grad.addColorStop(0, topColor);
  grad.addColorStop(1, botColor);
  g.save();
  path();
  g.fillStyle = grad;
  g.fill();
  g.restore();

  if (rim) {
    g.save();
    g.beginPath();
    g.moveTo(-10, yPts[0][1]);
    for (let i = 0; i < yPts.length - 1; i++) {
      const [x0, y0] = yPts[i];
      const [x1, y1] = yPts[i + 1];
      g.quadraticCurveTo(x0, y0, (x0 + x1) * 0.5, (y0 + y1) * 0.5);
    }
    const last = yPts[yPts.length - 1];
    g.lineTo(last[0], last[1]);
    g.lineTo(W + 10, last[1]);
    g.strokeStyle = 'rgba(255, 245, 224, 0.65)';
    g.lineWidth = 4;
    g.stroke();
    g.strokeStyle = 'rgba(74, 40, 18, 0.45)';
    g.lineWidth = 2;
    g.translate(0, -1.5);
    g.stroke();
    g.restore();
  }
}

// Bingkai kertas krem tebal ~28px di sekeliling panel (bagian dari gambar 1080x1350).
function drawPanelFrame(g) {
  const W = PANEL_W;
  const H = PANEL_H;
  const F = FRAME;

  // Bayangan dalam di tepi jendela diorama
  g.save();
  g.strokeStyle = 'rgba(74, 40, 18, 0.36)';
  g.lineWidth = 14;
  g.filter = 'blur(6px)';
  g.strokeRect(F - 2, F - 2, W - F * 2 + 4, H - F * 2 + 4);
  g.restore();

  // Tepi bingkai kertas krem #f4ecdc
  g.save();
  g.fillStyle = '#f4ecdc';
  g.beginPath();
  g.rect(0, 0, W, H);
  g.rect(F, F, W - F * 2, H - F * 2);
  g.fill('evenodd');

  // Tekstur kertas pada bingkai
  g.beginPath();
  g.rect(0, 0, W, H);
  g.rect(F, F, W - F * 2, H - F * 2);
  g.clip('evenodd');
  g.globalCompositeOperation = 'multiply';
  g.globalAlpha = 0.65;
  g.fillStyle = g.createPattern(getCardstockSheet(), 'repeat');
  g.fillRect(0, 0, W, H);
  g.restore();

  // Kilau tepi terang kiri-atas di batas dalam bingkai (kertas dipotong)
  g.save();
  g.strokeStyle = 'rgba(255, 248, 232, 0.85)';
  g.lineWidth = 3;
  g.beginPath();
  g.moveTo(F, H - F);
  g.lineTo(W - F, H - F);
  g.lineTo(W - F, F);
  g.stroke();

  // Garis potong coklat tua di tepi dalam & luar
  g.strokeStyle = '#4a2812';
  g.lineWidth = 3;
  g.strokeRect(F + 0.5, F + 0.5, W - F * 2 - 1, H - F * 2 - 1);
  g.strokeStyle = '#5a3418';
  g.lineWidth = 2;
  g.strokeRect(2, 2, W - 4, H - 4);
  g.restore();
}

// =================================================================================================
// Properti Papercraft Reusable
// =================================================================================================
const propCache = new Map();
function cached(key, fn) {
  if (!propCache.has(key)) propCache.set(key, fn());
  return propCache.get(key);
}

function propCloud(seed, w = 5.2, h = 1.9, c0 = '#fffaf0', c1 = '#e8dac2') {
  return cached(`cloud_${seed}_${w}_${c0}`, () =>
    card(P2.shape.cloud(P2.rng(seed), { w, h, puffs: 5 }), (P) => {
      P.gradient(c0, c1);
      P.innerShade('#8a6a4a', { alpha: 0.18, blurPx: 10 });
      P.rim({ dark: '#4a2812', color: LIP });
    }, 56, seed),
  );
}

function propSun(seed = 3, c0 = '#ffe9a6', c1 = '#f2b24a') {
  return cached(`sun_${seed}_${c0}`, () => {
    const pts = P2.shape.radial(P2.rng(seed), { rx: 1.45, ry: 1.45, lobes: 12, depth: 0.13, spiky: true })
      .map(([x, y]) => [x, y + 1.6]);
    return card(pts, (P) => {
      P.gradient(c0, c1);
      P.parts((g, ink) => {
        g.fillStyle = ink('#f7cf6a');
        ell(g, 0, 1.6, 0.96, 0.96);
        g.fillStyle = ink('#fff2c9');
        ell(g, -0.26, 1.86, 0.34, 0.24, 0.5);
      });
      P.rim({ dark: '#5a3418', color: LIP });
    }, 60, seed);
  });
}

function propJoglo(seed = 6, dim = false) {
  return cached(`joglo_${seed}_${dim}`, () => {
    const draw = (g) => {
      // Alas batu + badan dinding + atap joglo bertingkat
      g.fillRect(-2.45, 0, 4.9, 0.35);
      g.fillRect(-2.15, 0.3, 4.3, 1.55);
      poly(g, [[-2.75, 1.75], [2.75, 1.75], [1.75, 2.75], [-1.75, 2.75]]);
      poly(g, [[-1.5, 2.65], [1.5, 2.65], [0.55, 3.85], [-0.55, 3.85]]);
      g.fillRect(-0.55, 3.78, 1.1, 0.2);
    };
    const pts = drawnPts(draw, 6.2, 4.4, 'joglo', 72);
    const wall = dim ? '#c7bda8' : '#efe1c2';
    const roof1 = dim ? '#82574f' : '#bc6446';
    const roof2 = dim ? '#6d4742' : '#a45238';
    const wood = dim ? '#594238' : '#7b4c2a';
    const door = dim ? '#4b3830' : '#5e3820';

    return card(pts, (P) => {
      P.gradient(wall, P2.shade(wall, -0.08));
      P.parts((g, ink) => {
        // Alas batu
        g.fillStyle = ink(dim ? '#7a7270' : '#a99982');
        g.fillRect(-2.45, 0, 4.9, 0.34);
        // Dinding krem
        g.fillStyle = ink(wall);
        g.fillRect(-2.05, 0.34, 4.1, 1.48);
        // Tiang kayu joglo
        g.fillStyle = ink(wood);
        for (const tx of [-1.85, -0.78, 0.78, 1.85]) {
          g.fillRect(tx - 0.11, 0.34, 0.22, 1.48);
        }
        // Pintu & jendela hangat
        g.fillStyle = ink(door);
        g.fillRect(-0.46, 0.34, 0.92, 1.24);
        g.fillStyle = ink(dim ? '#8d7a64' : '#f4cf84');
        g.fillRect(-1.52, 0.82, 0.52, 0.56);
        g.fillRect(1.0, 0.82, 0.52, 0.56);
        // Garis kusen jendela
        g.strokeStyle = ink(wood, 'print');
        g.lineWidth = 0.06;
        g.strokeRect(-1.52, 0.82, 0.52, 0.56);
        g.strokeRect(1.0, 0.82, 0.52, 0.56);

        // Atap bawah (pendopo)
        g.fillStyle = ink(roof1);
        poly(g, [[-2.75, 1.75], [2.75, 1.75], [1.75, 2.75], [-1.75, 2.75]]);
        // Garis genteng
        g.strokeStyle = ink(P2.shade(roof1, -0.22), 'print');
        g.lineWidth = 0.05;
        for (let row = 0; row < 3; row++) {
          const y = 2.0 + row * 0.26;
          const hw = 2.45 - row * 0.24;
          g.beginPath();
          g.moveTo(-hw, y);
          g.lineTo(hw, y);
          g.stroke();
        }
        // Atap atas (tajug joglo)
        g.fillStyle = ink(roof2);
        poly(g, [[-1.5, 2.65], [1.5, 2.65], [0.55, 3.85], [-0.55, 3.85]]);
        // Bubungan mahkota
        g.fillStyle = ink(dim ? '#9a8466' : '#e2ae45');
        g.fillRect(-0.62, 3.76, 1.24, 0.2);
      });
      P.felt(0.14);
      P.innerShade('#4a2812', { alpha: 0.2, blurPx: 10 });
      P.rim({ dark: INK, color: LIP });
    }, 64, seed);
  });
}

function propTree(seed = 14, col = '#84a55a', dim = false) {
  return cached(`tree_${seed}_${col}_${dim}`, () => {
    const draw = (g) => {
      g.fillRect(-0.28, 0, 0.56, 2.0);
      ell(g, 0, 2.75, 1.35, 1.15);
      ell(g, -0.9, 2.25, 0.82, 0.72);
      ell(g, 0.9, 2.25, 0.82, 0.72);
    };
    const pts = drawnPts(draw, 3.8, 4.2, 'tree', 70);
    const trunk = dim ? '#5e4a3d' : '#7b5233';
    const leaf = dim ? P2.mix(col, '#524b5c', 0.45) : col;
    return card(pts, (P) => {
      P.gradient(leaf, P2.shade(leaf, -0.14));
      P.parts((g, ink) => {
        g.fillStyle = ink(trunk);
        g.fillRect(-0.26, 0, 0.52, 2.05);
        g.fillStyle = ink(P2.shade(leaf, -0.12));
        ell(g, -0.88, 2.22, 0.8, 0.7);
        ell(g, 0.88, 2.22, 0.8, 0.7);
        g.fillStyle = ink(leaf);
        ell(g, 0, 2.76, 1.32, 1.12);
        g.fillStyle = ink(P2.shade(leaf, 0.14));
        ell(g, -0.32, 3.12, 0.62, 0.46, 0.25);
      });
      P.felt(0.14);
      P.rim({ dark: INK, color: LIP });
    }, 62, seed);
  });
}

function propPalm(seed = 31, lean = 0.4, dim = false) {
  return cached(`palm_${seed}_${lean}_${dim}`, () => {
    const draw = (g) => {
      g.lineWidth = 0.42;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(0, 0);
      g.quadraticCurveTo(lean * 0.5, 2.2, lean, 4.1);
      g.stroke();
      for (let i = 0; i < 6; i++) {
        const a = -0.35 + i * 0.62;
        g.save();
        g.translate(lean, 4.05);
        g.rotate(a);
        ell(g, 1.1, 0.15, 1.15, 0.34, -0.15);
        g.restore();
      }
    };
    const pts = drawnPts(draw, 7.2, 6.8, 'palm', 66);
    const trunk = dim ? '#5e4c44' : '#8a5f3b';
    const leaf = dim ? '#576d56' : '#7ea154';
    return card(pts, (P) => {
      P.gradient(leaf, P2.shade(leaf, -0.16));
      P.parts((g, ink) => {
        g.strokeStyle = ink(trunk);
        g.lineWidth = 0.38;
        g.lineCap = 'round';
        g.beginPath();
        g.moveTo(0, 0);
        g.quadraticCurveTo(lean * 0.5, 2.2, lean, 4.05);
        g.stroke();
        for (let i = 0; i < 6; i++) {
          const a = -0.35 + i * 0.62;
          g.save();
          g.translate(lean, 4.05);
          g.rotate(a);
          g.fillStyle = ink(i % 2 ? leaf : P2.shade(leaf, 0.1));
          ell(g, 1.05, 0.15, 1.12, 0.32, -0.15);
          g.restore();
        }
      });
      P.felt(0.12);
      P.rim({ dark: INK, color: LIP });
    }, 58, seed);
  });
}

function propBush(seed = 41, col = '#7f9a52', w = 3.2) {
  return cached(`bush_${seed}_${col}_${w}`, () =>
    card(P2.shape.cloud(P2.rng(seed), { w, h: w * 0.45, puffs: 4 }), (P) => {
      P.gradient(P2.shade(col, 0.08), P2.shade(col, -0.15));
      P.felt(0.14);
      P.innerShade('#3a2419', { alpha: 0.22, blurPx: 10 });
      P.rim({ dark: INK, color: LIP });
    }, 58, seed),
  );
}

// Warga desa kertas lucu prosedural (satu keluarga gaya dengan tuyul & Jek: kepala bulat, pipi merah muda).
function propVillager(variant = 0, { surprised = false, seed = 200 } = {}) {
  return cached(`villager_${variant}_${surprised}`, () => {
    const specs = [
      { skin: '#e8c4a4', shirt: '#f5ebd6', sarong: '#4b6e56', hat: 'blangkon', hatCol: '#7b4c2a', accent: '#e2ae45', scale: 1.02 },
      { skin: '#eccbb0', shirt: '#d96e5d', sarong: '#6c4356', hat: 'konde', hatCol: '#3d2820', accent: '#f3d078', scale: 0.98 },
      { skin: '#e0b896', shirt: '#f2e6cf', sarong: '#3d5875', hat: 'peci', hatCol: '#38303d', accent: '#d98a4a', scale: 1.0 },
      { skin: '#f0d2b6', shirt: '#f5d27a', sarong: '#5a7e62', hat: 'band', hatCol: '#c65645', accent: '#f6e7c2', scale: 0.84 },
    ];
    const sp = specs[variant % specs.length];

    const draw = (g, ink) => {
      const s = sp.scale;
      g.save();
      g.scale(s, s);

      // Kaki & sandal
      g.fillStyle = ink('#6a452b');
      ell(g, -0.28, 0.14, 0.2, 0.12);
      ell(g, 0.28, 0.14, 0.2, 0.12);
      g.fillStyle = ink(sp.skin);
      g.fillRect(-0.36, 0.18, 0.18, 0.34);
      g.fillRect(0.18, 0.18, 0.18, 0.34);

      // Sarung batik sederhana
      g.fillStyle = ink(sp.sarong);
      poly(g, [[-0.58, 0.44], [0.58, 0.44], [0.46, 1.24], [-0.46, 1.24]]);
      // Motif titik/kawung sederhana
      g.fillStyle = ink(sp.accent, 'print');
      for (const bx of [-0.32, 0, 0.32]) {
        ell(g, bx, 0.72, 0.06, 0.06);
        ell(g, bx, 1.0, 0.05, 0.05);
      }

      // Lengan (terangkat sedikit jika terkejut / gembira)
      g.fillStyle = ink(sp.shirt);
      if (surprised) {
        g.save();
        g.translate(-0.56, 1.56);
        g.rotate(0.55);
        ell(g, -0.18, 0, 0.32, 0.14);
        g.restore();
        g.save();
        g.translate(0.56, 1.56);
        g.rotate(-0.55);
        ell(g, 0.18, 0, 0.32, 0.14);
        g.restore();
      } else {
        g.save();
        g.translate(-0.58, 1.48);
        g.rotate(-0.35);
        ell(g, -0.16, 0, 0.32, 0.14);
        g.restore();
        g.save();
        g.translate(0.58, 1.56);
        g.rotate(0.45);
        ell(g, 0.18, 0, 0.32, 0.14);
        g.restore();
      }

      // Baju
      g.fillStyle = ink(sp.shirt);
      poly(g, [[-0.54, 1.22], [0.54, 1.22], [0.46, 1.88], [-0.46, 1.88]]);
      // Sabuk
      g.fillStyle = ink('#7b4c2a');
      g.fillRect(-0.5, 1.18, 1.0, 0.13);

      // Telinga
      g.fillStyle = ink(sp.skin);
      ell(g, -0.78, 2.46, 0.15, 0.18);
      ell(g, 0.78, 2.46, 0.15, 0.18);

      // Kepala bulat besar
      g.fillStyle = ink(sp.skin);
      ell(g, 0, 2.52, 0.78, 0.72);

      // Rambut / penutup kepala
      if (sp.hat === 'blangkon') {
        g.fillStyle = ink(sp.hatCol);
        ell(g, 0, 2.98, 0.76, 0.36);
        g.fillStyle = ink(sp.accent);
        g.fillRect(-0.68, 2.82, 1.36, 0.1);
      } else if (sp.hat === 'konde') {
        g.fillStyle = ink(sp.hatCol);
        ell(g, 0.62, 2.96, 0.32, 0.3);
        ell(g, 0, 3.0, 0.74, 0.32);
        g.fillStyle = ink('#f2d074');
        ell(g, 0.62, 3.04, 0.1, 0.1);
      } else if (sp.hat === 'peci') {
        g.fillStyle = ink(sp.hatCol);
        poly(g, [[-0.66, 2.88], [0.66, 2.88], [0.56, 3.38], [-0.56, 3.38]]);
      } else {
        g.fillStyle = ink('#3d2820');
        ell(g, 0, 2.96, 0.74, 0.34);
        g.fillStyle = ink(sp.hatCol);
        g.fillRect(-0.68, 2.82, 1.36, 0.14);
      }

      // Mata besar ramah
      g.fillStyle = ink('#fffaf2', 'print');
      ell(g, -0.26, 2.54, 0.16, 0.17);
      ell(g, 0.26, 2.54, 0.16, 0.17);
      g.fillStyle = ink('#3a2419', 'print');
      ell(g, -0.24, 2.53, 0.10, 0.11);
      ell(g, 0.24, 2.53, 0.10, 0.11);
      g.fillStyle = ink('#ffffff', 'print');
      ell(g, -0.28, 2.58, 0.04, 0.04);
      ell(g, 0.20, 2.58, 0.04, 0.04);

      // Alis
      g.strokeStyle = ink('#3a2419', 'print');
      g.lineWidth = 0.055;
      g.lineCap = 'round';
      const browY = surprised ? 2.80 : 2.75;
      g.beginPath();
      g.moveTo(-0.38, browY);
      g.quadraticCurveTo(-0.26, browY + (surprised ? 0.08 : 0.04), -0.14, browY);
      g.moveTo(0.14, browY);
      g.quadraticCurveTo(0.26, browY + (surprised ? 0.08 : 0.04), 0.38, browY);
      g.stroke();

      // Pipi merah muda
      g.fillStyle = ink('#e28b82', 'print');
      ell(g, -0.44, 2.34, 0.14, 0.08);
      ell(g, 0.44, 2.34, 0.14, 0.08);

      // Mulut: senyum ceria (panel 1) vs "o" kecil terkejut (panel 2)
      if (surprised) {
        g.fillStyle = ink('#5c2e24', 'print');
        ell(g, 0, 2.22, 0.10, 0.12);
      } else {
        g.fillStyle = ink('#7b362b', 'print');
        g.beginPath();
        g.arc(0, 2.28, 0.20, Math.PI, 0, false);
        g.closePath();
        g.fill();
        g.fillStyle = ink('#e88a7e', 'print');
        ell(g, 0, 2.15, 0.11, 0.06);
      }

      g.restore();
    };

    return printPapercraftCard(draw, {
      w: 2.3,
      h: 3.7,
      seed: seed + variant * 19 + (surprised ? 7 : 0),
      yPad: 0.25,
      name: `villager_${variant}_${surprised ? 'o' : 'happy'}`,
    });
  });
}

// =================================================================================================
// Simbol Huruf Tunggal, Not Musik, Aksara Abstrak, Balon Kata & Ubin Huruf (TANPA KATA!)
// =================================================================================================
function drawAbstractGlyph(g, x, y, size, kind, rot, color) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.strokeStyle = color;
  g.fillStyle = color;
  g.lineWidth = Math.max(2.5, size * 0.12);
  g.lineCap = 'round';
  g.lineJoin = 'round';

  const r = size * 0.36;
  if (kind === 0) {
    // Not musik tunggal (vektor)
    ell(g, -r * 0.3, r * 0.55, r * 0.38, r * 0.28, -0.35);
    g.beginPath();
    g.moveTo(0, r * 0.45);
    g.lineTo(0, -r * 0.95);
    g.quadraticCurveTo(r * 0.75, -r * 0.7, r * 0.65, -r * 0.15);
    g.stroke();
  } else if (kind === 1) {
    // Not musik ganda
    ell(g, -r * 0.55, r * 0.62, r * 0.3, r * 0.22, -0.3);
    ell(g, r * 0.45, r * 0.46, r * 0.3, r * 0.22, -0.3);
    g.beginPath();
    g.moveTo(-r * 0.3, r * 0.52);
    g.lineTo(-r * 0.3, -r * 0.72);
    g.lineTo(r * 0.7, -r * 0.92);
    g.lineTo(r * 0.7, r * 0.36);
    g.stroke();
  } else if (kind === 2) {
    // Aksara lengkung abstrak (mirip goresan hanacaraka fiktif, bukan kata)
    g.beginPath();
    g.moveTo(-r * 0.8, r * 0.5);
    g.quadraticCurveTo(-r * 0.8, -r * 0.6, -r * 0.2, -r * 0.4);
    g.quadraticCurveTo(r * 0.1, -r * 0.1, 0, r * 0.5);
    g.quadraticCurveTo(r * 0.3, -r * 0.7, r * 0.85, -r * 0.25);
    g.stroke();
    ell(g, r * 0.15, -r * 0.82, r * 0.14, r * 0.14);
  } else {
    // Spiral aksara abstrak
    g.beginPath();
    g.arc(0, 0, r * 0.55, 0.3, Math.PI * 1.65);
    g.stroke();
    ell(g, 0, 0, r * 0.16, r * 0.16);
  }
  g.restore();
}

function drawPaperGlyphChip(g, x, y, size, glyph, rot, { bg = '#fff7e4', ink = '#4a2812', glow = false, alpha = 1 } = {}) {
  g.save();
  g.globalAlpha = alpha;
  g.translate(x, y);
  g.rotate(rot);

  if (glow) {
    const gr = g.createRadialGradient(0, 0, size * 0.1, 0, 0, size * 1.15);
    gr.addColorStop(0, 'rgba(255, 232, 148, 0.85)');
    gr.addColorStop(0.55, 'rgba(246, 212, 122, 0.32)');
    gr.addColorStop(1, 'rgba(246, 212, 122, 0)');
    g.fillStyle = gr;
    ell(g, 0, 0, size * 1.15, size * 1.15);
  }

  // Bayangan kartu kecil
  g.fillStyle = 'rgba(90, 58, 30, 0.26)';
  roundRectPath(g, -size * 0.48 + 3, -size * 0.48 + 4, size * 0.96, size * 0.96, size * 0.18);
  g.fill();

  // Kartu kertas kecil
  g.fillStyle = bg;
  roundRectPath(g, -size * 0.48, -size * 0.48, size * 0.96, size * 0.96, size * 0.18);
  g.fill();
  g.strokeStyle = '#4a2812';
  g.lineWidth = Math.max(2, size * 0.055);
  g.stroke();

  // Kilau tepi kiri atas
  g.strokeStyle = 'rgba(255, 250, 236, 0.8)';
  g.lineWidth = Math.max(1.5, size * 0.04);
  g.beginPath();
  g.moveTo(-size * 0.38, size * 0.25);
  g.lineTo(-size * 0.38, -size * 0.38);
  g.lineTo(size * 0.25, -size * 0.38);
  g.stroke();

  if (typeof glyph === 'number') {
    drawAbstractGlyph(g, 0, 0, size * 0.78, glyph, 0, ink);
  } else {
    g.fillStyle = ink;
    g.font = `800 ${Math.round(size * 0.62)}px "Baloo 2", "Segoe UI", system-ui, sans-serif`;
    g.textAlign = 'center';
    g.textBaseline = 'middle';
    g.fillText(glyph, 0, size * 0.04);
  }
  g.restore();
}

function drawSpeechBubble(g, x, y, rx, ry, tailX, tailY, { empty = false, items = [], glow = false } = {}) {
  const path = () => {
    g.beginPath();
    // Oval balon kata + ekor lancip kertas
    g.ellipse(x, y, rx, ry, 0, 0, Math.PI * 2);
  };
  const tailPath = () => {
    const ang = Math.atan2(tailY - y, tailX - x);
    const bx1 = x + Math.cos(ang - 0.24) * rx * 0.72;
    const by1 = y + Math.sin(ang - 0.24) * ry * 0.72;
    const bx2 = x + Math.cos(ang + 0.24) * rx * 0.72;
    const by2 = y + Math.sin(ang + 0.24) * ry * 0.72;
    g.beginPath();
    g.moveTo(bx1, by1);
    g.lineTo(tailX, tailY);
    g.lineTo(bx2, by2);
    g.closePath();
  };

  if (glow) {
    g.save();
    const gr = g.createRadialGradient(x, y, rx * 0.2, x, y, rx * 1.45);
    gr.addColorStop(0, 'rgba(255, 232, 152, 0.62)');
    gr.addColorStop(1, 'rgba(246, 212, 122, 0)');
    g.fillStyle = gr;
    ell(g, x, y, rx * 1.45, ry * 1.45);
    g.restore();
  }

  // Bayangan kertas kanan bawah
  g.save();
  g.fillStyle = 'rgba(90, 58, 30, 0.32)';
  g.filter = 'blur(6px)';
  g.translate(7, 9);
  tailPath();
  g.fill();
  path();
  g.fill();
  g.restore();

  // Badan balon kertas krem (lebih pucat jika kosong)
  const fillCol = empty ? '#ddd6cc' : '#fbf4e4';
  g.save();
  g.fillStyle = fillCol;
  g.strokeStyle = '#4a2812';
  g.lineWidth = 4;
  tailPath();
  g.fill();
  g.stroke();
  path();
  g.fill();
  g.stroke();
  // Tutup garis batas pangkal ekor agar menyatu mulus
  g.fillStyle = fillCol;
  g.beginPath();
  g.ellipse(x, y, rx - 2.5, ry - 2.5, 0, 0, Math.PI * 2);
  g.fill();

  // Kilau tepi kiri atas
  g.strokeStyle = 'rgba(255, 250, 236, 0.85)';
  g.lineWidth = 3.5;
  g.beginPath();
  g.ellipse(x, y, rx - 5, ry - 5, 0, Math.PI * 1.05, Math.PI * 1.78);
  g.stroke();
  g.restore();

  if (empty) {
    // Garis putus-putus samar menunjukkan kekosongan (tanpa huruf)
    g.save();
    g.strokeStyle = 'rgba(110, 96, 86, 0.28)';
    g.setLineDash([8, 10]);
    g.lineWidth = 3;
    g.beginPath();
    g.ellipse(x, y, rx * 0.56, ry * 0.48, 0, 0, Math.PI * 2);
    g.stroke();
    g.restore();
    return;
  }

  // Gambar potongan huruf tunggal & simbol acak di dalam balon (bukan kata)
  for (const it of items) {
    drawPaperGlyphChip(g, x + it.dx, y + it.dy, it.size, it.glyph, it.rot, {
      bg: it.bg || '#fff6de',
      ink: it.ink || '#4a2812',
      glow: !!it.glow,
    });
  }
}

// Serpih kertas hitam arang (Topeng Senyap / Sang Senyap)
function drawDarkShard(g, x, y, s, rot, alpha = 1) {
  g.save();
  g.globalAlpha = alpha;
  g.translate(x, y);
  g.rotate(rot);

  // Bayangan pendek
  g.fillStyle = 'rgba(42, 26, 18, 0.32)';
  poly(g, [[-0.9 * s + 4, -0.3 * s + 5], [0.2 * s + 4, -0.8 * s + 5], [0.95 * s + 4, 0.1 * s + 5], [0.1 * s + 4, 0.75 * s + 5], [-0.7 * s + 4, 0.5 * s + 5]]);

  g.fillStyle = '#2b2630';
  poly(g, [[-0.9 * s, -0.3 * s], [0.2 * s, -0.8 * s], [0.95 * s, 0.1 * s], [0.1 * s, 0.75 * s], [-0.7 * s, 0.5 * s]]);

  g.strokeStyle = '#6b5a7a';
  g.lineWidth = Math.max(1.5, s * 0.12);
  g.beginPath();
  g.moveTo(-0.35 * s, -0.2 * s);
  g.lineTo(0.15 * s, 0.08 * s);
  g.lineTo(0.45 * s, -0.18 * s);
  g.stroke();

  g.strokeStyle = '#1b1720';
  g.lineWidth = 2;
  g.beginPath();
  g.moveTo(-0.9 * s, -0.3 * s);
  g.lineTo(0.2 * s, -0.8 * s);
  g.lineTo(0.95 * s, 0.1 * s);
  g.lineTo(0.1 * s, 0.75 * s);
  g.lineTo(-0.7 * s, 0.5 * s);
  g.closePath();
  g.stroke();
  g.restore();
}

// Sang Senyap: siluet ORISINAL — gumpalan kertas sobek hitam arang bergelombang seperti asap/kain robek,
// dengan dua lubang mata lengkung kosong seperti Topeng Senyap. BUKAN figur dewa/hantu nyata.
function drawSangSenyap(g, cx, cy, scale = 1) {
  g.save();
  g.translate(cx, cy);
  g.scale(scale, scale);

  const traceWavyBlob = (rScale, seed) => {
    const r = P2.rng(seed);
    const pts = [];
    const N = 26;
    for (let i = 0; i < N; i++) {
      const a = (i / N) * Math.PI * 2;
      // Lebar bergelombang di atas, menjulur sobek di sisi & bawah
      const wave = 1 + 0.16 * Math.sin(a * 3 + 0.5) + 0.11 * Math.cos(a * 5) + (r() - 0.5) * 0.12;
      const rx = 250 * rScale * wave;
      const ry = 185 * rScale * wave * (Math.sin(a) > 0.2 ? 1.18 : 0.94);
      pts.push([Math.cos(a) * rx, Math.sin(a) * ry]);
    }
    g.beginPath();
    pts.forEach(([px, py], i) => {
      const next = pts[(i + 1) % pts.length];
      const mx = (px + next[0]) * 0.5;
      const my = (py + next[1]) * 0.5;
      if (i === 0) g.moveTo(mx, my);
      else g.quadraticCurveTo(px, py, mx, my);
    });
    g.closePath();
  };

  // Aura kelabu-ungu lembut di belakang
  const halo = g.createRadialGradient(0, 0, 80, 0, 0, 340);
  halo.addColorStop(0, 'rgba(43, 38, 48, 0.42)');
  halo.addColorStop(1, 'rgba(43, 38, 48, 0)');
  g.fillStyle = halo;
  ell(g, 0, 0, 340, 260);

  // Lapisan sobekan luar (kertas arang agak terang + bayangan)
  g.save();
  g.fillStyle = 'rgba(25, 18, 28, 0.35)';
  g.filter = 'blur(10px)';
  g.translate(10, 14);
  traceWavyBlob(1.08, 701);
  g.fill();
  g.restore();

  g.fillStyle = '#3a3442';
  traceWavyBlob(1.07, 701);
  g.fill();
  g.strokeStyle = '#1b1720';
  g.lineWidth = 3.5;
  g.stroke();

  // Ekor sobekan kain/asap kertas kiri & kanan
  for (const dir of [-1, 1]) {
    g.fillStyle = '#332d3b';
    poly(g, [
      [dir * 165, 45],
      [dir * 290, 95],
      [dir * 245, 145],
      [dir * 315, 190],
      [dir * 195, 175],
      [dir * 130, 105],
    ]);
  }

  // Lapisan utama arang pekat #2b2630
  g.fillStyle = '#2b2630';
  traceWavyBlob(0.95, 707);
  g.fill();
  g.strokeStyle = '#534763';
  g.lineWidth = 2.5;
  g.stroke();

  // Retakan tipis ungu kusam (bahasa visual Topeng Senyap)
  g.strokeStyle = '#6b5a7a';
  g.lineWidth = 4;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(115, -110);
  g.lineTo(84, -68);
  g.lineTo(106, -34);
  g.moveTo(-140, 48);
  g.lineTo(-96, 26);
  g.lineTo(-74, 46);
  g.stroke();

  // Dua lubang mata kosong berbentuk lengkung (sabit menghadap bawah, ramah & tidak seram)
  for (const side of [-1, 1]) {
    const ex = side * 74;
    const ey = 6;
    g.save();
    g.translate(ex, ey);
    g.rotate(side * 0.08);
    g.fillStyle = '#131018';
    g.beginPath();
    g.moveTo(-46, -12);
    g.bezierCurveTo(-22, 10, 22, 10, 46, -12);
    g.bezierCurveTo(36, 36, -36, 36, -46, -12);
    g.closePath();
    g.fill();
    g.strokeStyle = '#6e5e82';
    g.lineWidth = 3.5;
    g.stroke();
    g.restore();
  }

  // Pusaran hisapan kecil di bawah (mulut hisap kertas abstrak)
  g.strokeStyle = 'rgba(138, 120, 162, 0.55)';
  g.lineWidth = 4;
  g.beginPath();
  g.arc(0, 92, 24, 0.2, Math.PI * 1.7);
  g.stroke();

  g.restore();
}

// =================================================================================================
// 6 PANEL PEMBUKA + PANEL AKHIR
// =================================================================================================

// PANEL 1: Desa Jawa ceria, siang, warga bercerita & bernyanyi, balon kata penuh huruf & not musik, Jek ikut tertawa.
export function renderPanel1(assets) {
  const c = makeCanvas(PANEL_W, PANEL_H);
  const g = c.getContext('2d');

  // 1. Langit siang cerah
  const sky = g.createLinearGradient(0, 0, 0, 740);
  sky.addColorStop(0, '#8cc0d8');
  sky.addColorStop(0.65, '#c4dce0');
  sky.addColorStop(1, '#f3e2bd');
  g.fillStyle = sky;
  g.fillRect(0, 0, PANEL_W, PANEL_H);

  putCard(g, propSun(3), 185, 255, { k: 1.05, shadow: 0.25 });
  putCard(g, propCloud(10, 5.2, 1.8), 520, 235, { k: 0.95, shadow: 0.24 });
  putCard(g, propCloud(12, 4.4, 1.6), 885, 305, { k: 0.85, shadow: 0.22 });

  // 2. Pegunungan & perbukitan kertas
  drawHillBand(g, [[0, 620], [220, 470], [490, 560], [770, 445], [1080, 575]], '#8896b8', '#6e7c9e', { seed: 11 });
  drawHillBand(g, [[0, 710], [260, 650], [560, 695], [840, 635], [1080, 685]], '#a4b96e', '#869d54', { seed: 12 });

  // 3. Desa joglo & pepohonan
  putCard(g, propTree(14, '#7fa155'), 135, 815, { k: 0.92 });
  putCard(g, propTree(15, '#92ae60'), 955, 810, { k: 0.95 });
  putCard(g, propJoglo(6, false), 305, 855, { k: 0.96 });
  putCard(g, propJoglo(7, false), 780, 865, { k: 0.9 });
  putCard(g, propTree(16, '#88a75a'), 545, 845, { k: 0.72 });

  // 4. Tanah & jalan pasir desa
  drawHillBand(g, [[0, 865], [320, 848], [680, 868], [1080, 852]], '#b5c278', '#98ab5f', { seed: 13 });
  g.save();
  g.fillStyle = '#e6d29f';
  poly(g, [[-10, 1020], [1090, 995], [1090, 1360], [-10, 1360]]);
  g.strokeStyle = 'rgba(255, 246, 224, 0.75)';
  g.lineWidth = 4;
  g.beginPath();
  g.moveTo(-10, 1020);
  g.lineTo(1090, 995);
  g.stroke();
  g.restore();

  // 5. Warga desa kertas ceria + Jek ikut tertawa di antara warga
  putCard(g, propVillager(0, { surprised: false }), 215, 1175, { k: 0.45 });
  putCard(g, propVillager(1, { surprised: false }), 400, 1165, { k: 0.44 });
  stand(g, assets.heroJurus || assets.heroStandby, 575, 1185, 0.34, { shadow: 0.36 });
  putCard(g, propVillager(2, { surprised: false }), 745, 1170, { k: 0.45 });
  putCard(g, propVillager(3, { surprised: false }), 900, 1190, { k: 0.44 });

  // 6. 3 balon kata kertas penuh huruf tunggal miring acak & not musik (TANPA KATA)
  drawSpeechBubble(g, 250, 560, 150, 92, 240, 745, {
    items: [
      { dx: -72, dy: -10, size: 54, glyph: 'K', rot: -0.24, bg: '#fff5d6' },
      { dx: 4, dy: -22, size: 50, glyph: 0, rot: 0.16, bg: '#fce8d5', ink: '#a84534' },
      { dx: 74, dy: 12, size: 52, glyph: 'R', rot: 0.28, bg: '#e8f3e4' },
    ],
  });

  drawSpeechBubble(g, 565, 455, 165, 98, 565, 675, {
    items: [
      { dx: -80, dy: 12, size: 52, glyph: 1, rot: -0.18, bg: '#fcecd2', ink: '#9e4e2a' },
      { dx: -2, dy: -16, size: 56, glyph: 'M', rot: 0.22, bg: '#fff5d4' },
      { dx: 80, dy: 8, size: 50, glyph: 2, rot: -0.25, bg: '#e6eff6', ink: '#3b5878' },
    ],
  });

  drawSpeechBubble(g, 835, 585, 148, 88, 795, 765, {
    items: [
      { dx: -66, dy: 10, size: 50, glyph: 'G', rot: 0.25, bg: '#f6ebd2' },
      { dx: 6, dy: -16, size: 52, glyph: 'N', rot: -0.28, bg: '#eef5df' },
      { dx: 70, dy: 12, size: 46, glyph: 3, rot: 0.18, bg: '#fbe8dc', ink: '#8f3f38' },
    ],
  });

  // Beberapa potongan huruf & not musik melayang bebas di udara
  drawPaperGlyphChip(g, 405, 345, 44, 0, -0.3, { bg: '#fff7e0', ink: '#b24b39' });
  drawPaperGlyphChip(g, 715, 340, 42, 'B', 0.34, { bg: '#f7efd8', ink: '#3a546d' });
  drawPaperGlyphChip(g, 130, 415, 40, 2, 0.2, { bg: '#f2f6e2', ink: '#55703a' });

  // 7. Semak foreground kiri-kanan
  putCard(g, propBush(41, '#79974c', 3.4), 75, 1345, { k: 1.25 });
  putCard(g, propBush(42, '#88a557', 3.4), 1010, 1345, { k: 1.25 });

  applyPaperMultiply(g, PANEL_W, PANEL_H, 0.44);
  drawPanelFrame(g);
  return c;
}

// PANEL 2: Sang Senyap datang; langit ungu kelabu; huruf tersedot berpilin; balon kata kosong; warga terkejut.
export function renderPanel2(assets) {
  const c = makeCanvas(PANEL_W, PANEL_H);
  const g = c.getContext('2d');

  // 1. Langit ungu kelabu
  const sky = g.createLinearGradient(0, 0, 0, 820);
  sky.addColorStop(0, '#463f58');
  sky.addColorStop(0.55, '#726885');
  sky.addColorStop(1, '#aea3b0');
  g.fillStyle = sky;
  g.fillRect(0, 0, PANEL_W, PANEL_H);

  putCard(g, propCloud(21, 5.4, 1.8, '#aba1b2', '#83798c'), 210, 290, { k: 0.9, shadow: 0.28 });
  putCard(g, propCloud(22, 4.8, 1.7, '#a59bac', '#7e7488'), 890, 275, { k: 0.92, shadow: 0.28 });

  // 2. Bukit & desa yang sama (lebih teduh)
  drawHillBand(g, [[0, 650], [250, 540], [540, 610], [820, 520], [1080, 620]], '#6b677c', '#545166', { seed: 21 });
  drawHillBand(g, [[0, 760], [310, 710], [650, 745], [1080, 715]], '#7e8368', '#666b56', { seed: 22 });

  putCard(g, propTree(24, '#7a8a5c', true), 125, 845, { k: 0.88 });
  putCard(g, propJoglo(6, true), 295, 875, { k: 0.92 });
  putCard(g, propJoglo(7, true), 805, 880, { k: 0.88 });
  putCard(g, propTree(25, '#768658', true), 965, 845, { k: 0.9 });

  drawHillBand(g, [[0, 885], [380, 872], [720, 892], [1080, 878]], '#8d8f72', '#75775f', { seed: 23 });
  g.fillStyle = '#c5b89a';
  poly(g, [[-10, 1025], [1090, 1005], [1090, 1360], [-10, 1360]]);

  // 3. Sang Senyap di langit atas-tengah
  drawSangSenyap(g, 540, 290, 1.05);

  // 4. Garis pusaran hisap + huruf tunggal & not musik tersedot berpilin masuk ke Sang Senyap
  g.save();
  g.strokeStyle = 'rgba(232, 220, 240, 0.32)';
  g.lineWidth = 4;
  g.setLineDash([12, 12]);
  const curves = [
    [250, 670, 320, 490, 505, 375],
    [540, 630, 580, 490, 540, 385],
    [825, 675, 760, 495, 575, 375],
  ];
  for (const [x0, y0, cx1, cy1, x1, y1] of curves) {
    g.beginPath();
    g.moveTo(x0, y0);
    g.quadraticCurveTo(cx1, cy1, x1, y1);
    g.stroke();
  }
  g.restore();

  // Huruf-huruf tunggal & not musik melayang naik mengecil ke arah Sang Senyap
  const sucked = [
    { x: 295, y: 585, s: 44, g: 'K', r: -0.45, a: 0.95 },
    { x: 375, y: 495, s: 38, g: 0, r: 0.52, a: 0.88 },
    { x: 455, y: 425, s: 32, g: 'R', r: -0.7, a: 0.78 },
    { x: 545, y: 550, s: 44, g: 'M', r: 0.35, a: 0.95 },
    { x: 565, y: 460, s: 35, g: 2, r: -0.5, a: 0.85 },
    { x: 765, y: 575, s: 42, g: 'G', r: 0.42, a: 0.95 },
    { x: 695, y: 485, s: 36, g: 1, r: -0.62, a: 0.86 },
    { x: 620, y: 420, s: 30, g: 'N', r: 0.75, a: 0.76 },
  ];
  for (const it of sucked) {
    drawPaperGlyphChip(g, it.x, it.y, it.s, it.g, it.r, { bg: '#f5eedc', ink: '#4a2812', alpha: it.a });
  }

  // Serpih kertas hitam kecil melayang di sekitar Sang Senyap
  drawDarkShard(g, 210, 420, 18, 0.4, 0.85);
  drawDarkShard(g, 875, 400, 20, -0.5, 0.85);
  drawDarkShard(g, 410, 345, 14, 1.1, 0.8);
  drawDarkShard(g, 675, 345, 15, -0.9, 0.8);

  // 5. Warga desa terdiam terkejut (mulut kecil "o") + Jek menoleh ke atas
  stand(g, assets.heroStandby, 200, 1185, 0.33, { shadow: 0.36 });
  putCard(g, propVillager(0, { surprised: true }), 420, 1175, { k: 0.45 });
  putCard(g, propVillager(1, { surprised: true }), 630, 1170, { k: 0.44 });
  putCard(g, propVillager(2, { surprised: true }), 845, 1180, { k: 0.45 });

  // 6. 3 balon kata KOSONG
  drawSpeechBubble(g, 355, 735, 118, 68, 400, 855, { empty: true });
  drawSpeechBubble(g, 610, 705, 126, 72, 625, 845, { empty: true });
  drawSpeechBubble(g, 845, 745, 115, 66, 845, 865, { empty: true });

  putCard(g, propBush(43, '#5d6b4c', 3.4), 75, 1345, { k: 1.25 });
  putCard(g, propBush(44, '#657252', 3.4), 1010, 1345, { k: 1.25 });

  applyPaperMultiply(g, PANEL_W, PANEL_H, 0.48);
  drawPanelFrame(g);
  return c;
}

// PANEL 3: Hewan bertopeng di hutan pantai temaram (Badak + Si Kapuk & Si Kumbang memakai Topeng Senyap).
export function renderPanel3(assets) {
  const c = makeCanvas(PANEL_W, PANEL_H);
  const g = c.getContext('2d');

  // 1. Langit senja temaram (tidak seram, nuansa murung/dikuasai)
  const sky = g.createLinearGradient(0, 0, 0, 780);
  sky.addColorStop(0, '#535873');
  sky.addColorStop(0.58, '#837b94');
  sky.addColorStop(1, '#c3b2a5');
  g.fillStyle = sky;
  g.fillRect(0, 0, PANEL_W, PANEL_H);

  putCard(g, propCloud(31, 5.2, 1.8, '#c8bcc4', '#9a8e9c'), 260, 235, { k: 0.9, shadow: 0.25 });
  putCard(g, propCloud(32, 4.6, 1.6, '#c2b6be', '#928694'), 825, 290, { k: 0.88, shadow: 0.25 });

  // 2. Siluet Gunung Payung + laut pantai redup + bukit hutan
  drawHillBand(g, [[0, 620], [260, 500], [540, 470], [820, 535], [1080, 625]], '#67708a', '#535b73', { seed: 31 });

  // Garis laut tenang
  g.fillStyle = '#6c8d99';
  g.fillRect(0, 645, PANEL_W, 130);
  g.strokeStyle = 'rgba(220, 235, 238, 0.35)';
  g.lineWidth = 4;
  for (let i = 0; i < 6; i++) {
    g.beginPath();
    g.moveTo(120 + i * 165, 690 + (i % 2) * 24);
    g.lineTo(220 + i * 165, 690 + (i % 2) * 24);
    g.stroke();
  }

  // Bukit hutan pantai
  drawHillBand(g, [[0, 755], [220, 700], [520, 775], [840, 705], [1080, 760]], '#6d8258', '#566947', { seed: 32 });

  // Pohon pantai kiri-kanan
  putCard(g, propPalm(31, 0.55, true), 125, 895, { k: 1.05 });
  putCard(g, propPalm(32, -0.5, true), 955, 895, { k: 1.08 });
  putCard(g, propTree(33, '#5d734b', true), 255, 865, { k: 0.72 });
  putCard(g, propTree(34, '#5d734b', true), 835, 860, { k: 0.72 });

  // 3. Pasir & tanah pantai temaram
  drawHillBand(g, [[0, 860], [340, 845], [740, 868], [1080, 850]], '#c8b78e', '#a99973', { seed: 33 });

  // Aura ungu lembut di belakang hewan (kesan "dikuasai", bukan seram)
  const aura1 = g.createRadialGradient(345, 975, 40, 345, 975, 270);
  aura1.addColorStop(0, 'rgba(90, 72, 114, 0.34)');
  aura1.addColorStop(1, 'rgba(90, 72, 114, 0)');
  g.fillStyle = aura1;
  ell(g, 345, 975, 270, 230);

  const aura2 = g.createRadialGradient(755, 960, 40, 755, 960, 270);
  aura2.addColorStop(0, 'rgba(90, 72, 114, 0.34)');
  aura2.addColorStop(1, 'rgba(90, 72, 114, 0)');
  g.fillStyle = aura2;
  ell(g, 755, 960, 270, 230);

  // 4. Karakter bertopeng: Badak (badak_02_serang, flip menghadap kanan) + Duo Macan (macan_01_standby)
  stand(g, assets.badakSerang, 340, 1165, 0.49, { flip: true, shadow: 0.38 });
  stand(g, assets.macanStandby, 750, 1170, 0.50, { shadow: 0.38 });

  // 5. Beberapa serpih kertas hitam melayang di udara (kesan dikuasai Topeng Senyap)
  const shards = [
    [165, 570, 22, 0.3],
    [325, 625, 16, -0.6],
    [535, 535, 24, 0.8],
    [665, 615, 18, -0.4],
    [910, 560, 22, 0.5],
    [525, 765, 16, -0.8],
    [220, 790, 15, 0.9],
    [875, 785, 17, -0.3],
  ];
  for (const [sx, sy, ss, sr] of shards) {
    drawDarkShard(g, sx, sy, ss, sr, 0.88);
  }

  // Semak foreground
  putCard(g, propBush(45, '#526845', 3.4), 80, 1350, { k: 1.28 });
  putCard(g, propBush(46, '#5c724d', 3.4), 1005, 1350, { k: 1.28 });

  applyPaperMultiply(g, PANEL_W, PANEL_H, 0.48);
  drawPanelFrame(g);
  return c;
}

// PANEL 4: Di reruntuhan/gua kertas gelap, Jek menemukan tumpukan ubin huruf krem bercahaya hangat.
export function renderPanel4(assets) {
  const c = makeCanvas(PANEL_W, PANEL_H);
  const g = c.getContext('2d');

  // 1. Dinding belakang gua / reruntuhan gelap hangat
  const bg = g.createLinearGradient(0, 0, 0, PANEL_H);
  bg.addColorStop(0, '#362e3d');
  bg.addColorStop(0.6, '#4c4152');
  bg.addColorStop(1, '#3d3340');
  g.fillStyle = bg;
  g.fillRect(0, 0, PANEL_W, PANEL_H);

  // Lapisan batu reruntuhan belakang (terinspirasi batu candi kertas)
  g.save();
  g.fillStyle = '#473c4d';
  g.strokeStyle = '#2d2533';
  g.lineWidth = 3;
  for (let row = 0; row < 5; row++) {
    const y = 320 + row * 120;
    for (let col = 0; col < 5; col++) {
      const x = -20 + col * 235 + (row % 2 ? 75 : 0);
      roundRectPath(g, x, y, 220, 108, 10);
      g.fill();
      g.stroke();
    }
  }
  g.restore();

  // Lengkungan gua / gerbang kertas bertingkat (di depan dinding belakang)
  const traceArchOpening = (insetX, insetY) => {
    g.beginPath();
    g.rect(0, 0, PANEL_W, PANEL_H);
    g.moveTo(insetX, PANEL_H + 10);
    g.lineTo(insetX, 860);
    g.ellipse(PANEL_W * 0.5, 860, PANEL_W * 0.5 - insetX, 600 - insetY, 0, Math.PI, 0, false);
    g.lineTo(PANEL_W - insetX, PANEL_H + 10);
    g.closePath();
  };
  const drawArchLayer = (insetX, insetY, col) => {
    g.save();
    g.fillStyle = 'rgba(20, 14, 24, 0.35)';
    g.filter = 'blur(10px)';
    traceArchOpening(insetX, insetY);
    g.fill('evenodd');
    g.restore();

    g.save();
    g.fillStyle = col;
    traceArchOpening(insetX, insetY);
    g.fill('evenodd');
    g.strokeStyle = '#241d29';
    g.lineWidth = 4;
    g.stroke();
    g.restore();
  };
  drawArchLayer(145, 70, '#5a4e5e');
  drawArchLayer(75, 0, '#443a49');

  // Sulur lumut/akar kertas menggantung di lengkungan gua atas
  g.save();
  g.strokeStyle = '#3b4a3d';
  g.lineWidth = 8;
  g.lineCap = 'round';
  for (const [vx, vy, vh] of [[310, 340, 110], [345, 325, 75], [735, 330, 95], [770, 355, 65]]) {
    g.beginPath();
    g.moveTo(vx, vy);
    g.quadraticCurveTo(vx + 10, vy + vh * 0.5, vx - 4, vy + vh);
    g.stroke();
    g.fillStyle = '#5a7352';
    ell(g, vx + 6, vy + vh * 0.45, 14, 8, 0.4);
    ell(g, vx - 6, vy + vh * 0.78, 12, 7, -0.4);
  }
  g.restore();

  // 2. Lantai batu gua
  drawHillBand(g, [[0, 965], [340, 945], [740, 955], [1080, 970]], '#635663', '#493f4c', { seed: 41, rim: false });

  // 3. Cahaya hangat besar dari tumpukan ubin huruf (#f6d47a)
  const pileX = 690;
  const pileY = 1045;
  const bigGlow = g.createRadialGradient(pileX, pileY - 30, 35, pileX, pileY - 30, 440);
  bigGlow.addColorStop(0, 'rgba(255, 236, 158, 0.88)');
  bigGlow.addColorStop(0.4, 'rgba(246, 212, 122, 0.45)');
  bigGlow.addColorStop(0.75, 'rgba(246, 212, 122, 0.12)');
  bigGlow.addColorStop(1, 'rgba(246, 212, 122, 0)');
  g.fillStyle = bigGlow;
  ell(g, pileX, pileY - 30, 440, 400);

  // Pantulan hangat di lantai
  const floorGlow = g.createRadialGradient(pileX, pileY + 45, 20, pileX, pileY + 45, 320);
  floorGlow.addColorStop(0, 'rgba(246, 212, 122, 0.55)');
  floorGlow.addColorStop(1, 'rgba(246, 212, 122, 0)');
  g.fillStyle = floorGlow;
  ell(g, pileX, pileY + 45, 320, 120);

  // 4. Tumpukan ubin huruf kertas krem bercahaya (huruf tunggal acak, bukan kata)
  const tiles = [
    { x: 585, y: 1095, s: 78, g: 'R', r: -0.22 },
    { x: 670, y: 1110, s: 80, g: 'K', r: 0.14 },
    { x: 760, y: 1100, s: 78, g: 'M', r: -0.18 },
    { x: 830, y: 1082, s: 74, g: 'G', r: 0.28 },
    { x: 625, y: 1030, s: 76, g: 'T', r: 0.20 },
    { x: 715, y: 1038, s: 80, g: 'N', r: -0.12 },
    { x: 790, y: 1020, s: 74, g: 2, r: 0.24 },
    { x: 675, y: 968, s: 78, g: 'W', r: -0.25 },
    { x: 748, y: 960, s: 74, g: 'B', r: 0.16 },
    { x: 705, y: 902, s: 76, g: 'S', r: -0.08 },
  ];
  for (const t of tiles) {
    drawPaperGlyphChip(g, t.x, t.y, t.s, t.g, t.r, {
      bg: '#fff4d2',
      ink: '#4a2812',
      glow: true,
    });
  }

  // 5. Jek (hero_01_standby) berdiri di kiri-tengah menatap tumpukan ubin bercahaya
  stand(g, assets.heroStandby, 325, 1145, 0.44, { shadow: 0.42 });

  // Partikel titik cahaya lembut melayang naik dari tumpukan ubin
  const r = P2.rng(44);
  for (let i = 0; i < 22; i++) {
    const px = pileX + (r() - 0.5) * 340;
    const py = 540 + r() * 440;
    const pr = 4 + r() * 8;
    const spark = g.createRadialGradient(px, py, 0, px, py, pr * 2.5);
    spark.addColorStop(0, 'rgba(255, 246, 200, 0.95)');
    spark.addColorStop(1, 'rgba(246, 212, 122, 0)');
    g.fillStyle = spark;
    ell(g, px, py, pr * 2.5, pr * 2.5);
  }

  applyPaperMultiply(g, PANEL_W, PANEL_H, 0.45);
  drawPanelFrame(g);
  return c;
}

// PANEL 5: Jek mengangkat satu ubin tinggi-tinggi; huruf bercahaya berputar melindunginya; serpih hitam terpental.
export function renderPanel5(assets) {
  const c = makeCanvas(PANEL_W, PANEL_H);
  const g = c.getContext('2d');

  // 1. Latar malam-ungu dramatis (tetap lembut & ramah anak)
  const bg = g.createLinearGradient(0, 0, 0, PANEL_H);
  bg.addColorStop(0, '#362f46');
  bg.addColorStop(0.6, '#564b6b');
  bg.addColorStop(1, '#443c52');
  g.fillStyle = bg;
  g.fillRect(0, 0, PANEL_W, PANEL_H);

  // Bukit siluet bawah
  drawHillBand(g, [[0, 1020], [320, 970], [740, 995], [1080, 1015]], '#524962', '#3c3549', { seed: 51, rim: false });

  // 2. Perisai cahaya hangat melingkar di sekeliling Jek
  const cx = 540;
  const cy = 785;
  const shieldGlow = g.createRadialGradient(cx, cy, 60, cx, cy, 410);
  shieldGlow.addColorStop(0, 'rgba(255, 240, 178, 0.82)');
  shieldGlow.addColorStop(0.45, 'rgba(246, 212, 122, 0.44)');
  shieldGlow.addColorStop(0.78, 'rgba(246, 212, 122, 0.14)');
  shieldGlow.addColorStop(1, 'rgba(246, 212, 122, 0)');
  g.fillStyle = shieldGlow;
  ell(g, cx, cy, 410, 410);

  // Cincin cahaya tipis melingkar
  g.save();
  g.strokeStyle = 'rgba(255, 244, 198, 0.65)';
  g.lineWidth = 7;
  g.beginPath();
  g.ellipse(cx, cy, 315, 315, 0, 0, Math.PI * 2);
  g.stroke();

  g.strokeStyle = 'rgba(246, 212, 122, 0.45)';
  g.lineWidth = 4;
  g.setLineDash([22, 18]);
  g.beginPath();
  g.ellipse(cx, cy, 355, 355, 0, 0, Math.PI * 2);
  g.stroke();
  g.restore();

  // 3. Jek (hero_04_jurus) di tengah, mengangkat satu ubin huruf besar bercahaya tinggi-tinggi
  stand(g, assets.heroJurus, cx, 1065, 0.46, { shadow: 0.36 });

  // Ubin huruf bercahaya besar di atas tangan Jek yang terangkat
  drawPaperGlyphChip(g, cx, 535, 102, 'K', -0.06, {
    bg: '#fff8dd',
    ink: '#4a2812',
    glow: true,
  });

  // 4. Cincin huruf-huruf kertas tunggal bercahaya berputar mengelilingi Jek (TANPA KATA)
  const ringGlyphs = ['R', 2, 'M', 'G', 0, 'T', 'N', 3, 'B', 'W'];
  for (let i = 0; i < ringGlyphs.length; i++) {
    const ang = -Math.PI * 0.72 + (i / ringGlyphs.length) * Math.PI * 2;
    const gx = cx + Math.cos(ang) * 320;
    const gy = cy + Math.sin(ang) * 315;
    drawPaperGlyphChip(g, gx, gy, 62, ringGlyphs[i], Math.sin(i * 1.9) * 0.32, {
      bg: '#fff5d4',
      ink: '#4a2812',
      glow: true,
    });
  }

  // 5. Serpih kertas hitam terpental menjauh dari tepi perisai + garis gerak pendek
  const bounced = [
    { x: 145, y: 370, s: 28, r: -0.6 },
    { x: 225, y: 245, s: 22, r: 0.8 },
    { x: 890, y: 310, s: 26, r: 0.5 },
    { x: 945, y: 505, s: 24, r: -0.7 },
    { x: 120, y: 655, s: 25, r: 0.4 },
    { x: 160, y: 945, s: 22, r: -0.5 },
    { x: 925, y: 895, s: 25, r: 0.9 },
    { x: 825, y: 205, s: 19, r: -0.4 },
  ];
  for (const b of bounced) {
    const dx = b.x - cx;
    const dy = b.y - cy;
    const len = Math.hypot(dx, dy) || 1;
    const ux = dx / len;
    const uy = dy / len;
    // Garis gerak terpental (bukan teks)
    g.save();
    g.strokeStyle = 'rgba(255, 236, 178, 0.55)';
    g.lineWidth = 4;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(b.x - ux * 55, b.y - uy * 55);
    g.lineTo(b.x - ux * 20, b.y - uy * 20);
    g.stroke();
    g.restore();

    drawDarkShard(g, b.x, b.y, b.s, b.r, 0.92);
  }

  applyPaperMultiply(g, PANEL_W, PANEL_H, 0.46);
  drawPanelFrame(g);
  return c;
}

// PANEL 6: Pagi, matahari terbit; Jek di jalan setapak menuju peta kertas Banten besar di depan.
export function renderPanel6(assets) {
  const c = makeCanvas(PANEL_W, PANEL_H);
  const g = c.getContext('2d');

  // 1. Langit pagi matahari terbit
  const sky = g.createLinearGradient(0, 0, 0, 820);
  sky.addColorStop(0, '#8dbbd3');
  sky.addColorStop(0.55, '#e8cfa4');
  sky.addColorStop(1, '#f7c88a');
  g.fillStyle = sky;
  g.fillRect(0, 0, PANEL_W, PANEL_H);

  // Matahari terbit hangat di cakrawala kiri-tengah (terlihat penuh di samping peta Banten)
  const sunGlow = g.createRadialGradient(265, 620, 40, 265, 620, 340);
  sunGlow.addColorStop(0, 'rgba(255, 242, 186, 0.85)');
  sunGlow.addColorStop(1, 'rgba(255, 212, 132, 0)');
  g.fillStyle = sunGlow;
  ell(g, 265, 620, 340, 260);
  putCard(g, propSun(61, '#fff0b2', '#f3ab4e'), 265, 675, { k: 1.32, shadow: 0.2 });

  putCard(g, propCloud(62, 5.2, 1.8, '#fff7e6', '#f1d6b8'), 210, 230, { k: 0.92, shadow: 0.22 });
  putCard(g, propCloud(63, 4.6, 1.6, '#fff5e2', '#eccfb0'), 835, 265, { k: 0.88, shadow: 0.22 });

  // 2. Pegunungan & bukit pagi
  drawHillBand(g, [[0, 690], [260, 610], [540, 675], [840, 585], [1080, 665]], '#8696b3', '#6e7e9c', { seed: 61 });
  drawHillBand(g, [[0, 785], [280, 730], [590, 775], [890, 725], [1080, 770]], '#a4ba6d', '#88a156', { seed: 62 });

  // 3. Padang rumput & jalan setapak berkelok dari kiri bawah ke kanan tengah
  drawHillBand(g, [[0, 885], [320, 855], [700, 880], [1080, 855]], '#b5c678', '#98ad5d', { seed: 63 });

  // Jalan setapak pasir
  g.save();
  g.fillStyle = '#e7d29d';
  g.beginPath();
  g.moveTo(40, 1350);
  g.quadraticCurveTo(280, 1140, 560, 990);
  g.lineTo(680, 985);
  g.quadraticCurveTo(470, 1160, 355, 1350);
  g.closePath();
  g.fill();
  g.strokeStyle = 'rgba(138, 94, 48, 0.45)';
  g.lineWidth = 4;
  g.stroke();
  g.restore();

  // Pohon kecil pinggir bukit
  putCard(g, propTree(64, '#88a95a'), 125, 920, { k: 0.72 });
  putCard(g, propTree(65, '#95b262'), 965, 940, { k: 0.78 });

  // 4. Peta kertas Banten besar yang terbentang/tertancap di kanan-tengah
  drawBantenMapCard(g, assets.petaBanten, 695, 650, 540, 480);

  // 5. Jek (hero_01_standby) melangkah mantap menghadap kanan menuju peta Banten
  stand(g, assets.heroStandby, 275, 1210, 0.45, { shadow: 0.38 });

  // 2 ubin huruf kecil bersinar lembut menemani langkah Jek
  drawPaperGlyphChip(g, 395, 995, 48, 'R', -0.18, { bg: '#fff5d4', ink: '#4a2812', glow: true });
  drawPaperGlyphChip(g, 455, 925, 42, 'K', 0.22, { bg: '#fff5d4', ink: '#4a2812', glow: true });

  // Semak foreground
  putCard(g, propBush(47, '#7c9a4f', 3.4), 70, 1350, { k: 1.2 });
  putCard(g, propBush(48, '#8aa85a', 3.6), 995, 1350, { k: 1.25 });

  applyPaperMultiply(g, PANEL_W, PANEL_H, 0.44);
  drawPanelFrame(g);
  return c;
}

// Menggambar kartu peta kertas Banten berlipat & tertancap di dua tiang kayu kertas.
function drawBantenMapCard(g, petaImg, cx, cy, mw, mh) {
  g.save();
  g.translate(cx, cy);
  g.rotate(-0.04);

  const left = -mw / 2;
  const top = -mh / 2;

  // 2 tiang kayu penopang peta
  g.fillStyle = 'rgba(74, 40, 18, 0.3)';
  g.fillRect(left + 44 + 8, top + mh - 10, 26, 290);
  g.fillRect(left + mw - 70 + 8, top + mh - 10, 26, 290);

  g.fillStyle = '#7c5130';
  g.strokeStyle = '#3a2419';
  g.lineWidth = 3.5;
  for (const px of [left + 44, left + mw - 70]) {
    roundRectPath(g, px, top + mh - 14, 26, 285, 6);
    g.fill();
    g.stroke();
  }

  // Bayangan lembar peta
  g.save();
  g.fillStyle = 'rgba(74, 40, 18, 0.38)';
  g.filter = 'blur(9px)';
  roundRectPath(g, left + 12, top + 14, mw, mh, 14);
  g.fill();
  g.restore();

  // Bingkai kertas krem tebal
  g.fillStyle = '#f5ebd4';
  roundRectPath(g, left, top, mw, mh, 14);
  g.fill();
  g.strokeStyle = '#4a2812';
  g.lineWidth = 4;
  g.stroke();

  // Isi peta: potong wilayah daratan Banten dari peta_banten.png (1080x1920 -> y ~540..1360)
  const pad = 18;
  const iw = mw - pad * 2;
  const ih = mh - pad * 2;
  g.save();
  roundRectPath(g, left + pad, top + pad, iw, ih, 8);
  g.clip();
  if (petaImg) {
    // Wilayah daratan Banten pada peta_banten.png berada sekitar x:25..1055, y:550..1340
    g.drawImage(petaImg, 25, 550, 1030, 810, left + pad, top + pad, iw, ih);
  } else {
    g.fillStyle = '#85b9c5';
    g.fillRect(left + pad, top + pad, iw, ih);
  }

  // Efek lengkung lipatan kertas 3 bagian (shading vertikal lembut)
  const fold1 = g.createLinearGradient(left + pad, 0, left + pad + iw * 0.34, 0);
  fold1.addColorStop(0, 'rgba(255, 250, 236, 0.14)');
  fold1.addColorStop(0.88, 'rgba(74, 40, 18, 0.02)');
  fold1.addColorStop(1, 'rgba(74, 40, 18, 0.16)');
  g.fillStyle = fold1;
  g.fillRect(left + pad, top + pad, iw * 0.34, ih);

  const fold2 = g.createLinearGradient(left + pad + iw * 0.34, 0, left + pad + iw * 0.67, 0);
  fold2.addColorStop(0, 'rgba(255, 250, 236, 0.2)');
  fold2.addColorStop(0.88, 'rgba(74, 40, 18, 0.02)');
  fold2.addColorStop(1, 'rgba(74, 40, 18, 0.15)');
  g.fillStyle = fold2;
  g.fillRect(left + pad + iw * 0.34, top + pad, iw * 0.33, ih);

  const fold3 = g.createLinearGradient(left + pad + iw * 0.67, 0, left + pad + iw, 0);
  fold3.addColorStop(0, 'rgba(255, 250, 236, 0.18)');
  fold3.addColorStop(1, 'rgba(74, 40, 18, 0.08)');
  g.fillStyle = fold3;
  g.fillRect(left + pad + iw * 0.67, top + pad, iw * 0.33, ih);

  // Garis tipis lipatan kertas
  g.strokeStyle = 'rgba(74, 40, 18, 0.22)';
  g.lineWidth = 2;
  for (const fx of [left + pad + iw * 0.34, left + pad + iw * 0.67]) {
    g.beginPath();
    g.moveTo(fx, top + pad);
    g.lineTo(fx, top + pad + ih);
    g.stroke();
  }
  g.restore();

  // Garis tepi dalam peta
  g.strokeStyle = '#6c4524';
  g.lineWidth = 2.5;
  roundRectPath(g, left + pad, top + pad, iw, ih, 8);
  g.stroke();

  // Pin kayu merah kecil di sudut atas peta
  for (const px of [left + 32, left + mw - 32]) {
    g.fillStyle = '#c44b3c';
    ell(g, px, top + 28, 11, 11);
    g.fillStyle = '#f8d29c';
    ell(g, px - 3, top + 25, 4, 4);
  }

  g.restore();
}

// PANEL AKHIR: Banten bebas! Senja hangat Banten Lama, Jek + Badak + Banteng + Duo Macan pose bebas,
// serpihan topeng di tanah, 1 balon kata kertas besar berisi huruf-huruf tunggal bercahaya kembali.
export function renderPanelAkhir(assets) {
  const c = makeCanvas(PANEL_W, PANEL_H);
  const g = c.getContext('2d');

  // 1. Dasar langit senja-hangat Banten Lama
  const sky = g.createLinearGradient(0, 0, 0, 620);
  sky.addColorStop(0, '#6a5b82');
  sky.addColorStop(0.55, '#9d7684');
  sky.addColorStop(1, '#d49d85');
  g.fillStyle = sky;
  g.fillRect(0, 0, PANEL_W, PANEL_H);

  // Tempel latar bg_banten_lama_full.png (1080x720) secara proporsional di bagian tengah
  if (assets.bgBantenLama) {
    g.drawImage(assets.bgBantenLama, 0, 0, 1080, 720, 0, 310, 1080, 720);
    // Padukan transisi tepi atas langit bg_banten_lama ke langit atas
    const blendTop = g.createLinearGradient(0, 290, 0, 420);
    blendTop.addColorStop(0, 'rgba(106, 91, 130, 1)');
    blendTop.addColorStop(0.5, 'rgba(116, 94, 130, 0.5)');
    blendTop.addColorStop(1, 'rgba(116, 94, 130, 0)');
    g.fillStyle = blendTop;
    g.fillRect(0, 290, PANEL_W, 130);
  }

  // Perpanjang halaman bata & rumput Banten Lama ke bagian bawah (y = 995..1350)
  const floorGrad = g.createLinearGradient(0, 995, 0, PANEL_H);
  floorGrad.addColorStop(0, '#b58464');
  floorGrad.addColorStop(1, '#8c6147');
  g.fillStyle = floorGrad;
  g.fillRect(0, 995, PANEL_W, PANEL_H - 995);

  // Pola bata halaman
  g.save();
  g.strokeStyle = 'rgba(74, 40, 18, 0.25)';
  g.lineWidth = 2.5;
  for (let row = 0; row < 6; row++) {
    const ry = 1015 + row * 56;
    for (let col = 0; col < 8; col++) {
      const rx = col * 145 + (row % 2 ? -45 : 10);
      g.fillStyle = (row + col) % 2 ? 'rgba(218, 174, 132, 0.22)' : 'rgba(128, 82, 54, 0.16)';
      g.fillRect(rx, ry, 136, 48);
      g.strokeRect(rx, ry, 136, 48);
    }
  }
  g.restore();

  // Sinar hangat senja di langit atas + bintang kecil kertas
  const r = P2.rng(88);
  for (let i = 0; i < 16; i++) {
    const sx = 90 + r() * 900;
    const sy = 75 + r() * 230;
    const sr = 5 + r() * 8;
    g.fillStyle = '#ffe9a8';
    poly(g, [
      [sx, sy - sr], [sx + sr * 0.32, sy - sr * 0.32],
      [sx + sr, sy], [sx + sr * 0.32, sy + sr * 0.32],
      [sx, sy + sr], [sx - sr * 0.32, sy + sr * 0.32],
      [sx - sr, sy], [sx - sr * 0.32, sy - sr * 0.32],
    ]);
  }

  // 2. Karakter berkumpul bergembira dalam pose BEBAS!
  // Baris agak belakang: Badak (kiri, flip menghadap ke tengah) & Banteng (kanan-tengah)
  stand(g, assets.badakBebas, 245, 1085, 0.43, { flip: true, shadow: 0.36 });
  stand(g, assets.bantengBebas, 665, 1075, 0.42, { shadow: 0.36 });
  // Baris agak depan: Jek (tengah-kiri, gembira) & Si Kapuk & Si Kumbang (kanan-depan)
  stand(g, assets.heroJurus, 445, 1185, 0.36, { shadow: 0.38 });
  stand(g, assets.macanBebas, 840, 1190, 0.43, { shadow: 0.38 });

  // 3. Serpihan Topeng Senyap berserakan di tanah depan
  stand(g, assets.robek1, 275, 1255, 0.14, { rot: -0.25, shadow: 0.32, baseline: 0.65 });
  stand(g, assets.robek2, 545, 1270, 0.13, { rot: 0.4, shadow: 0.32, baseline: 0.65 });
  stand(g, assets.robek3, 725, 1250, 0.14, { rot: -0.15, shadow: 0.32, baseline: 0.65 });
  drawDarkShard(g, 395, 1275, 13, 0.6, 0.85);
  drawDarkShard(g, 635, 1240, 12, -0.5, 0.85);

  // 4. 1 balon kata kertas BESAR dari Jek berisi huruf-huruf tunggal bercahaya yang KEMBALI (TANPA KATA)
  drawSpeechBubble(g, 540, 275, 315, 142, 460, 515, {
    glow: true,
    items: [
      { dx: -190, dy: 14, size: 76, glyph: 'R', rot: -0.22, bg: '#fff5d4', glow: true },
      { dx: -95, dy: -26, size: 72, glyph: 0, rot: 0.18, bg: '#fde8d0', ink: '#a84534', glow: true },
      { dx: 0, dy: 18, size: 80, glyph: 'K', rot: -0.12, bg: '#fff6da', glow: true },
      { dx: 96, dy: -24, size: 74, glyph: 'M', rot: 0.24, bg: '#eef5df', ink: '#3b5a34', glow: true },
      { dx: 190, dy: 16, size: 74, glyph: 2, rot: -0.2, bg: '#e8f0f8', ink: '#3b5575', glow: true },
    ],
  });

  // Beberapa titik cahaya hangat melayang naik di sekitar karakter & balon kata
  for (let i = 0; i < 18; i++) {
    const px = 140 + r() * 800;
    const py = 420 + r() * 520;
    const pr = 5 + r() * 7;
    const sp = g.createRadialGradient(px, py, 0, px, py, pr * 2.4);
    sp.addColorStop(0, 'rgba(255, 244, 196, 0.92)');
    sp.addColorStop(1, 'rgba(246, 212, 122, 0)');
    g.fillStyle = sp;
    ell(g, px, py, pr * 2.4, pr * 2.4);
  }

  // Semak foreground sudut bawah
  putCard(g, propBush(49, '#5e7648', 3.4), 70, 1350, { k: 1.2 });
  putCard(g, propBush(50, '#688250', 3.4), 1010, 1350, { k: 1.2 });

  applyPaperMultiply(g, PANEL_W, PANEL_H, 0.42);
  drawPanelFrame(g);
  return c;
}

// =================================================================================================
// Lembar Pratinjau (6 panel dalam grid 3x2 + panel akhir di bawah, latar kertas biru #c5d4df)
// =================================================================================================
export function renderComicPreview(panels, akhirPanel) {
  const pw = 360;
  const ph = 450;
  const gap = 36;
  const padX = 56;
  const padTop = 56;
  const akhirW = 440;
  const akhirH = 550;
  const padBot = 56;

  const W = padX * 2 + pw * 3 + gap * 2;
  const H = padTop + ph * 2 + gap * 2 + akhirH + padBot;

  const c = makeCanvas(W, H);
  const g = c.getContext('2d');

  // Latar kertas biru #c5d4df + tekstur cardstock
  g.fillStyle = '#c5d4df';
  g.fillRect(0, 0, W, H);
  g.save();
  g.globalCompositeOperation = 'multiply';
  g.globalAlpha = 0.72;
  g.fillStyle = g.createPattern(getCardstockSheet(), 'repeat');
  g.fillRect(0, 0, W, H);
  g.restore();

  const drawThumb = (img, x, y, w, h) => {
    g.save();
    g.shadowColor = 'rgba(48, 28, 16, 0.34)';
    g.shadowBlur = 18;
    g.shadowOffsetX = 8;
    g.shadowOffsetY = 10;
    g.drawImage(img, x, y, w, h);
    g.restore();
  };

  // Grid 3x2 untuk 6 panel pembuka
  panels.forEach((p, idx) => {
    const col = idx % 3;
    const row = Math.floor(idx / 3);
    const x = padX + col * (pw + gap);
    const y = padTop + row * (ph + gap);
    drawThumb(p, x, y, pw, ph);
  });

  // Panel akhir di tengah bawah
  const ax = (W - akhirW) * 0.5;
  const ay = padTop + ph * 2 + gap * 2;
  drawThumb(akhirPanel, ax, ay, akhirW, akhirH);

  return c;
}
