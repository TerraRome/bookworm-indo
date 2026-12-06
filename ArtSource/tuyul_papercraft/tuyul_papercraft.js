// Tuyul Papercraft 5-Pose Asset Generator (built with papercraft / paperkit-2d.js)
// Polished Pass 2: clean quiet cardstock grain, symmetric ear rotations, unified cartoon hands/feet,
// clean die-cut arm holes, and crystal-clear silhouettes across all 5 poses.

import * as P2 from '/papercraft-lib/paperkit-2d.js';

export const PAL = {
  skin: '#e5c8b2',
  skinLight: '#f0d7c3',
  skinWarm: '#d7b49c',
  earInner: '#b5806c',
  earDeep: '#845749',
  sarongBase: '#33435c',
  sarongDark: '#425571',
  sarongMid: '#556a88',
  sarongLight: '#667d9c',
  sarongSash: '#6d84a3',
  sarongSashDark: '#516684',
  sarongWeave: '#29374d',
  brow: '#607897',
  iris: '#5f7796',
  irisDeep: '#3b4f6b',
  sclera: '#fcf8ee',
  cheek: '#e36c62',
  nose: '#a36b58',
  mouthDark: '#5d2b26',
  mouthLine: '#4a2a1e',
  tongue: '#df7b78',
  tooth: '#fcf7ea',
  tileRim: '#68432b',
  tileFace: '#f4e6c7',
  tileInner: '#e7d2a7',
  ink: '#3a2419',
  lip: '#fff5e0',
};

export const POSES = [
  { id: '01_standby',    file: 'tuyul_01_standby.png',    title: '1. Standby',        sub: 'Sebelum Pertempuran' },
  { id: '02_marah',      file: 'tuyul_02_marah.png',      title: '2. Marah',          sub: 'Ancang-ancang Serang' },
  { id: '03_kesakitan',  file: 'tuyul_03_kesakitan.png',  title: '3. Kesakitan',      sub: 'Terkena Serangan' },
  { id: '04_ambil_blok', file: 'tuyul_04_ambil_blok.png', title: '4. Ambil Blok',     sub: 'Mencuri Ubin Huruf' },
  { id: '05_kalah',      file: 'tuyul_05_kalah.png',      title: '5. Kalah',          sub: 'Tumbang / KO' },
];

// Quiet, clean matte cardstock sheet (calibrated so face stays smooth while paper fibres & tooth clearly read)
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
// Organic Bezier helpers (shape units, y UP)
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

// Smooth tapered cartoon limb as ONE unified closed path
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

// Smooth chibi leg + rounded bare foot drawn as ONE unified cardstock piece (zero harsh ankle crease!)
function drawChibiLegAndFoot(g, ink, hip, knee, ankle, footDir = 1, footRot = 0) {
  // Calf + ankle
  g.fillStyle = ink(PAL.skin);
  fillCurvedLimb(g, hip, knee, ankle, 0.42, 0.34, 0.28);

  // Cute rounded plump chibi foot seamlessly overlapping ankle
  g.save();
  g.translate(ankle[0], ankle[1] - 0.04);
  g.rotate(footRot);
  g.scale(footDir, 1);

  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(-0.14, 0.16);
  g.bezierCurveTo(-0.20, 0.04, -0.18, -0.10, -0.02, -0.12);
  g.bezierCurveTo(0.16, -0.13, 0.34, -0.11, 0.41, -0.04);
  g.bezierCurveTo(0.47, 0.02, 0.44, 0.11, 0.33, 0.13);
  g.bezierCurveTo(0.22, 0.15, 0.14, 0.17, 0.12, 0.24);
  g.closePath();
  g.fill();

  // Gentle short toe crease ticks
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.022;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.35, 0.03); g.lineTo(0.28, -0.03);
  g.moveTo(0.28, 0.01); g.lineTo(0.22, -0.05);
  g.moveTo(0.21, -0.01); g.lineTo(0.16, -0.06);
  g.stroke();
  g.restore();
}

// Cute soft unified cartoon open hand (ONE smooth path — no claw-like overlapping shadows!)
function drawOpenHand(g, ink, x, y, angle = 0, flip = 1, scale = 1) {
  g.save();
  g.translate(x, y);
  g.rotate(angle);
  g.scale(flip * scale, scale);

  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  // Start at wrist bottom-left -> thumb -> index -> middle -> ring/pinky -> wrist bottom-right
  g.moveTo(-0.14, -0.15);
  // Thumb curving out left
  g.bezierCurveTo(-0.22, -0.08, -0.32, 0.04, -0.26, 0.14);
  g.bezierCurveTo(-0.21, 0.21, -0.12, 0.18, -0.10, 0.11);
  // Index finger
  g.bezierCurveTo(-0.11, 0.23, -0.08, 0.34, 0.00, 0.34);
  g.bezierCurveTo(0.06, 0.34, 0.07, 0.24, 0.06, 0.18);
  // Middle finger
  g.bezierCurveTo(0.09, 0.29, 0.14, 0.35, 0.20, 0.32);
  g.bezierCurveTo(0.25, 0.29, 0.23, 0.19, 0.19, 0.13);
  // Pinky/outer finger
  g.bezierCurveTo(0.26, 0.20, 0.32, 0.21, 0.33, 0.13);
  g.bezierCurveTo(0.34, 0.04, 0.26, -0.08, 0.15, -0.15);
  g.quadraticCurveTo(0, -0.20, -0.14, -0.15);
  g.closePath();
  g.fill();

  // Delicate warm ink finger-base ticks
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.020;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.10, 0.10); g.lineTo(-0.08, 0.04);
  g.moveTo(0.06, 0.17);  g.lineTo(0.05, 0.10);
  g.moveTo(0.19, 0.13);  g.lineTo(0.16, 0.07);
  g.stroke();

  g.restore();
}

// Cute soft cupped grabbing hand (for hugging the letter block cleanly without claws!)
function drawGrabHand(g, ink, x, y, angle = 0, flip = 1) {
  g.save();
  g.translate(x, y);
  g.rotate(angle);
  g.scale(flip, 1);

  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(-0.18, -0.16);
  g.bezierCurveTo(-0.24, -0.02, -0.22, 0.16, -0.06, 0.22);
  g.bezierCurveTo(0.14, 0.26, 0.28, 0.18, 0.29, 0.06);
  g.bezierCurveTo(0.30, -0.06, 0.24, -0.18, 0.08, -0.21);
  g.quadraticCurveTo(-0.08, -0.23, -0.18, -0.16);
  g.closePath();
  g.fill();

  // Three gentle rounded finger crease lines
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.022;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.24, 0.09);  g.lineTo(0.07, 0.09);
  g.moveTo(0.25, -0.01); g.lineTo(0.08, -0.01);
  g.moveTo(0.21, -0.11); g.lineTo(0.06, -0.10);
  g.stroke();

  g.restore();
}

function drawFist(g, ink, x, y, angle = 0, flip = 1) {
  g.save();
  g.translate(x, y);
  g.rotate(angle);
  g.scale(flip, 1);

  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.ellipse(0, 0, 0.23, 0.21, 0, 0, Math.PI * 2);
  g.fill();

  // Soft knuckle & thumb fold lines
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.024;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.11, -0.01); g.quadraticCurveTo(0.01, 0.09, 0.12, 0.00);
  g.moveTo(-0.04, -0.10); g.lineTo(-0.03, 0.00);
  g.moveTo(0.05, -0.11);  g.lineTo(0.05, 0.00);
  g.stroke();

  g.restore();
}

// Pointed Tuyul ear (side = -1 left, +1 right)
// FIXED SYMMETRY: scale(side, 1) BEFORE rotate(rad) so +angle ALWAYS perks ear UP and -angle ALWAYS droops ear DOWN!
function drawEar(g, ink, hx, hy, side, upAngleDeg, scale = 1) {
  const rad = (upAngleDeg * Math.PI) / 180;
  g.save();
  g.translate(hx + side * 0.94, hy + 0.08);
  g.scale(side * scale, scale);
  g.rotate(rad);

  // Outer cardstock ear
  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(-0.22, 0.30);
  g.bezierCurveTo(0.18, 0.44, 0.72, 0.60, 1.12, 0.68);
  g.bezierCurveTo(1.20, 0.70, 1.21, 0.62, 1.14, 0.52);
  g.bezierCurveTo(0.90, 0.18, 0.68, -0.16, 0.30, -0.26);
  g.bezierCurveTo(0.05, -0.33, -0.16, -0.27, -0.26, -0.16);
  g.closePath();
  g.fill();

  // Mid inner-ear hollow (layered cut paper)
  g.fillStyle = ink(PAL.earInner);
  g.beginPath();
  g.moveTo(-0.02, 0.18);
  g.bezierCurveTo(0.24, 0.29, 0.62, 0.43, 0.88, 0.48);
  g.bezierCurveTo(0.73, 0.22, 0.55, -0.05, 0.24, -0.14);
  g.bezierCurveTo(0.08, -0.18, -0.04, -0.10, -0.06, 0.04);
  g.closePath();
  g.fill();

  // Deep inner ear shadow fold
  g.fillStyle = ink(PAL.earDeep);
  g.beginPath();
  g.moveTo(0.04, 0.08);
  g.bezierCurveTo(0.24, 0.16, 0.46, 0.23, 0.64, 0.27);
  g.bezierCurveTo(0.50, 0.14, 0.38, 0.04, 0.44, -0.04);
  g.bezierCurveTo(0.28, -0.08, 0.14, -0.06, 0.06, -0.02);
  g.bezierCurveTo(0.16, 0.03, 0.16, 0.06, 0.04, 0.08);
  g.closePath();
  g.fill();

  // Subtle printed ear ridge ink line
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.024;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.06, 0.16);
  g.quadraticCurveTo(0.38, 0.29, 0.78, 0.42);
  g.stroke();

  g.restore();
}

// Traditional Indonesian pleated slate-indigo wrapped sarong/cawat with woven Nusantara chevron print
function drawSarong(g, ink, cx, cy, { width = 1.46, height = 1.02, lean = 0, sitSpread = 0 } = {}) {
  g.save();
  g.translate(cx, cy);
  g.rotate(lean);

  const topW = width * 0.72;
  const botW = width + sitSpread * 0.45;
  const h = height;

  // Base cloth backing
  g.fillStyle = ink(PAL.sarongBase);
  fillPoly(g, [
    [-topW * 0.52, h * 0.52],
    [topW * 0.52, h * 0.52],
    [botW * 0.53, -h * 0.46],
    [0, -h * 0.52],
    [-botW * 0.53, -h * 0.46],
  ]);

  // 5 individual overlapping cut-paper pleat strips
  const pleatCount = 5;
  const tones = [PAL.sarongDark, PAL.sarongMid, PAL.sarongLight, PAL.sarongMid, PAL.sarongDark];
  for (let i = 0; i < pleatCount; i++) {
    const u0 = i / pleatCount - 0.5;
    const u1 = (i + 1) / pleatCount - 0.5;
    const overlap = 0.026;
    const tx0 = u0 * topW - (i > 0 ? overlap : 0);
    const tx1 = u1 * topW + (i < pleatCount - 1 ? overlap : 0);
    const bx0 = u0 * botW - (i > 0 ? overlap : 0);
    const bx1 = u1 * botW + (i < pleatCount - 1 ? overlap : 0);
    const yDip = i === 2 ? -0.052 : i === 1 || i === 3 ? -0.026 : 0.0;

    g.fillStyle = ink(tones[i]);
    fillPoly(g, [
      [tx0, h * 0.46],
      [tx1, h * 0.46],
      [bx1, -h * 0.46 + yDip],
      [bx0, -h * 0.46 + yDip],
    ]);

    // Printed Nusantara woven chevron motif down each pleat
    const mxTop = (tx0 + tx1) * 0.5;
    const mxBot = (bx0 + bx1) * 0.5;
    g.strokeStyle = ink(PAL.sarongWeave, 'print');
    g.lineWidth = 0.022;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    const rows = 6;
    for (let r = 0; r < rows; r++) {
      const f = 0.14 + (r / rows) * 0.72;
      const mx = mxTop + (mxBot - mxTop) * f;
      const my = h * 0.36 - f * (h * 0.78);
      const cw = 0.052;
      g.beginPath();
      g.moveTo(mx - cw, my + 0.030);
      g.lineTo(mx, my - 0.020);
      g.lineTo(mx + cw, my + 0.030);
      g.stroke();
    }

    if (i > 0) {
      g.strokeStyle = ink(PAL.sarongWeave, 'print');
      g.lineWidth = 0.022;
      g.beginPath();
      g.moveTo(tx0 + overlap * 0.5, h * 0.42);
      g.lineTo(bx0 + overlap * 0.5, -h * 0.44 + yDip);
      g.stroke();
    }
  }

  // Waistband base layer
  g.fillStyle = ink(PAL.sarongSashDark);
  g.beginPath();
  g.moveTo(-topW * 0.55, h * 0.55);
  g.quadraticCurveTo(0, h * 0.50, topW * 0.54, h * 0.54);
  g.lineTo(topW * 0.56, h * 0.30);
  g.quadraticCurveTo(0, h * 0.25, -topW * 0.57, h * 0.33);
  g.closePath();
  g.fill();

  // Diagonal wrapped sash knot fold sweeping toward right hip
  g.fillStyle = ink(PAL.sarongSash);
  g.beginPath();
  g.moveTo(-topW * 0.12, h * 0.56);
  g.bezierCurveTo(topW * 0.18, h * 0.56, topW * 0.45, h * 0.46, topW * 0.58, h * 0.24);
  g.bezierCurveTo(topW * 0.63, h * 0.10, topW * 0.66, -0.02, topW * 0.54, -0.08);
  g.bezierCurveTo(topW * 0.34, -0.05, topW * 0.08, h * 0.12, -topW * 0.16, h * 0.36);
  g.closePath();
  g.fill();

  g.strokeStyle = ink(PAL.sarongWeave, 'print');
  g.lineWidth = 0.022;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.02, h * 0.42);
  g.quadraticCurveTo(topW * 0.30, h * 0.26, topW * 0.48, 0.04);
  g.moveTo(-topW * 0.48, h * 0.44);
  g.quadraticCurveTo(-topW * 0.20, h * 0.40, -0.06, h * 0.42);
  g.stroke();

  g.restore();
}

// Big bald round Tuyul head + expressive face
function drawHead(g, ink, hx, hy, {
  tilt = 0,
  earUpL = 4,
  earUpR = 4,
  expression = 'standby',
} = {}) {
  g.save();
  g.translate(hx, hy);
  g.rotate(tilt);

  // Ears BEHIND head so head paper layer overlaps ear roots cleanly
  drawEar(g, ink, 0, 0, -1, earUpL, 1.0);
  drawEar(g, ink, 0, 0, 1, earUpR, 1.0);

  // Main bald round chibi head cardstock disc
  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(0, 1.06);
  g.bezierCurveTo(0.74, 1.06, 1.18, 0.62, 1.18, -0.02);
  g.bezierCurveTo(1.18, -0.64, 0.72, -1.04, 0, -1.04);
  g.bezierCurveTo(-0.72, -1.04, -1.18, -0.64, -1.18, -0.02);
  g.bezierCurveTo(-1.18, 0.62, -0.74, 1.06, 0, 1.06);
  g.closePath();
  g.fill();

  // Gentle warm matte top-left light tone step (printed flat, zero gloss)
  g.fillStyle = ink(PAL.skinLight, 'print');
  g.save();
  g.globalAlpha = 0.32;
  fillEllipse(g, -0.26, 0.50, 0.56, 0.28, 0.24);
  g.restore();

  // Glued cut-paper rosy coral cheeks
  const cheekColor = expression === 'marah' ? '#e55c54' : PAL.cheek;
  const cheekY = -0.32;
  g.fillStyle = ink(cheekColor);
  fillEllipse(g, -0.74, cheekY, 0.21, 0.13, 0.12);
  g.fillStyle = ink(cheekColor);
  fillEllipse(g, 0.74, cheekY, 0.21, 0.13, -0.12);

  // Cute button nose crease
  g.fillStyle = ink(PAL.nose, 'print');
  g.beginPath();
  g.moveTo(-0.14, -0.16);
  g.quadraticCurveTo(-0.07, -0.24, 0, -0.28);
  g.quadraticCurveTo(0.07, -0.24, 0.14, -0.16);
  g.quadraticCurveTo(0.05, -0.19, 0, -0.20);
  g.quadraticCurveTo(-0.05, -0.19, -0.14, -0.16);
  g.closePath();
  g.fill();
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.024;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.14, -0.17);
  g.quadraticCurveTo(0, -0.27, 0.14, -0.17);
  g.stroke();

  if (expression === 'standby') {
    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(-0.78, 0.44);
    g.quadraticCurveTo(-0.46, 0.67, -0.16, 0.48);
    g.quadraticCurveTo(-0.44, 0.51, -0.76, 0.34);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(0.16, 0.50);
    g.quadraticCurveTo(0.46, 0.72, 0.78, 0.50);
    g.quadraticCurveTo(0.48, 0.54, 0.18, 0.39);
    g.closePath();
    g.fill();

    for (const ex of [-0.46, 0.46]) {
      g.fillStyle = ink(PAL.sclera);
      fillEllipse(g, ex, 0.08, 0.31, 0.25, ex < 0 ? 0.05 : -0.05);
      g.fillStyle = ink(PAL.iris, 'print');
      fillEllipse(g, ex + 0.09, 0.07, 0.19, 0.20, 0);
      g.fillStyle = ink(PAL.sclera, 'print');
      fillEllipse(g, ex + 0.01, 0.14, 0.055, 0.055, 0);
      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.055;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(ex - 0.32, 0.14);
      g.quadraticCurveTo(ex, 0.37, ex + 0.32, 0.16);
      g.stroke();
    }

    // Cheeky smile + protruding little tooth
    g.fillStyle = ink(PAL.tooth);
    g.beginPath();
    g.moveTo(0.28, -0.58);
    g.lineTo(0.44, -0.53);
    g.bezierCurveTo(0.47, -0.69, 0.41, -0.77, 0.33, -0.75);
    g.bezierCurveTo(0.26, -0.73, 0.25, -0.65, 0.28, -0.58);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.025;
    g.beginPath();
    g.moveTo(0.28, -0.58);
    g.bezierCurveTo(0.25, -0.66, 0.27, -0.75, 0.34, -0.75);
    g.bezierCurveTo(0.42, -0.76, 0.46, -0.68, 0.44, -0.53);
    g.stroke();

    g.strokeStyle = ink(PAL.mouthLine, 'print');
    g.lineWidth = 0.045;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.48, -0.49);
    g.bezierCurveTo(-0.22, -0.72, 0.28, -0.70, 0.56, -0.43);
    g.stroke();
    g.lineWidth = 0.032;
    g.beginPath();
    g.moveTo(-0.52, -0.45); g.lineTo(-0.44, -0.53);
    g.moveTo(0.51, -0.39);  g.lineTo(0.60, -0.46);
    g.stroke();
  }

  else if (expression === 'marah') {
    for (const side of [-1, 1]) {
      const ex = side * 0.44;
      g.fillStyle = ink(PAL.sclera);
      g.beginPath();
      g.moveTo(ex - side * 0.26, 0.22);
      g.lineTo(ex + side * 0.30, 0.30);
      g.quadraticCurveTo(ex + side * 0.33, -0.08, ex, -0.12);
      g.quadraticCurveTo(ex - side * 0.29, -0.08, ex - side * 0.26, 0.22);
      g.closePath();
      g.fill();

      g.fillStyle = ink(PAL.iris, 'print');
      fillEllipse(g, ex - side * 0.02, 0.06, 0.16, 0.17, 0);
      g.fillStyle = ink(PAL.irisDeep, 'print');
      fillEllipse(g, ex - side * 0.02, 0.06, 0.08, 0.09, 0);
      g.fillStyle = ink(PAL.sclera, 'print');
      fillEllipse(g, ex - side * 0.08, 0.11, 0.045, 0.045, 0);

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.06;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(ex - side * 0.30, 0.16);
      g.lineTo(ex + side * 0.32, 0.31);
      g.stroke();
    }

    // Thick angry furrowed V-eyebrows
    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(-0.82, 0.48); g.lineTo(-0.10, 0.26); g.lineTo(-0.14, 0.12); g.lineTo(-0.84, 0.34);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(0.82, 0.48); g.lineTo(0.10, 0.26); g.lineTo(0.14, 0.12); g.lineTo(0.84, 0.34);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.028;
    g.beginPath();
    g.moveTo(-0.05, 0.24); g.lineTo(-0.07, 0.40);
    g.moveTo(0.05, 0.24);  g.lineTo(0.07, 0.40);
    g.stroke();

    // Open snarling mouth with fangs
    g.fillStyle = ink(PAL.mouthDark);
    g.beginPath();
    g.moveTo(-0.44, -0.46);
    g.quadraticCurveTo(0, -0.34, 0.44, -0.46);
    g.bezierCurveTo(0.48, -0.76, 0.26, -0.84, 0, -0.82);
    g.bezierCurveTo(-0.26, -0.84, -0.48, -0.76, -0.44, -0.46);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.tongue, 'print');
    fillEllipse(g, 0, -0.73, 0.24, 0.11, 0);

    g.fillStyle = ink(PAL.tooth);
    fillPoly(g, [[-0.28, -0.42], [-0.12, -0.41], [-0.20, -0.58]]);
    g.fillStyle = ink(PAL.tooth);
    fillPoly(g, [[0.14, -0.41], [0.32, -0.43], [0.24, -0.60]]);

    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.036;
    g.beginPath();
    g.moveTo(-0.44, -0.46);
    g.quadraticCurveTo(0, -0.34, 0.44, -0.46);
    g.bezierCurveTo(0.48, -0.76, 0.26, -0.84, 0, -0.82);
    g.bezierCurveTo(-0.26, -0.84, -0.48, -0.76, -0.44, -0.46);
    g.stroke();
  }

  else if (expression === 'kesakitan') {
    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(-0.78, 0.34);
    g.quadraticCurveTo(-0.42, 0.46, -0.14, 0.62);
    g.lineTo(-0.18, 0.48);
    g.quadraticCurveTo(-0.46, 0.34, -0.76, 0.22);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(0.78, 0.34);
    g.quadraticCurveTo(0.42, 0.46, 0.14, 0.62);
    g.lineTo(0.18, 0.48);
    g.quadraticCurveTo(0.46, 0.34, 0.76, 0.22);
    g.closePath();
    g.fill();

    // Crisp unobstructed "> <" wincing eyes
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.075;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.beginPath();
    g.moveTo(-0.66, 0.23); g.lineTo(-0.24, 0.06); g.lineTo(-0.66, -0.10);
    g.moveTo(0.66, 0.23);  g.lineTo(0.24, 0.06);  g.lineTo(0.66, -0.10);
    g.stroke();

    // Small comic teardrop / sweat bead at cheek corner (print-only cute cartoon hurt cue!)
    g.fillStyle = ink('#a8cbe0');
    g.beginPath();
    g.moveTo(-0.76, 0.02);
    g.bezierCurveTo(-0.90, -0.06, -0.92, -0.18, -0.81, -0.20);
    g.bezierCurveTo(-0.72, -0.21, -0.70, -0.10, -0.76, 0.02);
    g.closePath();
    g.fill();

    // Wavy grimacing "ouch!" mouth
    g.fillStyle = ink(PAL.mouthDark);
    g.beginPath();
    g.moveTo(-0.42, -0.58);
    g.bezierCurveTo(-0.24, -0.38, -0.06, -0.48, 0, -0.44);
    g.bezierCurveTo(0.06, -0.48, 0.24, -0.38, 0.42, -0.58);
    g.bezierCurveTo(0.46, -0.78, 0.20, -0.82, 0, -0.74);
    g.bezierCurveTo(-0.20, -0.82, -0.46, -0.78, -0.42, -0.58);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.tooth);
    fillRoundRect(g, 0.14, -0.59, 0.15, 0.14, 0.05);

    g.fillStyle = ink(PAL.tongue, 'print');
    fillEllipse(g, 0, -0.70, 0.18, 0.08, 0);

    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.036;
    g.beginPath();
    g.moveTo(-0.42, -0.58);
    g.bezierCurveTo(-0.24, -0.38, -0.06, -0.48, 0, -0.44);
    g.bezierCurveTo(0.06, -0.48, 0.24, -0.38, 0.42, -0.58);
    g.bezierCurveTo(0.46, -0.78, 0.20, -0.82, 0, -0.74);
    g.bezierCurveTo(-0.20, -0.82, -0.46, -0.78, -0.42, -0.58);
    g.stroke();
  }

  else if (expression === 'ambil_blok') {
    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(-0.78, 0.48);
    g.quadraticCurveTo(-0.44, 0.72, -0.14, 0.48);
    g.quadraticCurveTo(-0.44, 0.56, -0.76, 0.38);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(0.14, 0.48);
    g.quadraticCurveTo(0.46, 0.72, 0.78, 0.46);
    g.quadraticCurveTo(0.46, 0.55, 0.16, 0.37);
    g.closePath();
    g.fill();

    for (const ex of [-0.46, 0.46]) {
      g.fillStyle = ink(PAL.sclera);
      fillEllipse(g, ex, 0.09, 0.32, 0.27, 0);
      g.fillStyle = ink(PAL.iris, 'print');
      fillEllipse(g, ex - 0.11, 0.09, 0.18, 0.19, 0);
      g.fillStyle = ink(PAL.sclera, 'print');
      fillEllipse(g, ex - 0.16, 0.16, 0.055, 0.055, 0);
      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.055;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(ex - 0.33, 0.14);
      g.quadraticCurveTo(ex, 0.40, ex + 0.33, 0.14);
      g.stroke();
    }

    g.fillStyle = ink(PAL.tooth);
    g.beginPath();
    g.moveTo(0.28, -0.56);
    g.lineTo(0.46, -0.50);
    g.bezierCurveTo(0.48, -0.68, 0.42, -0.77, 0.33, -0.75);
    g.bezierCurveTo(0.26, -0.73, 0.25, -0.64, 0.28, -0.56);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.025;
    g.beginPath();
    g.moveTo(0.28, -0.56);
    g.bezierCurveTo(0.25, -0.65, 0.27, -0.75, 0.34, -0.75);
    g.bezierCurveTo(0.42, -0.76, 0.47, -0.67, 0.46, -0.50);
    g.stroke();

    g.strokeStyle = ink(PAL.mouthLine, 'print');
    g.lineWidth = 0.048;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.56, -0.44);
    g.bezierCurveTo(-0.24, -0.75, 0.30, -0.72, 0.62, -0.39);
    g.stroke();
    g.lineWidth = 0.032;
    g.beginPath();
    g.moveTo(-0.60, -0.40); g.lineTo(-0.51, -0.48);
    g.moveTo(0.56, -0.35);  g.lineTo(0.66, -0.43);
    g.stroke();
  }

  else if (expression === 'kalah') {
    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(-0.76, 0.36);
    g.quadraticCurveTo(-0.46, 0.42, -0.18, 0.56);
    g.lineTo(-0.22, 0.44);
    g.quadraticCurveTo(-0.48, 0.32, -0.74, 0.26);
    g.closePath();
    g.fill();

    g.fillStyle = ink(PAL.brow);
    g.beginPath();
    g.moveTo(0.76, 0.36);
    g.quadraticCurveTo(0.46, 0.42, 0.18, 0.56);
    g.lineTo(0.22, 0.44);
    g.quadraticCurveTo(0.48, 0.32, 0.74, 0.26);
    g.closePath();
    g.fill();

    for (const side of [-1, 1]) {
      const ex = side * 0.46;
      g.fillStyle = ink(PAL.sclera);
      fillEllipse(g, ex, 0.06, 0.30, 0.28, 0);

      g.strokeStyle = ink(PAL.irisDeep, 'print');
      g.lineWidth = 0.046;
      g.lineCap = 'round';
      g.beginPath();
      const turns = 2.4;
      for (let i = 0; i <= 48; i++) {
        const t = i / 48;
        const a = t * Math.PI * 2 * turns * side;
        const rad = t * 0.22;
        const sx = ex + Math.cos(a) * rad;
        const sy = 0.06 + Math.sin(a) * rad;
        if (i === 0) g.moveTo(sx, sy);
        else g.lineTo(sx, sy);
      }
      g.stroke();

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.036;
      g.beginPath();
      g.ellipse(ex, 0.06, 0.30, 0.28, 0, 0, Math.PI * 2);
      g.stroke();
    }

    g.fillStyle = ink(PAL.tongue);
    g.beginPath();
    g.moveTo(0.06, -0.58);
    g.bezierCurveTo(0.08, -0.84, 0.32, -0.88, 0.36, -0.68);
    g.bezierCurveTo(0.38, -0.58, 0.26, -0.54, 0.06, -0.58);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.025;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0.06, -0.58);
    g.bezierCurveTo(0.08, -0.84, 0.32, -0.88, 0.36, -0.68);
    g.moveTo(0.20, -0.60);
    g.lineTo(0.23, -0.74);
    g.stroke();

    g.strokeStyle = ink(PAL.mouthLine, 'print');
    g.lineWidth = 0.044;
    g.beginPath();
    g.moveTo(-0.42, -0.56);
    g.bezierCurveTo(-0.22, -0.48, -0.08, -0.64, 0.12, -0.56);
    g.bezierCurveTo(0.26, -0.50, 0.36, -0.60, 0.44, -0.54);
    g.stroke();
  }

  g.restore();
}

// Chunky blank cream cardstock letter tile block with dark warm wood rim (Pose 4)
function drawLetterBlock(g, ink, x, y, angle = 0.07) {
  g.save();
  g.translate(x, y);
  g.rotate(angle);

  g.fillStyle = ink(PAL.tileRim);
  fillRoundRect(g, -0.68, -0.66, 1.36, 1.32, 0.22);

  g.fillStyle = ink(PAL.tileFace);
  fillRoundRect(g, -0.56, -0.54, 1.12, 1.08, 0.15);

  g.strokeStyle = ink(PAL.tileInner, 'print');
  g.lineWidth = 0.032;
  g.beginPath();
  if (g.roundRect) g.roundRect(-0.45, -0.44, 0.90, 0.88, 0.10);
  else g.rect(-0.45, -0.44, 0.90, 0.88);
  g.stroke();

  g.fillStyle = ink(PAL.tileRim, 'print');
  g.save();
  g.globalAlpha = 0.25;
  for (const [dx, dy] of [[-0.37, 0.36], [0.37, 0.36], [-0.37, -0.36], [0.37, -0.36]]) {
    fillEllipse(g, dx, dy, 0.03, 0.03);
  }
  g.restore();

  g.restore();
}

// Real cut holes for closed negative-space pockets (like arm-on-hip triangle!)
function getPoseHoles(poseId) {
  if (poseId === '01_standby') {
    // Clean rounded triangle cutout between bent left elbow and torso waist
    return [[
      [-0.64, 2.08],
      [-0.86, 1.94],
      [-0.78, 1.74],
      [-0.62, 1.74],
    ]];
  }
  return null;
}

// ---------------------------------------------------------------------------
// 5 POSE DEFINITIONS (y UP, standing feet near y = 0.24)
// ---------------------------------------------------------------------------

function drawPose(poseId) {
  return (g, ink) => {
    if (poseId === '01_standby') {
      // Smooth chibi legs & feet
      drawChibiLegAndFoot(g, ink, [-0.36, 1.12], [-0.46, 0.72], [-0.52, 0.36], -1, 0.02);
      drawChibiLegAndFoot(g, ink, [0.36, 1.12],  [0.46, 0.72],  [0.52, 0.36],  1, -0.02);

      // Left arm bent confidently on hip (leaves a crisp cut-paper hole between elbow and waist!)
      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [-0.54, 2.28], [-1.18, 1.98], [-0.66, 1.56], 0.30, 0.26, 0.23);
      drawFist(g, ink, -0.62, 1.56, 0.2, -1);

      // Right arm raised playfully gesturing
      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [0.54, 2.26], [0.98, 1.84], [1.34, 2.22], 0.30, 0.26, 0.22);
      drawOpenHand(g, ink, 1.42, 2.34, -0.35, 1, 0.96);

      // Torso
      g.fillStyle = ink(PAL.skin);
      g.beginPath();
      g.moveTo(-0.56, 2.46);
      g.bezierCurveTo(-0.62, 2.08, -0.64, 1.72, -0.58, 1.44);
      g.lineTo(0.58, 1.44);
      g.bezierCurveTo(0.64, 1.72, 0.62, 2.08, 0.56, 2.46);
      g.closePath();
      g.fill();

      // Layered pleated indigo sarong
      drawSarong(g, ink, 0, 1.24, { width: 1.48, height: 1.04 });

      // Head on top with happily perked ears (+5 deg)
      drawHead(g, ink, 0, 3.36, { tilt: 0.02, earUpL: 5, earUpR: 5, expression: 'standby' });
    }

    else if (poseId === '02_marah') {
      // Wide angry stomping stance
      drawChibiLegAndFoot(g, ink, [-0.38, 1.14], [-0.66, 0.74], [-0.74, 0.36], -1, 0.04);
      drawChibiLegAndFoot(g, ink, [0.38, 1.14],  [0.68, 0.78],  [0.66, 0.44],  1, -0.14);

      // Torso leaning tense
      g.fillStyle = ink(PAL.skin);
      g.beginPath();
      g.moveTo(-0.60, 2.38);
      g.bezierCurveTo(-0.68, 2.02, -0.68, 1.66, -0.60, 1.40);
      g.lineTo(0.60, 1.40);
      g.bezierCurveTo(0.68, 1.66, 0.68, 2.02, 0.60, 2.38);
      g.closePath();
      g.fill();

      drawSarong(g, ink, 0, 1.20, { width: 1.54, height: 1.02, lean: -0.02 });

      // Tense angry raised clenched fists
      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [-0.56, 2.18], [-1.18, 1.88], [-1.22, 2.18], 0.32, 0.28, 0.24);
      drawFist(g, ink, -1.24, 2.28, 0.25, -1);

      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [0.56, 2.18], [1.18, 1.88], [1.22, 2.18], 0.32, 0.28, 0.24);
      drawFist(g, ink, 1.24, 2.28, -0.25, 1);

      // Head lowered & glaring, ears pinned sharply BACK/DOWN (-18 deg!)
      drawHead(g, ink, 0, 3.24, { tilt: -0.03, earUpL: -18, earUpR: -18, expression: 'marah' });
    }

    else if (poseId === '03_kesakitan') {
      // Recoiling off-balance: left foot bracing, right leg kicked up!
      drawChibiLegAndFoot(g, ink, [-0.32, 1.14], [-0.52, 0.72], [-0.58, 0.36], -1, 0.06);
      drawChibiLegAndFoot(g, ink, [0.40, 1.14],  [0.78, 0.86],  [1.02, 0.64],  1, -0.38);

      // Torso arched backward from impact
      g.fillStyle = ink(PAL.skin);
      g.beginPath();
      g.moveTo(-0.62, 2.40);
      g.bezierCurveTo(-0.68, 2.02, -0.58, 1.66, -0.52, 1.38);
      g.lineTo(0.62, 1.44);
      g.bezierCurveTo(0.66, 1.74, 0.56, 2.10, 0.50, 2.46);
      g.closePath();
      g.fill();

      drawSarong(g, ink, 0.04, 1.24, { width: 1.48, height: 1.00, lean: -0.10 });

      // Head jolted backward & tilted, ears drooped DOWN sharply (-32 deg!)
      drawHead(g, ink, -0.06, 3.30, { tilt: 0.13, earUpL: -32, earUpR: -30, expression: 'kesakitan' });

      // Left arm thrown outward/down-sideways in shock (clear gap below drooping ear — zero enclosed pocket!),
      // right arm clutching sore belly tightly (no empty elbow pocket!)
      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [-0.58, 2.22], [-1.18, 1.90], [-1.50, 2.14], 0.30, 0.26, 0.22);
      drawOpenHand(g, ink, -1.62, 2.22, 0.72, -1, 0.96);

      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [0.50, 2.24], [0.80, 1.92], [0.42, 1.72], 0.30, 0.27, 0.23);
      drawGrabHand(g, ink, 0.32, 1.72, 0.14, -1);
    }

    else if (poseId === '04_ambil_blok') {
      // Sneaky tiptoe scampering stride with cute chunky legs
      drawChibiLegAndFoot(g, ink, [-0.34, 1.14], [-0.66, 0.78], [-0.84, 0.38], -1, 0.16);
      drawChibiLegAndFoot(g, ink, [0.36, 1.14],  [0.68, 0.80],  [0.86, 0.44],  1, -0.20);

      // Slightly crouched sneaky torso
      g.fillStyle = ink(PAL.skin);
      g.beginPath();
      g.moveTo(-0.56, 2.40);
      g.bezierCurveTo(-0.62, 2.04, -0.62, 1.68, -0.56, 1.40);
      g.lineTo(0.56, 1.40);
      g.bezierCurveTo(0.62, 1.68, 0.62, 2.04, 0.56, 2.40);
      g.closePath();
      g.fill();

      drawSarong(g, ink, 0, 1.24, { width: 1.50, height: 1.02, lean: 0.04 });

      // Head leaning cheekily forward, wide alert ears (+9 deg)
      drawHead(g, ink, 0.04, 3.34, { tilt: -0.05, earUpL: 9, earUpR: 7, expression: 'ambil_blok' });

      // Chunky blank cream cardstock letter tile block hugged tightly in front of chest!
      drawLetterBlock(g, ink, 0.04, 1.88, 0.07);

      // Both arms & soft cupped grabbing hands gripping the left & right edges of the stolen block
      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [-0.58, 2.18], [-0.94, 1.94], [-0.62, 1.84], 0.30, 0.27, 0.23);
      drawGrabHand(g, ink, -0.54, 1.84, 0.12, 1);

      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [0.60, 2.24], [0.96, 2.04], [0.66, 2.00], 0.30, 0.27, 0.23);
      drawGrabHand(g, ink, 0.58, 2.00, -0.10, -1);
    }

    else if (poseId === '05_kalah') {
      // Slumped defeated sitting flat on the ground, splayed cute bare legs & feet resting weakly outward
      drawChibiLegAndFoot(g, ink, [-0.46, 0.86], [-0.90, 0.62], [-1.24, 0.44], -1, -0.34);
      drawChibiLegAndFoot(g, ink, [0.46, 0.86],  [0.90, 0.62],  [1.24, 0.44],  1, 0.34);

      // Slumped sitting torso
      g.fillStyle = ink(PAL.skin);
      g.beginPath();
      g.moveTo(-0.56, 1.86);
      g.bezierCurveTo(-0.68, 1.48, -0.72, 1.12, -0.64, 0.82);
      g.lineTo(0.64, 0.82);
      g.bezierCurveTo(0.72, 1.12, 0.68, 1.48, 0.56, 1.86);
      g.closePath();
      g.fill();

      // Spread pleated sarong resting flat on ground
      drawSarong(g, ink, 0, 0.84, { width: 1.56, height: 0.94, sitSpread: 0.65 });

      // Both limp arms tucked naturally over thighs/lap (zero awkward enclosed white holes!)
      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [-0.54, 1.72], [-0.74, 1.24], [-0.66, 0.72], 0.30, 0.26, 0.22);
      drawGrabHand(g, ink, -0.66, 0.60, -1.25, 1);

      g.fillStyle = ink(PAL.skin);
      fillCurvedLimb(g, [0.54, 1.72], [0.74, 1.24], [0.66, 0.72], 0.30, 0.26, 0.22);
      drawGrabHand(g, ink, 0.66, 0.60, 1.25, -1);

      // Head lolling heavily to one side with completely WILTED DROOPING EARS (-42 deg!) & spiral KO eyes!
      drawHead(g, ink, 0.06, 2.74, { tilt: -0.14, earUpL: -42, earUpR: -44, expression: 'kalah' });
    }
  };
}

/**
 * Render one Tuyul pose into a crisp 1024x1024 transparent PNG canvas using paperkit-2d.js.
 */
export function renderTuyulPose(poseId, { outSize = 1024, seed = 101 } = {}) {
  const sheet = getCardstockSheet();
  const drawFn = drawPose(poseId);
  const holes = getPoseHoles(poseId);

  const [pts, basePaint] = P2.drawnPiece(drawFn, {
    w: 5.4,
    h: 5.0,
    res: 140,
    simplify: 0.42,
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
    name: `tuyul_${poseId}`,
  });

  const cutPts = P2.roughen(pts, P2.rng(seed), { amp: 0.004, step: 0.06, keepBase: false });

  const card = P2.printCard(cutPts, {
    pxPerUnit: 205,
    sheet,
    seed,
    tooth: 0.22,
    holes,
    paint(P) {
      basePaint(P);
      // Quiet fine cardstock paper feel (not heavy felt/cork blotch!)
      P.felt(0.16);
      P.innerShade('#4a2814', { dx: 0.014, dy: -0.020, blurPx: 12, alpha: 0.18 });
      // Signature papercraft cut edge: crisp thin dark warm-brown line + lit-side pale highlight ONLY on upper-left edges
      P.rim({
        width: 0.046,
        dark: PAL.ink,
        darkWidth: 0.036,
        color: PAL.lip,
        light: [-0.55, 0.83],
        wobble: 0.16,
        alpha: 0.96,
      });
    },
  });

  // Unified 1024x1024 transparent sprite frame with shared world scale & baseline
  const out = document.createElement('canvas');
  out.width = outSize;
  out.height = outSize;
  const g = out.getContext('2d');

  const scalePx = outSize / 5.25;
  const drawW = card.box.w * scalePx;
  const drawH = card.box.h * scalePx;
  const dx = outSize * 0.5 + card.box.x0 * scalePx;
  const dy = outSize - 46 - card.box.y1 * scalePx;

  g.imageSmoothingEnabled = true;
  g.imageSmoothingQuality = 'high';
  g.drawImage(card.canvas, dx, dy, drawW, drawH);

  return { canvas: out, rawCard: card, pts: cutPts };
}

/**
 * Render all 5 poses side-by-side on a matte muted paper-blue presentation board (2560 x 820).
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
  g.fillText('TUYUL PAPERCRAFT — 5 GAYA ASET (DIE-CUT CARDSTOCK)', W / 2, 58);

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
