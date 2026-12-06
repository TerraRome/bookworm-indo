// Original paper-cut buto: a chubby jade-green giant boss with a curly ink mane, a little gold crown, friendly tusks,
// a round red nose, a big belly in a red-and-gold kain, and a wooden club (his move: charge, then smash).
import { printCard, fromDrawing, paperSheet, fillLimb, fillLeaf, shade, mix } from './lib/paperkit-2d.js';

const ell = (g, x, y, rx, ry, rot = 0) => { g.beginPath(); g.ellipse(x, y, rx, ry, rot, 0, Math.PI * 2); g.fill(); };
const poly = (g, pts) => { g.beginPath(); pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.closePath(); g.fill(); };
const W = 18, H = 15;

const HEAD = { x: 0, y: 9.9, rx: 2.6, ry: 2.35 };
function headShape(g) {
  ell(g, HEAD.x, HEAD.y, HEAD.rx, HEAD.ry);
  ell(g, 0, 8.6, 2.3, 1.3);                                  // jowls
  for (const s of [-1, 1]) { ell(g, s * 2.55, 9.7, 0.55, 0.75); }  // ears
}
function maneShape(g) { // curly mane behind the head, cut as round curls
  for (let i = 0; i < 13; i++) { const a = -0.55 + (Math.PI + 1.1) * (i / 12); ell(g, Math.cos(a) * 2.85, 9.9 + Math.sin(a) * 2.75, 0.95, 0.95); }
  ell(g, 0, 10.1, 2.9, 2.7);
  for (const s of [-1, 1]) for (let k = 0; k < 3; k++) ell(g, s * (2.6 + k * 0.2), 8.2 - k * 0.8, 0.8, 0.75); // locks down the back
}
function crownShape(g) {
  poly(g, [[-1.5, 11.75], [1.5, 11.75], [1.75, 12.35], [1.0, 12.25], [0.55, 13.2], [0, 12.5], [-0.55, 13.2], [-1.0, 12.25], [-1.75, 12.35]]);
  ell(g, 0, 13.05, 0.3, 0.3); g.fillRect(-0.12, 12.4, 0.24, 0.7);
}
function bodyShape(g) {
  ell(g, 0, 4.9, 3.9, 3.7);                                  // the belly
  ell(g, 0, 7.4, 3.2, 1.6);                                  // chest/shoulders
}
const SHOULDER = (s) => [s * 3.1, 7.4];
const HAND = (s) => [s * 4.6, 3.6];
const armShape = (s) => (g) => {
  const [x0, y0] = SHOULDER(s), [x1, y1] = HAND(s);
  fillLimb(g, x0, y0, s * 5.0, 6.2, x1, y1 + 0.3, 1.9, 1.3);
  ell(g, x0, y0 - 0.1, 1.05, 1.0);
  ell(g, x1, y1, 1.0, 0.92);
};
const HIP = (s) => [s * 1.55, 2.3];
const legShape = (s) => (g) => {
  const [x0, y0] = HIP(s);
  fillLimb(g, x0, y0, s * 1.7, 1.2, s * 1.75, 0.6, 1.9, 1.6);
  ell(g, s * 1.9, 0.45, 1.15, 0.45);
};

const skin = (P, pal) => P.gradient(mix(pal.skin, '#fff3dc', 0.16), shade(pal.skin, -0.14));
function paintHead(pal) {
  return (P) => {
    skin(P, pal);
    P.parts((g, ink) => {
      g.fillStyle = ink(shade(pal.skin, -0.1)); for (const s of [-1, 1]) ell(g, s * 2.6, 9.7, 0.3, 0.45);
      g.fillStyle = ink(pal.earring); for (const s of [-1, 1]) ell(g, s * 2.65, 8.85, 0.25, 0.25);
      g.fillStyle = ink(pal.blush); ell(g, -1.6, 9.0, 0.55, 0.32); ell(g, 1.6, 9.0, 0.55, 0.32);
      g.fillStyle = ink('#fbf3df'); ell(g, -0.95, 10.35, 0.78, 0.82); ell(g, 0.95, 10.35, 0.78, 0.82);   // big round eyes
      g.fillStyle = ink('#2c1d26'); ell(g, -0.85, 10.25, 0.48, 0.55); ell(g, 0.85, 10.25, 0.48, 0.55);
      g.fillStyle = ink(pal.ink);                            // thick wavy brows
      fillLimb(g, -1.9, 11.25, -1.1, 11.75, -0.25, 11.3, 0.38, 0.3);
      fillLimb(g, 1.9, 11.25, 1.1, 11.75, 0.25, 11.3, 0.38, 0.3);
      g.fillStyle = ink(pal.nose); ell(g, 0, 9.35, 0.62, 0.5);   // round red nose
      g.fillStyle = ink('#4a1e22');                          // wide grin
      g.beginPath(); g.moveTo(-1.45, 8.55); g.quadraticCurveTo(0, 8.2, 1.45, 8.55); g.quadraticCurveTo(0, 7.35, -1.45, 8.55); g.closePath(); g.fill();
      g.fillStyle = ink('#e57f7c'); ell(g, 0, 7.95, 0.55, 0.18);
      g.fillStyle = ink(pal.tusk);                           // tusks curling up from the corners
      fillLimb(g, -1.05, 8.0, -1.35, 8.6, -1.2, 9.05, 0.38, 0.12); fillLimb(g, 1.05, 8.0, 1.35, 8.6, 1.2, 9.05, 0.38, 0.12);
      g.fillStyle = ink('#fff8ea', 'print'); ell(g, -1.05, 10.5, 0.16, 0.16); ell(g, 0.65, 10.5, 0.16, 0.16); ell(g, -0.2, 9.55, 0.14, 0.1);
      g.fillStyle = ink(pal.gold); fillLimb(g, -2.0, 11.65, 0, 12.0, 2.0, 11.65, 0.4, 0.4); // head band under the crown
    });
    P.innerShade('#1e2a10', { alpha: 0.32, blurPx: 14 });
    P.rim();
  };
}
function paintMane(pal) {
  return (P) => {
    P.gradient(mix(pal.hair, '#8a7aa0', 0.25), pal.hair);
    P.parts((g, ink) => { g.fillStyle = ink(mix(pal.hair, '#a898c0', 0.3));
      for (let i = 0; i < 13; i++) { const a = -0.55 + (Math.PI + 1.1) * (i / 12); ell(g, Math.cos(a) * 2.85, 9.9 + Math.sin(a) * 2.75, 0.45, 0.45); } });
    P.innerShade('#100818', { alpha: 0.3, blurPx: 12 });
    P.rim();
  };
}
function paintCrown(pal) {
  return (P) => {
    P.gradient('#f3d27a', '#b98128');
    P.parts((g, ink) => {
      g.fillStyle = ink(pal.red); ell(g, 0, 12.25, 0.3, 0.3); ell(g, -1.05, 12.05, 0.18, 0.18); ell(g, 1.05, 12.05, 0.18, 0.18);
      g.fillStyle = ink('#f7e2a0'); g.fillRect(-1.5, 11.8, 3.0, 0.14);
    });
    P.rim();
  };
}
function paintBody(pal) {
  return (P) => {
    skin(P, pal);
    P.parts((g, ink) => {
      g.fillStyle = ink(mix(pal.skin, '#fff3dc', 0.28)); ell(g, 0, 4.6, 2.6, 2.4);       // belly
      g.fillStyle = ink(shade(pal.skin, -0.25), 'print'); ell(g, 0, 4.9, 0.13, 0.17);   // belly button
      g.fillStyle = ink(pal.gold); fillLimb(g, -2.4, 7.9, 0, 6.6, 2.4, 7.9, 0.35, 0.35); // gold necklace
      g.fillStyle = ink(pal.red); ell(g, 0, 6.65, 0.35, 0.35);
      g.fillStyle = ink(pal.kain);                           // kain wrapped under the belly
      g.beginPath(); g.moveTo(-4.1, 3.0); g.quadraticCurveTo(0, 2.3, 4.1, 3.0); g.lineTo(4.0, 0.9); g.quadraticCurveTo(0, 0.6, -4.0, 0.9); g.closePath(); g.fill();
      g.fillStyle = ink(pal.gold);                           // parang-like gold stripes
      g.save(); g.beginPath(); g.moveTo(-4.1, 3.0); g.quadraticCurveTo(0, 2.3, 4.1, 3.0); g.lineTo(4.0, 0.9); g.quadraticCurveTo(0, 0.6, -4.0, 0.9); g.closePath(); g.clip();
      for (let x = -5; x < 5; x += 0.9) fillLimb(g, x, 0.5, x + 0.5, 1.9, x + 1.0, 3.3, 0.2, 0.2); g.restore();
      g.fillStyle = ink(pal.gold); fillLimb(g, -4.1, 3.0, 0, 2.25, 4.1, 3.0, 0.4, 0.4);
    });
    P.innerShade('#1e2a10', { alpha: 0.32, blurPx: 14 });
    P.rim();
  };
}
function paintArm(pal, s) {
  return (P) => {
    skin(P, pal);
    const [x1, y1] = HAND(s), [x0, y0] = SHOULDER(s);
    P.parts((g, ink) => {
      g.fillStyle = ink(pal.gold); fillLimb(g, x1 - s * 0.75, y1 + 1.05, x1, y1 + 0.9, x1 + s * 0.75, y1 + 1.05, 0.38, 0.38); // gelang
      g.fillStyle = ink(pal.gold); fillLimb(g, x0 + s * 0.1, y0 - 1.3, x0 + s * 0.9, y0 - 1.2, x0 + s * 1.5, y0 - 1.05, 0.32, 0.32); // armband
      g.fillStyle = ink(shade(pal.skin, -0.12)); ell(g, x1 + s * 0.1, y1 - 0.1, 0.62, 0.5);
    });
    P.innerShade('#1e2a10', { alpha: 0.3, blurPx: 10 });
    P.rim();
  };
}
function paintLeg(pal, s) {
  return (P) => {
    skin(P, pal);
    P.parts((g, ink) => { g.fillStyle = ink(pal.gold); fillLimb(g, s * 1.0, 1.15, s * 1.75, 1.05, s * 2.5, 1.15, 0.3, 0.3); });
    P.innerShade('#1e2a10', { alpha: 0.32, blurPx: 10 });
    P.rim();
  };
}
function clubShape(g) {
  fillLimb(g, 0, 0, 0.05, 1.5, 0, 2.8, 0.42, 0.55);
  ell(g, 0, 3.7, 0.95, 1.35);
}
function paintClub(P) {
  P.gradient('#b88a56', '#7a5230');
  P.parts((g, ink) => {
    g.fillStyle = ink('#5e6a72'); g.fillRect(-0.95, 3.0, 1.9, 0.28); g.fillRect(-0.95, 4.1, 1.9, 0.28);  // iron bands
    g.fillStyle = ink('#c99d66'); ell(g, -0.35, 3.8, 0.25, 0.55, 0.2);
    g.fillStyle = ink('#8a3a2a'); fillLimb(g, -0.25, 0.6, 0, 0.75, 0.25, 0.9, 0.2, 0.2); fillLimb(g, -0.25, 1.0, 0, 1.15, 0.25, 1.3, 0.2, 0.2); // grip wrap
  });
  P.marks('hatch', { color: '#4a2a14', alpha: 0.18, size: 0.07, width: 1.3, angle: 1.4 });
  P.innerShade('#2a1608', { alpha: 0.3, blurPx: 10 });
  P.rim();
}

export const PALETTES = {
  B: { name: 'Buto', skin: '#8fb26e', blush: '#e88a78', nose: '#d65a4a', tusk: '#fbf1d8', ink: '#2f2a3a', hair: '#3b3350',
    gold: '#e2ae45', red: '#c4473a', kain: '#a8392e', earring: '#e2ae45' },
};

export function buildButo(pal, { ppu = 80, seed = 3 } = {}) {
  const sheet = paperSheet({ size: 512, color: '#f4ecdc', seed: 11, mottle: 0.035, grain: 0.025, tooth: 0.035 });
  const cut = (fn, name) => fromDrawing(fn, { w: W * 2, h: H, res: 45, simplify: 0.7, name });
  const card = (fn, paint, name, s = seed) => ({ name, ...printCard(cut(fn, name), { pxPerUnit: ppu, sheet, seed: s, paint, tooth: 0.2 }) });
  const parts = {
    leg_L: { ...card(legShape(-1), paintLeg(pal, -1), 'leg_L'), pivot: HIP(-1) },
    leg_R: { ...card(legShape(1), paintLeg(pal, 1), 'leg_R', 5), pivot: HIP(1) },
    arm_L: { ...card(armShape(-1), paintArm(pal, -1), 'arm_L'), pivot: SHOULDER(-1) },
    body: { ...card(bodyShape, paintBody(pal), 'body'), pivot: [0, 2.0] },
    mane: { ...card(maneShape, paintMane(pal), 'mane'), pivot: [0, 8.0], parent: 'head' },
    head: { ...card(headShape, paintHead(pal), 'head'), pivot: [0, 8.0] },
    crown: { ...card(crownShape, paintCrown(pal), 'crown', 8), pivot: [0, 11.8], parent: 'head' },
    arm_R: { ...card(armShape(1), paintArm(pal, 1), 'arm_R', 9), pivot: SHOULDER(1) },
  };
  const props = { club: { ...card(clubShape, paintClub, 'club'), pivot: [0, 0.8] } };
  return { parts, props, ppu, order: ['leg_L', 'leg_R', 'arm_L', 'body', 'mane', 'head', 'crown', 'arm_R'], bounds: [-7.6, 7.6, -0.4, 14.0] };
}
