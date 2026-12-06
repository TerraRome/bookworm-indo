// Original paper-cut genderuwo: a big shaggy, sleepy-sweet forest giant with a little underbite, a checked sarong and
// an old brass padlock (his move: locking tiles). Same method as tuyul.js: one character space, x right, y up, feet on y = 0.
import { printCard, fromDrawing, paperSheet, fillLimb, fillLeaf, shade, mix } from './lib/paperkit-2d.js';

const ell = (g, x, y, rx, ry, rot = 0) => { g.beginPath(); g.ellipse(x, y, rx, ry, rot, 0, Math.PI * 2); g.fill(); };
const poly = (g, pts) => { g.beginPath(); pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.closePath(); g.fill(); };
// shaggy edge: overlapping round tufts (scallops) along an ellipse arc, rooted inside it so the cut stays one piece
function fur(g, cx, cy, rx, ry, { n = 16, len = 0.7, a0 = 0, a1 = Math.PI * 2 } = {}) {
  for (let i = 0; i < n; i++) {
    const a = a0 + (a1 - a0) * ((i + 0.5) / n), r = len * (0.8 + 0.2 * ((i * 7) % 3) / 2);
    ell(g, cx + Math.cos(a) * (rx - r * 0.35), cy + Math.sin(a) * (ry - r * 0.35), r, r * 0.9, a);
  }
}
const W = 16, H = 13;

// ---------- geometry ----------
const HEAD = { x: 0, y: 8.75, rx: 2.35, ry: 2.05 };
function headShape(g) {
  ell(g, HEAD.x, HEAD.y, HEAD.rx, HEAD.ry);
  fur(g, HEAD.x, HEAD.y + 0.2, HEAD.rx + 0.3, HEAD.ry + 0.3, { n: 8, len: 0.75, a0: -0.1, a1: Math.PI + 0.1 }); // shaggy mop
  fur(g, HEAD.x, HEAD.y, HEAD.rx, HEAD.ry, { n: 7, len: 0.5, a0: Math.PI + 0.25, a1: Math.PI * 2 - 0.25 }); // beard fringe
}
function bodyShape(g) {
  ell(g, 0, 4.7, 3.15, 3.3);
  ell(g, 0, 6.9, 2.6, 1.6);
  fur(g, 0, 4.7, 3.15, 3.3, { n: 14, len: 0.55, a0: -0.2, a1: Math.PI + 0.2 });
}
const SHOULDER = (s) => [s * 2.55, 6.85];
const HAND = (s) => [s * 3.85, 1.75];
const armShape = (s) => (g) => {
  const [x0, y0] = SHOULDER(s), [x1, y1] = HAND(s);
  fillLimb(g, x0, y0, s * 4.3, 4.6, x1, y1 + 0.4, 1.55, 1.05);
  ell(g, x0, y0 - 0.1, 0.85, 0.85);
  for (let i = 0; i < 5; i++) { const t = 0.15 + i * 0.15, mt = 1 - t; const x = mt * mt * x0 + 2 * mt * t * s * 4.3 + t * t * x1, y = mt * mt * y0 + 2 * mt * t * 4.6 + t * t * (y1 + 0.4); ell(g, x + s * 0.55, y, 0.42, 0.5); }
  ell(g, x1, y1, 0.95, 0.78);                              // big soft fist
  ell(g, x1 - s * 0.62, y1 + 0.25, 0.32, 0.38, s * 0.4);   // thumb
};
const HIP = (s) => [s * 1.35, 2.2];
const legShape = (s) => (g) => {
  const [x0, y0] = HIP(s);
  fillLimb(g, x0, y0, s * 1.45, 1.2, s * 1.5, 0.55, 1.55, 1.35);
  ell(g, s * 1.62, 0.42, 1.0, 0.42);                       // wide flat foot
};

// ---------- painting ----------
const furBase = (P, pal) => P.gradient(mix(pal.fur, '#fff1d8', 0.12), shade(pal.fur, -0.16));
function paintHead(pal) {
  return (P) => {
    furBase(P, pal);
    P.parts((g, ink) => {
      g.fillStyle = ink(pal.furLight); fur(g, HEAD.x, HEAD.y + 0.45, HEAD.rx * 0.95, HEAD.ry * 0.95, { n: 6, len: 0.55, a0: 0.5, a1: Math.PI - 0.5 });
      g.fillStyle = ink(pal.face); ell(g, 0, 8.25, 1.75, 1.35); ell(g, 0, 7.6, 1.45, 0.85);   // face mask
      g.fillStyle = ink(pal.blush); ell(g, -1.25, 7.75, 0.42, 0.26); ell(g, 1.25, 7.75, 0.42, 0.26);
      g.fillStyle = ink(pal.eyeWhite); ell(g, -0.75, 8.6, 0.6, 0.62); ell(g, 0.75, 8.6, 0.6, 0.62);
      g.fillStyle = ink(pal.eye); ell(g, -0.72, 8.52, 0.44, 0.46); ell(g, 0.72, 8.52, 0.44, 0.46);  // amber glow
      g.fillStyle = ink('#2c1a14'); ell(g, -0.68, 8.48, 0.2, 0.26); ell(g, 0.68, 8.48, 0.2, 0.26);
      // sleepy heavy lids
      g.fillStyle = ink(shade(pal.face, -0.12));
      for (const cx of [-0.75, 0.75]) { g.save(); g.beginPath(); g.ellipse(cx, 8.6, 0.62, 0.64, 0, 0, Math.PI * 2); g.clip();
        g.fillRect(cx - 0.8, 8.78, 1.6, 0.6); g.restore(); }
      g.fillStyle = ink(pal.furDark);                    // bushy worried brows (inner ends up)
      fillLimb(g, -1.45, 9.25, -0.95, 9.45, -0.3, 9.6, 0.36, 0.26);
      fillLimb(g, 1.45, 9.25, 0.95, 9.45, 0.3, 9.6, 0.36, 0.26);
      g.fillStyle = ink(shade(pal.face, -0.28)); ell(g, 0, 7.92, 0.42, 0.26);  // broad nose
      g.fillStyle = ink('#4a2228');                      // small underbite mouth
      g.beginPath(); g.moveTo(-0.85, 7.38); g.quadraticCurveTo(0, 7.05, 0.85, 7.38); g.quadraticCurveTo(0, 6.95, -0.85, 7.38); g.closePath(); g.fill();
      ell(g, 0, 7.18, 0.7, 0.2);
      g.fillStyle = ink(pal.tusk);                       // two little up-tusks
      poly(g, [[-0.55, 7.05], [-0.32, 7.05], [-0.45, 7.55]]); poly(g, [[0.32, 7.05], [0.55, 7.05], [0.45, 7.55]]);
      g.fillStyle = ink('#fff4dc', 'print'); ell(g, -0.86, 8.68, 0.12, 0.12); ell(g, 0.58, 8.68, 0.12, 0.12);
      g.fillStyle = ink(pal.leaf); fillLeaf(g, 1.0, 10.55, 1.2, 0.5, 0.42);   // a banyan leaf caught in his hair
      g.fillStyle = ink(shade(pal.leaf, 0.2), 'print'); fillLimb(g, 1.0, 10.55, 1.5, 10.85, 2.0, 11.1, 0.05, 0.03);
    });
    P.marks('tick', { color: pal.furDark, alpha: 0.22, size: 0.05, angle: 1.2 });
    P.innerShade('#2a1608', { alpha: 0.34, blurPx: 14 });
    P.rim();
  };
}
function check(g, x0, x1, y0, y1, c, colA, colB) { // a sarong check, two stripe colours
  g.fillStyle = colA; for (let x = x0; x < x1; x += c * 2) g.fillRect(x, y0, c * 0.55, y1 - y0);
  g.fillStyle = colB; for (let y = y0; y < y1; y += c * 2) g.fillRect(x0, y, x1 - x0, c * 0.55);
}
function paintBody(pal) {
  return (P) => {
    furBase(P, pal);
    P.parts((g, ink) => {
      g.fillStyle = ink(pal.furLight); ell(g, 0, 5.5, 1.7, 1.45); // chest fluff
      g.fillStyle = ink(pal.sarong);
      g.beginPath(); g.moveTo(-3.5, 3.85); g.quadraticCurveTo(0, 3.35, 3.5, 3.85); g.lineTo(3.4, 1.2); g.quadraticCurveTo(0, 0.95, -3.4, 1.2); g.closePath(); g.fill();
      g.save(); g.beginPath(); g.moveTo(-3.5, 3.85); g.quadraticCurveTo(0, 3.35, 3.5, 3.85); g.lineTo(3.4, 1.2); g.quadraticCurveTo(0, 0.95, -3.4, 1.2); g.closePath(); g.clip();
      check(g, -3.6, 3.6, 0.9, 4.0, 0.42, ink(pal.check1, 'print'), ink(pal.check2, 'print')); g.restore();
      g.fillStyle = ink(pal.belt); fillLimb(g, -3.4, 3.75, 0, 3.25, 3.4, 3.75, 0.42, 0.42);
      g.fillStyle = ink(pal.belt); poly(g, [[0.6, 3.5], [1.2, 3.5], [1.35, 2.3], [0.95, 2.55], [0.55, 2.3]]);  // knot tail
    });
    P.marks('tick', { color: pal.furDark, alpha: 0.2, size: 0.045, angle: 1.3 });
    P.innerShade('#2a1608', { alpha: 0.34, blurPx: 14 });
    P.rim();
  };
}
function paintArm(pal, s) {
  return (P) => {
    furBase(P, pal);
    const [x1, y1] = HAND(s);
    P.parts((g, ink) => {
      g.fillStyle = ink(pal.face); ell(g, x1, y1 - 0.05, 0.78, 0.6); ell(g, x1 - s * 0.62, y1 + 0.25, 0.24, 0.3, s * 0.4); // palm/knuckles
      g.fillStyle = ink(shade(pal.face, -0.18), 'print');
      for (let i = 0; i < 3; i++) fillLimb(g, x1 - 0.42 + i * 0.36, y1 - 0.45, x1 - 0.4 + i * 0.36, y1 - 0.2, x1 - 0.36 + i * 0.36, y1, 0.06, 0.06);
      g.fillStyle = ink(pal.band); fillLimb(g, x1 - s * 0.6, y1 + 0.95, x1, y1 + 0.82, x1 + s * 0.65, y1 + 0.95, 0.32, 0.32); // rope bracelet
    });
    P.marks('tick', { color: pal.furDark, alpha: 0.22, size: 0.06, angle: 1.3 });
    P.innerShade('#2a1608', { alpha: 0.32, blurPx: 10 });
    P.rim();
  };
}
function paintLeg(pal, s) {
  return (P) => {
    furBase(P, pal);
    P.parts((g, ink) => { g.fillStyle = ink(pal.face); ell(g, s * 1.72, 0.36, 0.78, 0.26); }); // sole/toes
    P.innerShade('#2a1608', { alpha: 0.34, blurPx: 10 });
    P.rim();
  };
}
function lockShape(g) {
  g.beginPath(); g.arc(0, 1.45, 0.62, Math.PI, 0); g.lineTo(0.62, 1.75); g.lineTo(0.38, 1.75); g.lineTo(0.38, 1.45); g.arc(0, 1.45, 0.38, 0, Math.PI, true); g.lineTo(-0.38, 1.75); g.lineTo(-0.62, 1.75); g.closePath(); g.fill();
  const r = 0.2; g.beginPath(); g.moveTo(-0.85, 0.2 + r); g.arcTo(-0.85, 0, 0.85, 0, r); g.arcTo(0.85, 0, 0.85, 1.6, r); g.arcTo(0.85, 1.6, -0.85, 1.6, r); g.arcTo(-0.85, 1.6, -0.85, 0, r); g.closePath(); g.fill();
}
function paintLock(P) {
  P.gradient('#e9c46a', '#a8742a');
  P.parts((g, ink) => {
    g.fillStyle = ink('#c99640'); g.fillRect(-0.72, 0.15, 1.44, 0.25); g.fillRect(-0.72, 1.18, 1.44, 0.25);
    g.fillStyle = ink('#4a2a14'); ell(g, 0, 0.85, 0.17, 0.17); poly(g, [[-0.08, 0.85], [0.08, 0.85], [0.12, 0.45], [-0.12, 0.45]]);
    g.fillStyle = ink('#f7dc8e', 'print'); for (const x of [-0.55, 0.55]) ell(g, x, 0.8, 0.07, 0.07);
  });
  P.innerShade('#3a2010', { alpha: 0.3, blurPx: 8 });
  P.rim();
}

export const PALETTES = {
  G: { name: 'Genderuwo', fur: '#6e5a4c', furLight: '#93806c', furDark: '#3f3028', face: '#cfae8c', blush: '#e48f7a',
    eyeWhite: '#fbf1d8', eye: '#f2b33d', tusk: '#fbf1d8', sarong: '#7b3a46', check1: '#a5525c', check2: '#5a2632',
    belt: '#d9a24a', band: '#b5894e', leaf: '#7f9a52' },
};

export function buildGenderuwo(pal, { ppu = 80, seed = 3 } = {}) {
  const sheet = paperSheet({ size: 512, color: '#f4ecdc', seed: 11, mottle: 0.035, grain: 0.025, tooth: 0.035 });
  const cut = (fn, name) => fromDrawing(fn, { w: W * 2, h: H, res: 50, simplify: 0.7, name });
  const card = (fn, paint, name, s = seed) => ({ name, ...printCard(cut(fn, name), { pxPerUnit: ppu, sheet, seed: s, paint, tooth: 0.2 }) });
  const parts = {
    leg_L: { ...card(legShape(-1), paintLeg(pal, -1), 'leg_L'), pivot: HIP(-1) },
    leg_R: { ...card(legShape(1), paintLeg(pal, 1), 'leg_R', 5), pivot: HIP(1) },
    body: { ...card(bodyShape, paintBody(pal), 'body'), pivot: [0, 2.0] },
    arm_L: { ...card(armShape(-1), paintArm(pal, -1), 'arm_L'), pivot: SHOULDER(-1) },
    arm_R: { ...card(armShape(1), paintArm(pal, 1), 'arm_R', 9), pivot: SHOULDER(1) },
    head: { ...card(headShape, paintHead(pal), 'head'), pivot: [0, 7.0] },
  };
  const props = { padlock: { ...card(lockShape, paintLock, 'padlock'), pivot: [0, 2.0] } };
  return { parts, props, ppu, order: ['leg_L', 'leg_R', 'arm_L', 'body', 'head', 'arm_R'], bounds: [-7.4, 7.4, -0.4, 12.2] };
}
