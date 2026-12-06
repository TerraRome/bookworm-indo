// Papercraft world for Game Word Block, Chapter 1 Jawa: a side-view battle backdrop (layers for parallax) and a
// chapter map mockup. All original; generic Javanese countryside dressing (volcano, candi, palms, rice terraces, joglo).
import { printCard, fromDrawing, paperSheet, fillLeaf, fillLimb, shape, shade, mix, rgba, rng } from './lib/paperkit-2d.js';

const ell = (g, x, y, rx, ry, rot = 0) => { g.beginPath(); g.ellipse(x, y, rx, ry, rot, 0, Math.PI * 2); g.fill(); };
const poly = (g, pts) => { g.beginPath(); pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.closePath(); g.fill(); };
const canvas = (w, h) => { const c = document.createElement('canvas'); c.width = w; c.height = h; return c; };
const SH = '#5a3a1e';

let SHEET;
const sheet = () => (SHEET ||= paperSheet({ size: 512, color: '#f4ecdc', seed: 21, mottle: 0.04, grain: 0.028, tooth: 0.04 }));
const card = (pts, paint, ppu, seed = 1) => printCard(pts, { pxPerUnit: ppu, sheet: sheet(), seed, paint, tooth: 0.2 });
const drawn = (fn, w, h, name, res = 60) => fromDrawing(fn, { w, h, res, simplify: 0.7, name });

// place a printed card with its base centre at (x, y) px, scale k; a short soft stacked-paper shadow first
function put(g, c, x, y, { k = 1, shadow = 0.38, dx = 7, dy = 9, blur = 6, flip = false } = {}) {
  const w = c.canvas.width * k, h = c.canvas.height * k;
  const left = flip ? x - c.box.x1 * c.pxPerUnit * k : x + c.box.x0 * c.pxPerUnit * k, top = y - c.box.y1 * c.pxPerUnit * k;
  const s = canvas(c.canvas.width, c.canvas.height), sg = s.getContext('2d');
  sg.drawImage(c.canvas, 0, 0); sg.globalCompositeOperation = 'source-in'; sg.fillStyle = SH; sg.fillRect(0, 0, s.width, s.height);
  g.save(); if (flip) { g.translate(left + w, 0); g.scale(-1, 1); g.translate(-left, 0); }
  if (shadow) { g.save(); g.globalAlpha = shadow; g.filter = `blur(${blur}px)`; g.drawImage(s, left + (flip ? -dx : dx), top + dy, w, h); g.restore(); }
  g.drawImage(c.canvas, left, top, w, h); g.restore();
}

// ---------- props ----------
export const props = {
  cloud(seed, w = 5, h = 1.9) {
    return card(shape.cloud(rng(seed), { w, h, puffs: 5 }), (P) => { P.gradient('#fffaf0', '#e9dcc6'); P.innerShade('#8a6a4a', { alpha: 0.22, blurPx: 10 }); P.rim(); }, 60, seed);
  },
  sun() {
    return card(shape.radial(rng(3), { rx: 1.4, ry: 1.4, lobes: 12, depth: 0.12, spiky: true }).map(([x, y]) => [x, y + 1.5]), (P) => {
      P.gradient('#ffe7a0', '#f2b24a');
      P.parts((g, ink) => { g.fillStyle = ink('#f7cf6a'); ell(g, 0, 1.5, 0.95, 0.95); g.fillStyle = ink('#fff0c4'); ell(g, -0.25, 1.75, 0.35, 0.25, 0.5); });
      P.rim();
    }, 60, 3);
  },
  volcano(seed = 4) {
    const pts = drawn((g) => { poly(g, [[-6, 0], [-1.1, 4.6], [1.0, 4.7], [6, 0]]); ell(g, 0, 4.55, 1.15, 0.3); }, 13, 5.2, 'volcano');
    return card(pts, (P) => {
      P.gradient('#9aa7c4', '#6f7ea0');
      P.parts((g, ink) => {
        g.fillStyle = ink('#8593b2'); poly(g, [[-1.0, 4.6], [-2.2, 3.1], [-1.5, 3.3], [-0.6, 3.8], [0.2, 3.4], [0.9, 3.9], [1.6, 3.3], [1.0, 4.6]]); g.fillStyle = ink('#5d6a88'); ell(g, 0, 4.58, 0.9, 0.16);
        g.fillStyle = ink('#7d8db0'); for (const x of [-3, -1.2, 1.4, 3.2]) fillLeaf(g, x * 0.9, 0, 3.2 - Math.abs(x) * 0.45, Math.PI / 2 + x * 0.12, 0.08);
      });
      P.innerShade('#2a2a4a', { alpha: 0.3, blurPx: 18 }); P.rim();
    }, 60, seed);
  },
  smoke(seed = 9) { return card(shape.cloud(rng(seed), { w: 2.4, h: 1.5, puffs: 3 }), (P) => { P.gradient('#f2ece2', '#d6cfc4'); P.rim(); }, 60, seed); },
  hills(seed, col, w = 20, h = 3) {
    return card(shape.hill(rng(seed), { w, h, bumps: 2 }), (P) => {
      P.gradient(mix(col, '#fff2d0', 0.18), shade(col, -0.18));
      P.parts((g, ink) => { g.fillStyle = ink(shade(col, -0.08)); for (let i = 0; i < 4; i++) fillLimb(g, -w / 2, h * (0.18 + i * 0.13), 0, h * (0.32 + i * 0.13), w / 2, h * (0.16 + i * 0.12), 0.09, 0.09); }, { depth: 0.6 });
      P.innerShade('#2e1608', { alpha: 0.2, blurPx: 16 }); P.rim();
    }, 54, seed);
  },
  candi(seed = 5) { // stepped stone temple with a bell stupa
    const tiers = [[3.2, 0, 0.8], [2.6, 0.8, 0.8], [2.0, 1.6, 0.75], [1.4, 2.35, 0.7]];
    const draw = (g) => { for (const [hw, y, h] of tiers) g.fillRect(-hw, y, hw * 2, h); ell(g, 0, 3.45, 0.75, 0.6); poly(g, [[-0.12, 3.9], [0.12, 3.9], [0.05, 4.7], [-0.05, 4.7]]);
      for (const [hw, y, h] of tiers.slice(0, 3)) for (const s of [-1, 1]) ell(g, s * (hw - 0.25), y + h + 0.18, 0.2, 0.25); };
    return card(drawn(draw, 7, 5, 'candi'), (P) => {
      P.gradient('#d8c3a0', '#a68a66');
      P.parts((g, ink) => {
        g.fillStyle = ink('#c2a983'); for (const [hw, y, h] of tiers) g.fillRect(-hw, y + h - 0.16, hw * 2, 0.16);
        g.fillStyle = ink('#5a3e28'); g.beginPath(); g.moveTo(-0.45, 0); g.lineTo(-0.45, 1.25); g.arc(0, 1.25, 0.45, Math.PI, 0, true); g.lineTo(0.45, 0); g.closePath(); g.fill();
        g.fillStyle = ink('#e6d3b0'); ell(g, -0.25, 3.6, 0.25, 0.15, 0.4);
      });
      P.marks('brick', { color: '#6a4e34', alpha: 0.18, size: 0.05 });
      P.innerShade('#2e1608', { alpha: 0.3, blurPx: 12 }); P.rim();
    }, 60, seed);
  },
  palm(seed, lean = 0.6) {
    const top = [lean, 5.2];
    const draw = (g) => { fillLimb(g, 0, 0, lean * 0.1, 2.8, top[0], top[1], 0.5, 0.32);
      for (const [a, L] of [[0.15, 2.6], [0.65, 2.5], [1.3, 2.0], [1.85, 2.0], [2.5, 2.5], [3.0, 2.6], [-0.35, 2.2], [3.5, 2.2]]) fillLeaf(g, top[0], top[1], L, a, 0.2); };
    return card(drawn(draw, 7.5, 8, 'palm'), (P) => {
      P.gradient('#8fae5e', '#557a3a');
      P.parts((g, ink) => {
        g.fillStyle = ink('#9a7a52'); fillLimb(g, 0, 0, lean * 0.1, 2.8, top[0], top[1], 0.46, 0.28);
        g.fillStyle = ink('#7a5c3a', 'print'); for (let i = 1; i < 9; i++) { const t = i / 9, x = 2 * (1 - t) * t * lean * 0.1 + t * t * top[0], y = 2 * (1 - t) * t * 2.8 + t * t * top[1]; g.fillRect(x - 0.22, y, 0.44, 0.05); }
        g.fillStyle = ink('#a9c475'); for (const [a, L] of [[0.65, 2.5], [1.85, 2.0], [3.0, 2.6]]) fillLeaf(g, top[0], top[1], L * 0.9, a, 0.08);
        g.fillStyle = ink('#7a5a2a'); ell(g, top[0] - 0.2, top[1] - 0.15, 0.25, 0.25); ell(g, top[0] + 0.2, top[1] - 0.2, 0.25, 0.25);
      });
      P.rim();
    }, 54, seed);
  },
  bush(seed, c0 = '#8fa35e', w = 3) {
    return card(shape.mound(rng(seed), { w, h: w * 0.5, lobes: 6, depth: 0.2 }), (P) => {
      P.gradient(mix(c0, '#fff2d0', 0.15), shade(c0, -0.2));
      P.parts((g, ink) => { g.fillStyle = ink(shade(c0, -0.12)); for (let i = 0; i < 10; i++) fillLeaf(g, -w * 0.4 + (i % 5) * w * 0.2, 0.15 + Math.floor(i / 5) * w * 0.15, w * 0.17, 1.2 + (i % 3) * 0.35, 0.3);
        g.fillStyle = ink('#e98a6a'); for (let i = 0; i < 4; i++) ell(g, -w * 0.33 + i * w * 0.22, w * 0.3 + (i % 2) * w * 0.1, 0.12, 0.12); });
      P.innerShade('#2e1608', { alpha: 0.28 }); P.rim();
    }, 54, seed);
  },
  rock(seed, w = 1.8) {
    return card(shape.mound(rng(seed), { w, h: w * 0.5, lobes: 3, depth: 0.12 }), (P) => {
      P.gradient('#c8b9a0', '#8f7d66'); P.parts((g, ink) => { g.fillStyle = ink('#ddd0b6'); ell(g, -w * 0.18, w * 0.3, w * 0.25, w * 0.1, 0.2); });
      P.innerShade('#2e1608', { alpha: 0.35 }); P.rim();
    }, 54, seed);
  },
  joglo(seed = 6) { // a little Javanese house with a tall hipped roof
    const draw = (g) => { g.fillRect(-1.5, 0, 3.0, 1.4); poly(g, [[-2.1, 1.3], [2.1, 1.3], [1.2, 2.1], [0.55, 3.0], [-0.55, 3.0], [-1.2, 2.1]]); };
    return card(drawn(draw, 4.6, 3.4, 'joglo'), (P) => {
      P.gradient('#d9b98a', '#a5784a');
      P.parts((g, ink) => {
        g.fillStyle = ink('#b5533a'); poly(g, [[-2.1, 1.3], [2.1, 1.3], [1.2, 2.1], [0.55, 3.0], [-0.55, 3.0], [-1.2, 2.1]]);
        g.fillStyle = ink('#cf6e4e'); poly(g, [[-1.2, 2.1], [1.2, 2.1], [0.55, 3.0], [-0.55, 3.0]]);
        g.fillStyle = ink('#5a3a22'); g.fillRect(-0.3, 0, 0.6, 0.95); g.fillStyle = ink('#f3d58a'); g.fillRect(-1.2, 0.5, 0.5, 0.45); g.fillRect(0.7, 0.5, 0.5, 0.45);
      });
      P.marks('hatch', { color: '#5a3a22', alpha: 0.15, size: 0.05, angle: 0 }); P.innerShade('#2e1608', { alpha: 0.3 }); P.rim();
    }, 54, seed);
  },
  banyan(seed = 8) { // big round beringin, the genderuwo's tree
    const draw = (g) => { fillLimb(g, 0, 0, 0.1, 1.2, 0, 2.4, 1.3, 0.8); for (const s of [-1, 1]) fillLimb(g, s * 0.4, 1.8, s * 1.3, 1.0, s * 1.6, 0, 0.35, 0.2);
      for (let i = 0; i < 7; i++) { const a = Math.PI * (0.05 + 0.9 * i / 6); ell(g, Math.cos(a) * 2.3, 3.2 + Math.sin(a) * 1.4, 1.3, 1.0); } ell(g, 0, 3.4, 2.8, 1.6); };
    return card(drawn(draw, 9.5, 6.6, 'banyan'), (P) => {
      P.gradient('#6f9150', '#3f5e34');
      P.parts((g, ink) => {
        g.fillStyle = ink('#7a5c3a'); fillLimb(g, 0, 0, 0.1, 1.2, 0, 2.3, 1.2, 0.7); for (const s of [-1, 1]) fillLimb(g, s * 0.4, 1.8, s * 1.3, 1.0, s * 1.6, 0, 0.3, 0.16);
        g.fillStyle = ink('#5c4430', 'print'); for (const x of [-0.9, -0.4, 0.5, 1.0]) fillLimb(g, x, 2.6, x + 0.05, 1.8, x, 0.9, 0.06, 0.04);
        g.fillStyle = ink('#88a862'); for (let i = 0; i < 6; i++) ell(g, -2 + i * 0.8, 3.9 + (i % 2) * 0.5, 0.55, 0.38);
      });
      P.innerShade('#1e2a10', { alpha: 0.3 }); P.rim();
    }, 54, seed);
  },
  terraces(seed = 12, w = 8) { // stacked rice terrace strips, one card
    const draw = (g) => { for (let i = 0; i < 5; i++) { const hw = w / 2 - i * 0.55; g.fillRect(-hw, i * 0.42, hw * 2, 0.5); } };
    return card(drawn(draw, w + 0.5, 2.6, 'terraces'), (P) => {
      P.gradient('#c6d47e', '#7fa24e');
      P.parts((g, ink) => { for (let i = 0; i < 5; i++) { const hw = w / 2 - i * 0.55; g.fillStyle = ink(i % 2 ? '#a9c06a' : '#94b25a'); g.fillRect(-hw, i * 0.42 + 0.06, hw * 2, 0.34); } }, { depth: 0.5 });
      P.marks('tick', { color: '#5a7a34', alpha: 0.28, size: 0.04 }); P.rim();
    }, 54, seed);
  },
};

// ---------- battle backdrop: 1080 x 720, layers back to front, hero stands left (x~260), enemy right (x~820), feet y~610
export function battleBackdrop({ Wp = 1080, Hp = 720 } = {}) {
  const r = rng(7), layers = {};
  const L = (name, fn) => { const c = canvas(Wp, Hp), g = c.getContext('2d'); fn(g); layers[name] = c; };
  L('1_langit', (g) => {
    const gr = g.createLinearGradient(0, 0, 0, Hp); gr.addColorStop(0, '#9fc9dc'); gr.addColorStop(0.55, '#d9e6d8'); gr.addColorStop(1, '#f3e2bd');
    g.fillStyle = gr; g.fillRect(0, 0, Wp, Hp);
    g.globalCompositeOperation = 'multiply'; g.fillStyle = g.createPattern(sheet(), 'repeat'); g.fillRect(0, 0, Wp, Hp); g.globalCompositeOperation = 'source-over';
    put(g, props.sun(), 830, 190, { k: 1.0, shadow: 0.2 });
    put(g, props.cloud(11, 5, 1.8), 210, 150, { k: 0.85, shadow: 0.2 }); put(g, props.cloud(12, 4, 1.5), 640, 110, { k: 0.7, shadow: 0.2 });
    put(g, props.cloud(13, 3.4, 1.3), 990, 290, { k: 0.7, shadow: 0.2 });
  });
  L('2_gunung', (g) => {
    put(g, props.smoke(9), 590, 165, { k: 0.75, shadow: 0.15 }); put(g, props.smoke(10), 545, 205, { k: 0.55, shadow: 0.15 });
    put(g, props.volcano(), 560, 470, { k: 1.25, shadow: 0.2 });
    put(g, props.hills(21, '#a7b98a', 22, 2.2), 180, 470, { k: 1.0, shadow: 0.2 }); put(g, props.hills(22, '#9fb382', 22, 2.0), 980, 480, { k: 1.0, shadow: 0.2 });
  });
  L('3_bukit', (g) => {
    put(g, props.hills(31, '#9cb866', 24, 2.6), 300, 540, { k: 1.1 }); put(g, props.hills(32, '#8fae5c', 24, 2.4), 900, 545, { k: 1.1 });
    put(g, props.terraces(12, 7), 160, 525, { k: 0.75, shadow: 0.25 });
    put(g, props.candi(), 545, 520, { k: 0.95 });
    put(g, props.palm(41, -0.4), 420, 520, { k: 0.55 }); put(g, props.palm(42, 0.5), 690, 522, { k: 0.5 });
  });
  L('4_tanah', (g) => {
    const top = 515;
    // the ground: one torn paper strip with a sandy road between the two fighters
    const gg = canvas(Wp, Hp), q = gg.getContext('2d');
    q.fillStyle = '#c8c98a'; q.beginPath(); q.moveTo(0, top + 12); for (let x = 0; x <= Wp; x += 18) q.lineTo(x, top + 6 * Math.sin(x * 0.02) + (r() - 0.5) * 4); q.lineTo(Wp, Hp); q.lineTo(0, Hp); q.closePath(); q.fill();
    q.fillStyle = '#e3cd98'; q.beginPath(); q.moveTo(500, top + 4); q.lineTo(590, top + 4); q.bezierCurveTo(640, 600, 980, 650, 1080, 680); q.lineTo(1080, Hp); q.lineTo(0, Hp); q.lineTo(0, 690); q.bezierCurveTo(120, 650, 460, 600, 500, top + 4); q.closePath(); q.fill();
    q.fillStyle = '#d6bb84'; for (let i = 0; i < 40; i++) { const x = r() * Wp, y = 600 + r() * 110; ell(q, x, y, 4 + r() * 6, 2.5 + r() * 3); }
    q.fillStyle = '#a9b06e'; for (let i = 0; i < 70; i++) { const x = r() * Wp, y = top + 15 + r() * 70; if (x > 380 && x < 720) continue; for (let k = 0; k < 3; k++) fillLeaf(q, x + k * 5, y, 14, -Math.PI / 2 + (k - 1) * 0.4, 0.22); }
    q.globalCompositeOperation = 'multiply'; q.fillStyle = q.createPattern(sheet(), 'repeat'); q.fillRect(0, 0, Wp, Hp);
    q.globalCompositeOperation = 'destination-in'; q.fillStyle = '#000'; q.beginPath(); q.moveTo(0, top + 12); for (let x = 0; x <= Wp; x += 18) q.lineTo(x, top + 6 * Math.sin(x * 0.02)); q.lineTo(Wp, Hp); q.lineTo(0, Hp); q.closePath(); q.fill();
    g.save(); g.filter = 'blur(6px)'; g.globalAlpha = 0.35; g.drawImage(gg, 4, -8); g.restore(); // the strip's shadow on the hills
    g.drawImage(gg, 0, 0);
    g.fillStyle = 'rgba(255,243,216,0.8)'; g.fillRect(0, top + 9, Wp, 0); // (edge highlight drawn by the hills' shadows)
  });
  L('5_depan', (g) => {
    put(g, props.palm(51, 0.8), 30, 720, { k: 1.05 }); put(g, props.palm(52, -0.7), 1060, 725, { k: 1.0 });
    put(g, props.bush(53, '#8fa35e', 3), 150, 600, { k: 0.75 }); put(g, props.bush(54, '#9aa860', 2.6), 960, 600, { k: 0.75 });
    put(g, props.rock(55, 1.6), 440, 640, { k: 0.7 }); put(g, props.rock(56, 1.2), 690, 660, { k: 0.6 });
  });
  const full = canvas(Wp, Hp), fg = full.getContext('2d');
  for (const k of Object.keys(layers).sort()) fg.drawImage(layers[k], 0, 0);
  return { layers, full };
}

// ---------- Chapter 1 map mockup: 1080 x 1920 portrait, a paper island with a winding path of 10 stages + boss
export function chapterMap({ Wp = 1080, Hp = 1920, chars = {} } = {}) {
  const r = rng(31), c = canvas(Wp, Hp), g = c.getContext('2d');
  // sea: layered wave strips
  const sea = g.createLinearGradient(0, 0, 0, Hp); sea.addColorStop(0, '#8ec3cf'); sea.addColorStop(1, '#6aa7b8');
  g.fillStyle = sea; g.fillRect(0, 0, Wp, Hp);
  g.strokeStyle = 'rgba(240,250,245,0.45)'; g.lineWidth = 4; g.lineCap = 'round';
  for (let i = 0; i < 70; i++) { const x = r() * Wp, y = r() * Hp; g.beginPath(); g.arc(x, y, 14, Math.PI * 1.15, Math.PI * 1.85); g.stroke(); }
  // island: one big torn card with a sandy rim, viewed from above
  const isl = canvas(Wp, Hp), q = isl.getContext('2d');
  const blob = (inset, col, jit) => { q.fillStyle = col; q.beginPath();
    for (let i = 0; i <= 120; i++) { const t = i / 120 * Math.PI * 2, rx = Wp * 0.46 - inset, ry = Hp * 0.44 - inset;
      const w = 1 + 0.06 * Math.sin(t * 3 + 1) + 0.04 * Math.sin(t * 7) + (r() - 0.5) * jit; q.lineTo(Wp / 2 + Math.cos(t) * rx * w, Hp * 0.5 + Math.sin(t) * ry * w); } q.closePath(); q.fill(); };
  blob(-14, '#f1e2b8', 0.01); blob(10, '#b9c785', 0.006);
  for (let i = 0; i < 22; i++) { const x = 150 + r() * 780, y = 250 + r() * 1400, rr = 90 + r() * 160; const gr = q.createRadialGradient(x, y, 0, x, y, rr);
    const col = r() < 0.5 ? '#a8bd74' : '#c9cf92'; gr.addColorStop(0, rgba(col, 0.6)); gr.addColorStop(1, rgba(col, 0)); q.fillStyle = gr; q.fillRect(x - rr, y - rr, rr * 2, rr * 2); }
  q.globalCompositeOperation = 'source-atop'; q.globalAlpha = 1; q.fillStyle = q.createPattern(sheet(), 'repeat'); q.globalCompositeOperation = 'multiply'; q.fillRect(0, 0, Wp, Hp);
  q.globalCompositeOperation = 'destination-in'; blob(-14, '#000', 0);
  g.save(); g.filter = 'blur(10px)'; g.globalAlpha = 0.45; g.drawImage(isl, 10, 16); g.restore(); g.drawImage(isl, 0, 0);
  // stages from the bottom (start) to the top (boss)
  const nodes = [[300, 1640], [520, 1560], [760, 1480], [700, 1300], [460, 1220], [260, 1080], [420, 930], [690, 860], [800, 690], [560, 560], [430, 360]];
  // path: dashed sandy road
  g.save(); g.strokeStyle = '#e8d19a'; g.lineWidth = 30; g.lineJoin = g.lineCap = 'round';
  const road = () => { g.beginPath(); g.moveTo(...nodes[0]); for (let i = 1; i < nodes.length; i++) { const [x0, y0] = nodes[i - 1], [x1, y1] = nodes[i]; g.quadraticCurveTo(x0 + (x1 - x0) * 0.2 + 60 * (i % 2 ? 1 : -1), (y0 + y1) / 2, x1, y1); } };
  g.shadowColor = 'rgba(90,58,30,0.35)'; g.shadowOffsetY = 6; g.shadowBlur = 8; road(); g.stroke(); g.restore();
  g.save(); g.strokeStyle = '#b48a52'; g.setLineDash([4, 22]); g.lineWidth = 7; g.lineCap = 'round'; road(); g.stroke(); g.restore();
  // dressing (back to front by y)
  const dress = [
    [props.volcano(), 860, 520, 0.6], [props.smoke(9), 870, 340, 0.45], [props.banyan(), 230, 560, 0.75], [props.candi(), 760, 1080, 0.8],
    [props.terraces(12, 6), 270, 1400, 0.8], [props.joglo(), 880, 1690, 0.75], [props.joglo(61), 150, 1850, 0.5],
    [props.palm(62, 0.5), 960, 1250, 0.6], [props.palm(63, -0.4), 110, 1260, 0.6], [props.palm(64, 0.3), 980, 900, 0.5],
    [props.bush(65, '#7f9a52', 3), 610, 1010, 0.6], [props.bush(66, '#8fa35e', 2.6), 170, 760, 0.6], [props.rock(67, 1.6), 600, 1700, 0.6],
    [props.bush(68, '#6f8a4a', 3.2), 330, 480, 0.6], [props.banyan(69), 100, 420, 0.5],
  ].sort((a, b) => a[2] - b[2]);
  for (const [cd, x, y, k] of dress) put(g, cd, x, y, { k, shadow: 0.35 });
  // stage discs
  nodes.forEach(([x, y], i) => {
    const boss = i === nodes.length - 1, done = i < 3, here = i === 3, R = boss ? 62 : 44;
    g.save(); g.fillStyle = 'rgba(90,58,30,0.4)'; g.filter = 'blur(5px)'; ell(g, x + 5, y + 9, R, R * 0.92); g.restore();
    g.fillStyle = '#7a4e2a'; ell(g, x, y + 6, R, R * 0.92);
    g.fillStyle = boss ? '#c4473a' : done ? '#e2ae45' : here ? '#f7efe0' : '#d9cdb5'; ell(g, x, y, R, R * 0.92);
    g.fillStyle = 'rgba(255,248,232,0.6)'; ell(g, x - R * 0.25, y - R * 0.3, R * 0.45, R * 0.22, -0.4);
    g.fillStyle = boss ? '#fff3dc' : '#5a3418'; g.font = `800 ${boss ? 40 : 36}px "Baloo 2", system-ui, sans-serif`; g.textAlign = 'center'; g.textBaseline = 'middle';
    g.fillText(boss ? 'BOS' : String(i + 1), x, y + 3);
    if (done) { g.fillStyle = '#f7d77a'; for (let s = -1; s <= 1; s++) { star(g, x + s * 26, y - R - 12 + Math.abs(s) * 6, 11); } }
  });
  // enemy cards standing near their stages (passed in already rendered)
  const stand = (img, x, y, k) => { if (!img) return; const w = img.width * k, h = img.height * k;
    g.save(); g.globalAlpha = 0.35; g.filter = 'blur(6px)'; g.drawImage(silhouette(img), x - w / 2 + 8, y - h + 10, w, h); g.restore(); g.drawImage(img, x - w / 2, y - h, w, h); };
  stand(chars.tuyul, 560, 1480, 0.17); stand(chars.genderuwo, 360, 1080, 0.15); stand(chars.buto, 640, 420, 0.2);
  // banner
  const bw = 700, bx = (Wp - bw) / 2, by = 60;
  g.save(); g.fillStyle = 'rgba(90,58,30,0.4)'; g.filter = 'blur(6px)'; g.fillRect(bx + 6, by + 10, bw, 120); g.restore();
  g.fillStyle = '#b5533a'; poly(g, [[bx - 40, by + 30], [bx, by + 30], [bx, by + 130], [bx - 40, by + 130], [bx - 15, by + 80]]); poly(g, [[bx + bw + 40, by + 30], [bx + bw, by + 30], [bx + bw, by + 130], [bx + bw + 40, by + 130], [bx + bw + 15, by + 80]]);
  g.fillStyle = '#f4e6c6'; g.fillRect(bx, by, bw, 120); g.fillStyle = '#e8d4a8'; g.fillRect(bx, by + 100, bw, 20);
  g.fillStyle = '#5a3418'; g.font = '800 64px "Baloo 2", system-ui, sans-serif'; g.textAlign = 'center'; g.textBaseline = 'middle'; g.fillText('BAB 1 · JAWA', Wp / 2, by + 56);
  g.globalCompositeOperation = 'multiply'; g.fillStyle = g.createPattern(sheet(), 'repeat'); g.fillRect(0, 0, Wp, Hp); g.globalCompositeOperation = 'source-over';
  return c;
}
function star(g, x, y, R) { g.beginPath(); for (let i = 0; i < 10; i++) { const a = -Math.PI / 2 + i * Math.PI / 5, rr = i % 2 ? R * 0.45 : R; g.lineTo(x + Math.cos(a) * rr, y + Math.sin(a) * rr); } g.closePath(); g.fill(); }
function silhouette(img) { const s = canvas(img.width, img.height), q = s.getContext('2d'); q.drawImage(img, 0, 0); q.globalCompositeOperation = 'source-in'; q.fillStyle = SH; q.fillRect(0, 0, s.width, s.height); return s; }
