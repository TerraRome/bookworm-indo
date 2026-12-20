// Papercraft map of Banten province on real Natural Earth boundaries (peta/peta_banten_data.json).
// Style reference: ArtSource/papercraft/source/java_map.js (javaMap) and world.js.
import {
  printCard, fromDrawing, paperSheet, fillLeaf, fillLimb,
  shape, shade, mix, rgba, rng,
} from '/papercraft-lib/paperkit-2d.js';

const SH = '#5a3a1e';
const INK = '#4a2812';

const mkCanvas = (w, h) => {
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
const ringPath = (g, pts) => {
  g.beginPath();
  pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y)));
  g.closePath();
};

let SHEET;
const sheet = () => (SHEET ||= paperSheet({
  size: 512, color: '#f4ecdc', seed: 21, mottle: 0.04, grain: 0.028, tooth: 0.04,
}));

const card = (pts, paint, ppu = 54, seed = 1) =>
  printCard(pts, { pxPerUnit: ppu, sheet: sheet(), seed, paint, tooth: 0.22 });
const drawn = (fn, w, h, name, res = 60) =>
  fromDrawing(fn, { w, h, res, simplify: 0.7, name });

// Place a printed papercraft card with its base centre at (x, y), scale k, with soft paper shadow.
function put(g, c, x, y, { k = 1, shadow = 0.36, dx = 6, dy = 8, blur = 5, flip = false } = {}) {
  const w = c.canvas.width * k;
  const h = c.canvas.height * k;
  const left = flip
    ? x - c.box.x1 * c.pxPerUnit * k
    : x + c.box.x0 * c.pxPerUnit * k;
  const top = y - c.box.y1 * c.pxPerUnit * k;
  const s = mkCanvas(c.canvas.width, c.canvas.height);
  const sg = s.getContext('2d');
  sg.drawImage(c.canvas, 0, 0);
  sg.globalCompositeOperation = 'source-in';
  sg.fillStyle = SH;
  sg.fillRect(0, 0, s.width, s.height);
  g.save();
  if (flip) {
    g.translate(left + w, 0);
    g.scale(-1, 1);
    g.translate(-left, 0);
  }
  if (shadow) {
    g.save();
    g.globalAlpha = shadow;
    g.filter = `blur(${blur}px)`;
    g.drawImage(s, left + (flip ? -dx : dx), top + dy, w, h);
    g.restore();
  }
  g.drawImage(c.canvas, left, top, w, h);
  g.restore();
}

// Draw an external PNG image (e.g. rumah_sulah_nyanda.png) centred at (x, y) with max side = sizePx.
function putImage(g, img, x, y, sizePx = 140) {
  const k = sizePx / Math.max(img.width, img.height);
  const w = img.width * k;
  const h = img.height * k;
  const left = x - w / 2;
  const top = y - h * 0.62;
  const s = mkCanvas(img.width, img.height);
  const sg = s.getContext('2d');
  sg.drawImage(img, 0, 0);
  sg.globalCompositeOperation = 'source-in';
  sg.fillStyle = SH;
  sg.fillRect(0, 0, s.width, s.height);
  g.save();
  g.globalAlpha = 0.38;
  g.filter = 'blur(5px)';
  g.drawImage(s, left + 6, top + 8, w, h);
  g.restore();
  g.drawImage(img, left, top, w, h);
}

// Generate an organic small island ring around (cx, cy).
function islandRing(cx, cy, rx, ry, seed, rot = 0) {
  const r = rng(seed);
  const pts = [];
  const n = 20;
  const cr = Math.cos(rot), sr = Math.sin(rot);
  for (let i = 0; i < n; i++) {
    const a = (i / n) * Math.PI * 2;
    const rad = 1 + 0.14 * Math.sin(a * 3 + seed) + 0.08 * Math.cos(a * 5) + (r() - 0.5) * 0.12;
    const lx = Math.cos(a) * rx * rad;
    const ly = Math.sin(a) * ry * rad;
    pts.push([cx + lx * cr - ly * sr, cy + lx * sr + ly * cr]);
  }
  return pts;
}

// ---------- papercraft map props ----------
const mapProps = {
  // Tropical forest cluster (Ujung Kulon rainforest)
  forest(seed, col = '#688c48', w = 3.2) {
    const draw = (g) => {
      g.fillRect(-0.22, 0, 0.44, 0.9);
      ell(g, 0, 1.55, w * 0.42, w * 0.34);
      ell(g, -w * 0.3, 1.25, w * 0.28, w * 0.24);
      ell(g, w * 0.3, 1.28, w * 0.28, w * 0.23);
      ell(g, 0, 2.0, w * 0.3, w * 0.24);
    };
    return card(drawn(draw, w + 1.2, 3.2, 'forest'), (P) => {
      P.gradient(mix(col, '#fff2d0', 0.16), shade(col, -0.22));
      P.parts((g, ink) => {
        g.fillStyle = ink('#7c5a38');
        g.fillRect(-0.2, 0, 0.4, 0.85);
        g.fillStyle = ink(shade(col, -0.14));
        ell(g, -w * 0.28, 1.22, w * 0.24, w * 0.2);
        ell(g, w * 0.28, 1.25, w * 0.24, w * 0.19);
        g.fillStyle = ink(mix(col, '#e7f0a8', 0.25));
        ell(g, -w * 0.08, 1.92, w * 0.24, w * 0.17, -0.2);
        ell(g, w * 0.18, 1.5, w * 0.18, w * 0.13, 0.2);
      });
      P.innerShade('#1f2c12', { alpha: 0.28, blurPx: 10 });
      P.rim();
    }, 48, seed);
  },

  // Coastal palm tree (Tanjung Lesung / west coast)
  palm(seed, lean = 0.55) {
    const top = [lean, 4.8];
    const draw = (g) => {
      fillLimb(g, 0, 0, lean * 0.12, 2.6, top[0], top[1], 0.46, 0.28);
      for (const [a, L] of [
        [0.15, 2.4], [0.65, 2.3], [1.3, 1.9], [1.85, 1.9],
        [2.5, 2.3], [3.0, 2.4], [-0.35, 2.0], [3.5, 2.0],
      ]) {
        fillLeaf(g, top[0], top[1], L, a, 0.2);
      }
    };
    return card(drawn(draw, 7.2, 7.6, 'palm'), (P) => {
      P.gradient('#8fae5e', '#557a3a');
      P.parts((g, ink) => {
        g.fillStyle = ink('#9a7a52');
        fillLimb(g, 0, 0, lean * 0.12, 2.6, top[0], top[1], 0.42, 0.24);
        g.fillStyle = ink('#7a5c3a', 'print');
        for (let i = 1; i < 8; i++) {
          const t = i / 8;
          const x = 2 * (1 - t) * t * lean * 0.12 + t * t * top[0];
          const y = 2 * (1 - t) * t * 2.6 + t * t * top[1];
          g.fillRect(x - 0.2, y, 0.4, 0.05);
        }
        g.fillStyle = ink('#a9c475');
        for (const [a, L] of [[0.65, 2.3], [1.85, 1.9], [3.0, 2.4]]) {
          fillLeaf(g, top[0], top[1], L * 0.9, a, 0.08);
        }
        g.fillStyle = ink('#7a5a2a');
        ell(g, top[0] - 0.18, top[1] - 0.15, 0.22, 0.22);
        ell(g, top[0] + 0.18, top[1] - 0.18, 0.22, 0.22);
      });
      P.rim();
    }, 48, seed);
  },

  // Green mountain (Gunung Karang — lush green, NO smoke)
  greenMountain(seed = 14) {
    const draw = (g) => {
      poly(g, [[-4.8, 0], [-2.0, 2.6], [-0.7, 3.8], [0.6, 3.85], [2.1, 2.5], [4.8, 0]]);
      ell(g, -0.05, 3.7, 0.9, 0.45);
      ell(g, -2.5, 1.1, 1.9, 1.1);
      ell(g, 2.6, 1.0, 1.8, 1.0);
    };
    return card(drawn(draw, 10.6, 4.6, 'gunung_karang'), (P) => {
      P.gradient('#8eb266', '#567a3e');
      P.parts((g, ink) => {
        g.fillStyle = ink('#759a50');
        poly(g, [[-0.6, 3.75], [-1.9, 2.0], [-0.9, 2.2], [-0.2, 2.8], [0.5, 2.2], [1.6, 2.0], [0.6, 3.75]]);
        g.fillStyle = ink('#a7c579');
        for (const x of [-2.4, -0.9, 0.9, 2.4]) {
          fillLeaf(g, x * 0.85, 0.15, 2.3 - Math.abs(x) * 0.3, Math.PI / 2 + x * 0.14, 0.12);
        }
        g.fillStyle = ink('#4c6b36');
        ell(g, 1.9, 0.85, 1.4, 0.65);
      });
      P.innerShade('#1f2f14', { alpha: 0.28, blurPx: 14 });
      P.rim();
    }, 52, seed);
  },

  // Stepped rice terraces (central-north Banten)
  terraces(seed = 12, w = 5.4) {
    const draw = (g) => {
      for (let i = 0; i < 4; i++) {
        const hw = w / 2 - i * 0.45;
        g.fillRect(-hw, i * 0.44, hw * 2, 0.5);
      }
    };
    return card(drawn(draw, w + 0.6, 2.4, 'terraces'), (P) => {
      P.gradient('#c6d47e', '#7fa24e');
      P.parts((g, ink) => {
        for (let i = 0; i < 4; i++) {
          const hw = w / 2 - i * 0.45;
          g.fillStyle = ink(i % 2 ? '#b1c770' : '#96b55c');
          g.fillRect(-hw, i * 0.44 + 0.06, hw * 2, 0.34);
        }
      }, { depth: 0.45 });
      P.marks('tick', { color: '#5a7a34', alpha: 0.26, size: 0.045 });
      P.rim();
    }, 48, seed);
  },

  // Flat rice field patch (petak sawah)
  ricePatch(seed = 19, w = 4.6, h = 2.4) {
    const draw = (g) => {
      poly(g, [[-w * 0.5, 0], [w * 0.48, 0.15], [w * 0.42, h], [-w * 0.44, h * 0.9]]);
    };
    return card(drawn(draw, w + 0.6, h + 0.5, 'rice_patch'), (P) => {
      P.gradient('#cdd984', '#8eb058');
      P.parts((g, ink) => {
        g.fillStyle = ink('#b8ca72');
        g.fillRect(-w * 0.42, 0.18, w * 0.4, h * 0.38);
        g.fillStyle = ink('#9eba60');
        g.fillRect(0.05, 0.22, w * 0.36, h * 0.36);
        g.fillStyle = ink('#a8c468');
        g.fillRect(-w * 0.38, h * 0.54, w * 0.36, h * 0.32);
        g.fillStyle = ink('#c2d37a');
        g.fillRect(0.04, h * 0.56, w * 0.34, h * 0.32);
        // narrow bunds
        g.fillStyle = ink('#d6c28e');
        g.fillRect(-w * 0.44, h * 0.5, w * 0.86, 0.08);
        g.fillRect(-0.02, 0.12, 0.08, h * 0.8);
      }, { depth: 0.3 });
      P.marks('tick', { color: '#5c7a34', alpha: 0.24, size: 0.045 });
      P.rim();
    }, 48, seed);
  },

  // Rolling green hill (south Lebak)
  hill(seed = 31, col = '#8fb060', w = 4.4, h = 1.6) {
    return card(shape.hill(rng(seed), { w, h, bumps: 2 }), (P) => {
      P.gradient(mix(col, '#fff2d0', 0.16), shade(col, -0.18));
      P.parts((g, ink) => {
        g.fillStyle = ink(shade(col, -0.1));
        for (let i = 0; i < 3; i++) {
          fillLimb(g, -w * 0.45, h * (0.2 + i * 0.16), 0, h * (0.36 + i * 0.16), w * 0.45, h * (0.18 + i * 0.15), 0.08, 0.08);
        }
      }, { depth: 0.5 });
      P.innerShade('#2e1608', { alpha: 0.22, blurPx: 10 });
      P.rim();
    }, 48, seed);
  },

  // Small papercraft sailboat for the sea (single connected silhouette: hull + mast + both sails)
  paperBoat(seed = 71, sailCol = '#f7efe0', accentCol = '#c86042') {
    const draw = (g) => {
      // hull
      poly(g, [[-1.3, 0.58], [1.35, 0.58], [0.92, 0.05], [-0.95, 0.05]]);
      // solid mast connecting hull and both sails
      g.fillRect(-0.18, 0.45, 0.22, 1.92);
      // main sail + jib overlapping the mast & hull cleanly
      poly(g, [[-0.08, 0.5], [-0.08, 2.35], [1.08, 0.62], [0.95, 0.5]]);
      poly(g, [[-0.1, 0.5], [-0.1, 1.88], [-0.98, 0.62], [-0.85, 0.5]]);
    };
    return card(drawn(draw, 3.2, 2.8, 'boat'), (P) => {
      P.gradient(sailCol, shade(sailCol, -0.1));
      P.parts((g, ink) => {
        // hull in warm timber / folded paper
        g.fillStyle = ink('#a87246');
        poly(g, [[-1.3, 0.58], [1.35, 0.58], [0.92, 0.05], [-0.95, 0.05]]);
        g.fillStyle = ink('#c89260');
        poly(g, [[-1.2, 0.58], [1.25, 0.58], [1.05, 0.35], [-1.05, 0.35]]);
        // accent stripe on main sail
        g.fillStyle = ink(accentCol);
        poly(g, [[-0.06, 1.28], [0.66, 0.94], [0.88, 0.78], [-0.06, 1.0]]);
        // mast
        g.fillStyle = ink('#6d4628');
        g.fillRect(-0.14, 0.52, 0.1, 1.84);
      });
      P.innerShade('#3a2010', { alpha: 0.22, blurPx: 8 });
      P.rim();
    }, 52, seed);
  },

  // Fallback placeholder for Rumah Sulah Nyanda (stilt bamboo house with single long sloping palm-fibre roof)
  rumahPlaceholder(seed = 88) {
    const draw = (g) => {
      // stilts
      g.fillRect(-1.55, 0, 0.22, 0.85);
      g.fillRect(-0.55, 0, 0.22, 0.85);
      g.fillRect(0.45, 0, 0.22, 0.85);
      g.fillRect(1.38, 0, 0.22, 0.85);
      // raised floor + woven bamboo walls
      g.fillRect(-1.7, 0.72, 3.4, 1.25);
      // iconic asymmetric sloping roof (longer slope on one side)
      poly(g, [[-2.35, 1.55], [-0.55, 3.35], [0.45, 3.35], [2.45, 1.25], [1.75, 1.25], [-1.85, 1.55]]);
    };
    return card(drawn(draw, 5.4, 3.9, 'rumah_sulah_nyanda_ph'), (P) => {
      P.gradient('#e0c492', '#b38d58');
      P.parts((g, ink) => {
        // stilts & floor beam
        g.fillStyle = ink('#8b6238');
        g.fillRect(-1.55, 0, 0.22, 0.82);
        g.fillRect(-0.55, 0, 0.22, 0.82);
        g.fillRect(0.45, 0, 0.22, 0.82);
        g.fillRect(1.38, 0, 0.22, 0.82);
        g.fillRect(-1.75, 0.72, 3.5, 0.16);
        // woven bamboo wall
        g.fillStyle = ink('#d9bc86');
        g.fillRect(-1.62, 0.88, 3.24, 0.92);
        // door & small window
        g.fillStyle = ink('#5a3a22');
        g.fillRect(-0.95, 0.88, 0.52, 0.76);
        g.fillStyle = ink('#6d492c');
        g.fillRect(0.35, 1.18, 0.48, 0.42);
        // dark ijuk roof sloping longer to the right
        g.fillStyle = ink('#524238');
        poly(g, [[-2.35, 1.55], [-0.55, 3.35], [0.45, 3.35], [2.45, 1.25]]);
        g.fillStyle = ink('#695649');
        poly(g, [[-2.15, 1.65], [-0.55, 3.25], [0.25, 3.25], [-0.95, 1.65]]);
        // ridge beam
        g.fillStyle = ink('#9b7444');
        g.fillRect(-0.62, 3.22, 1.12, 0.16);
      });
      P.marks('hatch', { color: '#4a321e', alpha: 0.16, size: 0.05, angle: 0 });
      P.innerShade('#2e1608', { alpha: 0.3, blurPx: 10 });
      P.rim();
    }, 54, seed);
  },
};

// Render a land card layer (sand rim + grass + mottle + paper grain + crisp cut edge)
export function buildLandLayer(W, H, rings, {
  rimWidth, sandColor, grassColor, mottleA, mottleB,
  cutColor, cutWidth, highlight = false, seed = 41,
}) {
  const r = rng(seed);
  const isl = mkCanvas(W, H);
  const q = isl.getContext('2d');
  q.lineJoin = 'round';
  q.lineCap = 'round';

  for (const ring of rings) {
    ringPath(q, ring);
    q.fillStyle = q.strokeStyle = sandColor;
    q.lineWidth = rimWidth;
    q.stroke();
    q.fill();
  }
  for (const ring of rings) {
    ringPath(q, ring);
    q.fillStyle = grassColor;
    q.fill();
  }

  q.save();
  q.globalCompositeOperation = 'source-atop';
  for (let i = 0; i < 95; i++) {
    const x = r() * W;
    const y = 120 + r() * (H - 320);
    const rr = 70 + r() * 140;
    const gr = q.createRadialGradient(x, y, 0, x, y, rr);
    const col = r() < 0.5 ? mottleA : mottleB;
    gr.addColorStop(0, rgba(col, 0.55));
    gr.addColorStop(1, rgba(col, 0));
    q.fillStyle = gr;
    q.fillRect(x - rr, y - rr, rr * 2, rr * 2);
  }
  q.globalCompositeOperation = 'multiply';
  q.fillStyle = q.createPattern(sheet(), 'repeat');
  q.fillRect(0, 0, W, H);
  q.restore();

  // Mask to exact stroke+fill silhouette so mottle never bleeds outside
  const mask = mkCanvas(W, H);
  const mg = mask.getContext('2d');
  mg.lineJoin = 'round';
  mg.lineCap = 'round';
  mg.fillStyle = mg.strokeStyle = '#000';
  mg.lineWidth = rimWidth;
  for (const ring of rings) {
    ringPath(mg, ring);
    mg.stroke();
    mg.fill();
  }
  q.save();
  q.globalCompositeOperation = 'destination-in';
  q.drawImage(mask, 0, 0);
  q.restore();

  // Subtle top-left bevel highlight on the outer sand edge (no inner double-line)
  if (highlight) {
    const hi = mkCanvas(W, H);
    const hg = hi.getContext('2d');
    hg.drawImage(mask, 0, 0);
    hg.globalCompositeOperation = 'source-in';
    hg.fillStyle = 'rgba(255,248,232,0.55)';
    hg.fillRect(0, 0, W, H);
    hg.globalCompositeOperation = 'destination-out';
    hg.drawImage(mask, 3, 3);
    q.drawImage(hi, 0, 0);
  }

  // Outer cut edge (drawn around the expanded sand silhouette via offset alpha-edge trick)
  const edge = mkCanvas(W, H);
  const eg = edge.getContext('2d');
  eg.lineJoin = 'round';
  eg.lineCap = 'round';
  eg.strokeStyle = cutColor;
  eg.lineWidth = rimWidth + cutWidth * 2;
  for (const ring of rings) {
    ringPath(eg, ring);
    eg.stroke();
  }
  eg.globalCompositeOperation = 'destination-out';
  eg.drawImage(mask, 0, 0);

  const out = mkCanvas(W, H);
  const og = out.getContext('2d');
  og.drawImage(edge, 0, 0);
  og.drawImage(isl, 0, 0);
  return out;
}

export function renderBantenMap(data, { rumahImg = null } = {}) {
  const [W, H] = data.canvas;
  const r = rng(47);
  const c = mkCanvas(W, H);
  const g = c.getContext('2d');

  // 1. Sea gradient (#8ec3cf -> #6aa7b8) + papercraft wave arcs
  const sea = g.createLinearGradient(0, 0, 0, H);
  sea.addColorStop(0, '#8ec3cf');
  sea.addColorStop(1, '#6aa7b8');
  g.fillStyle = sea;
  g.fillRect(0, 0, W, H);

  g.strokeStyle = 'rgba(240,250,245,0.45)';
  g.lineWidth = 3.8;
  g.lineCap = 'round';
  for (let i = 0; i < 165; i++) {
    const x = 24 + r() * (W - 48);
    const y = 24 + r() * (H - 48);
    const rad = 11 + r() * 5;
    g.beginPath();
    g.arc(x, y, rad, Math.PI * 1.15, Math.PI * 1.85);
    g.stroke();
  }

  // 2. Neighbours (Lampung, Jawa Barat, Jakarta): muted pale cream-green cards, no decorations
  const neighbourRings = [
    ...(data.neighbours.lampung || []),
    ...(data.neighbours.jawa_barat || []),
    ...(data.neighbours.jakarta || []),
  ];
  const nbCard = buildLandLayer(W, H, neighbourRings, {
    rimWidth: 20,
    sandColor: '#ded6bf',
    grassColor: '#c6caa8',
    mottleA: '#bdc29f',
    mottleB: '#d1d3b5',
    cutColor: 'rgba(105,76,48,0.42)',
    cutWidth: 2,
    highlight: false,
    seed: 51,
  });
  g.save();
  g.filter = 'blur(8px)';
  g.globalAlpha = 0.28;
  g.drawImage(nbCard, 7, 11);
  g.restore();
  g.drawImage(nbCard, 0, 0);

  // 3. Decorative small islets in Sunda Strait (unlabelled)
  const sundaIslets = [
    islandRing(355, 660, 17, 13, 101, 0.3),
    islandRing(245, 745, 13, 10, 102, -0.4),
    islandRing(425, 710, 11, 9, 103, 0.5),
    islandRing(185, 840, 12, 9, 104, -0.2),
  ];
  const isletCard = buildLandLayer(W, H, sundaIslets, {
    rimWidth: 12,
    sandColor: '#f1e2b8',
    grassColor: '#b7c683',
    mottleA: '#a7bc72',
    mottleB: '#c8ce90',
    cutColor: 'rgba(74,40,18,0.62)',
    cutWidth: 2,
    highlight: true,
    seed: 61,
  });
  g.save();
  g.filter = 'blur(6px)';
  g.globalAlpha = 0.38;
  g.drawImage(isletCard, 6, 9);
  g.restore();
  g.drawImage(isletCard, 0, 0);

  // 4. Banten main card (exact JSON rings) + distinct small Pulau Peucang card at stage 2 node
  const bantenCard = buildLandLayer(W, H, data.banten, {
    rimWidth: 22,
    sandColor: '#f1e2b8',
    grassColor: '#b9c785',
    mottleA: '#a8bd74',
    mottleB: '#c9cf92',
    cutColor: 'rgba(74,40,18,0.72)',
    cutWidth: 2.2,
    highlight: true,
    seed: 41,
  });
  g.save();
  g.filter = 'blur(10px)';
  g.globalAlpha = 0.45;
  g.drawImage(bantenCard, 10, 16);
  g.restore();
  g.drawImage(bantenCard, 0, 0);

  const peucangNode = data.nodes.find((n) => n.stage === 2);
  const peucangRing = peucangNode
    ? islandRing(peucangNode.px[0], peucangNode.px[1], 19, 14, 202, -0.3)
    : null;
  if (peucangRing) {
    const peucangCard = buildLandLayer(W, H, [peucangRing], {
      rimWidth: 10,
      sandColor: '#f1e2b8',
      grassColor: '#b9c785',
      mottleA: '#a8bd74',
      mottleB: '#c9cf92',
      cutColor: 'rgba(74,40,18,0.72)',
      cutWidth: 2,
      highlight: true,
      seed: 202,
    });
    g.save();
    g.filter = 'blur(5px)';
    g.globalAlpha = 0.42;
    g.drawImage(peucangCard, 5, 7);
    g.restore();
    g.drawImage(peucangCard, 0, 0);
  }

  // 5. Path connecting nodes stage 1 -> 6: sandy road on land, dashed boat route on sea
  const orderedNodes = [...data.nodes].sort((a, b) => a.stage - b.stage);
  const roadBend = (i) => (i === 1 ? -14 : i === 2 ? -24 : i === 3 ? 22 : i === 4 ? -16 : 18);
  const drawRoad = (ctx) => {
    ctx.beginPath();
    ctx.moveTo(...orderedNodes[0].px);
    for (let i = 1; i < orderedNodes.length; i++) {
      const [x0, y0] = orderedNodes[i - 1].px;
      const [x1, y1] = orderedNodes[i].px;
      const mx = (x0 + x1) / 2;
      const my = (y0 + y1) / 2;
      // gentle bends that stay well inside Banten and keep the route readable
      const bend = roadBend(i);
      ctx.quadraticCurveTo(mx + bend * 0.4, my + bend, x1, y1);
    }
  };

  // Land mask matching Banten + Pulau Peucang silhouettes (including sand rims)
  const landMask = mkCanvas(W, H);
  const lm = landMask.getContext('2d');
  lm.lineJoin = 'round';
  lm.lineCap = 'round';
  lm.fillStyle = lm.strokeStyle = '#000';
  lm.lineWidth = 22;
  for (const ring of data.banten) {
    ringPath(lm, ring);
    lm.stroke();
    lm.fill();
  }
  if (peucangRing) {
    lm.lineWidth = 10;
    ringPath(lm, peucangRing);
    lm.stroke();
    lm.fill();
  }

  // Sea segments: thin pale cream dashed boat route (no sand ribbon)
  const seaRoad = mkCanvas(W, H);
  const sr = seaRoad.getContext('2d');
  sr.strokeStyle = '#f4ecdc';
  sr.setLineDash([10, 12]);
  sr.lineWidth = 4.5;
  sr.lineCap = 'round';
  drawRoad(sr);
  sr.stroke();
  sr.globalCompositeOperation = 'destination-out';
  sr.drawImage(landMask, 0, 0);
  g.drawImage(seaRoad, 0, 0);

  // Land segments: sandy ribbon + brown dashed footsteps (clipped to land)
  const landRoad = mkCanvas(W, H);
  const lr = landRoad.getContext('2d');
  lr.save();
  lr.strokeStyle = '#e8d19a';
  lr.lineWidth = 22;
  lr.lineJoin = 'round';
  lr.lineCap = 'round';
  lr.shadowColor = 'rgba(90,58,30,0.35)';
  lr.shadowOffsetX = 3;
  lr.shadowOffsetY = 5;
  lr.shadowBlur = 7;
  drawRoad(lr);
  lr.stroke();
  lr.restore();

  lr.save();
  lr.strokeStyle = '#b48a52';
  lr.setLineDash([4, 20]);
  lr.lineWidth = 6;
  lr.lineCap = 'round';
  drawRoad(lr);
  lr.stroke();
  lr.restore();

  lr.globalCompositeOperation = 'destination-in';
  lr.drawImage(landMask, 0, 0);
  g.drawImage(landRoad, 0, 0);

  // Midpoint of sea route between stage 2 (Pulau Peucang) and stage 3 (Tanjung Lesung)
  const [p2x, p2y] = orderedNodes[1].px;
  const [p3x, p3y] = orderedNodes[2].px;
  const b2 = roadBend(2);
  const boatX = 0.25 * p2x + 0.5 * ((p2x + p3x) / 2 + b2 * 0.4) + 0.25 * p3x;
  const boatY = 0.25 * p2y + 0.5 * ((p2y + p3y) / 2 + b2) + 0.25 * p3y;

  // 6. Papercraft decorations inside Banten (every item >= 70 px from every node) + boats in Sunda Strait / Java Sea
  const items = [
    // Small paper boat midway along the sea route (stage 2 -> stage 3)
    { type: 'card', cd: mapProps.paperBoat(74, '#f7efe0', '#c86042'), x: boatX, y: boatY + 4, k: 0.29 },
    // Sea boats (Sunda Strait & north sea; southern sea stays calm waves only)
    { type: 'card', cd: mapProps.paperBoat(71, '#f7efe0', '#c86042'), x: 285, y: 845, k: 0.38 },
    { type: 'card', cd: mapProps.paperBoat(72, '#f7efe0', '#d9a43d'), x: 465, y: 610, k: 0.34, flip: true },
    { type: 'card', cd: mapProps.paperBoat(73, '#f7efe0', '#5a889c'), x: 805, y: 510, k: 0.36 },

    // Dense rainforest in Ujung Kulon peninsula (SW)
    { type: 'card', cd: mapProps.forest(11, '#5e8342', 3.4), x: 325, y: 1095, k: 0.34 },
    { type: 'card', cd: mapProps.forest(12, '#6d914b', 3.2), x: 370, y: 1065, k: 0.36 },
    { type: 'card', cd: mapProps.forest(13, '#567a3d', 3.3), x: 420, y: 1085, k: 0.34 },
    { type: 'card', cd: mapProps.forest(14, '#739852', 3.0), x: 470, y: 1025, k: 0.31 },
    { type: 'card', cd: mapProps.forest(15, '#648846', 2.8), x: 295, y: 1120, k: 0.28 },

    // Coastal palms near Tanjung Lesung & west coast (clear of road and stage 3 node)
    { type: 'card', cd: mapProps.palm(21, 0.5), x: 472, y: 970, k: 0.25 },
    { type: 'card', cd: mapProps.palm(22, -0.45), x: 432, y: 1012, k: 0.23 },
    { type: 'card', cd: mapProps.palm(23, 0.4), x: 500, y: 770, k: 0.23 },

    // Green mountain (Gunung Karang, no smoke), clear of stage 5 node
    { type: 'card', cd: mapProps.greenMountain(31), x: 722, y: 785, k: 0.29 },

    // Rice terraces & paddy patches in central-north Banten
    { type: 'card', cd: mapProps.terraces(41, 5.4), x: 790, y: 740, k: 0.34 },
    { type: 'card', cd: mapProps.ricePatch(42, 4.8, 2.4), x: 895, y: 730, k: 0.34 },
    { type: 'card', cd: mapProps.ricePatch(43, 4.4, 2.2), x: 835, y: 815, k: 0.33 },
    { type: 'card', cd: mapProps.terraces(44, 4.8), x: 935, y: 805, k: 0.30 },

    // Rolling hills in south Lebak
    { type: 'card', cd: mapProps.hill(51, '#8eb05e', 4.6, 1.6), x: 585, y: 1070, k: 0.34 },
    { type: 'card', cd: mapProps.hill(52, '#7fa352', 4.4, 1.5), x: 675, y: 1105, k: 0.35 },
    { type: 'card', cd: mapProps.hill(53, '#94b366', 4.2, 1.4), x: 765, y: 1135, k: 0.32 },
    { type: 'card', cd: mapProps.hill(54, '#84a658', 3.8, 1.4), x: 505, y: 1095, k: 0.30 },
  ];

  // Rumah Sulah Nyanda marker at markers[0].px (Lebak)
  const rumahMarker = data.markers && data.markers[0];
  if (rumahMarker) {
    const [mx, my] = rumahMarker.px;
    if (rumahImg) {
      items.push({ type: 'img', img: rumahImg, x: mx, y: my, sizePx: 140 });
    } else {
      const ph = mapProps.rumahPlaceholder(88);
      const k = 140 / Math.max(ph.canvas.width, ph.canvas.height);
      items.push({ type: 'card', cd: ph, x: mx, y: my + 32, k });
    }
  }

  // Sort back-to-front by y so overlapping shadows feel stacked
  items.sort((a, b) => a.y - b.y);
  for (const it of items) {
    if (it.type === 'img') {
      putImage(g, it.img, it.x, it.y, it.sizePx);
    } else {
      put(g, it.cd, it.x, it.y, { k: it.k, flip: !!it.flip, shadow: 0.35 });
    }
  }

  // 7. Overall cardstock grain multiply pass (matches javaMap)
  g.save();
  g.globalCompositeOperation = 'multiply';
  g.fillStyle = g.createPattern(sheet(), 'repeat');
  g.globalAlpha = 0.55;
  g.fillRect(0, 0, W, H);
  g.restore();

  return c;
}

// Preview overlay (for review ONLY — peta_banten.png itself has NO nodes or text)
export function renderPreview(baseCanvas, data) {
  const c = mkCanvas(baseCanvas.width, baseCanvas.height);
  const g = c.getContext('2d');
  g.drawImage(baseCanvas, 0, 0);

  const labelOffsets = {
    1: [24, 34],   // Ujung Kulon: slightly right & below so it clears Pulau Peucang
    2: [-14, -36], // Pulau Peucang: above
    3: [-8, -36],  // Tanjung Lesung: above
    4: [0, 34],    // Pandeglang: below
    5: [-10, -38], // Gunung Karang: above
    6: [0, -40],   // Banten Lama: above
  };

  for (const n of data.nodes) {
    const [x, y] = n.px;
    const isBoss = !!n.penjaga;
    const isElite = !!n.elite;
    const R = isBoss ? 28 : isElite ? 25 : 22;

    g.save();
    g.fillStyle = 'rgba(90,58,30,0.4)';
    g.filter = 'blur(4px)';
    ell(g, x + 3, y + 6, R, R * 0.92);
    g.restore();

    g.fillStyle = '#7a4e2a';
    ell(g, x, y + 4, R, R * 0.92);
    g.fillStyle = isBoss ? '#c4473a' : isElite ? '#d99e3b' : '#f7efe0';
    ell(g, x, y, R, R * 0.92);
    g.fillStyle = 'rgba(255,248,232,0.55)';
    ell(g, x - R * 0.22, y - R * 0.28, R * 0.42, R * 0.2, -0.4);

    g.fillStyle = isBoss ? '#fff3dc' : INK;
    g.font = '800 22px "Baloo 2", system-ui, sans-serif';
    g.textAlign = 'center';
    g.textBaseline = 'middle';
    g.fillText(String(n.stage), x, y + 1);

    // Small review label
    const [ox, oy] = labelOffsets[n.stage] || [0, 34];
    const lx = x + ox;
    const ly = y + oy;
    const text = n.name + (isBoss ? ' (Penjaga)' : isElite ? ' (Elite)' : '');
    g.font = '700 18px "Baloo 2", system-ui, sans-serif';
    const tw = g.measureText(text).width + 16;
    const th = 26;
    g.fillStyle = 'rgba(247,239,224,0.92)';
    g.fillRect(lx - tw / 2, ly - th / 2, tw, th);
    g.strokeStyle = '#8a5a30';
    g.lineWidth = 1.5;
    g.strokeRect(lx - tw / 2, ly - th / 2, tw, th);
    g.fillStyle = INK;
    g.fillText(text, lx, ly + 1);
  }

  // Marker tag for Rumah Sulah Nyanda
  const m = data.markers && data.markers[0];
  if (m) {
    const [mx, my] = m.px;
    const text = 'Rumah Sulah Nyanda';
    g.font = '700 16px "Baloo 2", system-ui, sans-serif';
    const tw = g.measureText(text).width + 14;
    const th = 24;
    const ly = my + 56;
    g.fillStyle = 'rgba(247,239,224,0.9)';
    g.fillRect(mx - tw / 2, ly - th / 2, tw, th);
    g.strokeStyle = '#8a5a30';
    g.lineWidth = 1.5;
    g.strokeRect(mx - tw / 2, ly - th / 2, tw, th);
    g.fillStyle = INK;
    g.textAlign = 'center';
    g.textBaseline = 'middle';
    g.fillText(text, mx, ly + 1);
  }

  return c;
}
