// Badak Jawa Papercraft 5-Pose Asset Module (TASK-007, pilot Banten)
// Satu keluarga dengan tuyul resmi (ArtSource/tuyul_papercraft/tuyul_papercraft.js).
// Semua pose menghadap ke KIRI (arah pahlawan), tampak 3/4 samping, kaki di y = 0, tengah x = 0.

import { INK } from './karakter_common.js';
import { drawFaceMask, drawTopengFragment } from './topeng_senyap.js';

const PAL = {
  skinLight: '#a9b39d',
  skin: '#8f9a86',
  skinMid: '#808b78',
  skinDark: '#6f7a68',
  skinDeep: '#5b6655',
  belly: '#b5beaa',
  earInner: '#a7958b',
  earDeep: '#7d6c64',
  horn: '#e8dcc0',
  hornBase: '#d4c4a2',
  hornLine: '#9e8d6d',
  nail: '#e8dcc0',
  nailShade: '#cfc1a0',
  tailTuft: '#5a6353',
  sclera: '#fcf8ee',
  iris: '#6d442a',
  pupil: '#382014',
  cheek: '#e36c62',
  mouthDark: '#5d2b26',
  tongue: '#df7b78',
  motion: '#f4ecdc',
  motionEdge: '#d8ccb4',
};

// ---------------------------------------------------------------------------
// Primitif gambar (unit dunia, sumbu y ke atas)
// ---------------------------------------------------------------------------

function fillEllipse(g, cx, cy, rx, ry, rot = 0) {
  g.beginPath();
  g.ellipse(cx, cy, rx, ry, rot, 0, Math.PI * 2);
  g.fill();
}

function drawStubbyLeg(g, ink, x, yTop, yBot, wTop, wBot, color, {
  rot = 0,
  nailScale = 1,
  showNails = true,
} = {}) {
  g.save();
  g.translate(x, yTop);
  if (rot) g.rotate(rot);

  const h = yTop - yBot;
  const hwT = wTop * 0.5;
  const hwB = wBot * 0.5;

  // Batang kaki pendek tebal dengan pangkal atas membulat organik (tidak kotak)
  g.fillStyle = ink(color);
  g.beginPath();
  g.moveTo(-hwT * 0.92, -0.06);
  g.bezierCurveTo(-hwT * 1.06, -h * 0.38, -hwB * 1.10, -h * 0.78, -hwB, -h + 0.16);
  g.quadraticCurveTo(-hwB * 0.96, -h, -hwB * 0.45, -h);
  g.lineTo(hwB * 0.52, -h);
  g.quadraticCurveTo(hwB * 1.04, -h, hwB, -h + 0.16);
  g.bezierCurveTo(hwB * 1.06, -h * 0.76, hwT * 1.04, -h * 0.36, hwT * 0.92, -0.06);
  g.bezierCurveTo(hwT * 0.68, 0.34, -hwT * 0.68, 0.34, -hwT * 0.92, -0.06);
  g.closePath();
  g.fill();

  // Lipatan kertas lutut kecil (print)
  g.strokeStyle = ink(PAL.skinDeep, 'print');
  g.lineWidth = 0.026;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-hwB * 0.48, -h * 0.48);
  g.quadraticCurveTo(-hwB * 0.05, -h * 0.55, hwB * 0.38, -h * 0.48);
  g.stroke();

  // 3 kuku krem bulat di bawah kaki (menghadap ke kiri)
  if (showNails) {
    const ny = -h + 0.07;
    const nails = [
      { ox: -hwB * 0.64, rx: 0.13 * nailScale, ry: 0.10 * nailScale },
      { ox: -hwB * 0.18, rx: 0.14 * nailScale, ry: 0.11 * nailScale },
      { ox: hwB * 0.28, rx: 0.12 * nailScale, ry: 0.095 * nailScale },
    ];
    for (const n of nails) {
      g.fillStyle = ink(PAL.nail);
      g.beginPath();
      g.ellipse(n.ox, ny + 0.04, n.rx, n.ry, 0, 0, Math.PI * 2);
      g.fill();

      g.strokeStyle = ink(INK, 'print');
      g.lineWidth = 0.022;
      g.beginPath();
      g.arc(n.ox, ny + 0.03, n.rx * 0.88, 0.15, Math.PI - 0.15);
      g.stroke();
    }
  }

  g.restore();
}

function drawTail(g, ink, x, y, angle = 0) {
  g.save();
  g.translate(x, y);
  g.rotate(angle);

  // Ekor pendek gemuk
  g.fillStyle = ink(PAL.skinDark);
  g.beginPath();
  g.moveTo(-0.12, 0.14);
  g.bezierCurveTo(0.18, 0.12, 0.44, -0.06, 0.52, -0.34);
  g.bezierCurveTo(0.56, -0.46, 0.40, -0.52, 0.32, -0.40);
  g.bezierCurveTo(0.24, -0.22, 0.06, -0.10, -0.16, -0.12);
  g.closePath();
  g.fill();

  // Ujung rambut ekor kecil bulat
  g.fillStyle = ink(PAL.tailTuft);
  g.beginPath();
  g.moveTo(0.36, -0.32);
  g.bezierCurveTo(0.54, -0.32, 0.64, -0.48, 0.54, -0.62);
  g.bezierCurveTo(0.42, -0.68, 0.28, -0.56, 0.30, -0.40);
  g.closePath();
  g.fill();

  g.restore();
}

function drawRhinoEar(g, ink, x, y, rot = 0, scale = 1, back = false) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.scale(scale, scale);

  // Daun telinga kecil membulat tegak
  g.fillStyle = ink(back ? PAL.skinDark : PAL.skin);
  g.beginPath();
  g.moveTo(-0.24, -0.10);
  g.bezierCurveTo(-0.34, 0.22, -0.22, 0.62, 0.02, 0.66);
  g.bezierCurveTo(0.26, 0.66, 0.36, 0.26, 0.24, -0.10);
  g.quadraticCurveTo(0, -0.20, -0.24, -0.10);
  g.closePath();
  g.fill();

  // Bagian dalam telinga berlapis
  g.fillStyle = ink(back ? PAL.earDeep : PAL.earInner);
  g.beginPath();
  g.moveTo(-0.13, 0.00);
  g.bezierCurveTo(-0.18, 0.20, -0.11, 0.45, 0.02, 0.48);
  g.bezierCurveTo(0.15, 0.47, 0.20, 0.22, 0.13, 0.00);
  g.quadraticCurveTo(0, -0.06, -0.13, 0.00);
  g.closePath();
  g.fill();

  g.restore();
}

function drawSingleHorn(g, ink, x, y, rot = 0, scale = 1) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.scale(scale, scale);

  // Pangkal cula sedikit lebih hangat agar menyatu ke moncong
  g.fillStyle = ink(PAL.hornBase);
  fillEllipse(g, 0, 0.04, 0.33, 0.18, 0.08);

  // Cula SATU kecil membulat krem tulang (#e8dcc0), lucu tidak tajam
  g.fillStyle = ink(PAL.horn);
  g.beginPath();
  g.moveTo(-0.27, 0.04);
  g.bezierCurveTo(-0.34, 0.38, -0.24, 0.78, -0.04, 0.86);
  g.bezierCurveTo(0.14, 0.90, 0.26, 0.64, 0.27, 0.22);
  g.quadraticCurveTo(0.26, 0.02, 0.16, -0.04);
  g.quadraticCurveTo(-0.06, -0.10, -0.27, 0.04);
  g.closePath();
  g.fill();

  // Garis cincin halus di cula (print)
  g.strokeStyle = ink(PAL.hornLine, 'print');
  g.lineWidth = 0.028;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.19, 0.24);
  g.quadraticCurveTo(-0.02, 0.19, 0.19, 0.25);
  g.moveTo(-0.15, 0.46);
  g.quadraticCurveTo(-0.02, 0.42, 0.14, 0.48);
  g.stroke();

  g.restore();
}

// Tubuh bulat gemuk seperti bantal dengan pelat lipatan kulit karton bertumpuk
function drawArmoredBody(g, ink, cx, cy, {
  rot = 0,
  scaleX = 1,
  scaleY = 1,
  tailAngle = 0,
} = {}) {
  g.save();
  g.translate(cx, cy);
  if (rot) g.rotate(rot);
  if (scaleX !== 1 || scaleY !== 1) g.scale(scaleX, scaleY);

  // Ekor di belakang pinggul kanan
  drawTail(g, ink, 2.02, 0.28, tailAngle);

  // 1. Lapisan dasar tubuh (bayangan tepi paling belakang, lebih gemuk seperti bantal)
  g.fillStyle = ink(PAL.skinDark);
  g.beginPath();
  g.moveTo(-1.86, 0.16);
  g.bezierCurveTo(-1.76, 1.56, -0.58, 2.08, 0.56, 1.94);
  g.bezierCurveTo(1.72, 1.78, 2.38, 1.02, 2.30, -0.22);
  g.bezierCurveTo(2.22, -1.32, 1.40, -1.76, 0.22, -1.76);
  g.bezierCurveTo(-1.04, -1.76, -1.96, -1.10, -1.86, 0.16);
  g.closePath();
  g.fill();

  // 2. Pelat pinggul belakang (lapisan kertas terpisah)
  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(0.54, 1.84);
  g.bezierCurveTo(1.56, 1.74, 2.22, 0.98, 2.18, -0.18);
  g.bezierCurveTo(2.14, -1.18, 1.44, -1.66, 0.62, -1.66);
  g.bezierCurveTo(0.94, -0.88, 0.98, 0.76, 0.54, 1.84);
  g.closePath();
  g.fill();

  // 3. Pelat perut / punggung tengah (lebih terang, bertumpuk di atas pinggul)
  g.fillStyle = ink(PAL.skinLight);
  g.beginPath();
  g.moveTo(-0.84, 1.88);
  g.bezierCurveTo(-0.12, 2.06, 0.54, 1.96, 0.96, 1.62);
  g.bezierCurveTo(1.26, 0.80, 1.26, -0.70, 0.88, -1.60);
  g.bezierCurveTo(0.28, -1.74, -0.56, -1.68, -1.08, -1.44);
  g.bezierCurveTo(-0.74, -0.50, -0.72, 0.92, -0.84, 1.88);
  g.closePath();
  g.fill();

  // Perut bawah sedikit lebih lembut (flat print)
  g.fillStyle = ink(PAL.belly, 'print');
  g.save();
  g.globalAlpha = 0.45;
  fillEllipse(g, 0.08, -1.12, 0.92, 0.40, -0.05);
  g.restore();

  // 4. Pelat bahu depan (bertumpuk di atas pelat tengah, khas punuk badak jawa)
  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(-1.80, 0.20);
  g.bezierCurveTo(-1.72, 1.46, -0.94, 2.00, -0.22, 1.96);
  g.bezierCurveTo(0.08, 1.10, 0.04, -0.44, -0.38, -1.50);
  g.bezierCurveTo(-1.14, -1.50, -1.88, -0.84, -1.80, 0.20);
  g.closePath();
  g.fill();

  // 5. Lipatan pelat leher (kerah karton berlapis sebelum kepala)
  g.fillStyle = ink(PAL.skinDark);
  g.beginPath();
  g.moveTo(-1.94, 0.26);
  g.bezierCurveTo(-1.86, 1.24, -1.38, 1.76, -0.82, 1.78);
  g.bezierCurveTo(-0.66, 0.98, -0.70, -0.28, -1.04, -1.24);
  g.bezierCurveTo(-1.60, -1.16, -2.02, -0.54, -1.94, 0.26);
  g.closePath();
  g.fill();

  g.fillStyle = ink(PAL.skinLight);
  g.beginPath();
  g.moveTo(-1.86, 0.30);
  g.bezierCurveTo(-1.80, 1.14, -1.44, 1.58, -0.98, 1.62);
  g.bezierCurveTo(-0.88, 0.90, -0.92, -0.22, -1.20, -1.06);
  g.bezierCurveTo(-1.62, -0.96, -1.92, -0.40, -1.86, 0.30);
  g.closePath();
  g.fill();

  // Tekstur bintik/sisik halus khas badak jawa (print sangat tipis)
  g.fillStyle = ink(PAL.skinDark, 'print');
  g.save();
  g.globalAlpha = 0.26;
  const pebbles = [
    [1.46, 0.56, 0.10], [1.66, 0.14, 0.08], [1.34, -0.28, 0.09],
    [0.24, 0.92, 0.09], [0.52, 0.36, 0.08], [0.16, -0.12, 0.09],
    [-0.52, 0.78, 0.08], [-0.42, 0.18, 0.09],
  ];
  for (const [px, py, r] of pebbles) {
    fillEllipse(g, px, py, r, r * 0.78, 0.2);
  }
  g.restore();

  g.restore();
}

// Kontur Topeng Senyap Badak: menutup penuh muka dari dahi sampai ujung moncong & dagu
function traceRhinoMaskOutline(g) {
  g.beginPath();
  // Dahi di antara kedua telinga
  g.moveTo(0.56, 0.86);
  g.bezierCurveTo(0.20, 1.24, -0.44, 1.28, -0.88, 1.06);
  g.bezierCurveTo(-1.18, 0.88, -1.32, 0.56, -1.44, 0.34);
  // Menutup penuh moncong badak yang memanjang ke kiri
  g.bezierCurveTo(-1.74, 0.16, -1.84, -0.22, -1.68, -0.60);
  g.bezierCurveTo(-1.50, -0.96, -1.04, -1.08, -0.42, -1.04);
  // Rahang bawah & pipi kanan
  g.bezierCurveTo(0.16, -1.00, 0.62, -0.68, 0.72, -0.06);
  g.bezierCurveTo(0.76, 0.36, 0.70, 0.68, 0.56, 0.86);
  g.closePath();
}

// Kepala badak jawa menghadap KIRI (3/4 samping)
// masked = true untuk pose 01-04 (Topeng Senyap), false untuk pose 05_bebas (wajah ramah asli)
function drawRhinoHead(g, ink, hx, hy, {
  rot = 0,
  masked = true,
  crack = 0.12,
  earBackRot = 0.18,
  earFrontRot = -0.10,
  happy = false,
} = {}) {
  g.save();
  g.translate(hx, hy);
  if (rot) g.rotate(rot);

  // Telinga jauh (kiri-atas kepala, di luar topeng)
  drawRhinoEar(g, ink, -0.24, 1.18, earBackRot, 0.94, true);

  // Bentuk kepala bulat gemuk menyambung ke moncong ke arah kiri
  g.fillStyle = ink(PAL.skin);
  g.beginPath();
  g.moveTo(0.84, 0.24);
  g.bezierCurveTo(0.92, 1.02, 0.26, 1.38, -0.44, 1.24);
  g.bezierCurveTo(-0.92, 1.14, -1.20, 0.80, -1.36, 0.42);
  // Lengkung moncong ke kiri
  g.bezierCurveTo(-1.66, 0.24, -1.78, -0.14, -1.62, -0.52);
  g.bezierCurveTo(-1.44, -0.92, -0.94, -1.04, -0.34, -1.02);
  g.bezierCurveTo(0.42, -1.00, 0.96, -0.52, 0.84, 0.24);
  g.closePath();
  g.fill();

  // Pelat pipi / rahang berlapis sedikit lebih terang
  g.fillStyle = ink(PAL.skinLight);
  g.beginPath();
  g.moveTo(0.68, 0.14);
  g.bezierCurveTo(0.72, 0.78, 0.22, 1.12, -0.34, 1.04);
  g.bezierCurveTo(-0.62, 0.98, -0.82, 0.66, -0.84, 0.16);
  g.bezierCurveTo(-0.86, -0.42, -0.44, -0.86, 0.12, -0.82);
  g.bezierCurveTo(0.56, -0.78, 0.74, -0.34, 0.68, 0.14);
  g.closePath();
  g.fill();

  if (masked) {
    // Tali kertas tipis pengikat topeng ke belakang kepala
    g.strokeStyle = ink('#4a3c34', 'print');
    g.lineWidth = 0.075;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0.58, 0.22);
    g.quadraticCurveTo(0.76, 0.28, 0.86, 0.24);
    g.stroke();

    // Topeng Senyap menutup penuh seluruh muka (dahi sampai ujung moncong & dagu)
    drawFaceMask(g, ink, traceRhinoMaskOutline, {
      eyes: [
        [-0.64, 0.24, 0.22],
        [0.04, 0.26, 0.26],
      ],
      crack,
      seed: 711,
      rimInset: 0.085,
    });

    // Telinga dekat (di atas/luar topeng)
    drawRhinoEar(g, ink, 0.44, 1.12, earFrontRot, 1.04, false);

    // Cula SATU menembus/menonjol keluar dari bagian depan topeng
    drawSingleHorn(g, ink, -1.30, 0.08, 0.42, 0.96);
  } else {
    // Telinga dekat
    drawRhinoEar(g, ink, 0.44, 1.12, earFrontRot, 1.04, false);

    // Pose 05_bebas: wajah asli Badak Jawa tanpa topeng — ramah & ceria!
    // Moncong bulat lembut
    g.fillStyle = ink(PAL.skinLight);
    g.beginPath();
    g.moveTo(-0.84, 0.18);
    g.bezierCurveTo(-1.42, 0.24, -1.78, -0.08, -1.68, -0.52);
    g.bezierCurveTo(-1.58, -0.92, -1.08, -1.02, -0.62, -0.88);
    g.bezierCurveTo(-0.50, -0.52, -0.58, -0.06, -0.84, 0.18);
    g.closePath();
    g.fill();

    // Cula SATU ramah di ujung moncong
    drawSingleHorn(g, ink, -1.30, 0.12, 0.36, 0.94);

    // Lubang hidung imut (print)
    g.fillStyle = ink(PAL.skinDeep, 'print');
    fillEllipse(g, -1.38, -0.32, 0.10, 0.07, -0.3);

    // Pipi merah muda lembut (#e36c62) tepat di bawah mata dekat (3/4 samping)
    g.fillStyle = ink(PAL.cheek);
    fillEllipse(g, 0.22, -0.22, 0.26, 0.16, -0.10);

    // Dua mata bulat besar coklat ramah (tampak 3/4 menghadap kiri)
    const eyes = [
      { ex: -0.64, ey: 0.24, rx: 0.22, ry: 0.25 },
      { ex: 0.02, ey: 0.26, rx: 0.27, ry: 0.29 },
    ];
    for (const e of eyes) {
      g.fillStyle = ink(PAL.sclera);
      fillEllipse(g, e.ex, e.ey, e.rx, e.ry, 0);

      g.fillStyle = ink(PAL.iris, 'print');
      fillEllipse(g, e.ex - 0.05, e.ey + 0.01, e.rx * 0.68, e.ry * 0.72, 0);

      g.fillStyle = ink(PAL.pupil, 'print');
      fillEllipse(g, e.ex - 0.06, e.ey + 0.01, e.rx * 0.36, e.ry * 0.40, 0);

      // Kilau mata bersinar senang
      g.fillStyle = ink(PAL.sclera, 'print');
      fillEllipse(g, e.ex - 0.11, e.ey + 0.09, e.rx * 0.24, e.ry * 0.22, 0);
      fillEllipse(g, e.ex + 0.04, e.ey - 0.06, e.rx * 0.11, e.ry * 0.10, 0);

      // Kelopak atas ramah
      g.strokeStyle = ink(INK, 'print');
      g.lineWidth = 0.048;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(e.ex - e.rx * 1.02, e.ey + e.ry * 0.34);
      g.quadraticCurveTo(e.ex, e.ey + e.ry * 1.24, e.ex + e.rx * 1.02, e.ey + e.ry * 0.30);
      g.stroke();
    }

    // Alis ceria terangkat
    g.strokeStyle = ink(PAL.skinDeep, 'print');
    g.lineWidth = 0.042;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.84, 0.58);
    g.quadraticCurveTo(-0.62, 0.72, -0.44, 0.60);
    g.moveTo(-0.20, 0.64);
    g.quadraticCurveTo(0.06, 0.78, 0.30, 0.60);
    g.stroke();

    // Senyum lebar gembira
    if (happy) {
      g.fillStyle = ink(PAL.mouthDark);
      g.beginPath();
      g.moveTo(-1.38, -0.58);
      g.quadraticCurveTo(-0.92, -0.70, -0.42, -0.50);
      g.bezierCurveTo(-0.50, -0.84, -0.96, -0.94, -1.38, -0.58);
      g.closePath();
      g.fill();

      g.fillStyle = ink(PAL.tongue, 'print');
      fillEllipse(g, -0.86, -0.76, 0.22, 0.09, 0.10);

      g.strokeStyle = ink(INK, 'print');
      g.lineWidth = 0.040;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(-1.42, -0.56);
      g.quadraticCurveTo(-0.92, -0.70, -0.38, -0.48);
      g.stroke();
    }
  }

  g.restore();
}

// Garis gerak kertas pendek untuk pose 04_jurus (digambar sebagai extra cardstock)
function makeMotionStrip(len, thickness) {
  return (g, ink) => {
    g.fillStyle = ink(PAL.motion);
    g.beginPath();
    g.moveTo(-len * 0.5, 0);
    g.quadraticCurveTo(0, thickness * 0.65, len * 0.5, thickness * 0.42);
    g.quadraticCurveTo(len * 0.36, 0, len * 0.5, -thickness * 0.42);
    g.quadraticCurveTo(0, -thickness * 0.65, -len * 0.5, 0);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(PAL.motionEdge, 'print');
    g.lineWidth = 0.032;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-len * 0.30, 0);
    g.lineTo(len * 0.32, 0);
    g.stroke();
  };
}

// ---------------------------------------------------------------------------
// 5 Pose Badak Jawa (y = 0 dasar kaki, x = 0 tengah, menghadap KIRI)
// ---------------------------------------------------------------------------

function pose01Standby(g, ink) {
  // Kaki jauh (pendek tebal, sebagian tertutup perut bantal)
  drawStubbyLeg(g, ink, 0.68, 1.48, 0.12, 0.84, 0.76, PAL.skinDark, { rot: 0.03, nailScale: 0.92 });
  drawStubbyLeg(g, ink, -1.04, 1.48, 0.12, 0.84, 0.76, PAL.skinDark, { rot: -0.04, nailScale: 0.92 });

  // Tubuh bantal bulat gemuk berlapis karton
  drawArmoredBody(g, ink, 0.34, 2.66, { rot: 0.02, tailAngle: 0.04 });

  // Kaki dekat pendek gemuk menjejak y = 0
  drawStubbyLeg(g, ink, 1.44, 1.52, 0.0, 0.94, 0.84, PAL.skin, { rot: -0.02 });
  drawStubbyLeg(g, ink, -0.56, 1.52, 0.0, 0.94, 0.84, PAL.skin, { rot: 0.02 });

  // Kepala + Topeng Senyap (puncak telinga ~5.42 -> ~816 px di frame 6.8)
  drawRhinoHead(g, ink, -1.24, 3.60, {
    rot: 0.03,
    masked: true,
    crack: 0.12,
    earBackRot: 0.18,
    earFrontRot: -0.08,
  });
}

function pose02Serang(g, ink) {
  // Kaki jauh mendorong dari belakang & melangkah maju ke kiri
  drawStubbyLeg(g, ink, 0.84, 1.46, 0.12, 0.84, 0.76, PAL.skinDark, { rot: 0.18, nailScale: 0.92 });
  drawStubbyLeg(g, ink, -1.14, 1.44, 0.12, 0.84, 0.76, PAL.skinDark, { rot: -0.16, nailScale: 0.92 });

  // Tubuh condong maju ke kiri
  drawArmoredBody(g, ink, 0.26, 2.58, { rot: 0.11, tailAngle: 0.42 });

  // Kaki dekat pendek menjejak kuat
  drawStubbyLeg(g, ink, 1.52, 1.48, 0.0, 0.94, 0.84, PAL.skin, { rot: 0.16 });
  drawStubbyLeg(g, ink, -0.66, 1.46, 0.0, 0.94, 0.84, PAL.skin, { rot: -0.14 });

  // Kepala mencondong ke kiri siap menyerang
  drawRhinoHead(g, ink, -1.38, 3.38, {
    rot: 0.16,
    masked: true,
    crack: 0.16,
    earBackRot: -0.16,
    earFrontRot: -0.32,
  });
}

function pose03Kena(g, ink) {
  // Badan terdorong sedikit ke kanan, kaki belakang menahan
  drawStubbyLeg(g, ink, 0.88, 1.48, 0.10, 0.84, 0.76, PAL.skinDark, { rot: -0.14, nailScale: 0.92 });
  drawStubbyLeg(g, ink, -0.92, 1.56, 0.26, 0.82, 0.74, PAL.skinDark, { rot: -0.20, nailScale: 0.92 });

  // Tubuh bergoyang ke kanan
  drawArmoredBody(g, ink, 0.54, 2.66, { rot: -0.11, tailAngle: -0.28 });

  // Kaki dekat menahan di y = 0
  drawStubbyLeg(g, ink, 1.62, 1.48, 0.0, 0.94, 0.84, PAL.skin, { rot: -0.12 });
  drawStubbyLeg(g, ink, -0.36, 1.54, 0.06, 0.92, 0.82, PAL.skin, { rot: -0.16 });

  // Kepala terdorong ke kanan-atas; YANG KENA ADALAH TOPENG (crack 0.95, tanpa luka/ekspresi sakit!)
  drawRhinoHead(g, ink, -0.96, 3.70, {
    rot: -0.22,
    masked: true,
    crack: 0.95,
    earBackRot: 0.34,
    earFrontRot: 0.18,
  });
}

function pose04Jurus(g, ink) {
  // "Seruduk Cula": kaki belakang menjejak mendorong kuat, tubuh condong rendah ke kiri
  drawStubbyLeg(g, ink, 0.96, 1.46, 0.10, 0.84, 0.76, PAL.skinDark, { rot: 0.28, nailScale: 0.92 });
  drawStubbyLeg(g, ink, -1.06, 1.38, 0.16, 0.82, 0.74, PAL.skinDark, { rot: -0.22, nailScale: 0.92 });

  // Tubuh menunduk menyeruduk ke kiri
  drawArmoredBody(g, ink, 0.24, 2.48, { rot: 0.20, tailAngle: 0.65 });

  // Kaki dekat: belakang menjejak kuat di y = 0, depan melangkah rendah
  drawStubbyLeg(g, ink, 1.66, 1.50, 0.0, 0.94, 0.84, PAL.skin, { rot: 0.26 });
  drawStubbyLeg(g, ink, -0.60, 1.38, 0.02, 0.92, 0.82, PAL.skin, { rot: -0.20 });

  // Kepala menunduk rendah, cula mengarah ke depan (kiri)
  drawRhinoHead(g, ink, -1.48, 2.86, {
    rot: 0.48,
    masked: true,
    crack: 0.18,
    earBackRot: -0.36,
    earFrontRot: -0.48,
  });
}

function pose05Bebas(g, ink) {
  // Kaki jauh menjejak ceria
  drawStubbyLeg(g, ink, 0.74, 1.50, 0.12, 0.84, 0.76, PAL.skinDark, { rot: 0.08, nailScale: 0.92 });
  drawStubbyLeg(g, ink, -1.02, 1.50, 0.14, 0.84, 0.76, PAL.skinDark, { rot: -0.08, nailScale: 0.92 });

  // Tubuh sedikit terangkat riang
  drawArmoredBody(g, ink, 0.42, 2.74, { rot: -0.07, tailAngle: 0.58 });

  // Kaki belakang dekat menjejak y = 0; satu kaki depan dekat terangkat riang!
  drawStubbyLeg(g, ink, 1.48, 1.52, 0.0, 0.94, 0.84, PAL.skin, { rot: 0.06 });
  drawStubbyLeg(g, ink, -0.58, 1.82, 0.62, 0.88, 0.78, PAL.skin, { rot: -0.78 });

  // Wajah badak asli tanpa topeng: mata bulat coklat ramah, pipi merah muda, senyum lebar!
  drawRhinoHead(g, ink, -1.14, 3.70, {
    rot: -0.08,
    masked: false,
    earBackRot: 0.24,
    earFrontRot: 0.02,
    happy: true,
  });
}

// ---------------------------------------------------------------------------
// Ekspor CHARACTER sesuai kontrak ArtSource/banten/karakter_common.js
// ---------------------------------------------------------------------------

export const CHARACTER = {
  id: 'badak',
  name: 'Badak Jawa',
  frame: 6.8,
  w: 7.6,
  h: 6.6,
  seed: 701,
  poses: [
    {
      id: '01_standby',
      title: '1. Siaga',
      sub: 'Bertopeng Senyap',
      draw: pose01Standby,
    },
    {
      id: '02_serang',
      title: '2. Serang',
      sub: 'Ancang-ancang Maju',
      draw: pose02Serang,
    },
    {
      id: '03_kena',
      title: '3. Topeng Retak',
      sub: 'Topeng Senyap Retak',
      draw: pose03Kena,
    },
    {
      id: '04_jurus',
      title: '4. Seruduk Cula',
      sub: 'Menunduk Menyeruduk',
      draw: pose04Jurus,
      extras: [
        { draw: makeMotionStrip(0.76, 0.20), x: 2.52, y: 3.68, rot: 0.10, w: 1.2, h: 0.7 },
        { draw: makeMotionStrip(0.64, 0.18), x: 2.66, y: 3.06, rot: 0.04, w: 1.1, h: 0.6 },
        { draw: makeMotionStrip(0.54, 0.16), x: 2.54, y: 2.46, rot: -0.04, w: 1.0, h: 0.6 },
      ],
    },
    {
      id: '05_bebas',
      title: '5. Bebas!',
      sub: 'Topeng Robek, Riang',
      draw: pose05Bebas,
      extras: [
        { draw: (g, ink) => drawTopengFragment(g, ink, 1, 0, 0, 0.50, 0), x: -2.44, y: 5.30, rot: 0.44, w: 1.6, h: 1.6 },
        { draw: (g, ink) => drawTopengFragment(g, ink, 2, 0, 0, 0.46, 0), x: -2.62, y: 2.02, rot: -0.58, w: 1.5, h: 1.5 },
        { draw: (g, ink) => drawTopengFragment(g, ink, 3, 0, 0, 0.48, 0), x: 0.22, y: 5.42, rot: -0.24, w: 1.5, h: 1.5 },
      ],
    },
  ],
};
