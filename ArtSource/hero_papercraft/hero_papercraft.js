// Hero (Penjaga Kata) Papercraft 5-Pose Asset Generator (built with papercraft / paperkit-2d.js)
// Same family as tuyul_papercraft.js: quiet matte cardstock, warm dark-brown cut edge,
// top-left lit lip, consistent baseline (y = 938 px in 1024x1024), ~1.12x Tuyul height, facing RIGHT.

import * as P2 from '/papercraft-lib/paperkit-2d.js';

export const PAL = {
  skin: '#e8ba8e',
  skinLight: '#f3cfa9',
  skinWarm: '#d19b6c',
  hair: '#4a3226',
  hairLight: '#684938',
  udeng: '#c64137',
  udengLight: '#df5d51',
  udengDark: '#952b24',
  gold: '#e5b449',
  goldLight: '#f6d47a',
  goldDark: '#b38122',
  shirt: '#f4ecdc',
  shirtShade: '#dfd2ba',
  shirtLine: '#bca98c',
  belt: '#8a562d',
  beltDark: '#633b1d',
  sarong: '#3d9168',
  sarongLight: '#55ab80',
  sarongDark: '#2c714f',
  sandal: '#684232',
  sandalLight: '#855844',
  cheek: '#e37268',
  sclera: '#fcf8ee',
  iris: '#3b251c',
  brow: '#4a3226',
  mouthDark: '#632928',
  tongue: '#e27d79',
  blade: '#dde5ed',
  bladeLight: '#f4f8fc',
  bladeShade: '#a4b5c4',
  hilt: '#7d4d29',
  ink: '#3a2419',
  lip: '#fff5e0',
};

export const POSES = [
  { id: '01_standby', file: 'hero_01_standby.png', title: '1. Standby',       sub: 'Berdiri, Keris di Tangan' },
  { id: '02_serang',  file: 'hero_02_serang.png',  title: '2. Serang',        sub: 'Menerjang dengan Keris' },
  { id: '03_kena',    file: 'hero_03_kena.png',    title: '3. Kena',          sub: 'Kesakitan, Mundur' },
  { id: '04_jurus',   file: 'hero_04_jurus.png',   title: '4. Senang/Menang', sub: 'Angkat Keris Tinggi' },
  { id: '05_kalah',   file: 'hero_05_kalah.png',   title: '5. Kalah',         sub: 'Jatuh Terduduk' },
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
// Organic Bezier Helpers (world units: feet bottom at y = 0, standby top ~4.72)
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

// Chibi leg + traditional brown selop/sandal facing RIGHT (foot bottom at y = 0 when ankle y = 0.22)
function drawLeg(g, ink, hip, knee, ankle, { footDir = 1, footRot = 0 } = {}) {
  g.fillStyle = ink(PAL.skin);
  fillCurvedLimb(g, hip, knee, ankle, 0.42, 0.36, 0.30);

  g.save();
  g.translate(ankle[0], ankle[1] - 0.06);
  g.rotate(footRot);
  g.scale(footDir, 1);

  // Cute rounded Javanese selop / sandal (bottom at y = -0.16 -> world y = 0.00!)
  g.fillStyle = ink(PAL.sandal);
  g.beginPath();
  g.moveTo(-0.20, 0.16);
  g.bezierCurveTo(-0.28, 0.04, -0.26, -0.16, -0.02, -0.16);
  g.bezierCurveTo(0.22, -0.16, 0.42, -0.14, 0.48, -0.02);
  g.bezierCurveTo(0.52, 0.08, 0.42, 0.17, 0.26, 0.17);
  g.quadraticCurveTo(0.06, 0.17, -0.20, 0.16);
  g.closePath();
  g.fill();

  // Sandal strap & warm highlight
  g.fillStyle = ink(PAL.sandalLight, 'print');
  fillEllipse(g, 0.14, 0.03, 0.24, 0.08, 0);
  g.strokeStyle = ink(PAL.gold, 'print');
  g.lineWidth = 0.032;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.08, 0.10); g.quadraticCurveTo(0.10, 0.02, 0.24, 0.10);
  g.stroke();

  g.restore();
}

// Arm with white shirt sleeve + warm skin hand/fist
function drawArm(g, ink, shoulder, elbow, wrist, { handRot = 0, flip = 1, open = false } = {}) {
  // Upper arm sleeve (white cream shirt)
  const mid = [
    shoulder[0] * 0.38 + elbow[0] * 0.46 + wrist[0] * 0.16,
    shoulder[1] * 0.38 + elbow[1] * 0.46 + wrist[1] * 0.16,
  ];
  g.fillStyle = ink(PAL.skin);
  fillCurvedLimb(g, shoulder, elbow, wrist, 0.36, 0.30, 0.24);

  // White rolled sleeve over shoulder & upper arm
  g.fillStyle = ink(PAL.shirt);
  fillCurvedLimb(g, shoulder, [shoulder[0] * 0.5 + elbow[0] * 0.5, shoulder[1] * 0.5 + elbow[1] * 0.5], mid, 0.44, 0.38, 0.34);

  // Cute round chibi hand
  g.save();
  g.translate(wrist[0], wrist[1]);
  g.rotate(handRot);
  g.scale(flip, 1);

  g.fillStyle = ink(PAL.skin);
  fillEllipse(g, 0, 0, 0.24, 0.22, 0);
  g.fillStyle = ink(PAL.skin);
  fillEllipse(g, -0.17, 0.07, 0.09, 0.11, -0.35);

  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.024;
  g.lineCap = 'round';
  g.beginPath();
  if (open) {
    g.moveTo(-0.08, 0.12); g.lineTo(-0.08, 0.02);
    g.moveTo(0.03, 0.14);  g.lineTo(0.03, 0.02);
    g.moveTo(0.13, 0.10);  g.lineTo(0.12, 0.00);
  } else {
    g.moveTo(-0.10, -0.02); g.quadraticCurveTo(0.02, 0.08, 0.13, -0.02);
    g.moveTo(-0.04, -0.11); g.lineTo(-0.03, 0.00);
    g.moveTo(0.06, -0.11);  g.lineTo(0.06, 0.00);
  }
  g.stroke();

  g.restore();
}

// Traditional Javanese Keris (wavy luk blade + gold ganja + carved wooden hilt, origin at grip!)
function drawKeris(g, ink, x, y, { rot = 0, scale = 1, glow = false } = {}) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.scale(scale, scale);

  // Optional warm golden matte aura behind keris on victory / lunge
  if (glow) {
    g.fillStyle = ink('#f6dc8a');
    fillEllipse(g, 0.04, 1.05, 0.56, 0.96, 0);
  }

  // Carved wooden hilt (hulu keris) below grip
  g.fillStyle = ink(PAL.hilt);
  g.beginPath();
  g.moveTo(-0.11, 0.12);
  g.bezierCurveTo(-0.14, -0.12, -0.18, -0.36, -0.04, -0.44);
  g.bezierCurveTo(0.12, -0.48, 0.22, -0.34, 0.14, -0.14);
  g.lineTo(0.11, 0.12);
  g.closePath();
  g.fill();

  // Gold ferrule ring (mendak) + asymmetric cross-base (ganja)
  g.fillStyle = ink(PAL.gold);
  fillRoundRect(g, -0.14, 0.06, 0.28, 0.12, 0.05);
  fillPoly(g, [
    [-0.36, 0.20],
    [-0.14, 0.34],
    [0.24, 0.30],
    [0.34, 0.18],
    [-0.28, 0.14],
  ]);

  // Iconic wavy 5-luk silver-cream keris blade!
  g.fillStyle = ink(PAL.blade);
  g.beginPath();
  g.moveTo(-0.16, 0.28);
  g.bezierCurveTo(-0.24, 0.54, -0.02, 0.72, -0.14, 0.98);
  g.bezierCurveTo(-0.22, 1.18, 0.02, 1.36, -0.08, 1.62);
  g.quadraticCurveTo(-0.04, 1.82, 0.06, 1.98);
  g.quadraticCurveTo(0.14, 1.78, 0.10, 1.60);
  g.bezierCurveTo(0.20, 1.34, -0.02, 1.16, 0.10, 0.96);
  g.bezierCurveTo(0.20, 0.70, 0.02, 0.52, 0.16, 0.28);
  g.closePath();
  g.fill();

  // Printed pamor wave rib down center of blade
  g.strokeStyle = ink(PAL.bladeShade, 'print');
  g.lineWidth = 0.045;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.0, 0.34);
  g.bezierCurveTo(-0.08, 0.58, 0.08, 0.74, -0.02, 0.98);
  g.bezierCurveTo(-0.08, 1.20, 0.08, 1.38, 0.01, 1.62);
  g.lineTo(0.05, 1.84);
  g.stroke();

  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.028;
  g.beginPath();
  g.moveTo(-0.34, 0.19); g.lineTo(0.32, 0.19);
  g.stroke();

  g.restore();
}

// White Javanese shirt + brown belt with gold buckle + green gold-dotted sarong
function drawTorsoAndSarong(g, ink, cx, cy, { lean = 0, sitSpread = 0 } = {}) {
  g.save();
  g.translate(cx, cy);
  g.rotate(lean);

  // Green sarong wrapped around waist & hips
  const sTop = -0.06;
  const sBot = -1.10 + sitSpread * 0.18;
  const wTop = 0.72;
  const wBot = 0.90 + sitSpread * 0.28;

  const sarongPath = () => {
    g.beginPath();
    g.moveTo(-wTop, sTop);
    g.lineTo(wTop, sTop);
    g.lineTo(wBot, sBot);
    g.quadraticCurveTo(0, sBot - 0.10, -wBot, sBot);
    g.closePath();
  };

  g.fillStyle = ink(PAL.sarong);
  sarongPath();
  g.fill();

  // Pleat folds & golden batik kawung dots clipped inside sarong
  g.save();
  sarongPath();
  g.clip();
  // Soft vertical pleat strips
  g.fillStyle = ink(PAL.sarongLight, 'print');
  fillPoly(g, [[-0.22, sTop], [0.26, sTop], [0.34, sBot - 0.1], [-0.24, sBot - 0.1]]);
  g.fillStyle = ink(PAL.sarongDark, 'print');
  fillPoly(g, [[-0.95, sTop], [-0.52, sTop], [-0.62, sBot - 0.1], [-1.05, sBot - 0.1]]);

  // Golden batik dots & diamond florets (from mockup!)
  g.fillStyle = ink(PAL.gold, 'print');
  const dots = [
    [-0.50, -0.44, 0.075], [0.02, -0.48, 0.080], [0.50, -0.42, 0.075],
    [-0.28, -0.78, 0.070], [0.28, -0.78, 0.070], [0.68, -0.76, 0.060],
    [-0.68, -0.76, 0.060], [0.02, -0.96, 0.060],
  ];
  for (const [dx, dy, dr] of dots) {
    fillEllipse(g, dx, dy, dr, dr);
  }
  // Gold bottom border trim on sarong
  g.fillStyle = ink(PAL.gold, 'print');
  g.fillRect(-1.3, sBot + 0.04, 2.6, 0.07);
  g.restore();

  // Crisp white-cream Javanese shirt (beskap / baju)
  g.fillStyle = ink(PAL.shirt);
  g.beginPath();
  g.moveTo(-0.68, 1.06);
  g.bezierCurveTo(-0.78, 0.68, -0.78, 0.24, -0.72, -0.08);
  g.lineTo(0.72, -0.08);
  g.bezierCurveTo(0.78, 0.24, 0.78, 0.68, 0.68, 1.06);
  g.quadraticCurveTo(0, 1.16, -0.68, 1.06);
  g.closePath();
  g.fill();

  // Traditional diagonal Javanese shirt placket line + collar trim
  g.strokeStyle = ink(PAL.shirtLine, 'print');
  g.lineWidth = 0.036;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.18, 1.04);
  g.quadraticCurveTo(0.20, 0.88, 0.34, 0.60);
  g.lineTo(0.32, 0.04);
  g.stroke();

  // Small gold shirt buttons
  g.fillStyle = ink(PAL.gold, 'print');
  fillEllipse(g, 0.26, 0.74, 0.042, 0.042);
  fillEllipse(g, 0.28, 0.52, 0.042, 0.042);
  fillEllipse(g, 0.27, 0.30, 0.042, 0.042);

  // Brown leather belt around waist
  g.fillStyle = ink(PAL.belt);
  fillRoundRect(g, -0.78, -0.18, 1.56, 0.26, 0.08);
  g.strokeStyle = ink(PAL.beltDark, 'print');
  g.lineWidth = 0.028;
  g.beginPath();
  g.moveTo(-0.72, -0.05); g.lineTo(0.72, -0.05);
  g.stroke();

  // Gold belt buckle slightly toward right (3/4 facing right!)
  g.fillStyle = ink(PAL.gold);
  fillEllipse(g, 0.14, -0.05, 0.20, 0.18);
  g.fillStyle = ink(PAL.goldLight, 'print');
  fillEllipse(g, 0.10, -0.01, 0.09, 0.08);
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.026;
  g.beginPath();
  g.ellipse(0.14, -0.05, 0.20, 0.18, 0, 0, Math.PI * 2);
  g.stroke();

  g.restore();
}

// Cheerful Javanese youth head facing RIGHT (3/4 view) + red udeng with gold trim & knot tail!
function drawHead(g, ink, hx, hy, {
  tilt = 0,
  expression = 'standby',
  udengTilt = 0,
  tailKick = 0,
} = {}) {
  g.save();
  g.translate(hx, hy);
  g.rotate(tilt);

  // Back udeng knot tails sticking out playfully to the LEFT!
  g.save();
  g.rotate(udengTilt);
  g.fillStyle = ink(PAL.udengDark);
  g.beginPath();
  g.moveTo(-1.02, 0.28);
  g.bezierCurveTo(-1.42, 0.50 + tailKick, -1.70, 0.42 + tailKick, -1.78, 0.18 + tailKick);
  g.bezierCurveTo(-1.60, 0.02 + tailKick * 0.5, -1.32, 0.00, -1.04, 0.06);
  g.closePath();
  g.fill();

  g.fillStyle = ink(PAL.udeng);
  g.beginPath();
  g.moveTo(-1.00, 0.34);
  g.bezierCurveTo(-1.38, 0.66 + tailKick, -1.68, 0.64 + tailKick, -1.72, 0.40 + tailKick);
  g.bezierCurveTo(-1.54, 0.24 + tailKick * 0.5, -1.28, 0.14, -1.02, 0.14);
  g.closePath();
  g.fill();
  g.restore();

  // Left ear peeking on the back-left side of 3/4 head (facing RIGHT!)
  g.fillStyle = ink(PAL.skin);
  fillEllipse(g, -1.16, -0.04, 0.25, 0.30, -0.10);
  g.fillStyle = ink(PAL.skinWarm, 'print');
  fillEllipse(g, -1.14, -0.04, 0.13, 0.16, -0.10);

  // Back hair tuft peeking behind ear under udeng
  g.fillStyle = ink(PAL.hair);
  fillEllipse(g, -0.96, 0.16, 0.34, 0.46, 0.18);

  // Main round chibi head (same friendly rounded proportions as Tuyul!)
  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(0, 1.12);
  g.bezierCurveTo(0.80, 1.12, 1.24, 0.64, 1.22, -0.04);
  g.bezierCurveTo(1.20, -0.68, 0.74, -1.08, 0.02, -1.08);
  g.bezierCurveTo(-0.74, -1.08, -1.22, -0.66, -1.22, -0.02);
  g.bezierCurveTo(-1.22, 0.64, -0.78, 1.12, 0, 1.12);
  g.closePath();
  g.fill();

  // Soft warm cheek & forehead light
  g.fillStyle = ink(PAL.skinLight, 'print');
  g.save(); g.globalAlpha = 0.32; fillEllipse(g, -0.18, 0.28, 0.52, 0.26, 0.20); g.restore();

  // Hair bangs peeking cleanly below udeng forehead rim
  g.fillStyle = ink(PAL.hair);
  g.beginPath();
  g.moveTo(-1.08, 0.36);
  g.quadraticCurveTo(-0.88, 0.12, -0.66, 0.34);
  g.quadraticCurveTo(-0.46, 0.16, -0.24, 0.36);
  g.quadraticCurveTo(0.10, 0.26, 0.42, 0.42);
  g.lineTo(1.06, 0.42);
  g.lineTo(0.96, 0.74);
  g.lineTo(-1.04, 0.74);
  g.closePath();
  g.fill();

  // Red Javanese UDENG (headscarf) wrapping top of head with gold headband trim!
  g.save();
  g.rotate(udengTilt);
  g.fillStyle = ink(PAL.udeng);
  g.beginPath();
  g.moveTo(-1.24, 0.24);
  g.bezierCurveTo(-1.26, 0.96, -0.66, 1.32, 0.02, 1.30);
  g.bezierCurveTo(0.72, 1.28, 1.26, 0.92, 1.22, 0.28);
  g.quadraticCurveTo(0.56, 0.56, -0.08, 0.48);
  g.quadraticCurveTo(-0.70, 0.42, -1.24, 0.24);
  g.closePath();
  g.fill();

  // Folded cloth top highlight layer on udeng
  g.fillStyle = ink(PAL.udengLight);
  g.beginPath();
  g.moveTo(-0.98, 0.62);
  g.bezierCurveTo(-0.56, 1.18, 0.42, 1.22, 0.98, 0.66);
  g.quadraticCurveTo(0.18, 0.92, -0.98, 0.62);
  g.closePath();
  g.fill();

  // Signature GOLD decorative band along the udeng curve!
  g.strokeStyle = ink(PAL.gold, 'print');
  g.lineWidth = 0.12;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-1.12, 0.36);
  g.quadraticCurveTo(0.06, 0.72, 1.12, 0.40);
  g.stroke();

  g.strokeStyle = ink(PAL.udengDark, 'print');
  g.lineWidth = 0.032;
  g.beginPath();
  g.moveTo(-0.88, 0.68); g.quadraticCurveTo(-0.04, 0.98, 0.88, 0.66);
  g.stroke();
  g.restore();

  // Rosy coral-pink cheeks (shifted slightly RIGHT for 3/4 view facing right!)
  g.fillStyle = ink(PAL.cheek);
  fillEllipse(g, -0.18, -0.38, 0.22, 0.13, 0.08);
  g.fillStyle = ink(PAL.cheek);
  fillEllipse(g, 0.96, -0.36, 0.17, 0.12, -0.10);

  // Small cute button nose pointing slightly right
  g.strokeStyle = ink(PAL.ink, 'print');
  g.lineWidth = 0.032;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.42, -0.14);
  g.quadraticCurveTo(0.56, -0.22, 0.44, -0.28);
  g.stroke();

  // --- EYES, BROWS & MOUTH PER EXPRESSION (3/4 view facing RIGHT: left eye x=0.06, right eye x=0.76) ---
  const exL = 0.04, exR = 0.76;

  if (expression === 'standby') {
    // Cheerful brows
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-0.26, 0.30], [0.04, 0.42], [0.30, 0.32], 0.10, 0.11, 0.09);
    fillCurvedLimb(g, [0.54, 0.32],  [0.78, 0.42], [1.00, 0.30], 0.09, 0.11, 0.09);

    // Big bright expressive eyes looking RIGHT toward enemy!
    for (const [ex, rx] of [[exL, 0.27], [exR, 0.24]]) {
      g.fillStyle = ink(PAL.sclera);
      fillEllipse(g, ex, 0.00, rx, 0.26, 0);
      g.fillStyle = ink(PAL.iris, 'print');
      fillEllipse(g, ex + 0.06, -0.01, rx * 0.64, 0.20, 0);
      g.fillStyle = ink(PAL.sclera, 'print');
      fillEllipse(g, ex + 0.02, 0.07, 0.06, 0.06, 0);
      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.046;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(ex - rx, 0.06);
      g.quadraticCurveTo(ex, 0.28, ex + rx, 0.06);
      g.stroke();
    }

    // Warm confident smile
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.046;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0.14, -0.50);
    g.quadraticCurveTo(0.46, -0.74, 0.78, -0.46);
    g.stroke();
  }

  else if (expression === 'serang') {
    // Determined action brows angled down toward right
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-0.26, 0.36], [0.06, 0.26], [0.32, 0.18], 0.11, 0.12, 0.10);
    fillCurvedLimb(g, [0.52, 0.18],  [0.78, 0.28], [1.02, 0.36], 0.10, 0.12, 0.11);

    for (const [ex, rx] of [[exL, 0.27], [exR, 0.24]]) {
      g.fillStyle = ink(PAL.sclera);
      fillEllipse(g, ex, -0.01, rx, 0.24, 0);
      g.fillStyle = ink(PAL.iris, 'print');
      fillEllipse(g, ex + 0.08, -0.02, rx * 0.60, 0.18, 0);
      g.fillStyle = ink(PAL.sclera, 'print');
      fillEllipse(g, ex + 0.03, 0.05, 0.055, 0.055, 0);
      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.052;
      g.beginPath();
      g.moveTo(ex - rx, 0.12); g.lineTo(ex + rx, 0.12);
      g.stroke();
    }

    // Energetic battle shout mouth ("Haa!")
    g.fillStyle = ink(PAL.mouthDark);
    g.beginPath();
    g.moveTo(0.16, -0.46);
    g.quadraticCurveTo(0.48, -0.38, 0.76, -0.46);
    g.bezierCurveTo(0.78, -0.76, 0.54, -0.84, 0.44, -0.82);
    g.bezierCurveTo(0.24, -0.82, 0.12, -0.70, 0.16, -0.46);
    g.closePath();
    g.fill();
    g.fillStyle = ink(PAL.tongue, 'print');
    fillEllipse(g, 0.46, -0.73, 0.18, 0.08, 0);
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.036;
    g.stroke();
  }

  else if (expression === 'kena') {
    // Worried raised brows
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-0.24, 0.22], [0.06, 0.34], [0.30, 0.42], 0.10, 0.11, 0.09);
    fillCurvedLimb(g, [0.54, 0.42],  [0.78, 0.34], [0.98, 0.22], 0.09, 0.11, 0.10);

    // Crisp "> <" wincing eyes
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.072;
    g.lineCap = 'round';
    g.lineJoin = 'round';
    g.beginPath();
    g.moveTo(-0.18, 0.14); g.lineTo(0.22, -0.02); g.lineTo(-0.18, -0.16);
    g.moveTo(0.94, 0.14);  g.lineTo(0.58, -0.02); g.lineTo(0.94, -0.16);
    g.stroke();

    // Small sweat bead
    g.fillStyle = ink('#a8cbe0');
    g.beginPath();
    g.moveTo(-0.46, 0.04);
    g.bezierCurveTo(-0.60, -0.04, -0.62, -0.18, -0.50, -0.20);
    g.bezierCurveTo(-0.40, -0.21, -0.38, -0.08, -0.46, 0.04);
    g.closePath();
    g.fill();

    // Wavy grimace mouth
    g.fillStyle = ink(PAL.mouthDark);
    g.beginPath();
    g.moveTo(0.14, -0.56);
    g.bezierCurveTo(0.32, -0.40, 0.56, -0.42, 0.74, -0.56);
    g.bezierCurveTo(0.74, -0.76, 0.50, -0.80, 0.44, -0.74);
    g.bezierCurveTo(0.26, -0.80, 0.12, -0.74, 0.14, -0.56);
    g.closePath();
    g.fill();
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.034;
    g.stroke();
  }

  else if (expression === 'menang') {
    // High happy brows
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-0.26, 0.34], [0.04, 0.46], [0.30, 0.36], 0.10, 0.11, 0.09);
    fillCurvedLimb(g, [0.54, 0.36],  [0.78, 0.46], [1.00, 0.34], 0.09, 0.11, 0.09);

    // Joyful laughing "^ ^" arc eyes!
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.072;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.20, -0.04); g.quadraticCurveTo(0.04, 0.24, 0.28, -0.04);
    g.moveTo(0.54, -0.04);  g.quadraticCurveTo(0.76, 0.24, 0.96, -0.04);
    g.stroke();

    // Big joyous open grin!
    g.fillStyle = ink(PAL.mouthDark);
    g.beginPath();
    g.moveTo(0.08, -0.42);
    g.quadraticCurveTo(0.46, -0.48, 0.84, -0.38);
    g.bezierCurveTo(0.84, -0.78, 0.56, -0.88, 0.44, -0.86);
    g.bezierCurveTo(0.22, -0.84, 0.06, -0.68, 0.08, -0.42);
    g.closePath();
    g.fill();
    g.fillStyle = ink(PAL.tongue, 'print');
    fillEllipse(g, 0.46, -0.76, 0.22, 0.09, 0);
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.038;
    g.stroke();
  }

  else if (expression === 'kalah') {
    g.fillStyle = ink(PAL.brow);
    fillCurvedLimb(g, [-0.24, 0.22], [0.06, 0.30], [0.28, 0.38], 0.09, 0.10, 0.08);
    fillCurvedLimb(g, [0.54, 0.38],  [0.76, 0.30], [0.98, 0.22], 0.08, 0.10, 0.09);

    // Dizzy spiral KO eyes (same family as Tuyul/Genderuwo/Buto!)
    for (const [ex, side, rx] of [[exL, -1, 0.26], [exR, 1, 0.23]]) {
      g.fillStyle = ink(PAL.sclera);
      fillEllipse(g, ex, 0.00, rx, 0.24, 0);

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.040;
      g.lineCap = 'round';
      g.beginPath();
      const turns = 2.2;
      for (let i = 0; i <= 42; i++) {
        const t = i / 42;
        const a = t * Math.PI * 2 * turns * side;
        const rad = t * (rx * 0.74);
        const sx = ex + Math.cos(a) * rad;
        const sy = Math.sin(a) * rad;
        if (i === 0) g.moveTo(sx, sy);
        else g.lineTo(sx, sy);
      }
      g.stroke();

      g.strokeStyle = ink(PAL.ink, 'print');
      g.lineWidth = 0.032;
      g.beginPath(); g.ellipse(ex, 0.00, rx, 0.24, 0, 0, Math.PI * 2); g.stroke();
    }

    // Dizzy wavy mouth
    g.strokeStyle = ink(PAL.ink, 'print');
    g.lineWidth = 0.044;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0.14, -0.56);
    g.bezierCurveTo(0.28, -0.48, 0.42, -0.64, 0.56, -0.54);
    g.bezierCurveTo(0.68, -0.48, 0.76, -0.58, 0.82, -0.52);
    g.stroke();
  }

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
      // Confident balanced stance facing RIGHT (feet bottom at y = 0!)
      drawLeg(g, ink, [-0.34, 1.06], [-0.42, 0.62], [-0.46, 0.22], { footDir: 1, footRot: 0.0 });
      drawLeg(g, ink, [0.36, 1.06],  [0.44, 0.62],  [0.48, 0.22],  { footDir: 1, footRot: 0.0 });

      // Back arm (left side of canvas) bent confidently on hip
      drawArm(g, ink, [-0.58, 2.34], [-1.22, 1.98], [-0.74, 1.56], { handRot: 0.22, flip: -1 });

      // Torso (white shirt + brown belt + green sarong)
      drawTorsoAndSarong(g, ink, 0, 1.62);

      // Front arm (right side) holding Keris ready angled up-right!
      drawKeris(g, ink, 1.38, 1.94, { rot: -0.34, scale: 0.92 });
      drawArm(g, ink, [0.56, 2.30], [0.98, 1.88], [1.34, 1.96], { handRot: -0.28, flip: 1 });

      // Cheerful head facing RIGHT (top of udeng ~4.72 -> ~1.12x Tuyul!)
      drawHead(g, ink, 0.04, 3.44, { tilt: 0.0, expression: 'standby' });
    }

    else if (poseId === '02_serang') {
      // Dynamic forward lunge to the RIGHT with Keris thrusting (shifted slightly left so full Keris stays well inside 1024x1024!)
      const sx = -0.38;
      drawLeg(g, ink, [-0.44 + sx, 1.06], [-0.84 + sx, 0.66], [-1.06 + sx, 0.22], { footDir: 1, footRot: -0.14 });
      drawLeg(g, ink, [0.38 + sx, 1.06],  [0.84 + sx, 0.68],  [1.04 + sx, 0.22],  { footDir: 1, footRot: 0.02 });

      // Back arm thrown back for lunge balance
      drawArm(g, ink, [-0.58 + sx, 2.26], [-1.18 + sx, 2.08], [-1.42 + sx, 1.76], { handRot: 0.50, flip: -1 });

      // Leaning forward into the strike
      drawTorsoAndSarong(g, ink, 0.10 + sx, 1.56, { lean: -0.16 });

      // Crisp wavy Keris thrusting forward to the RIGHT (no blob halo — clean iconic luk silhouette!)
      drawKeris(g, ink, 1.52 + sx, 2.12, { rot: -1.12, scale: 1.02, glow: false });
      drawArm(g, ink, [0.62 + sx, 2.24], [1.12 + sx, 2.10], [1.52 + sx, 2.12], { handRot: -0.90, flip: 1 });

      // Focused head leaning forward
      drawHead(g, ink, 0.30 + sx, 3.30, { tilt: -0.10, expression: 'serang', tailKick: 0.16 });
    }

    else if (poseId === '03_kena') {
      // Recoiling backward to the LEFT; right foot lifted off ground!
      drawLeg(g, ink, [-0.36, 1.06], [-0.62, 0.62], [-0.72, 0.22], { footDir: 1, footRot: 0.04 });
      drawLeg(g, ink, [0.40, 1.08],  [0.84, 0.80],  [1.10, 0.56],  { footDir: 1, footRot: -0.36 });

      // Back arm thrown back-left in shock
      drawArm(g, ink, [-0.60, 2.28], [-1.26, 2.04], [-1.52, 2.38], { handRot: 0.72, flip: -1, open: true });

      // Torso jolted backward (tilted left)
      drawTorsoAndSarong(g, ink, -0.08, 1.62, { lean: 0.16 });

      // Front arm holding keris lowered defensively
      drawKeris(g, ink, 1.02, 1.58, { rot: -0.96, scale: 0.88 });
      drawArm(g, ink, [0.46, 2.26], [0.88, 1.88], [0.98, 1.62], { handRot: -0.78, flip: 1 });

      // Wincing head jolted back with fluttering udeng tail
      drawHead(g, ink, -0.22, 3.40, { tilt: 0.15, expression: 'kena', udengTilt: 0.08, tailKick: 0.22 });
    }

    else if (poseId === '04_jurus') {
      // Joyful victory stance raising Keris HIGH overhead!
      drawLeg(g, ink, [-0.36, 1.06], [-0.52, 0.62], [-0.60, 0.22], { footDir: 1, footRot: 0.0 });
      drawLeg(g, ink, [0.38, 1.06],  [0.58, 0.64],  [0.68, 0.22],  { footDir: 1, footRot: 0.02 });

      // Left arm raised happily in celebration (or fist on hip — raised cheer feels super joyful!)
      drawArm(g, ink, [-0.58, 2.34], [-1.24, 2.58], [-1.36, 3.16], { handRot: 0.45, flip: -1, open: true });

      drawTorsoAndSarong(g, ink, 0, 1.64, { lean: -0.04 });

      // Crisp wavy Keris lifted HIGH into the air in victory (no oval blob — sharp keris silhouette!)
      drawKeris(g, ink, 1.24, 3.68, { rot: -0.22, scale: 1.02, glow: false });
      drawArm(g, ink, [0.58, 2.34], [1.14, 2.86], [1.24, 3.62], { handRot: -0.14, flip: 1 });

      // Beaming happy head!
      drawHead(g, ink, 0.02, 3.46, { tilt: 0.04, expression: 'menang', tailKick: 0.14 });
    }

    else if (poseId === '05_kalah') {
      // Fallen sitting slumped on the ground (butt & splayed outstretched legs resting clearly on baseline y = 0!)
      drawLeg(g, ink, [-0.34, 0.68], [-0.94, 0.44], [-1.36, 0.28], { footDir: -1, footRot: -0.44 });
      drawLeg(g, ink, [0.24, 0.66],  [0.84, 0.42],  [1.36, 0.26],  { footDir: 1,  footRot: 0.50 });

      // Slumped torso sitting flat
      drawTorsoAndSarong(g, ink, -0.10, 1.08, { lean: 0.08, sitSpread: 0.62 });

      // Keris dropped flat on the ground touching front hand & leg (single unified die-cut card!)
      drawKeris(g, ink, 0.96, 0.58, { rot: -1.44, scale: 0.90 });

      // Limp arms propping/resting on ground
      drawArm(g, ink, [-0.62, 1.76], [-1.02, 1.08], [-0.88, 0.44], { handRot: 0.35, flip: -1, open: true });
      drawArm(g, ink, [0.46, 1.74],  [0.80, 1.12],  [0.86, 0.58],  { handRot: -0.45, flip: 1 });

      // Dizzy slumped head with tilted udeng & spiral KO eyes!
      drawHead(g, ink, -0.02, 2.84, { tilt: -0.14, expression: 'kalah', udengTilt: 0.16, tailKick: -0.22 });
    }

    g.restore();
  };
}

// Cut clean closed negative-space hole for bent left arm on hip in 01_standby
function getPoseHoles(poseId) {
  if (poseId === '01_standby') {
    return [[
      [-0.74, 2.12 + Y_PAD],
      [-0.98, 1.96 + Y_PAD],
      [-0.90, 1.74 + Y_PAD],
      [-0.72, 1.76 + Y_PAD],
    ]];
  }
  return null;
}

/**
 * Render one Hero pose into a crisp 1024x1024 transparent PNG canvas using paperkit-2d.js.
 * Baseline matches tuyul_01_standby.png (feet bottom at y = 938 px).
 */
export function renderHeroPose(poseId, { outSize = 1024, seed = 401 } = {}) {
  const sheet = getCardstockSheet();
  const drawFn = drawPose(poseId);
  const holes = getPoseHoles(poseId);

  const [pts, basePaint] = P2.drawnPiece(drawFn, {
    w: 7.4,
    h: 7.4,
    res: 115,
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
    name: `hero_${poseId}`,
  });

  const cutPts = P2.roughen(pts, P2.rng(seed), { amp: 0.004, step: 0.06, keepBase: false });

  const card = P2.printCard(cutPts, {
    pxPerUnit: 175,
    sheet,
    seed,
    tooth: 0.22,
    holes,
    paint(P) {
      basePaint(P);
      P.felt(0.16);
      P.innerShade('#4a2814', { dx: 0.015, dy: -0.022, blurPx: 12, alpha: 0.18 });
      P.rim({
        width: 0.048,
        dark: PAL.ink,
        darkWidth: 0.038,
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

  // Consistent world scale for Hero (~1.12x Tuyul):
  // worldFrame = 6.5 units -> 157.54 px/unit; standby (~4.72u) = 744px, victory (~5.75u) = 906px (clean fit!)
  // Feet at y_world = Y_PAD land exactly at y_canvas = 938 px (identical to Tuyul!)
  const scalePx = outSize / 6.5;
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
  g.fillText('PAHLAWAN (PENJAGA KATA) PAPERCRAFT — 5 GAYA ASET (DIE-CUT CARDSTOCK)', W / 2, 58);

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
