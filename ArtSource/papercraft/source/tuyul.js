// Original paper-cut tuyul, built as separate cards (rig parts) in one character space: x right, y up, feet on y = 0.
import { printCard, fromDrawing, paperSheet, fillLimb, fillLeaf, shade, mix, rgba, rng, shape } from './lib/paperkit-2d.js';

const ell = (g, x, y, rx, ry, rot = 0) => { g.beginPath(); g.ellipse(x, y, rx, ry, rot, 0, Math.PI * 2); g.fill(); };
const poly = (g, pts) => { g.beginPath(); pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.closePath(); g.fill(); };
const W = 12, H = 11; // trace box for every part (character space)

// ---------- geometry (shared by cut and print) ----------
const HEAD = { x: 0, y: 6.45, rx: 2.75, ry: 2.4 };
function headShape(g) {
  ell(g, HEAD.x, HEAD.y + 0.1, HEAD.rx, HEAD.ry * 0.95);
  ell(g, HEAD.x, HEAD.y - 0.55, HEAD.rx * 0.86, HEAD.ry * 0.78); // round toddler jaw
  fillLeaf(g, 0.15, HEAD.y + 2.15, 0.95, 1.25, 0.32);           // one sprout tuft
  fillLeaf(g, 0.1, HEAD.y + 2.15, 0.7, 2.1, 0.3);
}
const earShape = (s) => (g) => {
  poly(g, [[s * 2.0, 7.35], [s * 3.1, 7.75], [s * 4.75, 8.25], [s * 4.25, 7.2], [s * 3.4, 6.0], [s * 2.1, 5.7]]);
  ell(g, s * 3.05, 6.85, 1.05, 0.95, 0);
};
const earInner = (s) => (g) => {
  poly(g, [[s * 2.4, 7.2], [s * 3.2, 7.45], [s * 4.25, 7.85], [s * 3.9, 7.1], [s * 3.25, 6.3], [s * 2.4, 6.15]]);
};
function bodyShape(g) {
  g.beginPath();
  g.moveTo(-1.05, 4.5); g.lineTo(1.05, 4.5);
  g.bezierCurveTo(1.7, 4.2, 2.1, 3.2, 2.0, 2.4);
  g.bezierCurveTo(1.95, 1.6, 1.3, 1.25, 0, 1.25);
  g.bezierCurveTo(-1.3, 1.25, -1.95, 1.6, -2.0, 2.4);
  g.bezierCurveTo(-2.1, 3.2, -1.7, 4.2, -1.05, 4.5);
  g.closePath(); g.fill();
}
const SHOULDER = (s) => [s * 1.45, 3.95];
const HAND = (s) => [s * 2.55, 2.35];
const armShape = (s) => (g) => {
  const [x0, y0] = SHOULDER(s), [x1, y1] = HAND(s);
  fillLimb(g, x0, y0, s * 2.25, 3.55, x1, y1 + 0.25, 0.82, 0.66);
  ell(g, x0 + s * 0.12, y0 - 0.08, 0.38, 0.38);
  ell(g, x1, y1, 0.52, 0.5);                    // mitten hand
  ell(g, x1 - s * 0.38, y1 + 0.22, 0.2, 0.25, s * 0.5); // thumb
};
const HIP = (s) => [s * 0.8, 1.9];
const legShape = (s) => (g) => {
  const [x0, y0] = HIP(s);
  fillLimb(g, x0, y0, s * 0.86, 1.1, s * 0.92, 0.45, 0.98, 0.84);
  ell(g, s * 1.02, 0.3, 0.64, 0.3);             // foot
};

// ---------- painting ----------
// each paint: P.parts draws every fill as its own cut-paper layer (lip + short warm shadow), ink(c,'print') = flat
function skinBase(P, pal) {
  P.gradient(mix(pal.skin, '#fff3dc', 0.18), shade(pal.skin, -0.12));
}
function paintHead(pal) {
  return (P) => {
    skinBase(P, pal);
    P.parts((g, ink) => {
      g.fillStyle = ink(mix(pal.skin, '#fff6e2', 0.4)); ell(g, -0.95, 7.95, 1.0, 0.42, 0.35); // bald shine
      g.fillStyle = ink(shade(pal.skin, -0.14)); fillLeaf(g, 0.15, HEAD.y + 2.15, 0.85, 1.25, 0.26); // tuft
      g.fillStyle = ink(pal.blush); ell(g, -1.75, 5.7, 0.55, 0.34); ell(g, 1.75, 5.7, 0.55, 0.34);
      g.fillStyle = ink('#fbf3df'); ell(g, -0.98, 6.55, 0.66, 0.76); ell(g, 0.98, 6.55, 0.66, 0.76); // eyes
      g.fillStyle = ink('#2c1d33'); ell(g, -1.1, 6.42, 0.42, 0.52); ell(g, 0.86, 6.42, 0.42, 0.52); // pupils, a sly side glance
      // heavy sly lids: the mischief (left lid lower than the right)
      g.fillStyle = ink(shade(pal.skin, -0.04));
      const lid = (cx, top, bot) => { g.save(); g.beginPath(); g.ellipse(cx, 6.55, 0.7, 0.8, 0, 0, Math.PI * 2); g.clip();
        g.beginPath(); g.moveTo(cx - 0.8, 7.5); g.lineTo(cx + 0.8, 7.5); g.lineTo(cx + 0.8, bot); g.lineTo(cx - 0.8, top); g.closePath(); g.fill(); g.restore(); };
      lid(-0.98, 6.72, 6.92); lid(0.98, 6.98, 6.86);
      g.fillStyle = ink(pal.ink);                       // brows: one cocked up
      fillLimb(g, -1.65, 7.55, -1.0, 7.78, -0.35, 7.55, 0.24, 0.2);
      fillLimb(g, 0.35, 7.62, 1.0, 8.05, 1.65, 7.95, 0.2, 0.24);
      g.fillStyle = ink(shade(pal.skin, -0.2)); ell(g, 0.05, 5.95, 0.26, 0.17); // nose
      g.fillStyle = ink('#5b2131');                     // lopsided grin
      g.beginPath(); g.moveTo(-0.95, 5.42); g.quadraticCurveTo(0.2, 5.25, 1.05, 5.62);
      g.quadraticCurveTo(0.55, 4.72, -0.15, 4.88); g.quadraticCurveTo(-0.7, 5.0, -0.95, 5.42); g.closePath(); g.fill();
      g.fillStyle = ink('#e98b86'); ell(g, 0.15, 5.0, 0.36, 0.16);    // tongue
      g.fillStyle = ink('#fbf3df'); poly(g, [[0.12, 5.36], [0.52, 5.42], [0.47, 5.12], [0.17, 5.1]]); // one tooth
      g.fillStyle = ink('#fff8ea', 'print'); ell(g, -1.25, 6.62, 0.13, 0.13); ell(g, 0.71, 6.62, 0.13, 0.13);
    });
    P.innerShade('#3a2010', { alpha: 0.32, blurPx: 14 });
    P.rim();
  };
}
function paintEar(pal, s) {
  return (P) => {
    skinBase(P, pal);
    P.parts((g, ink) => { g.fillStyle = ink(pal.earIn); earInner(s)(g); });
    P.innerShade('#3a2010', { alpha: 0.3, blurPx: 10 });
    P.rim();
  };
}
function kawung(g, x, y, r) { // four-petal batik motif
  for (let k = 0; k < 4; k++) { const a = k * Math.PI / 2 + Math.PI / 4; ell(g, x + Math.cos(a) * r * 0.62, y + Math.sin(a) * r * 0.62, r * 0.55, r * 0.33, a); }
}
function paintBody(pal) {
  return (P) => {
    skinBase(P, pal);
    P.parts((g, ink) => {
      g.fillStyle = ink(mix(pal.skin, '#fff3dc', 0.3)); ell(g, 0, 3.05, 1.15, 0.95); // belly
      g.fillStyle = ink(pal.shorts);
      g.beginPath(); g.moveTo(-2.3, 2.62); g.quadraticCurveTo(0, 2.35, 2.3, 2.62); g.lineTo(2.3, 0.9); g.lineTo(-2.3, 0.9); g.closePath(); g.fill();
      g.fillStyle = ink(pal.motif);
      for (const [x, y] of [[-1.25, 1.65], [0, 1.55], [1.25, 1.65], [-0.62, 2.1], [0.62, 2.1]]) kawung(g, x, y, 0.36);
      g.fillStyle = ink(pal.band);
      g.beginPath(); g.moveTo(-2.3, 2.72); g.quadraticCurveTo(0, 2.45, 2.3, 2.72); g.lineTo(2.3, 2.42); g.quadraticCurveTo(0, 2.15, -2.3, 2.42); g.closePath(); g.fill();
      g.fillStyle = ink(shade(pal.skin, -0.3), 'print'); ell(g, 0.05, 3.0, 0.1, 0.13); // belly button
    });
    P.innerShade('#3a2010', { alpha: 0.32, blurPx: 12 });
    P.rim();
  };
}
function paintArm(pal, s) {
  return (P) => {
    skinBase(P, pal);
    const [x1, y1] = HAND(s);
    P.parts((g, ink) => {
      g.fillStyle = ink(pal.band); fillLimb(g, x1 - s * 0.2, y1 + 0.72, x1 - s * 0.05, y1 + 0.62, x1 + s * 0.25, y1 + 0.66, 0.26, 0.26); // bracelet
      g.fillStyle = ink(shade(pal.skin, -0.08)); ell(g, x1 + s * 0.05, y1 - 0.08, 0.36, 0.3); // palm fold
    });
    P.innerShade('#3a2010', { alpha: 0.3, blurPx: 10 });
    P.rim();
  };
}
function paintLeg(pal, s) {
  return (P) => {
    skinBase(P, pal);
    P.parts((g, ink) => {
      g.fillStyle = ink(shade(pal.skin, -0.1)); ell(g, s * 1.1, 0.3, 0.52, 0.22); // foot top
      g.fillStyle = ink(pal.band); fillLimb(g, s * 0.45, 0.72, s * 0.92, 0.66, s * 1.38, 0.72, 0.2, 0.2); // anklet
    });
    P.innerShade('#3a2010', { alpha: 0.32, blurPx: 10 });
    P.rim();
  };
}
// props
const COIN = { x: 0, y: 0, r: 0.62 };
function coinShape(g) { ell(g, 0, 0.7, 0.66, 0.66); }
function paintCoin(P) {
  P.gradient('#f2c55a', '#c98c22');
  P.parts((g, ink) => {
    g.fillStyle = ink('#e0a83a'); ell(g, 0, 0.7, 0.5, 0.5);
    g.fillStyle = ink('#f7d77a'); ell(g, -0.12, 0.84, 0.22, 0.14, 0.6);
    g.fillStyle = ink('#5a3418'); poly(g, [[-0.16, 0.54], [0.16, 0.54], [0.16, 0.86], [-0.16, 0.86]]); // kepeng hole
  });
  P.rim();
}
function sackShape(g) {
  g.beginPath(); g.moveTo(-0.45, 2.6); g.quadraticCurveTo(-1.5, 1.6, -1.2, 0.4); g.quadraticCurveTo(0, -0.05, 1.2, 0.4);
  g.quadraticCurveTo(1.5, 1.6, 0.45, 2.6); g.closePath(); g.fill();
  ell(g, 0, 2.75, 0.62, 0.32); ell(g, -0.35, 3.05, 0.35, 0.25, 0.4); ell(g, 0.35, 3.05, 0.35, 0.25, -0.4);
}
function paintSack(P) {
  P.gradient('#c9a06a', '#8e6436');
  P.parts((g, ink) => {
    g.fillStyle = ink('#b28552'); poly(g, [[0.15, 1.5], [0.95, 1.4], [0.9, 0.7], [0.2, 0.75]]); // patch
    g.fillStyle = ink('#c4553a'); fillLimb(g, -0.6, 2.42, 0, 2.3, 0.6, 2.42, 0.24, 0.24); // red tie
    g.fillStyle = ink('#f2c55a'); ell(g, -0.25, 3.05, 0.3, 0.3); ell(g, 0.3, 3.1, 0.28, 0.28); // coins peeking
    g.fillStyle = ink('#5a3418', 'print'); g.fillRect(0.25, 1.0, 0.5, 0.06);
  });
  P.marks('hatch', { color: '#5a3418', alpha: 0.18, size: 0.08, width: 1.4, angle: 0.4 });
  P.innerShade('#3a2010', { alpha: 0.32, blurPx: 10 });
  P.rim();
}
function leafShape(g) { fillLeaf(g, -1.1, 0.6, 2.6, 0.35, 0.36); }
function paintLeaf(P) {
  P.gradient('#9bb26a', '#5f7d3e');
  P.parts((g, ink) => {
    g.fillStyle = ink('#b9c98a'); fillLimb(g, -1.1, 0.6, 0.1, 1.02, 1.3, 1.5, 0.12, 0.06);
    g.fillStyle = ink('#7c9650');
    for (let i = 0; i < 5; i++) { const t = 0.18 + i * 0.16; fillLeaf(g, -1.1 + 2.4 * t, 0.6 + 0.95 * t, 0.55, 2.0, 0.22); }
  });
  P.rim();
}

export const PALETTES = {
  A: { name: 'Sage', skin: '#b8c79f', blush: '#e79a86', earIn: '#e3a68f', ink: '#4a2c3a', shorts: '#c4553a', motif: '#f1dcb4', band: '#e9b949' },
  B: { name: 'Krem', skin: '#f0cfa8', blush: '#ef8f7d', earIn: '#e8a08d', ink: '#4a2c2a', shorts: '#3e4f8c', motif: '#e9d3a6', band: '#d8a03a' },
  C: { name: 'Lavender', skin: '#c7b6dd', blush: '#ea93a6', earIn: '#e7a3b6', ink: '#3b2546', shorts: '#d6992c', motif: '#7a3a2e', band: '#5f8f6a' },
};

// The rig: parts in draw order, each with its pivot (character space) and optional parent.
export function buildTuyul(pal, { ppu = 80, seed = 3 } = {}) {
  const sheet = paperSheet({ size: 512, color: '#f4ecdc', seed: 11, mottle: 0.035, grain: 0.025, tooth: 0.035 });
  const cut = (fn, name) => fromDrawing(fn, { w: W * 2, h: H, res: 60, simplify: 0.7, name });
  const card = (fn, paint, name, s = seed) => ({ name, ...printCard(cut(fn, name), { pxPerUnit: ppu, sheet, seed: s, paint, tooth: 0.2 }) });
  const parts = {
    leg_L: { ...card(legShape(-1), paintLeg(pal, -1), 'leg_L'), pivot: HIP(-1) },
    leg_R: { ...card(legShape(1), paintLeg(pal, 1), 'leg_R', 5), pivot: HIP(1) },
    body: { ...card(bodyShape, paintBody(pal), 'body'), pivot: [0, 1.6] },
    ear_L: { ...card(earShape(-1), paintEar(pal, -1), 'ear_L'), pivot: [-2.3, 6.6], parent: 'head' },
    ear_R: { ...card(earShape(1), paintEar(pal, 1), 'ear_R', 7), pivot: [2.3, 6.6], parent: 'head' },
    head: { ...card(headShape, paintHead(pal), 'head'), pivot: [0, 4.3] },
    arm_L: { ...card(armShape(-1), paintArm(pal, -1), 'arm_L'), pivot: SHOULDER(-1) },
    arm_R: { ...card(armShape(1), paintArm(pal, 1), 'arm_R', 9), pivot: SHOULDER(1) },
  };
  const props = {
    coin: { ...card(coinShape, paintCoin, 'coin'), pivot: [0, 0.7] },
    sack: { ...card(sackShape, paintSack, 'sack'), pivot: [0, 2.9] },
    leaf: { ...card(leafShape, paintLeaf, 'leaf'), pivot: [-1.1, 0.6] },
  };
  return { parts, props, ppu };
}

// Pose: { partName: degrees }, extras: [{ prop, parent, at:[x,y], rot }]. Composite with stacked-paper shadows.
export function compose(rig, pose = {}, extras = [], { pad = 1.2, interShadow = true } = {}) {
  const S = rig.ppu, [X0, X1, Y0, Y1] = rig.bounds || [-6.2, 6.2, -0.4, 9.9];
  const Wp = Math.ceil((X1 - X0) * S), Hp = Math.ceil((Y1 - Y0) * S);
  const c = document.createElement('canvas'); c.width = Wp; c.height = Hp;
  const g = c.getContext('2d');
  const toPx = (x, y) => [(x - X0) * S, (Y1 - y) * S];
  const order = rig.order || ['leg_L', 'leg_R', 'body', 'arm_L', 'arm_R', 'ear_L', 'ear_R', 'head'];
  const xf = (name) => { // matrix for a part in pixels: parent rotation then own
    const p = rig.parts[name] ?? null; const m = new DOMMatrix();
    const chain = []; let n = name; while (n) { chain.unshift(n); n = rig.parts[n]?.parent; }
    for (const k of chain) { const pv = toPx(...rig.parts[k].pivot); m.translateSelf(pv[0], pv[1]).rotateSelf(-(pose[k] || 0)).translateSelf(-pv[0], -pv[1]); }
    return m;
  };
  const draws = [];
  for (const name of order) draws.push({ img: rig.parts[name], m: xf(name), name });
  // props are inserted after their parent part (so a raised arm holds them in front)
  for (const e of extras) {
    const pr = rig.props[e.prop], base = e.parent ? xf(e.parent) : new DOMMatrix();
    const at = toPx(...e.at), pv = toPx(...pr.pivot);
    const m = base.translate(at[0], at[1]).rotate(-(e.rot || 0)).translate(-pv[0], -pv[1]);
    const idx = e.behind ? draws.findIndex((d) => d.name === e.parent) : draws.findIndex((d) => d.name === e.parent) + 1;
    draws.splice(e.top ? draws.length : idx, 0, { img: pr, m, name: e.prop });
  }
  const tmp = document.createElement('canvas'); tmp.width = Wp; tmp.height = Hp; const tg = tmp.getContext('2d');
  for (const d of draws) {
    const [bx, by] = toPx(d.img.box.x0, d.img.box.y1);
    if (interShadow) { // this card's soft warm shadow falls only on the cards already laid under it
      tg.clearRect(0, 0, Wp, Hp); tg.save(); tg.setTransform(d.m); tg.filter = 'blur(5px)'; tg.globalAlpha = 0.55;
      tg.drawImage(d.img.canvas, bx + 7, by + 9); tg.restore();
      tg.save(); tg.globalCompositeOperation = 'source-in'; tg.fillStyle = '#4a2a12'; tg.fillRect(0, 0, Wp, Hp); tg.restore();
      g.save(); g.globalCompositeOperation = 'source-atop'; g.globalAlpha = 0.5; g.drawImage(tmp, 0, 0); g.restore();
    }
    g.save(); g.setTransform(d.m); g.drawImage(d.img.canvas, bx, by); g.restore();
  }
  return { canvas: c, toPx, S, X0, Y1 };
}
