// Genderuwo Papercraft 5-Pose Asset Generator (built with papercraft / paperkit-2d.js)
// Same family as tuyul_papercraft.js: quiet matte cardstock, warm dark-brown cut edge,
// top-left lit lip, consistent baseline (y = 938 px in 1024x1024), ~1.4x Tuyul height.

import * as P2 from '/papercraft-lib/paperkit-2d.js';

export const PAL = {
  fur: '#6e5a4c',
  furLight: '#887261',
  furMid: '#7a6556',
  furDark: '#514035',
  face: '#cfae8c',
  faceLight: '#dec1a2',
  faceShade: '#b89472',
  lid: '#b99675',
  cheek: '#e0746a',
  nose: '#9c785c',
  eyeWhite: '#fcf7eb',
  amber: '#f2b33d',
  amberDeep: '#c8801c',
  pupil: '#2f1c14',
  brow: '#463328',
  mouthDark: '#522626',
  tongue: '#df7b78',
  tooth: '#fcf7ea',
  sarong: '#7b3a46',
  sarongLight: '#9c505e',
  sarongDark: '#59242f',
  belt: '#dca642',
  beltDark: '#b37e24',
  beltLight: '#f0c86d',
  leaf: '#749c4c',
  leafLight: '#96bf6c',
  leafDark: '#507232',
  brass: '#dca642',
  brassLight: '#f2cb72',
  brassDark: '#aa7722',
  shackle: '#9c7c48',
  ink: '#3a2419',
  lip: '#fff5e0',
};

export const POSES = [
  { id: '01_standby', file: 'genderuwo_01_standby.png', title: '1. Standby',  sub: 'Berdiri, Gembok di Tangan' },
  { id: '02_serang',  file: 'genderuwo_02_serang.png',  title: '2. Serang',   sub: 'Memukul dengan Kepalan' },
  { id: '03_kena',    file: 'genderuwo_03_kena.png',    title: '3. Kena',     sub: 'Kesakitan, Bulu Berdiri' },
  { id: '04_jurus',   file: 'genderuwo_04_jurus.png',   title: '4. Jurus',    sub: 'Angkat Gembok (Kunci 2 Ubin)' },
  { id: '05_kalah',   file: 'genderuwo_05_kalah.png',   title: '5. Kalah',    sub: 'Duduk Lemas, Mata Berputar' },
];

// Shared quiet matte cardstock sheet (identical parameters to tuyul_papercraft.js)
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
// Organic Bezier & Scalloped Fur Helpers (world units: feet at y = 0, top ~5.9)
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

// Scalloped rounded fur blob (wavy cloud-like tufts around an ellipse — soft, never spiky!)
function fillScallopedBlob(g, cx, cy, rx, ry, {
  lobes = 14,
  bump = 0.22,
  phase = 0,
  a0 = 0,
  a1 = Math.PI * 2,
  spike = 0, // 0 = round friendly lobes; >0 (kena pose) = puffed-up shocked tufts
} = {}) {
  const full = Math.abs(a1 - a0) >= Math.PI * 2 - 0.01;
  const pts = [];
  const N = lobes * 10;
  for (let i = 0; i <= N; i++) {
    const t = i / N;
    const a = a0 + (a1 - a0) * t;
    const wave = Math.abs(Math.sin(t * lobes * Math.PI + phase));
    const shaped = spike > 0 ? Math.pow(wave, 1 - spike * 0.45) : Math.pow(wave, 0.72);
    const varr = 0.88 + 0.24 * Math.sin(a * 3.0 + phase * 1.7);
    const rAdd = bump * varr * shaped;
    const px = cx + Math.cos(a) * (rx + rAdd);
    const py = cy + Math.sin(a) * (ry + rAdd * 0.92);
    pts.push([px, py]);
  }
  g.beginPath();
  if (!full) g.moveTo(cx, cy);
  pts.forEach(([x, y], i) => (i === 0 && full ? g.moveTo(x, y) : g.lineTo(x, y)));
  g.closePath();
  g.fill();
}

// Scalloped fur limb as ONE unified closed path (fast + zero artificial inner overlap shadows!)
function fillFurLimb(g, p0, p1, p2, w0, w1, w2, { puff = 0.14, tufts = 6, shocked = false } = {}) {
  const steps = Math.max(24, tufts * 6);
  const L = [], R = [];
  const amp = shocked ? puff * 1.45 : puff;
  for (let i = 0; i <= steps; i++) {
    const t = i / steps, mt = 1 - t;
    const x = mt * mt * p0[0] + 2 * mt * t * p1[0] + t * t * p2[0];
    const y = mt * mt * p0[1] + 2 * mt * t * p1[1] + t * t * p2[1];
    const dx = 2 * mt * (p1[0] - p0[0]) + 2 * t * (p2[0] - p1[0]);
    const dy = 2 * mt * (p1[1] - p0[1]) + 2 * t * (p2[1] - p1[1]);
    const dl = Math.hypot(dx, dy) || 1;
    const baseW = (mt * mt * w0 + 2 * mt * t * w1 + t * t * w2) * 0.5;
    const env = Math.sin(t * Math.PI); // taper scallops cleanly near joints
    const waveL = Math.pow(Math.abs(Math.sin(t * tufts * Math.PI)), shocked ? 0.55 : 0.72);
    const waveR = Math.pow(Math.abs(Math.sin(t * tufts * Math.PI + 0.9)), shocked ? 0.55 : 0.72);
    const wL = baseW + amp * env * waveL;
    const wR = baseW + amp * 0.85 * env * waveR;
    L.push([x - (dy / dl) * wL, y + (dx / dl) * wL]);
    R.push([x + (dy / dl) * wR, y - (dx / dl) * wR]);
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

// Short subtle printed fur texture ticks (quiet paper ink marks, not cluttered)
function strokeFurTicks(g, ink, points) {
  g.strokeStyle = ink(PAL.furDark, 'print');
  g.lineWidth = 0.032;
  g.lineCap = 'round';
  g.beginPath();
  for (const [x, y, ang, len] of points) {
    g.moveTo(x, y);
    g.lineTo(x + Math.cos(ang) * len, y + Math.sin(ang) * len);
  }
  g.stroke();
}

// Sturdy furry Genderuwo leg + wide soft foot (foot bottom sits cleanly at y = 0 when ankle y = 0.28)
function drawLeg(g, ink, hip, knee, ankle, { footDir = 1, footRot = 0 } = {}) {
  g.fillStyle = ink(PAL.fur);
  fillFurLimb(g, hip, knee, ankle, 0.82, 0.74, 0.68, { puff: 0.11, tufts: 3 });

  // Wide friendly foot
  g.save();
  g.translate(ankle[0], ankle[1] - 0.10);
  g.rotate(footRot);
  g.scale(footDir, 1);

  g.fillStyle = ink(PAL.fur);
  g.beginPath();
  g.moveTo(-0.34, 0.26);
  g.bezierCurveTo(-0.46, 0.08, -0.44, -0.18, -0.14, -0.18);
  g.bezierCurveTo(0.20, -0.18, 0.54, -0.16, 0.64, -0.02);
  g.bezierCurveTo(0.70, 0.10, 0.56, 0.24, 0.34, 0.26);
  g.closePath();
  g.fill();

  // Pale oval toe pad
  g.fillStyle = ink(PAL.face);
  fillEllipse(g, 0.14, 0.02, 0.42, 0.15, 0);

  // Subtle toe lines
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.032;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.38, 0.08); g.lineTo(0.32, -0.04);
  g.moveTo(0.22, 0.09); g.lineTo(0.18, -0.05);
  g.restore();
}

// Big gentle Genderuwo fist + gold wrist band
function drawFist(g, ink, x, y, { rot = 0, flip = 1, scale = 1, open = false } = {}) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.scale(flip * scale, scale);

  // Wrist rope/gold band
  g.fillStyle = ink(PAL.belt);
  fillRoundRect(g, -0.44, 0.32, 0.88, 0.22, 0.09);
  g.strokeStyle = ink(PAL.beltDark, 'print');
  g.lineWidth = 0.03;
  g.beginPath();
  g.moveTo(-0.40, 0.43); g.lineTo(0.40, 0.43);
  g.stroke();

  // Fur cuff behind fist
  g.fillStyle = ink(PAL.fur);
  fillEllipse(g, 0, -0.02, 0.58, 0.50, 0);

  // Big soft pale palm/knuckle pad
  g.fillStyle = ink(PAL.face);
  fillEllipse(g, 0.02, -0.04, 0.47, 0.39, 0);

  // Thumb
  g.fillStyle = ink(PAL.face);
  fillEllipse(g, -0.40, 0.06, 0.18, 0.22, -0.32);

  // Soft printed knuckle creases
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.034;
  g.lineCap = 'round';
  g.beginPath();
  if (open) {
    g.moveTo(-0.22, -0.30); g.lineTo(-0.18, -0.08);
    g.moveTo(0.02, -0.34);  g.lineTo(0.02, -0.10);
    g.moveTo(0.24, -0.28);  g.lineTo(0.20, -0.08);
  } else {
    g.moveTo(-0.20, -0.32); g.lineTo(-0.18, -0.06);
    g.moveTo(0.02, -0.34);  g.lineTo(0.02, -0.06);
    g.moveTo(0.24, -0.30);  g.lineTo(0.20, -0.06);
    g.moveTo(-0.30, 0.12);  g.quadraticCurveTo(-0.22, -0.04, -0.34, -0.12);
  }
  g.stroke();

  g.restore();
}

// Old brass padlock (Genderuwo's signature prop for locking 2 tiles)
function drawPadlock(g, ink, x, y, { rot = 0, scale = 1, glow = false } = {}) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.scale(scale, scale);

  // Optional soft paper halo ring behind lock during jurus
  if (glow) {
    g.fillStyle = ink('#f6dc8a');
    fillEllipse(g, 0, 0.06, 0.88, 0.96, 0);
  }

  // Thick solid U-shackle (solid filled outer arc + warm shadow recess inside so it stays sturdy paper)
  g.fillStyle = ink(PAL.shackle);
  g.beginPath();
  g.arc(0, 0.42, 0.42, 0, Math.PI, false);
  g.lineTo(-0.42, 0.18);
  g.lineTo(0.42, 0.18);
  g.closePath();
  g.fill();

  // Inner shackle recess printed dark-warm (gives U-hoop read without fragile thin cutout)
  g.fillStyle = ink(PAL.furDark, 'print');
  g.beginPath();
  g.arc(0, 0.40, 0.22, 0, Math.PI, false);
  g.lineTo(-0.22, 0.22);
  g.lineTo(0.22, 0.22);
  g.closePath();
  g.fill();

  // Brass padlock body
  g.fillStyle = ink(PAL.brass);
  fillRoundRect(g, -0.54, -0.58, 1.08, 0.90, 0.14);

  // Horizontal brass reinforcement bands
  g.fillStyle = ink(PAL.brassLight);
  fillRoundRect(g, -0.50, 0.10, 1.00, 0.14, 0.05);
  fillRoundRect(g, -0.50, -0.48, 1.00, 0.14, 0.05);

  // Rivet dots
  g.fillStyle = ink(PAL.brassLight);
  fillEllipse(g, -0.35, -0.12, 0.06, 0.06);
  fillEllipse(g, 0.35, -0.12, 0.06, 0.06);

  // Keyhole (warm dark ink)
  g.fillStyle = ink(PAL.ink);
  fillEllipse(g, 0, -0.06, 0.11, 0.11);
  fillPoly(g, [[-0.06, -0.08], [0.06, -0.08], [0.10, -0.34], [-0.10, -0.34]]);

  // Crisp printed outline details
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.032;
  g.beginPath();
  if (g.roundRect) g.roundRect(-0.54, -0.58, 1.08, 0.90, 0.14);
  else g.rect(-0.54, -0.58, 1.08, 0.90);
  g.stroke();

  g.restore();
}

// Big shaggy body + checked red sarong + gold belt with hanging knot tail
function drawBody(g, ink, cx, cy, { lean = 0, sitSpread = 0, shocked = false } = {}) {
  g.save();
  g.translate(cx, cy);
  g.rotate(lean);

  const rx = 1.66 + sitSpread * 0.22;
  const ry = 1.62 - sitSpread * 0.18;

  // Main furry torso silhouette with soft rounded scallops
  g.fillStyle = ink(PAL.fur);
  fillScallopedBlob(g, 0, 0.08, rx, ry, {
    lobes: 16,
    bump: shocked ? 0.28 : 0.18,
    phase: 0.4,
    spike: shocked ? 0.35 : 0,
  });

  // Chest oval fluff patch (signature cute belly/chest detail from concept)
  g.fillStyle = ink(PAL.furLight);
  fillEllipse(g, 0, 0.38, 0.92, 0.78, 0);

  // Subtle fur ticks on chest & shoulders
  strokeFurTicks(g, ink, [
    [-1.15, 0.78, -1.4, 0.22],
    [-1.25, 0.28, -1.5, 0.20],
    [1.15, 0.78, -1.7, 0.22],
    [1.25, 0.28, -1.6, 0.20],
    [-0.36, 0.56, -1.57, 0.18],
    [0.36, 0.56, -1.57, 0.18],
    [0.0, 0.18, -1.57, 0.18],
  ]);

  // Checked red sarong wrapped cleanly around lower body
  const sTop = -0.34;
  const sBot = -1.52 + sitSpread * 0.18;
  const wTop = rx * 0.98;
  const wBot = rx * 0.84 + sitSpread * 0.22;

  const sarongPath = () => {
    g.beginPath();
    g.moveTo(-wTop, sTop);
    g.quadraticCurveTo(0, sTop - 0.24, wTop, sTop);
    g.bezierCurveTo(wTop * 1.02, sTop - 0.68, wBot * 0.90, sBot + 0.10, 0, sBot);
    g.bezierCurveTo(-wBot * 0.90, sBot + 0.10, -wTop * 1.02, sTop - 0.68, -wTop, sTop);
    g.closePath();
  };

  g.fillStyle = ink(PAL.sarong);
  sarongPath();
  g.fill();

  // Printed checkered pattern clipped inside sarong
  g.save();
  sarongPath();
  g.clip();
  const step = 0.40;
  g.fillStyle = ink(PAL.sarongLight, 'print');
  for (let x = -2.2; x <= 2.2; x += step) {
    g.fillRect(x, sBot - 0.2, step * 0.36, sTop - sBot + 0.5);
  }
  g.fillStyle = ink(PAL.sarongDark, 'print');
  for (let y = sBot; y <= sTop + 0.1; y += step) {
    g.fillRect(-2.2, y, 4.4, step * 0.34);
  }
  g.restore();

  // Gold belt band along sarong waist
  g.fillStyle = ink(PAL.belt);
  g.beginPath();
  g.moveTo(-wTop * 1.01, sTop + 0.10);
  g.quadraticCurveTo(0, sTop - 0.14, wTop * 1.01, sTop + 0.10);
  g.lineTo(wTop * 0.99, sTop - 0.14);
  g.quadraticCurveTo(0, sTop - 0.38, -wTop * 0.99, sTop - 0.14);
  g.closePath();
  g.fill();

  // Belt seam line
  g.strokeStyle = ink(PAL.beltDark, 'print');
  g.lineWidth = 0.028;
  g.beginPath();
  g.moveTo(-wTop * 0.94, sTop - 0.03);
  g.quadraticCurveTo(0, sTop - 0.26, wTop * 0.94, sTop - 0.03);
  g.stroke();

  // Hanging gold sash knot tail
  g.fillStyle = ink(PAL.belt);
  fillPoly(g, [
    [0.34, sTop - 0.04],
    [0.72, sTop - 0.02],
    [0.80, sTop - 0.72],
    [0.54, sTop - 0.54],
    [0.30, sTop - 0.74],
  ]);
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.026;
  g.beginPath();
  g.moveTo(0.34, sTop - 0.04);
  g.lineTo(0.30, sTop - 0.74);
  g.lineTo(0.54, sTop - 0.54);
  g.lineTo(0.80, sTop - 0.72);
  g.lineTo(0.72, sTop - 0.02);
  g.stroke();

  g.restore();
}

// Shaggy friendly head + oval pale face + big amber eyes + 2 bottom teeth + banyan leaf
function drawHead(g, ink, hx, hy, {
  tilt = 0,
  expression = 'standby',
  shocked = false,
  leafTilt = 0.42,
} = {}) {
  g.save();
  g.translate(hx, hy);
  g.rotate(tilt);

  // Outer shaggy rounded hair/mane blob
  g.fillStyle = ink(PAL.fur);
  fillScallopedBlob(g, 0, 0.12, 1.38, 1.24, {
    lobes: shocked ? 15 : 13,
    bump: shocked ? 0.34 : 0.23,
    phase: 0.2,
    spike: shocked ? 0.42 : 0,
  });

  // Layered top-crown rounded fur curls as ONE unified cardstock layer
  const curls = [
    [-0.78, 0.94, 0.34],
    [-0.36, 1.12, 0.36],
    [0.10, 1.14, 0.36],
    [0.56, 1.00, 0.34],
    [0.88, 0.74, 0.30],
  ];
  g.fillStyle = ink(PAL.furLight);
  g.beginPath();
  for (const [cx, cy, cr] of curls) {
    g.moveTo(cx + cr, cy);
    g.ellipse(cx, cy, cr, cr * 0.92, 0, 0, Math.PI * 2);
  }
  g.fill();

  // Banyan leaf tucked cheerfully in his upper-right hair!
  g.save();
  g.translate(0.72, 1.10);
  g.rotate(leafTilt);
  g.fillStyle = ink(PAL.leaf);
  g.beginPath();
  g.moveTo(-0.34, 0);
  g.bezierCurveTo(-0.18, 0.28, 0.20, 0.30, 0.48, 0.02);
  g.bezierCurveTo(0.20, -0.26, -0.18, -0.26, -0.34, 0);
  g.closePath();
  g.fill();
  g.strokeStyle = ink(PAL.leafLight, 'print');
  g.lineWidth = 0.032;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.26, 0); g.quadraticCurveTo(0.08, 0.04, 0.36, 0.02);
  g.moveTo(-0.02, 0.01); g.lineTo(0.10, 0.14);
  g.moveTo(0.04, 0.01);  g.lineTo(0.16, -0.11);
  g.stroke();
  g.restore();

  // Pale oval face mask layered cleanly on top of shaggy fur
  g.fillStyle = ink(PAL.face);
  g.beginPath();
  g.ellipse(0, -0.10, 0.98, 0.80, 0, 0, Math.PI * 2);
  g.fill();

  // Soft matte highlight on forehead
  g.fillStyle = ink(PAL.faceLight, 'print');
  g.save();
  g.globalAlpha = 0.35;
  fillEllipse(g, -0.20, 0.32, 0.44, 0.20, 0.16);
  g.restore();

  // Rosy coral-pink cheeks (one family with Tuyul!)
  g.fillStyle = ink(PAL.cheek);
  fillEllipse(g, -0.72, -0.34, 0.24, 0.15, 0.10);
  g.fillStyle = ink(PAL.cheek);
  fillEllipse(g, 0.72, -0.34, 0.24, 0.15, -0.10);

  // Broad cute oval nose
  g.fillStyle = ink(PAL.nose);
  fillEllipse(g, 0, -0.22, 0.23, 0.15, 0);
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.026;
  g.beginPath();
  g.moveTo(-0.18, -0.28);
  g.quadraticCurveTo(0, -0.39, 0.18, -0.28);
  g.stroke();

  // --- EYES + BROWS + MOUTH PER EXPRESSION ---
  if (expression === 'standby') {
    for (const side of [-1, 1]) {
      const ex = side * 0.40;
      g.fillStyle = ink(PAL.eyeWhite);
      fillEllipse(g, ex, 0.12, 0.33, 0.33, 0);
      g.fillStyle = ink(PAL.amber, 'print');
      fillEllipse(g, ex - 0.03, 0.09, 0.24, 0.25, 0);
      g.fillStyle = ink(PAL.amberDeep, 'print');
      fillEllipse(g, ex - 0.03, 0.08, 0.16, 0.17, 0);
      g.fillStyle = ink(PAL.pupil, 'print');
      fillEllipse(g, ex - 0.03, 0.08, 0.11, 0.13, 0);
      g.fillStyle = ink(PAL.eyeWhite, 'print');
      fillEllipse(g, ex - 0.11, 0.17, 0.065, 0.065, 0);

      // Heavy sleepy upper eyelid
      g.save();
      g.beginPath();
      g.ellipse(ex, 0.12, 0.34, 0.34, 0, 0, Math.PI * 2);
      g.clip();
      g.fillStyle = ink(PAL.lid);
      g.fillRect(ex - 0.42, 0.22, 0.84, 0.34);
      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.044;
      g.beginPath();
      g.moveTo(ex - 0.36, 0.22); g.lineTo(ex + 0.36, 0.22);
      g.stroke();
      g.restore();

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.034;
      g.beginPath();
      g.ellipse(ex, 0.12, 0.33, 0.33, 0, 0, Math.PI * 2);
      g.stroke();
    }

    // Thick sleepy-kind eyebrows (inner ends gently raised)
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[-0.82, 0.56], [-0.14, 0.72], [-0.18, 0.56], [-0.84, 0.42]]);
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[0.82, 0.56], [0.14, 0.72], [0.18, 0.56], [0.84, 0.42]]);

    // Friendly small underbite mouth + 2 cute bottom teeth pointing up
    drawUnderbiteMouth(g, ink, 0, -0.56, { open: 0.20, smile: true });
  }

  else if (expression === 'serang') {
    for (const side of [-1, 1]) {
      const ex = side * 0.40;
      g.fillStyle = ink(PAL.eyeWhite);
      fillEllipse(g, ex, 0.12, 0.33, 0.32, 0);
      g.fillStyle = ink(PAL.amber, 'print');
      fillEllipse(g, ex - 0.08, 0.10, 0.23, 0.24, 0);
      g.fillStyle = ink(PAL.pupil, 'print');
      fillEllipse(g, ex - 0.09, 0.10, 0.12, 0.14, 0);
      g.fillStyle = ink(PAL.eyeWhite, 'print');
      fillEllipse(g, ex - 0.15, 0.18, 0.06, 0.06, 0);

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.04;
      g.beginPath();
      g.ellipse(ex, 0.12, 0.33, 0.32, 0, 0, Math.PI * 2);
      g.stroke();
    }

    // Thick furrowed determined brows (still friendly!)
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[-0.84, 0.62], [-0.12, 0.40], [-0.16, 0.26], [-0.86, 0.46]]);
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[0.84, 0.62], [0.12, 0.40], [0.16, 0.26], [0.86, 0.46]]);

    // Open roaring mouth with 2 bottom teeth
    drawUnderbiteMouth(g, ink, 0, -0.58, { open: 0.34, smile: false });
  }

  else if (expression === 'kena') {
    // Worried raised brows
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[-0.82, 0.48], [-0.16, 0.74], [-0.20, 0.58], [-0.84, 0.34]]);
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[0.82, 0.48], [0.16, 0.74], [0.20, 0.58], [0.84, 0.34]]);

    // Crisp "> <" wincing eyes
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.082;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.beginPath();
    g.moveTo(-0.66, 0.28); g.lineTo(-0.22, 0.10); g.lineTo(-0.66, -0.08);
    g.moveTo(0.66, 0.28);  g.lineTo(0.22, 0.10);  g.lineTo(0.66, -0.08);
    g.stroke();

    // Cute sweat drop
    g.fillStyle = ink('#a8cbe0');
    g.beginPath();
    g.moveTo(-0.78, 0.06);
    g.bezierCurveTo(-0.92, -0.02, -0.94, -0.16, -0.82, -0.18);
    g.bezierCurveTo(-0.72, -0.19, -0.70, -0.08, -0.78, 0.06);
    g.closePath();
    g.fill();

    // Grimacing mouth + 2 bottom teeth
    drawUnderbiteMouth(g, ink, 0, -0.58, { open: 0.30, wavy: true });
  }

  else if (expression === 'jurus') {
    // Wide-awake excited amber eyes! (Lids lifted up!)
    for (const side of [-1, 1]) {
      const ex = side * 0.40;
      g.fillStyle = ink(PAL.eyeWhite);
      fillEllipse(g, ex, 0.14, 0.35, 0.36, 0);
      g.fillStyle = ink(PAL.amber, 'print');
      fillEllipse(g, ex, 0.14, 0.26, 0.27, 0);
      g.fillStyle = ink(PAL.amberDeep, 'print');
      fillEllipse(g, ex, 0.13, 0.17, 0.18, 0);
      g.fillStyle = ink(PAL.pupil, 'print');
      fillEllipse(g, ex, 0.13, 0.11, 0.12, 0);
      g.fillStyle = ink(PAL.eyeWhite, 'print');
      fillEllipse(g, ex - 0.10, 0.22, 0.08, 0.08, 0);
      fillEllipse(g, ex + 0.08, 0.06, 0.04, 0.04, 0);

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.042;
      g.beginPath();
      g.ellipse(ex, 0.14, 0.35, 0.36, 0, 0, Math.PI * 2);
      g.stroke();
    }

    // High excited brows
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[-0.84, 0.64], [-0.16, 0.80], [-0.18, 0.64], [-0.84, 0.50]]);
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[0.84, 0.64], [0.16, 0.80], [0.18, 0.64], [0.84, 0.50]]);

    // Big proud grin + 2 bottom teeth
    drawUnderbiteMouth(g, ink, 0, -0.54, { open: 0.32, smile: true });
  }

  else if (expression === 'kalah') {
    // Drooping brows
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[-0.80, 0.44], [-0.18, 0.64], [-0.22, 0.52], [-0.82, 0.32]]);
    g.fillStyle = ink(PAL.brow);
    fillPoly(g, [[0.80, 0.44], [0.18, 0.64], [0.22, 0.52], [0.82, 0.32]]);

    // Dizzy spiral KO eyes (matching Tuyul's KO language!)
    for (const side of [-1, 1]) {
      const ex = side * 0.40;
      g.fillStyle = ink(PAL.eyeWhite);
      fillEllipse(g, ex, 0.10, 0.33, 0.31, 0);

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.048;
      g.lineCap = 'round';
      g.beginPath();
      const turns = 2.4;
      for (let i = 0; i <= 48; i++) {
        const t = i / 48;
        const a = t * Math.PI * 2 * turns * side;
        const rad = t * 0.24;
        const sx = ex + Math.cos(a) * rad;
        const sy = 0.10 + Math.sin(a) * rad;
        if (i === 0) g.moveTo(sx, sy);
        else g.lineTo(sx, sy);
      }
      g.stroke();

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.036;
      g.beginPath();
      g.ellipse(ex, 0.10, 0.33, 0.31, 0, 0, Math.PI * 2);
      g.stroke();
    }

    // Dizzy wavy mouth + little tongue out + tiny bottom teeth
    g.fillStyle = ink(PAL.tongue);
    g.beginPath();
    g.moveTo(0.06, -0.56);
    g.bezierCurveTo(0.08, -0.82, 0.32, -0.84, 0.36, -0.64);
    g.bezierCurveTo(0.36, -0.56, 0.24, -0.52, 0.06, -0.56);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.044;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.44, -0.54);
    g.bezierCurveTo(-0.20, -0.46, -0.06, -0.62, 0.12, -0.54);
    g.bezierCurveTo(0.28, -0.48, 0.38, -0.58, 0.46, -0.52);
    g.stroke();

    // Small protruding bottom teeth
    g.fillStyle = ink(PAL.tooth);
    fillPoly(g, [[-0.30, -0.56], [-0.18, -0.54], [-0.24, -0.38]]);
    fillPoly(g, [[0.24, -0.56], [0.36, -0.54], [0.30, -0.40]]);
  }

  g.restore();
}

function drawUnderbiteMouth(g, ink, mx, my, { open = 0.22, smile = true, wavy = false } = {}) {
  g.save();
  g.translate(mx, my);

  g.fillStyle = ink(PAL.mouthDark);
  g.beginPath();
  if (wavy) {
    g.moveTo(-0.48, 0.04);
    g.bezierCurveTo(-0.24, 0.18, -0.06, 0.08, 0, 0.12);
    g.bezierCurveTo(0.06, 0.08, 0.24, 0.18, 0.48, 0.04);
    g.bezierCurveTo(0.50, -open, 0.22, -open - 0.06, 0, -open + 0.02);
    g.bezierCurveTo(-0.22, -open - 0.06, -0.50, -open, -0.48, 0.04);
  } else {
    g.moveTo(-0.50, smile ? 0.10 : 0.02);
    g.quadraticCurveTo(0, smile ? 0.00 : 0.14, 0.50, smile ? 0.10 : 0.02);
    g.bezierCurveTo(0.48, -open, 0.22, -open - 0.06, 0, -open - 0.04);
    g.bezierCurveTo(-0.22, -open - 0.06, -0.48, -open, -0.50, smile ? 0.10 : 0.02);
  }
  g.closePath();
  g.fill();

  // Tongue
  g.fillStyle = ink(PAL.tongue, 'print');
  fillEllipse(g, 0, -open * 0.72, 0.22, 0.09, 0);

  // Two cute little bottom teeth sticking UP
  g.fillStyle = ink(PAL.tooth);
  fillPoly(g, [[-0.36, -open * 0.55], [-0.20, -open * 0.65], [-0.28, 0.18]]);
  g.fillStyle = ink(PAL.tooth);
  fillPoly(g, [[0.20, -open * 0.65], [0.36, -open * 0.55], [0.28, 0.18]]);

  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.032;
  g.lineJoin = 'round';
  g.beginPath();
  g.moveTo(-0.36, -open * 0.55); g.lineTo(-0.28, 0.18); g.lineTo(-0.20, -open * 0.65);
  g.moveTo(0.20, -open * 0.65);  g.lineTo(0.28, 0.18);  g.lineTo(0.36, -open * 0.55);
  g.stroke();

  g.restore();
}

// ---------------------------------------------------------------------------
// 5 POSE DEFINITIONS (shifted up by Y_PAD = 0.50 inside fromDrawing, feet at y = 0!)
// ---------------------------------------------------------------------------
const Y_PAD = 0.50;

function drawPose(poseId) {
  return (g, ink) => {
    g.save();
    g.translate(0, Y_PAD);
    if (poseId === '01_standby') {
      // Sturdy short furry legs on ground (y = 0)
      drawLeg(g, ink, [-0.74, 1.38], [-0.80, 0.80], [-0.82, 0.28], { footDir: -1, footRot: 0.0 });
      drawLeg(g, ink, [0.74, 1.38],  [0.80, 0.80],  [0.82, 0.28],  { footDir: 1,  footRot: 0.0 });

      // Shaggy round body + checked red sarong
      drawBody(g, ink, 0, 2.66);

      // Right arm (left side of canvas) long hanging near knee with big soft fist
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [-1.32, 3.68], [-2.18, 2.52], [-2.06, 1.18], 0.86, 0.72, 0.62, { puff: 0.14, tufts: 6 });
      drawFist(g, ink, -2.06, 0.96, { rot: 0.08, flip: -1 });

      // Left arm (right side of canvas) holding brass padlock hanging clearly
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [1.32, 3.68], [2.26, 2.66], [2.46, 1.56], 0.86, 0.72, 0.62, { puff: 0.14, tufts: 6 });
      drawPadlock(g, ink, 2.58, 0.62, { rot: -0.06, scale: 0.94 });
      drawFist(g, ink, 2.48, 1.38, { rot: -0.10, flip: 1 });

      // Sleepy gentle shaggy head on top
      drawHead(g, ink, 0, 4.64, { tilt: 0.02, expression: 'standby' });
    }

    else if (poseId === '02_serang') {
      // Wide planted attacking stance leaning LEFT toward Hero
      drawLeg(g, ink, [-0.84, 1.38], [-1.18, 0.82], [-1.32, 0.28], { footDir: -1, footRot: 0.02 });
      drawLeg(g, ink, [0.72, 1.38],  [1.06, 0.80],  [1.16, 0.28],  { footDir: 1,  footRot: -0.04 });

      // Back arm (right side) swinging back holding padlock for balance
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [1.22, 3.54], [2.24, 2.94], [2.46, 2.18], 0.84, 0.70, 0.60, { puff: 0.14, tufts: 5 });
      drawPadlock(g, ink, 2.62, 1.44, { rot: -0.34, scale: 0.88 });
      drawFist(g, ink, 2.50, 2.02, { rot: -0.32, flip: 1 });

      // Body leaning forward to the left
      drawBody(g, ink, -0.10, 2.58, { lean: 0.10 });

      // Head lowered & focused toward left
      drawHead(g, ink, -0.30, 4.48, { tilt: 0.08, expression: 'serang' });

      // Giant front fist punching forward to the LEFT!
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [-1.10, 3.42], [-2.18, 2.84], [-2.68, 2.62], 0.90, 0.78, 0.68, { puff: 0.14, tufts: 5 });
      drawFist(g, ink, -2.96, 2.58, { rot: -1.45, flip: -1, scale: 1.22 });
    }

    else if (poseId === '03_kena') {
      // Recoiling backward to the right; front-left foot lifted off ground!
      drawLeg(g, ink, [-0.66, 1.42], [-1.18, 1.06], [-1.52, 0.72], { footDir: -1, footRot: 0.38 });
      drawLeg(g, ink, [0.68, 1.38],  [0.98, 0.82],  [1.08, 0.28],  { footDir: 1,  footRot: -0.04 });

      // Body arched back with puffed-up startled fur!
      drawBody(g, ink, 0.16, 2.66, { lean: -0.14, shocked: true });

      // Left arm (front-left) thrown up in surprise
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [-1.10, 3.60], [-2.06, 3.30], [-2.42, 3.92], 0.82, 0.70, 0.60, { puff: 0.16, tufts: 6, shocked: true });
      drawFist(g, ink, -2.48, 4.10, { rot: 2.85, flip: -1, open: true });

      // Right arm (back-right) flailing back with padlock swinging
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [1.40, 3.50], [2.32, 2.74], [2.56, 2.20], 0.82, 0.70, 0.60, { puff: 0.16, tufts: 5, shocked: true });
      drawPadlock(g, ink, 2.94, 1.56, { rot: -0.58, scale: 0.88 });
      drawFist(g, ink, 2.62, 2.06, { rot: -0.54, flip: 1 });

      // Startled head with fur standing up & leaf tilted!
      drawHead(g, ink, 0.34, 4.62, { tilt: -0.15, expression: 'kena', shocked: true, leafTilt: 0.92 });
    }

    else if (poseId === '04_jurus') {
      // Grounded wide triumphant stance lifting padlock HIGH overhead!
      drawLeg(g, ink, [-0.78, 1.38], [-0.94, 0.80], [-1.02, 0.28], { footDir: -1, footRot: 0.0 });
      drawLeg(g, ink, [0.78, 1.38],  [0.94, 0.80],  [1.02, 0.28],  { footDir: 1,  footRot: 0.0 });

      // Raised long arms behind head reaching up to hold the giant brass padlock high!
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [-1.32, 3.58], [-2.12, 4.74], [-1.06, 6.04], 0.84, 0.70, 0.60, { puff: 0.14, tufts: 6 });
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [1.32, 3.58],  [2.12, 4.74],  [1.06, 6.04],  0.84, 0.70, 0.60, { puff: 0.14, tufts: 6 });

      drawBody(g, ink, 0, 2.66);

      // Head looking up excitedly with wide amber eyes
      drawHead(g, ink, 0, 4.56, { tilt: 0.0, expression: 'jurus' });

      // Giant brass padlock lifted high above head (clean padlock silhouette without halo blob!)
      drawPadlock(g, ink, 0, 6.26, { rot: 0.04, scale: 1.16, glow: false });

      // Both big hands gripping left & right sides of padlock
      drawFist(g, ink, -0.84, 6.00, { rot: 1.50, flip: -1, scale: 0.94 });
      drawFist(g, ink, 0.84, 6.00,  { rot: -1.50, flip: 1, scale: 0.94 });
    }

    else if (poseId === '05_kalah') {
      // Sitting slumped flat on the ground (feet & butt resting on baseline y = 0!)
      drawLeg(g, ink, [-0.86, 0.96], [-1.54, 0.66], [-2.06, 0.34], { footDir: -1, footRot: -0.52 });
      drawLeg(g, ink, [0.86, 0.96],  [1.54, 0.66],  [2.06, 0.34],  { footDir: 1,  footRot: 0.52 });

      // Slumped lower body on ground
      drawBody(g, ink, 0, 1.72, { sitSpread: 0.65 });

      // Padlock resting on the ground touching right foot/hand (single unified paper card!)
      drawPadlock(g, ink, 2.16, 0.68, { rot: 0.62, scale: 0.90 });

      // Limp long arms flopped forward onto lap & ground
      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [-1.36, 2.66], [-1.84, 1.56], [-1.32, 0.62], 0.82, 0.68, 0.58, { puff: 0.13, tufts: 5 });
      drawFist(g, ink, -1.24, 0.48, { rot: 0.36, flip: -1, scale: 0.96 });

      g.fillStyle = ink(PAL.fur);
      fillFurLimb(g, [1.36, 2.66], [1.94, 1.62], [1.58, 0.72], 0.82, 0.68, 0.58, { puff: 0.13, tufts: 5 });
      drawFist(g, ink, 1.50, 0.56, { rot: -0.40, flip: 1, scale: 0.96 });

      // Head lolling heavily to one side with spiral KO eyes & tilted leaf
      drawHead(g, ink, 0.14, 3.66, { tilt: -0.18, expression: 'kalah', leafTilt: -0.35 });
    }

    g.restore();
  };
}

// Cut clean closed negative-space holes (symmetric elbow gaps outside hair in 04_jurus!)
function getPoseHoles(poseId) {
  if (poseId === '04_jurus') {
    return [
      [[-1.62, 5.05 + Y_PAD], [-1.54, 4.52 + Y_PAD], [-1.34, 4.74 + Y_PAD], [-1.38, 5.20 + Y_PAD]],
      [[1.62, 5.05 + Y_PAD],  [1.54, 4.52 + Y_PAD],  [1.34, 4.74 + Y_PAD],  [1.38, 5.20 + Y_PAD]],
    ];
  }
  return null;
}

/**
 * Render one Genderuwo pose into a crisp 1024x1024 transparent PNG canvas using paperkit-2d.js.
 * Baseline matches tuyul_01_standby.png (feet bottom at y = 938 px).
 */
export function renderGenderuwoPose(poseId, { outSize = 1024, seed = 201 } = {}) {
  const sheet = getCardstockSheet();
  const drawFn = drawPose(poseId);
  const holes = getPoseHoles(poseId);

  const [pts, basePaint] = P2.drawnPiece(drawFn, {
    w: 8.6,
    h: 9.0,
    res: 105,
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
    name: `genderuwo_${poseId}`,
  });

  const cutPts = P2.roughen(pts, P2.rng(seed), { amp: 0.005, step: 0.07, keepBase: false });

  const card = P2.printCard(cutPts, {
    pxPerUnit: 145,
    sheet,
    seed,
    tooth: 0.22,
    holes,
    paint(P) {
      basePaint(P);
      P.felt(0.16);
      P.innerShade('#4a2814', { dx: 0.018, dy: -0.024, blurPx: 12, alpha: 0.18 });
      P.rim({
        width: 0.054,
        dark: PAL.ink,
        darkWidth: 0.042,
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

  // Consistent world scale for Genderuwo (~1.4x Tuyul):
  // worldFrame = 8.1 units -> 126.42 px/unit; standby (~5.95u) = 752px, jurus (~7.35u) = 929px (fits cleanly!)
  // Baseline y_world = Y_PAD lands exactly at y_canvas = 938 px (same as Tuyul!)
  const scalePx = outSize / 8.1;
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
  g.fillText('GENDERUWO PAPERCRAFT — 5 GAYA ASET (DIE-CUT CARDSTOCK)', W / 2, 58);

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
