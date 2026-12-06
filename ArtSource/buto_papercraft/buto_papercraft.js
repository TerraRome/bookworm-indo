// Buto (Boss Bab 1) Papercraft 5-Pose Asset Generator (built with papercraft / paperkit-2d.js)
// Same family as tuyul_papercraft.js: quiet matte cardstock, warm dark-brown cut edge,
// top-left lit lip, consistent baseline (y = 938 px in 1024x1024), ~1.7x Tuyul height.

import * as P2 from '/papercraft-lib/paperkit-2d.js';

export const PAL = {
  skin: '#8fb26e',
  skinLight: '#aac88a',
  skinShade: '#719352',
  belly: '#b0cd90',
  hair: '#3b3350',
  hairCurl: '#564c73',
  hairDark: '#2b243b',
  gold: '#e2ae45',
  goldLight: '#f4cf73',
  goldDark: '#b37e20',
  gem: '#c93c32',
  gemLight: '#e6675c',
  kain: '#a8392e',
  kainDark: '#7f261d',
  nose: '#d64e3f',
  noseLight: '#ec7c6e',
  cheek: '#e37e74',
  eyeWhite: '#fcf7eb',
  pupil: '#2c1c25',
  brow: '#322945',
  mouthDark: '#522226',
  tongue: '#e27c7a',
  tooth: '#fcf7ea',
  clubWood: '#8c5a34',
  clubLight: '#a97449',
  clubDark: '#694020',
  iron: '#6b7680',
  ironLight: '#8c97a1',
  ironDark: '#4a535c',
  ink: '#3a2419',
  lip: '#fff5e0',
};

export const POSES = [
  { id: '01_standby', file: 'buto_01_standby.png', title: '1. Standby',  sub: 'Berdiri, Gada di Bahu' },
  { id: '02_serang',  file: 'buto_02_serang.png',  title: '2. Serang',   sub: 'Mengayun Gada' },
  { id: '03_kena',    file: 'buto_03_kena.png',    title: '3. Kena',     sub: 'Kesakitan, Mahkota Miring' },
  { id: '04_jurus',   file: 'buto_04_jurus.png',   title: '4. Jurus',    sub: 'Kumpul Tenaga, Pipi Gembung' },
  { id: '05_kalah',   file: 'buto_05_kalah.png',   title: '5. Kalah',    sub: 'Jatuh Terduduk, Mahkota Lepas' },
];

// Shared quiet matte cardstock sheet (identical to tuyul_papercraft.js)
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
// Organic Bezier Helpers (world units: feet bottom at y = 0, standby crown top ~7.18)
// ---------------------------------------------------------------------------

function fillEllipse(g, cx, cy, rx, ry, rot = 0) {
  g.beginPath();
  g.ellipse(cx, cy, rx, ry, rot, 0, Math.PI * 2);
  g.fill();
}

function fillRoundRect(g, x, y, w, h, r) {
  g.beginPath();
  if (g.roundRect) g.roundRect(x, y, w, h, r);
  else g.rect(x, y, w, h);
  g.fill();
}

function fillPoly(g, pts) {
  g.beginPath();
  pts.forEach(([x, y], i) => (i === 0 ? g.moveTo(x, y) : g.lineTo(x, y)));
  g.closePath();
  g.fill();
}

function fillCurvedLimb(g, p0, p1, p2, w0, w1, w2, steps = 22) {
  const L = [], R = [];
  for (let i = 0; i <= steps; i++) {
    const t = i / steps, mt = 1 - t;
    const x = mt * mt * p0[0] + 2 * mt * t * p1[0] + t * t * p2[0];
    const y = mt * mt * p0[1] + 2 * mt * t * p1[1] + t * t * p2[1];
    const dx = 2 * mt * (p1[0] - p0[0]) + 2 * t * (p2[0] - p1[0]);
    const dy = 2 * mt * (p1[1] - p0[1]) + 2 * t * (p2[1] - p1[1]);
    const dl = Math.hypot(dx, dy) || 1;
    const w = (mt * mt * w0 + 2 * mt * t * w1 + t * t * w2) * 0.5;
    L.push([x - (dy / dl) * w, y + (dx / dl) * w]);
    R.push([x + (dy / dl) * w, y - (dx / dl) * w]);
  }
  const aEnd = Math.atan2(p2[1] - p1[1], p2[0] - p1[0]);
  const aStart = Math.atan2(p0[1] - p1[1], p0[0] - p1[0]);
  g.beginPath();
  g.moveTo(L[0][0], L[0][1]);
  for (let i = 1; i < L.length; i++) g.lineTo(L[i][0], L[i][1]);
  g.arc(p2[0], p2[1], w2 * 0.5, aEnd + Math.PI / 2, aEnd - Math.PI / 2, true);
  for (let i = R.length - 1; i >= 0; i--) g.lineTo(R[i][0], R[i][1]);
  g.arc(p0[0], p0[1], w0 * 0.5, aStart + Math.PI / 2, aStart - Math.PI / 2, true);
  g.closePath();
  g.fill();
}

// Chunky jade-green leg + gold anklet + plump bare foot (foot bottom at y = 0 when ankle y = 0.30)
function drawLeg(g, ink, hip, knee, ankle, { footDir = 1, footRot = 0 } = {}) {
  g.fillStyle = ink(PAL.skin);
  fillCurvedLimb(g, hip, knee, ankle, 1.08, 0.96, 0.88);

  // Gold anklet band
  const ang = Math.atan2(ankle[1] - knee[1], ankle[0] - knee[0]) - Math.PI / 2;
  g.save();
  g.translate(ankle[0] * 0.72 + knee[0] * 0.28, ankle[1] * 0.72 + knee[1] * 0.28);
  g.rotate(ang);
  g.fillStyle = ink(PAL.gold);
  fillRoundRect(g, -0.52, -0.13, 1.04, 0.26, 0.11);
  g.strokeStyle = ink(PAL.goldDark, 'print');
  g.lineWidth = 0.032;
  g.beginPath();
  g.moveTo(-0.46, 0); g.lineTo(0.46, 0);
  g.stroke();
  g.restore();

  // Plump rounded foot
  g.save();
  g.translate(ankle[0], ankle[1] - 0.10);
  g.rotate(footRot);
  g.scale(footDir, 1);

  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(-0.44, 0.28);
  g.bezierCurveTo(-0.56, 0.08, -0.52, -0.20, -0.14, -0.20);
  g.bezierCurveTo(0.24, -0.20, 0.62, -0.18, 0.74, -0.02);
  g.bezierCurveTo(0.80, 0.12, 0.64, 0.26, 0.36, 0.28);
  g.closePath();
  g.fill();

  // Gentle toe lines
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.036;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.56, 0.08); g.lineTo(0.46, -0.06);
  g.moveTo(0.38, 0.06); g.lineTo(0.30, -0.08);
  g.moveTo(0.20, 0.04); g.lineTo(0.14, -0.08);
  g.stroke();
  g.restore();
}

// Arm with gold upper armband + gold wrist bangle + chunky round fist
function drawArm(g, ink, shoulder, elbow, wrist, {
  fistRot = 0,
  flip = 1,
  fistScale = 1,
  open = false,
} = {}) {
  g.fillStyle = ink(PAL.skin);
  fillCurvedLimb(g, shoulder, elbow, wrist, 1.12, 0.96, 0.80);

  // Upper gold armband (kelat bahu)
  const tU = 0.36, mtU = 1 - tU;
  const ux = mtU * mtU * shoulder[0] + 2 * mtU * tU * elbow[0] + tU * tU * wrist[0];
  const uy = mtU * mtU * shoulder[1] + 2 * mtU * tU * elbow[1] + tU * tU * wrist[1];
  const udx = 2 * mtU * (elbow[0] - shoulder[0]) + 2 * tU * (wrist[0] - elbow[0]);
  const udy = 2 * mtU * (elbow[1] - shoulder[1]) + 2 * tU * (wrist[1] - elbow[1]);
  g.save();
  g.translate(ux, uy);
  g.rotate(Math.atan2(udy, udx) - Math.PI / 2);
  g.fillStyle = ink(PAL.gold);
  fillRoundRect(g, -0.54, -0.13, 1.08, 0.25, 0.10);
  g.fillStyle = ink(PAL.gem);
  fillEllipse(g, 0, 0, 0.11, 0.11);
  g.restore();

  // Wrist gold bangle
  const tW = 0.86, mtW = 1 - tW;
  const wx = mtW * mtW * shoulder[0] + 2 * mtW * tW * elbow[0] + tW * tW * wrist[0];
  const wy = mtW * mtW * shoulder[1] + 2 * mtW * tW * elbow[1] + tW * tW * wrist[1];
  const wdx = 2 * mtW * (elbow[0] - shoulder[0]) + 2 * tW * (wrist[0] - elbow[0]);
  const wdy = 2 * mtW * (elbow[1] - shoulder[1]) + 2 * tW * (wrist[1] - elbow[1]);
  g.save();
  g.translate(wx, wy);
  g.rotate(Math.atan2(wdy, wdx) - Math.PI / 2);
  g.fillStyle = ink(PAL.gold);
  fillRoundRect(g, -0.46, -0.14, 0.92, 0.28, 0.10);
  g.restore();

  // Chunky friendly fist
  drawButoFist(g, ink, wrist[0], wrist[1], { rot: fistRot, flip, scale: fistScale, open });
}

function drawButoFist(g, ink, x, y, { rot = 0, flip = 1, scale = 1, open = false } = {}) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.scale(flip * scale, scale);

  g.fillStyle = ink(PAL.skin);
  fillEllipse(g, 0, 0, 0.58, 0.52, 0);
  g.fillStyle = ink(PAL.skinLight, 'print');
  g.save(); g.globalAlpha = 0.35; fillEllipse(g, -0.12, 0.14, 0.30, 0.22, 0.2); g.restore();

  // Thumb
  g.fillStyle = ink(PAL.skin);
  fillEllipse(g, -0.44, 0.12, 0.20, 0.24, -0.35);

  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.038;
  g.lineCap = 'round';
  g.beginPath();
  if (open) {
    g.moveTo(-0.22, -0.34); g.lineTo(-0.18, -0.06);
    g.moveTo(0.02, -0.38);  g.lineTo(0.02, -0.08);
    g.moveTo(0.26, -0.32);  g.lineTo(0.22, -0.06);
  } else {
    g.moveTo(-0.22, -0.24); g.quadraticCurveTo(0.04, -0.06, 0.32, -0.22);
    g.moveTo(-0.10, -0.34); g.lineTo(-0.08, -0.14);
    g.moveTo(0.12, -0.34);  g.lineTo(0.12, -0.14);
  }
  g.stroke();

  g.restore();
}

// Wooden club (gada kayu) with 2 iron bands & red handle wrap (origin at grip center!)
function drawClub(g, ink, x, y, { rot = 0, scale = 1, chargeGlow = false } = {}) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.scale(scale, scale);

  // Optional warm paper burst behind club head during 04_jurus charge
  if (chargeGlow) {
    g.fillStyle = ink('#f6dc8a');
    fillEllipse(g, 0, 1.72, 1.05, 1.25, 0);
  }

  // Main wooden club silhouette (handle at y = -0.55..0.65, big round heavy head y = 0.65..2.70)
  const clubPath = () => {
    g.beginPath();
    g.moveTo(-0.17, -0.52);
    g.lineTo(0.17, -0.52);
    g.bezierCurveTo(0.20, 0.18, 0.56, 0.78, 0.72, 1.48);
    g.bezierCurveTo(0.84, 2.08, 0.54, 2.66, 0, 2.70);
    g.bezierCurveTo(-0.54, 2.66, -0.84, 2.08, -0.72, 1.48);
    g.bezierCurveTo(-0.56, 0.78, -0.20, 0.18, -0.17, -0.52);
    g.closePath();
  };

  g.fillStyle = ink(PAL.clubWood);
  clubPath();
  g.fill();

  // Subtle wood highlight & grain clipped inside club
  g.save();
  clubPath();
  g.clip();
  g.fillStyle = ink(PAL.clubLight, 'print');
  fillEllipse(g, -0.28, 1.75, 0.30, 0.75, 0.12);

  // Two iron reinforcement bands
  g.fillStyle = ink(PAL.iron);
  g.fillRect(-0.85, 1.18, 1.70, 0.24);
  g.fillRect(-0.85, 1.94, 1.70, 0.24);
  g.fillStyle = ink(PAL.ironLight, 'print');
  g.fillRect(-0.85, 1.32, 1.70, 0.08);
  g.fillRect(-0.85, 2.08, 1.70, 0.08);

  // Iron studs on bands (printed directly on iron band)
  g.fillStyle = ink(PAL.ironLight, 'print');
  for (const bx of [-0.42, 0, 0.42]) {
    fillEllipse(g, bx, 1.30, 0.065, 0.065);
    fillEllipse(g, bx, 2.06, 0.065, 0.065);
  }

  // Red grip leather wrap near handle base
  g.fillStyle = ink(PAL.kain);
  g.beginPath();
  g.moveTo(-0.24, -0.28); g.lineTo(0.24, -0.10); g.lineTo(0.24, 0.04); g.lineTo(-0.24, -0.14);
  g.closePath(); g.fill();
  g.beginPath();
  g.moveTo(-0.24, -0.02); g.lineTo(0.24, 0.16); g.lineTo(0.24, 0.28); g.lineTo(-0.24, 0.10);
  g.closePath(); g.fill();

  // Wood grain lines
  g.strokeStyle = ink(PAL.clubDark, 'print');
  g.lineWidth = 0.032;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.18, 0.45); g.quadraticCurveTo(-0.26, 0.90, -0.22, 1.16);
  g.moveTo(0.16, 1.46);  g.quadraticCurveTo(0.24, 1.70, 0.18, 1.92);
  g.moveTo(-0.10, 2.22); g.quadraticCurveTo(-0.04, 2.42, -0.12, 2.58);
  g.stroke();
  g.restore();

  // Pommel cap
  g.fillStyle = ink(PAL.gold);
  fillEllipse(g, 0, -0.52, 0.21, 0.12);

  g.restore();
}

// Small gold crown with 3 red gems (drawn separately so it can tilt in 03_kena or fall off in 05_kalah!)
function drawCrown(g, ink, x, y, { rot = 0, scale = 1 } = {}) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.scale(scale, scale);

  // Back crown spikes + center finial
  g.fillStyle = ink(PAL.gold);
  fillPoly(g, [
    [-0.92, 0.0],
    [0.92, 0.0],
    [1.06, 0.56],
    [0.60, 0.38],
    [0.36, 0.98],
    [0.0, 0.52],
    [-0.36, 0.98],
    [-0.60, 0.38],
    [-1.06, 0.56],
  ]);

  // Center round finial peak
  g.fillStyle = ink(PAL.gold);
  fillRoundRect(g, -0.09, 0.44, 0.18, 0.46, 0.06);
  fillEllipse(g, 0, 0.96, 0.20, 0.20);

  // Base rim band
  g.fillStyle = ink(PAL.goldLight);
  fillRoundRect(g, -0.96, -0.08, 1.92, 0.20, 0.08);

  // 3 red gems
  g.fillStyle = ink(PAL.gem);
  fillEllipse(g, 0, 0.36, 0.20, 0.20);
  fillEllipse(g, -0.62, 0.24, 0.12, 0.12);
  fillEllipse(g, 0.62, 0.24, 0.12, 0.12);

  // Gem highlight dots
  g.fillStyle = ink(PAL.gemLight, 'print');
  fillEllipse(g, -0.06, 0.42, 0.06, 0.05);

  // Crisp gold ink detail
  g.strokeStyle = ink(PAL.goldDark, 'print');
  g.lineWidth = 0.032;
  g.beginPath();
  g.moveTo(-0.90, 0.04); g.lineTo(0.90, 0.04);
  g.stroke();

  g.restore();
}

// Curly deep-purple mane behind Buto's head (batch circles into ONE layer + ONE highlight layer for crisp speed!)
function drawMane(g, ink, hx, hy, { tilt = 0, messy = false } = {}) {
  g.save();
  g.translate(hx, hy);
  g.rotate(tilt);

  // Entire curly hair mass as ONE unified cardstock layer
  g.fillStyle = ink(PAL.hair);
  g.beginPath();
  g.ellipse(0, 0.12, 1.88, 1.72, 0, 0, Math.PI * 2);

  const count = 13;
  for (let i = 0; i < count; i++) {
    const a = -0.58 + (Math.PI + 1.16) * (i / (count - 1));
    const jitter = messy ? Math.sin(i * 4.1) * 0.18 : 0;
    const cx = Math.cos(a) * (1.82 + jitter);
    const cy = 0.10 + Math.sin(a) * (1.72 + jitter);
    const cr = 0.56 + ((i % 2) * 0.06);
    g.moveTo(cx + cr, cy);
    g.ellipse(cx, cy, cr, cr * 0.96, 0, 0, Math.PI * 2);
  }
  for (const side of [-1, 1]) {
    for (let k = 0; k < 3; k++) {
      const lx = side * (1.68 + k * 0.06) + (side === -1 ? -0.10 : 0.06);
      const ly = -0.82 - k * 0.48;
      const lr = 0.48 - k * 0.04;
      g.moveTo(lx + lr, ly);
      g.ellipse(lx, ly, lr, lr * 0.96, 0, 0, Math.PI * 2);
    }
  }
  g.fill();

  // Lighter layered paper curl highlights as ONE unified cardstock layer
  g.fillStyle = ink(PAL.hairCurl);
  g.beginPath();
  for (let i = 0; i < count; i++) {
    const a = -0.45 + (Math.PI + 0.90) * (i / (count - 1));
    const cx = Math.cos(a) * 1.66;
    const cy = 0.12 + Math.sin(a) * 1.56;
    g.moveTo(cx + 0.27, cy);
    g.ellipse(cx, cy, 0.27, 0.25, 0, 0, Math.PI * 2);
  }
  g.fill();

  g.restore();
}

// Big jolly jade-green belly body + gold necklace + red diagonal-gold-stripe kain
function drawBody(g, ink, cx, cy, { lean = 0, sitSpread = 0 } = {}) {
  g.save();
  g.translate(cx, cy);
  g.rotate(lean);

  const rx = 2.16 + sitSpread * 0.26;
  const ry = 2.02 - sitSpread * 0.20;

  // Main chubby green torso
  g.fillStyle = ink(PAL.skin);
  fillEllipse(g, 0, -0.05, rx, ry, 0);
  // Broad friendly shoulders
  fillEllipse(g, 0, 1.05, rx * 0.80, 0.84, 0);

  // Lighter round belly patch + cute belly button
  g.fillStyle = ink(PAL.belly);
  fillEllipse(g, 0, -0.18, rx * 0.68, ry * 0.66, 0);
  g.fillStyle = ink(PAL.skinShade, 'print');
  fillEllipse(g, 0, -0.12, 0.09, 0.12, 0);

  // Gold necklace with red gem pendant
  g.fillStyle = ink(PAL.gold);
  g.beginPath();
  g.moveTo(-1.32, 1.52);
  g.quadraticCurveTo(0, 0.78, 1.32, 1.52);
  g.lineTo(1.24, 1.24);
  g.quadraticCurveTo(0, 0.50, -1.24, 1.24);
  g.closePath();
  g.fill();

  g.fillStyle = ink(PAL.gem);
  fillEllipse(g, 0, 0.78, 0.24, 0.24);
  g.fillStyle = ink(PAL.gemLight, 'print');
  fillEllipse(g, -0.06, 0.85, 0.07, 0.06);

  // Red kain wrapped under the big belly with diagonal gold parang stripes!
  const kTop = -0.96;
  const kBot = -1.96 + sitSpread * 0.22;
  const wTop = rx * 0.96;
  const wBot = rx * 0.82 + sitSpread * 0.20;

  const kainPath = () => {
    g.beginPath();
    g.moveTo(-wTop, kTop);
    g.quadraticCurveTo(0, kTop - 0.36, wTop, kTop);
    g.bezierCurveTo(wTop * 0.96, kTop - 0.62, wBot * 0.85, kBot + 0.12, 0, kBot);
    g.bezierCurveTo(-wBot * 0.85, kBot + 0.12, -wTop * 0.96, kTop - 0.62, -wTop, kTop);
    g.closePath();
  };

  g.fillStyle = ink(PAL.kain);
  kainPath();
  g.fill();

  // Diagonal gold stripes clipped cleanly inside kain
  g.save();
  kainPath();
  g.clip();
  g.strokeStyle = ink(PAL.gold, 'print');
  g.lineWidth = 0.16;
  g.beginPath();
  for (let x = -3.2; x <= 3.2; x += 0.56) {
    g.moveTo(x, kBot - 0.2);
    g.lineTo(x + 0.68, kTop + 0.2);
  }
  g.stroke();
  g.strokeStyle = ink(PAL.kainDark, 'print');
  g.lineWidth = 0.05;
  g.beginPath();
  for (let x = -3.0; x <= 3.2; x += 0.56) {
    g.moveTo(x + 0.28, kBot - 0.2);
    g.lineTo(x + 0.96, kTop + 0.2);
  }
  g.stroke();
  g.restore();

  // Thick gold waistband rim on top of kain
  g.fillStyle = ink(PAL.gold);
  g.beginPath();
  g.moveTo(-wTop * 1.01, kTop + 0.12);
  g.quadraticCurveTo(0, kTop - 0.26, wTop * 1.01, kTop + 0.12);
  g.lineTo(wTop * 0.99, kTop - 0.14);
  g.quadraticCurveTo(0, kTop - 0.52, -wTop * 0.99, kTop - 0.14);
  g.closePath();
  g.fill();

  g.strokeStyle = ink(PAL.goldDark, 'print');
  g.lineWidth = 0.032;
  g.beginPath();
  g.moveTo(-wTop * 0.94, kTop - 0.02);
  g.quadraticCurveTo(0, kTop - 0.39, wTop * 0.94, kTop - 0.02);
  g.stroke();

  g.restore();
}

// Round friendly Buto head + ears with gold earrings + red round nose + big eyes + curved tusks
function drawHead(g, ink, hx, hy, {
  tilt = 0,
  expression = 'standby',
  crownOffset = [0, 1.38],
  crownRot = 0,
  showCrown = true,
  messyHair = false,
} = {}) {
  // Draw mane behind head first
  drawMane(g, ink, hx, hy, { tilt, messy: messyHair });

  g.save();
  g.translate(hx, hy);
  g.rotate(tilt);

  // Round ears with gold earrings
  for (const side of [-1, 1]) {
    g.fillStyle = ink(PAL.skin);
    fillEllipse(g, side * 1.54, -0.02, 0.36, 0.44, 0);
    g.fillStyle = ink(PAL.skinShade);
    fillEllipse(g, side * 1.54, -0.02, 0.19, 0.25, 0);
    // Gold earring
    g.fillStyle = ink(PAL.gold);
    fillEllipse(g, side * 1.56, -0.50, 0.18, 0.18, 0);
  }

  // Main round jade head + cute chubby jowls
  g.fillStyle = ink(PAL.skin);
  fillEllipse(g, 0, 0.08, 1.52, 1.38, 0);
  fillEllipse(g, 0, -0.52, 1.34, 0.80, 0);

  // Soft matte highlight on upper forehead
  g.fillStyle = ink(PAL.skinLight, 'print');
  g.save(); g.globalAlpha = 0.30; fillEllipse(g, -0.30, 0.72, 0.65, 0.28, 0.16); g.restore();

  // Gold headband below crown
  g.fillStyle = ink(PAL.gold);
  g.beginPath();
  g.moveTo(-1.18, 1.06);
  g.quadraticCurveTo(0, 1.34, 1.18, 1.06);
  g.lineTo(1.22, 1.28);
  g.quadraticCurveTo(0, 1.56, -1.22, 1.28);
  g.closePath();
  g.fill();

  // Rosy cheeks (puffed up HUGE in 04_jurus!)
  const puffed = expression === 'jurus';
  g.fillStyle = ink(puffed ? '#e87268' : PAL.cheek);
  if (puffed) {
    // Giant inflated cheeks full of breath!
    fillEllipse(g, -0.96, -0.44, 0.56, 0.48, 0.12);
    fillEllipse(g, 0.96, -0.44, 0.56, 0.48, -0.12);
    // Cute curved cheek-puff crease lines
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.044;
    g.lineCap = 'round';
    g.beginPath();
    g.arc(-0.96, -0.44, 0.48, Math.PI * 0.72, Math.PI * 1.32);
    g.stroke();
    g.beginPath();
    g.arc(0.96, -0.44, 0.48, -Math.PI * 0.32, Math.PI * 0.28);
    g.stroke();
  } else {
    fillEllipse(g, -0.96, -0.42, 0.34, 0.20, 0.08);
    fillEllipse(g, 0.96, -0.42, 0.34, 0.20, -0.08);
  }

  // --- EYES & BROWS PER EXPRESSION ---
  if (expression === 'standby') {
    for (const side of [-1, 1]) {
      const ex = side * 0.56;
      g.fillStyle = ink(PAL.eyeWhite);
      fillEllipse(g, ex, 0.32, 0.46, 0.48, 0);
      g.fillStyle = ink(PAL.pupil, 'print');
      fillEllipse(g, ex - 0.05, 0.28, 0.28, 0.32, 0);
      g.fillStyle = ink(PAL.eyeWhite, 'print');
      fillEllipse(g, ex - 0.16, 0.42, 0.10, 0.10, 0);
      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.042;
      g.beginPath(); g.ellipse(ex, 0.32, 0.46, 0.48, 0, 0, Math.PI * 2); g.stroke();
    }
    // Thick friendly curved brows
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-1.12, 0.88], [-0.60, 1.12], [-0.14, 0.90], 0.22, 0.24, 0.18);
    fillCurvedLimb(g, [1.12, 0.88],  [0.60, 1.12],  [0.14, 0.90],  0.22, 0.24, 0.18);

    drawButoSmile(g, ink, 0, -0.66, { open: 0.42 });
  }

  else if (expression === 'serang') {
    for (const side of [-1, 1]) {
      const ex = side * 0.56;
      g.fillStyle = ink(PAL.eyeWhite);
      fillEllipse(g, ex, 0.32, 0.46, 0.46, 0);
      g.fillStyle = ink(PAL.pupil, 'print');
      fillEllipse(g, ex - 0.10, 0.28, 0.26, 0.30, 0);
      g.fillStyle = ink(PAL.eyeWhite, 'print');
      fillEllipse(g, ex - 0.19, 0.40, 0.09, 0.09, 0);
      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.046;
      g.beginPath(); g.ellipse(ex, 0.32, 0.46, 0.46, 0, 0, Math.PI * 2); g.stroke();
    }
    // Angled energetic brows
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-1.16, 1.02], [-0.62, 0.86], [-0.12, 0.66], 0.24, 0.26, 0.20);
    fillCurvedLimb(g, [1.16, 1.02],  [0.62, 0.86],  [0.12, 0.66],  0.24, 0.26, 0.20);

    drawButoSmile(g, ink, 0, -0.64, { open: 0.58, roar: true });
  }

  else if (expression === 'kena') {
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-1.10, 0.72], [-0.60, 0.94], [-0.18, 1.08], 0.20, 0.22, 0.18);
    fillCurvedLimb(g, [1.10, 0.72],  [0.60, 0.94],  [0.18, 1.08],  0.20, 0.22, 0.18);

    // Crisp "> <" wincing eyes
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.10;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.beginPath();
    g.moveTo(-0.90, 0.56); g.lineTo(-0.28, 0.32); g.lineTo(-0.90, 0.08);
    g.moveTo(0.90, 0.56);  g.lineTo(0.28, 0.32);  g.lineTo(0.90, 0.08);
    g.stroke();

    // Sweat drop
    g.fillStyle = ink('#a8cbe0');
    g.beginPath();
    g.moveTo(-1.10, 0.18);
    g.bezierCurveTo(-1.30, 0.06, -1.32, -0.14, -1.16, -0.16);
    g.bezierCurveTo(-1.02, -0.17, -1.00, -0.02, -1.10, 0.18);
    g.closePath();
    g.fill();

    drawButoSmile(g, ink, 0, -0.68, { open: 0.44, wavy: true });
  }

  else if (expression === 'jurus') {
    // Wide bulging eyes concentrating + puffed cheeks!
    for (const side of [-1, 1]) {
      const ex = side * 0.56;
      g.fillStyle = ink(PAL.eyeWhite);
      fillEllipse(g, ex, 0.36, 0.49, 0.50, 0);
      g.fillStyle = ink(PAL.pupil, 'print');
      fillEllipse(g, ex, 0.34, 0.22, 0.25, 0);
      g.fillStyle = ink(PAL.eyeWhite, 'print');
      fillEllipse(g, ex - 0.12, 0.46, 0.09, 0.09, 0);
      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.048;
      g.beginPath(); g.ellipse(ex, 0.36, 0.49, 0.50, 0, 0, Math.PI * 2); g.stroke();
    }
    // Determined V-brows
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-1.18, 1.04], [-0.62, 0.90], [-0.12, 0.72], 0.24, 0.26, 0.20);
    fillCurvedLimb(g, [1.18, 1.04],  [0.62, 0.90],  [0.12, 0.72],  0.24, 0.26, 0.20);

    // Tight puffed-up holding-breath mouth + tusks peeking from sides!
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.065;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.56, -0.70);
    g.quadraticCurveTo(0, -0.56, 0.56, -0.70);
    g.stroke();

    // Small crease dimples at corners + curved tusks still visible!
    g.fillStyle = ink(PAL.tooth);
    fillCurvedLimb(g, [-0.54, -0.74], [-0.66, -0.52], [-0.58, -0.26], 0.20, 0.14, 0.06);
    fillCurvedLimb(g, [0.54, -0.74],  [0.66, -0.52],  [0.58, -0.26],  0.20, 0.14, 0.06);
  }

  else if (expression === 'kalah') {
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-1.08, 0.72], [-0.60, 0.88], [-0.20, 1.02], 0.20, 0.20, 0.16);
    fillCurvedLimb(g, [1.08, 0.72],  [0.60, 0.88],  [0.20, 1.02],  0.20, 0.20, 0.16);

    for (const side of [-1, 1]) {
      const ex = side * 0.56;
      g.fillStyle = ink(PAL.eyeWhite);
      fillEllipse(g, ex, 0.30, 0.44, 0.42, 0);

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.060;
      g.lineCap = 'round';
      g.beginPath();
      const turns = 2.4;
      for (let i = 0; i <= 48; i++) {
        const t = i / 48;
        const a = t * Math.PI * 2 * turns * side;
        const rad = t * 0.32;
        const sx = ex + Math.cos(a) * rad;
        const sy = 0.30 + Math.sin(a) * rad;
        if (i === 0) g.moveTo(sx, sy);
        else g.lineTo(sx, sy);
      }
      g.stroke();

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.042;
      g.beginPath(); g.ellipse(ex, 0.30, 0.44, 0.42, 0, 0, Math.PI * 2); g.stroke();
    }

    // Dizzy mouth + tongue + tusks
    g.fillStyle = ink(PAL.tongue);
    g.beginPath();
    g.moveTo(0.08, -0.70);
    g.bezierCurveTo(0.10, -1.08, 0.44, -1.10, 0.48, -0.82);
    g.bezierCurveTo(0.48, -0.70, 0.32, -0.66, 0.08, -0.70);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.056;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.68, -0.68);
    g.bezierCurveTo(-0.34, -0.56, -0.10, -0.78, 0.16, -0.68);
    g.bezierCurveTo(0.40, -0.58, 0.56, -0.74, 0.70, -0.66);
    g.stroke();

    g.fillStyle = ink(PAL.tooth);
    fillCurvedLimb(g, [-0.56, -0.74], [-0.68, -0.54], [-0.60, -0.32], 0.18, 0.13, 0.06);
    fillCurvedLimb(g, [0.56, -0.74],  [0.68, -0.54],  [0.60, -0.32],  0.18, 0.13, 0.06);
  }

  // Iconic big round RED NOSE (layered cleanly on top of center face!)
  g.fillStyle = ink(PAL.nose);
  fillEllipse(g, 0, -0.22, 0.38, 0.32, 0);
  g.fillStyle = ink(PAL.noseLight, 'print');
  fillEllipse(g, -0.12, -0.10, 0.11, 0.08, -0.3);

  // Crown on head (tilted in 03_kena, omitted here if fallen off in 05_kalah)
  if (showCrown) {
    drawCrown(g, ink, crownOffset[0], crownOffset[1], { rot: crownRot });
  }

  g.restore();
}

function drawButoSmile(g, ink, mx, my, { open = 0.44, roar = false, wavy = false } = {}) {
  g.save();
  g.translate(mx, my);

  g.fillStyle = ink(PAL.mouthDark);
  g.beginPath();
  if (wavy) {
    g.moveTo(-0.76, 0.04);
    g.bezierCurveTo(-0.38, 0.22, -0.12, 0.08, 0, 0.14);
    g.bezierCurveTo(0.12, 0.08, 0.38, 0.22, 0.76, 0.04);
    g.bezierCurveTo(0.74, -open, 0.34, -open - 0.08, 0, -open + 0.02);
    g.bezierCurveTo(-0.34, -open - 0.08, -0.74, -open, -0.76, 0.04);
  } else {
    g.moveTo(-0.84, roar ? 0.06 : 0.14);
    g.quadraticCurveTo(0, roar ? 0.22 : -0.04, 0.84, roar ? 0.06 : 0.14);
    g.bezierCurveTo(0.76, -open, 0.36, -open - 0.12, 0, -open - 0.10);
    g.bezierCurveTo(-0.36, -open - 0.12, -0.76, -open, -0.84, roar ? 0.06 : 0.14);
  }
  g.closePath();
  g.fill();

  // Friendly pink tongue
  g.fillStyle = ink(PAL.tongue, 'print');
  fillEllipse(g, 0, -open * 0.84, 0.38, 0.14, 0);

  // Two cute curved bottom tusks curling UP from mouth corners
  g.fillStyle = ink(PAL.tooth);
  fillCurvedLimb(g, [-0.62, -open * 0.62], [-0.80, -0.06], [-0.70, 0.34], 0.24, 0.17, 0.07);
  g.fillStyle = ink(PAL.tooth);
  fillCurvedLimb(g, [0.62, -open * 0.62],  [0.80, -0.06],  [0.70, 0.34],  0.24, 0.17, 0.07);

  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.036;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.74, -open * 0.56); g.quadraticCurveTo(-0.84, -0.04, -0.70, 0.34);
  g.moveTo(0.74, -open * 0.56);  g.quadraticCurveTo(0.84, -0.04, 0.70, 0.34);
  g.stroke();

  g.restore();
}

// ---------------------------------------------------------------------------
// 5 POSE DEFINITIONS (shifted up by Y_PAD = 0.45 inside fromDrawing, feet at y = 0!)
// ---------------------------------------------------------------------------
const Y_PAD = 0.45;

function drawPose(poseId) {
  return (g, ink) => {
    g.save();
    g.translate(0, Y_PAD);

    if (poseId === '01_standby') {
      // Sturdy short legs on ground (y = 0)
      drawLeg(g, ink, [-0.94, 1.50], [-1.02, 0.86], [-1.06, 0.30], { footDir: -1, footRot: 0.0 });
      drawLeg(g, ink, [0.94, 1.50],  [1.02, 0.86],  [1.06, 0.30],  { footDir: 1,  footRot: 0.0 });

      // Big jolly belly body + kain
      drawBody(g, ink, 0, 3.06);

      // Right arm (left side of canvas) resting strong & relaxed at side
      drawArm(g, ink, [-1.76, 4.10], [-2.78, 3.24], [-2.56, 2.02], { fistRot: 0.16, flip: -1 });

      // Club resting casually over Buto's left shoulder (right side of canvas)!
      drawClub(g, ink, 2.58, 3.30, { rot: -0.44, scale: 0.96 });

      // Left arm bent up holding club handle at shoulder!
      drawArm(g, ink, [1.74, 4.10], [2.86, 3.64], [2.42, 3.16], { fistRot: -0.55, flip: 1 });

      // Big smiling head + curly mane + gold crown on top (crown peak ~7.18!)
      drawHead(g, ink, 0, 5.42, { tilt: 0.0, expression: 'standby' });
    }

    else if (poseId === '02_serang') {
      // Wide stomping lunge leaning LEFT to swing the giant club (shifted slightly right so full club stays inside 1024x1024!)
      const sx = 0.55;
      drawLeg(g, ink, [-1.02 + sx, 1.52], [-1.42 + sx, 0.86], [-1.56 + sx, 0.30], { footDir: -1, footRot: 0.02 });
      drawLeg(g, ink, [0.94 + sx, 1.50],  [1.32 + sx, 0.86],  [1.48 + sx, 0.30],  { footDir: 1,  footRot: -0.06 });

      // Back arm swinging back for counterbalance
      drawArm(g, ink, [1.66 + sx, 3.96], [2.58 + sx, 3.56], [2.88 + sx, 2.86], { fistRot: -0.40, flip: 1 });

      // Body leaning powerfully to the LEFT
      drawBody(g, ink, -0.10 + sx, 2.98, { lean: 0.12 });

      // Head lowered & glaring excitedly toward left
      drawHead(g, ink, -0.32 + sx, 5.26, { tilt: 0.10, expression: 'serang' });

      // Giant wooden club swung dynamically forward-up-LEFT (100% visible inside canvas!)
      drawClub(g, ink, -2.56 + sx, 3.06, { rot: 0.78, scale: 1.02 });

      // Front arm extending smoothly from left shoulder driving the club swing!
      drawArm(g, ink, [-1.58 + sx, 3.96], [-2.28 + sx, 3.52], [-2.58 + sx, 3.04], { fistRot: 0.85, flip: -1, fistScale: 1.04 });
    }

    else if (poseId === '03_kena') {
      // Jolted backward to the right; front foot lifted off ground (shifted slightly left so full club fits cleanly!)
      const sx = -0.35;
      drawLeg(g, ink, [-0.84 + sx, 1.54], [-1.44 + sx, 1.18], [-1.86 + sx, 0.82], { footDir: -1, footRot: 0.42 });
      drawLeg(g, ink, [0.88 + sx, 1.50],  [1.26 + sx, 0.86],  [1.38 + sx, 0.30],  { footDir: 1,  footRot: -0.04 });

      drawBody(g, ink, 0.18 + sx, 3.06, { lean: -0.14 });

      // Left arm thrown up defensively
      drawArm(g, ink, [-1.52 + sx, 4.10], [-2.56 + sx, 3.94], [-2.82 + sx, 4.64], { fistRot: 2.75, flip: -1, open: true });

      // Right arm wobbling back holding club tilted UP-right (100% visible inside canvas!)
      drawClub(g, ink, 2.86 + sx, 2.66, { rot: -0.58, scale: 0.94 });
      drawArm(g, ink, [1.82 + sx, 3.92], [2.72 + sx, 3.24], [2.82 + sx, 2.68], { fistRot: -0.62, flip: 1 });

      // Head recoiling with CROWN TILTED precariously!
      drawHead(g, ink, 0.40 + sx, 5.38, {
        tilt: -0.14,
        expression: 'kena',
        crownOffset: [0.44, 1.36],
        crownRot: -0.44,
        messyHair: true,
      });
    }

    else if (poseId === '04_jurus') {
      // Deep power stance — charging up with club lifted HIGH overhead & puffed cheeks!
      drawLeg(g, ink, [-1.02, 1.48], [-1.36, 0.84], [-1.48, 0.30], { footDir: -1, footRot: 0.0 });
      drawLeg(g, ink, [1.02, 1.48],  [1.36, 0.84],  [1.48, 0.30],  { footDir: 1,  footRot: 0.0 });

      drawBody(g, ink, 0, 2.94);

      // Both beefy arms raised overhead framing head cleanly
      drawArm(g, ink, [-1.72, 4.00], [-2.74, 5.78], [-1.24, 7.56], { fistRot: 1.50, flip: -1 });
      drawArm(g, ink, [1.72, 4.00],  [2.74, 5.78],  [1.06, 7.64],  { fistRot: -1.42, flip: 1 });

      // Head with HUGE puffed cheeks holding breath!
      drawHead(g, ink, 0, 5.18, { tilt: 0.0, expression: 'jurus' });

      // Giant club lifted cleanly horizontally-diagonally RIGHT OVER crown, gripped by both hands!
      drawClub(g, ink, -1.10, 7.54, { rot: -1.48, scale: 1.00, chargeGlow: false });
      drawButoFist(g, ink, -1.24, 7.56, { rot: 1.50, flip: -1 });
      drawButoFist(g, ink, 0.72, 7.68,  { rot: -1.42, flip: 1 });
    }

    else if (poseId === '05_kalah') {
      // Fallen sitting flat on the ground (butt & splayed legs resting on y = 0!)
      drawLeg(g, ink, [-1.14, 1.12], [-1.96, 0.72], [-2.62, 0.36], { footDir: -1, footRot: -0.54 });
      drawLeg(g, ink, [1.14, 1.12],  [1.96, 0.72],  [2.62, 0.36],  { footDir: 1,  footRot: 0.54 });

      drawBody(g, ink, 0, 2.02, { sitSpread: 0.70 });

      // Club dropped across right thigh/ground (overlapping body/leg so it stays one solid die-cut card!)
      drawClub(g, ink, 1.66, 0.92, { rot: -1.36, scale: 0.96 });

      // Limp arms resting on lap & ground
      drawArm(g, ink, [-1.78, 3.04], [-2.52, 1.88], [-1.86, 0.84], { fistRot: 0.42, flip: -1, open: true });
      drawArm(g, ink, [1.78, 3.04],  [2.52, 1.92],  [1.96, 0.94],  { fistRot: -0.46, flip: 1, open: true });

      // Dizzy slumped head WITHOUT crown on top...
      drawHead(g, ink, 0.14, 4.38, { tilt: -0.18, expression: 'kalah', showCrown: false, messyHair: true });

      // ...and the fallen GOLD CROWN slipped off sideways resting on the ground next to his left leg!
      drawCrown(g, ink, -2.56, 1.10, { rot: 0.86, scale: 0.96 });
    }

    g.restore();
  };
}

// No artificial cutout holes needed on Buto (arms & curly mane sit cleanly together!)
function getPoseHoles(_poseId) {
  return null;
}

/**
 * Render one Buto pose into a crisp 1024x1024 transparent PNG canvas using paperkit-2d.js.
 * Baseline matches tuyul_01_standby.png (feet bottom at y = 938 px).
 */
export function renderButoPose(poseId, { outSize = 1024, seed = 301 } = {}) {
  const sheet = getCardstockSheet();
  const drawFn = drawPose(poseId);
  const holes = getPoseHoles(poseId);

  const [pts, basePaint] = P2.drawnPiece(drawFn, {
    w: 11.4,
    h: 11.2,
    res: 96,
    simplify: 0.45,
    finish: false,
    layered: true,
    layer: {
      depth: 0.64,
      shadow: 0.92,
      lip: 0.92,
      shade: 0.62,
      shadowColor: 'rgba(50, 26, 10, 0.38)',
      lipColor: PAL.lip,
      shadeColor: '#3a2010',
      light: [-0.55, 0.83],
    },
    name: `buto_${poseId}`,
  });

  const cutPts = P2.roughen(pts, P2.rng(seed), { amp: 0.006, step: 0.08, keepBase: false });

  const card = P2.printCard(cutPts, {
    pxPerUnit: 130,
    sheet,
    seed,
    tooth: 0.22,
    holes,
    paint(P) {
      basePaint(P);
      P.felt(0.16);
      P.innerShade('#4a2814', { dx: 0.020, dy: -0.028, blurPx: 12, alpha: 0.18 });
      P.rim({
        width: 0.060,
        dark: PAL.ink,
        darkWidth: 0.046,
        color: PAL.lip,
        light: [-0.55, 0.83],
        wobble: 0.16,
        alpha: 0.96,
      });
    },
  });

  const out = document.createElement('canvas');
  out.width = outSize;
  out.height = outSize;
  const g = out.getContext('2d');

  // Consistent world scale for Buto (~1.7x Tuyul):
  // worldFrame = 10.2 units -> 100.39 px/unit; standby (~7.2u) = 723px, jurus (~8.6u) = 863px (100% zero crop!)
  // Feet at y_world = Y_PAD land exactly at y_canvas = 938 px (identical to Tuyul!)
  const scalePx = outSize / 10.2;
  const baselineY = 938 + Y_PAD * scalePx;
  const drawW = card.box.w * scalePx;
  const drawH = card.box.h * scalePx;
  const dx = outSize * 0.5 + card.box.x0 * scalePx;
  const dy = baselineY - card.box.y1 * scalePx;

  g.imageSmoothingEnabled = true;
  g.imageSmoothingQuality = 'high';
  g.drawImage(card.canvas, dx, dy, drawW, drawH);

  return { canvas: out, rawCard: card, pts: cutPts };
}

/**
 * Render all 5 poses side-by-side on a matte muted paper board (2560 x 820).
 */
export function renderContactSheet(renderedList) {
  const W = 2560, H = 820;
  const c = document.createElement('canvas');
  c.width = W;
  c.height = H;
  const g = c.getContext('2d');

  g.fillStyle = '#c5d4df';
  g.fillRect(0, 0, W, H);

  const sheet = getCardstockSheet();
  g.save();
  g.globalCompositeOperation = 'multiply';
  g.globalAlpha = 0.78;
  g.fillStyle = g.createPattern(sheet, 'repeat');
  g.fillRect(0, 0, W, H);
  g.restore();

  g.fillStyle = '#2d2019';
  g.font = '800 34px "Segoe UI", system-ui, sans-serif';
  g.textAlign = 'center';
  g.fillText('BUTO (BOSS BAB 1) PAPERCRAFT — 5 GAYA ASET (DIE-CUT CARDSTOCK)', W / 2, 58);

  const cellW = W / renderedList.length;
  renderedList.forEach(({ pose, canvas }, i) => {
    const cx = cellW * (i + 0.5);
    const padX = 24;

    g.save();
    g.fillStyle = 'rgba(252, 248, 240, 0.45)';
    g.beginPath();
    if (g.roundRect) g.roundRect(i * cellW + padX, 92, cellW - padX * 2, 610, 22);
    else g.rect(i * cellW + padX, 92, cellW - padX * 2, 610);
    g.fill();

    g.shadowColor = 'rgba(48, 28, 16, 0.28)';
    g.shadowBlur = 18;
    g.shadowOffsetX = 9;
    g.shadowOffsetY = 12;
    const drawSize = 480;
    g.drawImage(canvas, cx - drawSize / 2, 160, drawSize, drawSize);
    g.restore();

    g.fillStyle = '#2d2019';
    g.font = '700 26px "Segoe UI", system-ui, sans-serif';
    g.textAlign = 'center';
    g.fillText(pose.title, cx, 742);

    g.fillStyle = '#53453c';
    g.font = '500 18px "Segoe UI", system-ui, sans-serif';
    g.fillText(pose.sub, cx, 772);
  });

  return c;
}
