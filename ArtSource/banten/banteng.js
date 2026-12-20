// Banteng Papercraft 5-Pose Character Module (TASK-007 bagian 1)
// Gaya satu keluarga dengan tuyul resmi (ArtSource/tuyul_papercraft/tuyul_papercraft.js).
// Menghadap ke KIRI (3/4 samping), kaki di y = 0, tengah x = 0, frame = 7.35 (1.4x tuyul).

import { INK } from './karakter_common.js';
import { drawFaceMask, drawTopengFragment } from './topeng_senyap.js';

const PAL = {
  coat: '#a5533a',        // coklat kemerahan dasar
  coatLight: '#c06a4c',   // terang hangat
  coatDark: '#7f3d2b',    // gelap / kaki belakang / lipatan
  coatDeep: '#5e2b1d',    // aksen garis dalam
  hump: '#994a33',        // punuk bahu
  muzzle: '#e9d6bd',      // moncong krem pucat
  muzzleShade: '#d5bfa1', // bayangan moncong
  sock: '#f4ecdc',        // "kaus kaki" putih & bercak pantat
  sockBack: '#e2d7c3',    // kaus kaki bagian belakang (lebih redup)
  hoof: '#4a2f24',        // kuku gelap hangat
  hoofLight: '#664335',   // kilau kuku
  horn: '#d9cfb8',        // tanduk krem-abu
  hornTip: '#6b5e4f',     // ujung tanduk lebih gelap
  hornRing: '#a89c84',    // garis cincin tanduk
  earInner: '#d49a84',    // daun telinga dalam
  earDeep: '#a66a55',     // lipatan telinga
  tailTuft: '#5b2b1d',    // rumbai ekor gelap
  sclera: '#fcf8ee',      // putih mata
  iris: '#2c1e18',        // mata hitam-coklat ramah
  cheek: '#e36c62',       // pipi merah muda lembut
  mouthDark: '#5d2b26',   // dalam mulut
  tongue: '#df7b78',      // lidah
  dirt: '#b89468',        // serpih tanah jurus
  dirtDark: '#8a6842',    // serpih tanah gelap
  dust: '#e6d7bd',        // gumpal debu kertas kecil
  maskShard: '#2b2630',   // serpih kecil topeng retak
  maskRim: '#3a3440',
  maskCrack: '#6b5a7a',
};

// ---------------------------------------------------------------------------
// Primitif gambar (unit dunia, y ke atas)
// ---------------------------------------------------------------------------

function fillEllipse(g, cx, cy, rx, ry, rot = 0) {
  g.beginPath();
  g.ellipse(cx, cy, rx, ry, rot, 0, Math.PI * 2);
  g.fill();
}

function fillCurvedLimb(g, p0, p1, p2, w0, w1, w2, steps = 20) {
  const L = [];
  const R = [];
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const mt = 1 - t;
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

// Kaki banteng gemuk dengan "kaus kaki" putih di bagian bawah dan kuku bulat
function drawLeg(g, ink, hip, knee, ankle, {
  isBack = false,
  wHip = 0.78,
  wKnee = 0.56,
  wAnkle = 0.44,
  hoofRot = 0,
} = {}) {
  const coatCol = isBack ? PAL.coatDark : PAL.coat;
  const sockCol = isBack ? PAL.sockBack : PAL.sock;

  // Bagian atas kaki (bulu coklat kemerahan)
  g.fillStyle = ink(coatCol);
  fillCurvedLimb(g, hip, knee, ankle, wHip, wKnee, wAnkle);

  // Titik awal kaus kaki (~45% bawah kaki, sekitar lutut ke pergelangan)
  const midX = (hip[0] + 2 * knee[0] + ankle[0]) * 0.25;
  const midY = (hip[1] + 2 * knee[1] + ankle[1]) * 0.25;
  const lowCtrl = [
    (knee[0] + ankle[0]) * 0.5,
    (knee[1] + ankle[1]) * 0.5,
  ];

  // "Kaus kaki" putih khas banteng
  g.fillStyle = ink(sockCol);
  fillCurvedLimb(g, [midX, midY], lowCtrl, ankle, wKnee * 0.96, wAnkle * 1.04, wAnkle * 0.96);

  // Garis batas atas kaus kaki lembut (print)
  const ang = Math.atan2(ankle[1] - knee[1], ankle[0] - knee[0]);
  g.save();
  g.translate(midX, midY);
  g.rotate(ang + Math.PI / 2);
  g.strokeStyle = ink(PAL.coatDeep, 'print');
  g.lineWidth = 0.024;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-wKnee * 0.42, 0.02);
  g.quadraticCurveTo(0, -0.05, wKnee * 0.42, 0.02);
  g.stroke();
  g.restore();

  // Kuku bulat kokoh menempel mulus di ujung kaki
  g.save();
  g.translate(ankle[0], ankle[1] - 0.04);
  g.rotate(hoofRot);

  g.fillStyle = ink(PAL.hoof);
  g.beginPath();
  g.moveTo(-0.28, 0.20);
  g.bezierCurveTo(-0.34, 0.04, -0.32, -0.14, -0.14, -0.16);
  g.lineTo(0.18, -0.16);
  g.bezierCurveTo(0.30, -0.15, 0.30, 0.04, 0.22, 0.20);
  g.quadraticCurveTo(-0.03, 0.25, -0.28, 0.20);
  g.closePath();
  g.fill();

  // Belahan kuku (print)
  g.strokeStyle = ink(PAL.hoofLight, 'print');
  g.lineWidth = 0.032;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-0.08, 0.12);
  g.lineTo(-0.10, -0.12);
  g.stroke();

  g.restore();
}

// Ekor berumbai kecil di sisi kanan pantat
function drawTail(g, ink, bx, by, { lift = 0, curl = 0 } = {}) {
  const p0 = [bx, by];
  const p1 = [bx + 0.52 + lift * 0.20, by - 0.25 + lift * 0.65];
  const p2 = [bx + 0.68 + curl * 0.22, by - 1.05 + lift * 1.35];

  g.fillStyle = ink(PAL.coatDark);
  fillCurvedLimb(g, p0, p1, p2, 0.20, 0.14, 0.11);

  // Rumbai ujung ekor gelap
  const tipAng = Math.atan2(p2[1] - p1[1], p2[0] - p1[0]);
  g.save();
  g.translate(p2[0], p2[1]);
  g.rotate(tipAng);
  g.fillStyle = ink(PAL.tailTuft);
  g.beginPath();
  g.moveTo(-0.08, 0);
  g.bezierCurveTo(0.08, 0.22, 0.34, 0.24, 0.50, 0.04);
  g.bezierCurveTo(0.56, -0.02, 0.54, -0.08, 0.44, -0.12);
  g.bezierCurveTo(0.28, -0.24, 0.06, -0.20, -0.08, 0);
  g.closePath();
  g.fill();

  g.strokeStyle = ink(INK, 'print');
  g.lineWidth = 0.024;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.06, 0.04);
  g.quadraticCurveTo(0.24, 0.08, 0.38, 0.02);
  g.moveTo(0.06, -0.05);
  g.quadraticCurveTo(0.22, -0.09, 0.34, -0.06);
  g.stroke();
  g.restore();
}

// Telinga banteng menyamping (side = -1 kiri/depan, +1 kanan/belakang)
function drawEar(g, ink, x, y, side, rotDeg = 0, scale = 1) {
  const rad = (rotDeg * Math.PI) / 180;
  g.save();
  g.translate(x, y);
  g.scale(side * scale, scale);
  g.rotate(rad);

  g.fillStyle = ink(side > 0 ? PAL.coat : PAL.coatDark);
  g.beginPath();
  g.moveTo(-0.18, 0.20);
  g.bezierCurveTo(0.18, 0.42, 0.68, 0.38, 0.92, 0.10);
  g.bezierCurveTo(0.98, 0.02, 0.94, -0.12, 0.80, -0.20);
  g.bezierCurveTo(0.54, -0.34, 0.14, -0.32, -0.20, -0.14);
  g.closePath();
  g.fill();

  g.fillStyle = ink(PAL.earInner);
  g.beginPath();
  g.moveTo(0.02, 0.10);
  g.bezierCurveTo(0.26, 0.22, 0.58, 0.18, 0.72, 0.02);
  g.bezierCurveTo(0.56, -0.16, 0.24, -0.18, 0.00, -0.06);
  g.closePath();
  g.fill();

  g.strokeStyle = ink(PAL.earDeep, 'print');
  g.lineWidth = 0.028;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.10, 0.02);
  g.quadraticCurveTo(0.36, 0.04, 0.58, 0.00);
  g.stroke();

  g.restore();
}

// Tanduk kecil melengkung ke atas-dalam (krem-abu dengan ujung lebih gelap)
function drawHorn(g, ink, x, y, side, rotDeg = 0, scale = 1) {
  const rad = (rotDeg * Math.PI) / 180;
  g.save();
  g.translate(x, y);
  g.scale(side * scale, scale);
  g.rotate(rad);

  // Pangkal & batang tanduk melengkung keluar lalu naik melengkung ke dalam
  g.fillStyle = ink(PAL.horn);
  g.beginPath();
  g.moveTo(-0.26, -0.06);
  g.bezierCurveTo(0.10, -0.12, 0.54, 0.08, 0.68, 0.50);
  g.bezierCurveTo(0.76, 0.76, 0.62, 1.06, 0.30, 1.18);
  g.bezierCurveTo(0.20, 1.22, 0.14, 1.16, 0.20, 1.08);
  g.bezierCurveTo(0.38, 0.88, 0.42, 0.66, 0.30, 0.46);
  g.bezierCurveTo(0.18, 0.28, -0.06, 0.22, -0.26, 0.24);
  g.closePath();
  g.fill();

  // Ujung tanduk lebih gelap (#6b5e4f)
  g.fillStyle = ink(PAL.hornTip, 'print');
  g.beginPath();
  g.moveTo(0.58, 0.70);
  g.bezierCurveTo(0.68, 0.90, 0.56, 1.10, 0.30, 1.18);
  g.bezierCurveTo(0.20, 1.22, 0.14, 1.16, 0.20, 1.08);
  g.bezierCurveTo(0.34, 0.92, 0.40, 0.78, 0.38, 0.64);
  g.quadraticCurveTo(0.49, 0.65, 0.58, 0.70);
  g.closePath();
  g.fill();

  // Cincin pangkal tanduk (print)
  g.strokeStyle = ink(PAL.hornRing, 'print');
  g.lineWidth = 0.028;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(0.06, -0.02); g.quadraticCurveTo(0.08, 0.14, 0.00, 0.24);
  g.moveTo(0.22, 0.04);  g.quadraticCurveTo(0.24, 0.20, 0.16, 0.31);
  g.moveTo(0.37, 0.17);  g.quadraticCurveTo(0.36, 0.32, 0.28, 0.41);
  g.stroke();

  g.restore();
}

// Badan bulat gemuk banteng + punuk bahu + bercak putih pantat
function drawBody(g, ink, cx, cy, { tilt = 0, scaleX = 1, scaleY = 1 } = {}) {
  g.save();
  g.translate(cx, cy);
  g.rotate(tilt);
  g.scale(scaleX, scaleY);

  // Punuk kecil di bahu depan-atas (khas banteng)
  g.fillStyle = ink(PAL.hump);
  g.beginPath();
  g.moveTo(-1.45, 0.70);
  g.bezierCurveTo(-1.35, 1.48, -0.70, 1.88, -0.08, 1.66);
  g.bezierCurveTo(0.36, 1.50, 0.58, 1.15, 0.64, 0.76);
  g.closePath();
  g.fill();

  // Badan utama bulat gemuk
  g.fillStyle = ink(PAL.coat);
  g.beginPath();
  g.moveTo(-1.95, 0.18);
  g.bezierCurveTo(-2.06, 0.98, -1.35, 1.48, -0.20, 1.44);
  g.bezierCurveTo(1.10, 1.40, 2.08, 0.96, 2.12, 0.06);
  g.bezierCurveTo(2.16, -0.84, 1.38, -1.36, 0.10, -1.38);
  g.bezierCurveTo(-1.18, -1.40, -1.84, -0.78, -1.95, 0.18);
  g.closePath();
  g.fill();

  // Bercak putih di pantat (tampak sebagian di sisi kanan belakang)
  g.fillStyle = ink(PAL.sock);
  g.beginPath();
  g.moveTo(1.52, 0.62);
  g.bezierCurveTo(1.94, 0.50, 2.13, 0.14, 2.06, -0.34);
  g.bezierCurveTo(1.98, -0.74, 1.66, -1.00, 1.24, -1.04);
  g.bezierCurveTo(1.16, -0.66, 1.16, -0.14, 1.30, 0.28);
  g.quadraticCurveTo(1.38, 0.52, 1.52, 0.62);
  g.closePath();
  g.fill();

  // Garis lipatan lembut pemisah pantat (print)
  g.strokeStyle = ink(PAL.coatDark, 'print');
  g.lineWidth = 0.026;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(1.24, 0.42);
  g.quadraticCurveTo(1.06, -0.12, 1.16, -0.86);
  g.stroke();

  // Sorotan cahaya matte hangat di punggung kiri-atas (print)
  g.fillStyle = ink(PAL.coatLight, 'print');
  g.save();
  g.globalAlpha = 0.42;
  fillEllipse(g, -0.58, 0.92, 0.88, 0.36, -0.16);
  fillEllipse(g, -0.64, 1.38, 0.42, 0.18, -0.06);
  g.restore();

  // Bayangan perut bawah lembut (print)
  g.fillStyle = ink(PAL.coatDark, 'print');
  g.save();
  g.globalAlpha = 0.32;
  fillEllipse(g, 0.04, -0.96, 1.38, 0.30, 0.04);
  g.restore();

  // Lipatan bahu depan (print)
  g.strokeStyle = ink(PAL.coatDeep, 'print');
  g.lineWidth = 0.032;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-1.18, 0.56);
  g.quadraticCurveTo(-1.42, -0.06, -1.16, -0.64);
  g.stroke();

  g.restore();
}

// Kontur Topeng Senyap Banteng: menutup penuh kepala sapi yang lebar sampai ujung moncong lebar
function traceBantengMaskOutline(g) {
  g.beginPath();
  // Dahi lebar di bawah pangkal tanduk
  g.moveTo(-0.08, 1.04);
  g.bezierCurveTo(0.46, 1.04, 0.94, 0.80, 1.08, 0.24);
  // Pipi kanan mengecil sedikit lalu melebar mengikuti moncong sapi
  g.bezierCurveTo(1.12, -0.18, 0.92, -0.48, 0.68, -0.78);
  g.bezierCurveTo(0.56, -1.16, 0.14, -1.36, -0.46, -1.34);
  // Moncong bawah lebar membulat
  g.bezierCurveTo(-1.08, -1.32, -1.38, -1.04, -1.34, -0.58);
  // Pipi kiri & dahi kiri kembali ke tengah dahi
  g.bezierCurveTo(-1.32, -0.16, -1.26, 0.34, -1.04, 0.76);
  g.bezierCurveTo(-0.84, 1.00, -0.48, 1.04, -0.08, 1.04);
  g.closePath();
}

// Kepala banteng: tanduk, telinga, jambul kecil, moncong krem pucat, Topeng Senyap (01-04) atau wajah ramah (05)
function drawHead(g, ink, hx, hy, {
  tilt = 0,
  earLRot = -8,
  earRRot = -10,
  masked = true,
  crack = 0.08,
  maskRot = 0.04,
  happy = false,
} = {}) {
  g.save();
  g.translate(hx, hy);
  g.rotate(tilt);

  // Telinga kiri (sisi jauh/kiri) & kanan (sisi dekat/kanan) di luar topeng
  drawEar(g, ink, -0.78, 0.44, -1, earLRot, 0.96);
  drawEar(g, ink, 0.82, 0.38, 1, earRRot, 1.04);

  if (masked) {
    // Kepala utama bulat-gemuk di belakang topeng
    g.fillStyle = ink(PAL.coat);
    g.beginPath();
    g.moveTo(-0.08, 1.18);
    g.bezierCurveTo(0.76, 1.18, 1.24, 0.66, 1.18, -0.06);
    g.bezierCurveTo(1.12, -0.74, 0.56, -1.14, -0.22, -1.14);
    g.bezierCurveTo(-0.92, -1.14, -1.26, -0.64, -1.22, 0.08);
    g.bezierCurveTo(-1.18, 0.76, -0.74, 1.18, -0.08, 1.18);
    g.closePath();
    g.fill();

    // Tali kertas tipis di sisi kanan kepala
    g.strokeStyle = ink('#4a3830', 'print');
    g.lineWidth = 0.075;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(0.96, 0.14);
    g.quadraticCurveTo(1.10, 0.18, 1.18, 0.12);
    g.stroke();

    // Topeng Senyap menutup penuh seluruh wajah & moncong lebar banteng
    drawFaceMask(g, ink, traceBantengMaskOutline, {
      eyes: [
        [-0.66, 0.26, 0.24],
        [0.14, 0.26, 0.28],
      ],
      crack,
      seed: 811,
      rot: maskRot,
      rimInset: 0.085,
    });

    // Tanduk kiri & kanan + jambul di atas/luar topeng
    drawHorn(g, ink, -0.56, 0.84, -1, 10, 0.96);
    drawHorn(g, ink, 0.58, 0.80, 1, 6, 1.02);

    g.fillStyle = ink(PAL.coatDark);
    g.beginPath();
    g.moveTo(-0.34, 1.04);
    g.quadraticCurveTo(-0.18, 1.38, 0.04, 1.14);
    g.quadraticCurveTo(0.20, 1.34, 0.34, 1.02);
    g.quadraticCurveTo(0.00, 0.92, -0.34, 1.04);
    g.closePath();
    g.fill();
  } else {
    // Tanduk kiri & kanan melengkung ke atas-dalam di belakang jambul dahi
    drawHorn(g, ink, -0.56, 0.84, -1, 10, 0.96);
    drawHorn(g, ink, 0.58, 0.80, 1, 6, 1.02);

    // Kepala utama bulat-gemuk (menghadap kiri 3/4)
    g.fillStyle = ink(PAL.coat);
    g.beginPath();
    g.moveTo(-0.08, 1.18);
    g.bezierCurveTo(0.76, 1.18, 1.24, 0.66, 1.18, -0.06);
    g.bezierCurveTo(1.12, -0.74, 0.56, -1.14, -0.22, -1.14);
    g.bezierCurveTo(-0.92, -1.14, -1.26, -0.64, -1.22, 0.08);
    g.bezierCurveTo(-1.18, 0.76, -0.74, 1.18, -0.08, 1.18);
    g.closePath();
    g.fill();

    // Sorotan hangat di dahi kiri-atas (print)
    g.fillStyle = ink(PAL.coatLight, 'print');
    g.save();
    g.globalAlpha = 0.36;
    fillEllipse(g, -0.22, 0.68, 0.56, 0.24, 0.14);
    g.restore();

    // Jambul bulu kecil lucu di antara pangkal tanduk
    g.fillStyle = ink(PAL.coatDark);
    g.beginPath();
    g.moveTo(-0.34, 1.04);
    g.quadraticCurveTo(-0.18, 1.38, 0.04, 1.14);
    g.quadraticCurveTo(0.20, 1.34, 0.34, 1.02);
    g.quadraticCurveTo(0.00, 0.92, -0.34, 1.04);
    g.closePath();
    g.fill();

    // Moncong krem pucat (#e9d6bd) lebar-bulat di bagian bawah wajah
    g.fillStyle = ink(PAL.muzzle);
    g.beginPath();
    g.moveTo(-0.42, -0.18);
    g.bezierCurveTo(0.24, -0.16, 0.62, -0.44, 0.54, -0.84);
    g.bezierCurveTo(0.46, -1.20, -0.02, -1.34, -0.54, -1.30);
    g.bezierCurveTo(-1.08, -1.26, -1.34, -0.96, -1.26, -0.56);
    g.bezierCurveTo(-1.18, -0.24, -0.82, -0.18, -0.42, -0.18);
    g.closePath();
    g.fill();

    // Bayangan bawah moncong (print)
    g.fillStyle = ink(PAL.muzzleShade, 'print');
    g.save();
    g.globalAlpha = 0.45;
    fillEllipse(g, -0.36, -1.06, 0.68, 0.16, 0.04);
    g.restore();

    // Lubang hidung lucu di moncong krem
    g.fillStyle = ink(PAL.coatDeep, 'print');
    fillEllipse(g, -0.82, -0.66, 0.13, 0.09, -0.32);
    fillEllipse(g, -0.16, -0.66, 0.13, 0.09, 0.28);

    // Wajah asli Banteng di pose 05_bebas: mata besar hitam berkilau ramah, pipi merah muda, senyum ceria
    // Pipi merah muda lembut
    g.fillStyle = ink(PAL.cheek);
    fillEllipse(g, -0.96, -0.18, 0.20, 0.12, 0.12);
    g.fillStyle = ink(PAL.cheek);
    fillEllipse(g, 0.54, -0.14, 0.22, 0.13, -0.10);

    // Dua mata besar ramah menghadap ke kiri 3/4
    const eyes = [
      { ex: -0.66, ey: 0.26, rx: 0.25, ry: 0.28, lookX: -0.04 },
      { ex: 0.14,  ey: 0.26, rx: 0.29, ry: 0.30, lookX: -0.05 },
    ];
    for (const e of eyes) {
      g.fillStyle = ink(PAL.sclera);
      fillEllipse(g, e.ex, e.ey, e.rx, e.ry, 0);

      // Iris hitam-coklat besar berkilau
      g.fillStyle = ink(PAL.iris, 'print');
      fillEllipse(g, e.ex + e.lookX, e.ey - 0.01, e.rx * 0.72, e.ry * 0.76, 0);

      // Kilau mata besar & kecil
      g.fillStyle = ink(PAL.sclera, 'print');
      fillEllipse(g, e.ex + e.lookX - 0.07, e.ey + 0.09, 0.072, 0.072, 0);
      fillEllipse(g, e.ex + e.lookX + 0.07, e.ey - 0.09, 0.036, 0.036, 0);

      // Kelopak atas ramah
      g.strokeStyle = ink(INK, 'print');
      g.lineWidth = 0.052;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(e.ex - e.rx * 1.02, e.ey + 0.06);
      g.quadraticCurveTo(e.ex, e.ey + e.ry * 1.24, e.ex + e.rx * 1.02, e.ey + 0.06);
      g.stroke();
    }

    // Alis pendek ramah terangkat ceria
    g.strokeStyle = ink(PAL.coatDeep, 'print');
    g.lineWidth = 0.054;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.84, 0.64);
    g.quadraticCurveTo(-0.66, 0.76, -0.44, 0.66);
    g.moveTo(-0.08, 0.66);
    g.quadraticCurveTo(0.16, 0.78, 0.42, 0.64);
    g.stroke();

    // Senyum lebar gembira di moncong krem
    if (happy) {
      g.fillStyle = ink(PAL.mouthDark);
      g.beginPath();
      g.moveTo(-0.82, -0.90);
      g.quadraticCurveTo(-0.46, -0.82, -0.06, -0.88);
      g.bezierCurveTo(-0.08, -1.16, -0.32, -1.24, -0.50, -1.22);
      g.bezierCurveTo(-0.68, -1.20, -0.84, -1.08, -0.82, -0.90);
      g.closePath();
      g.fill();

      g.fillStyle = ink(PAL.tongue, 'print');
      fillEllipse(g, -0.46, -1.12, 0.18, 0.08, 0);

      g.strokeStyle = ink(PAL.coatDeep, 'print');
      g.lineWidth = 0.044;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(-0.86, -0.88);
      g.quadraticCurveTo(-0.46, -1.02, -0.02, -0.86);
      g.stroke();
    }
  }

  g.restore();
}

// ---------------------------------------------------------------------------
// Kartu ekstra (serpih tanah & garis getar jurus, serpih retak, potongan topeng)
// ---------------------------------------------------------------------------

function makeShockwaveExtra(x, y, size, rot = 0) {
  return {
    x,
    y,
    rot,
    w: 1.6,
    h: 0.9,
    draw(g, ink) {
      // Lempeng debu/getar kertas kecil melengkung di tanah + garis getar print
      g.fillStyle = ink(PAL.dust);
      g.beginPath();
      g.moveTo(-0.62 * size, -0.06 * size);
      g.quadraticCurveTo(0, 0.24 * size, 0.62 * size, -0.06 * size);
      g.quadraticCurveTo(0, -0.22 * size, -0.62 * size, -0.06 * size);
      g.closePath();
      g.fill();

      g.strokeStyle = ink(PAL.dirtDark, 'print');
      g.lineWidth = 0.048 * size;
      g.lineCap = 'round';
      g.beginPath();
      g.moveTo(-0.46 * size, 0.00);
      g.quadraticCurveTo(0, 0.14 * size, 0.46 * size, 0.00);
      g.moveTo(-0.30 * size, -0.09 * size);
      g.quadraticCurveTo(0, -0.01 * size, 0.30 * size, -0.09 * size);
      g.stroke();
    },
  };
}

function makeDirtShardExtra(x, y, size, rot, dark = false) {
  return {
    x,
    y,
    rot,
    w: 1.0,
    h: 1.0,
    draw(g, ink) {
      g.fillStyle = ink(dark ? PAL.dirtDark : PAL.dirt);
      g.beginPath();
      g.moveTo(-0.42 * size, -0.22 * size);
      g.lineTo(-0.14 * size, 0.34 * size);
      g.lineTo(0.38 * size, 0.18 * size);
      g.lineTo(0.46 * size, -0.20 * size);
      g.lineTo(0.06 * size, -0.38 * size);
      g.closePath();
      g.fill();

      g.fillStyle = ink(PAL.dust, 'print');
      g.save();
      g.globalAlpha = 0.45;
      fillEllipse(g, -0.06 * size, 0.08 * size, 0.16 * size, 0.09 * size, 0.2);
      g.restore();
    },
  };
}

function makeMaskChipExtra(x, y, size, rot) {
  return {
    x,
    y,
    rot,
    w: 0.9,
    h: 0.9,
    draw(g, ink) {
      g.fillStyle = ink(PAL.maskRim);
      g.beginPath();
      g.moveTo(-0.36 * size, -0.18 * size);
      g.lineTo(0.08 * size, 0.36 * size);
      g.lineTo(0.42 * size, 0.04 * size);
      g.lineTo(0.10 * size, -0.34 * size);
      g.closePath();
      g.fill();

      g.fillStyle = ink(PAL.maskShard);
      g.beginPath();
      g.moveTo(-0.24 * size, -0.12 * size);
      g.lineTo(0.06 * size, 0.24 * size);
      g.lineTo(0.28 * size, 0.02 * size);
      g.lineTo(0.08 * size, -0.22 * size);
      g.closePath();
      g.fill();

      g.strokeStyle = ink(PAL.maskCrack, 'print');
      g.lineWidth = 0.045 * size;
      g.beginPath();
      g.moveTo(-0.08 * size, 0.14 * size);
      g.lineTo(0.14 * size, -0.08 * size);
      g.stroke();
    },
  };
}

function makeTopengFragmentExtra(idx, x, y, s, rot) {
  return {
    x,
    y,
    rot,
    w: 1.7,
    h: 1.7,
    draw(g, ink) {
      drawTopengFragment(g, ink, idx, 0, 0, s, 0);
    },
  };
}

// ---------------------------------------------------------------------------
// 5 Pose Banteng
// ---------------------------------------------------------------------------

function drawStandby(g, ink) {
  // Ekor di belakang kanan
  drawTail(g, ink, 2.28, 3.05, { lift: 0.04, curl: 0.12 });

  // Kaki belakang sisi jauh (kiri belakang & kiri depan jauh)
  drawLeg(g, ink, [1.46, 1.98], [1.56, 1.05], [1.50, 0.22], { isBack: true, wHip: 0.78, wKnee: 0.56, wAnkle: 0.44 });
  drawLeg(g, ink, [-0.52, 1.92], [-0.58, 1.04], [-0.56, 0.22], { isBack: true, wHip: 0.74, wKnee: 0.54, wAnkle: 0.43 });

  // Badan bulat gemuk
  drawBody(g, ink, 0.42, 2.86, { tilt: 0.02 });

  // Kaki sisi dekat (belakang dekat & depan dekat)
  drawLeg(g, ink, [1.94, 1.98], [2.04, 1.02], [1.98, 0.19], { isBack: false, wHip: 0.84, wKnee: 0.58, wAnkle: 0.46 });
  drawLeg(g, ink, [-1.06, 1.96], [-1.14, 1.04], [-1.10, 0.19], { isBack: false, wHip: 0.80, wKnee: 0.56, wAnkle: 0.45 });

  // Kepala dengan Topeng Senyap (puncak tanduk di y ~ 5.82 -> ~811 px pada frame 7.35)
  drawHead(g, ink, -1.46, 3.82, {
    tilt: 0.04,
    earLRot: -8,
    earRRot: -12,
    masked: true,
    crack: 0.08,
    maskRot: 0.04,
  });
}

function drawSerang(g, ink) {
  // Ekor terangkat tegang siap menerjang
  drawTail(g, ink, 2.24, 3.16, { lift: 0.72, curl: 0.30 });

  // Kaki belakang mendorong ke depan, kaki depan menjejak siap seruduk
  drawLeg(g, ink, [1.42, 2.02], [1.66, 1.08], [1.80, 0.22], { isBack: true, wHip: 0.78, wKnee: 0.56, wAnkle: 0.44, hoofRot: -0.10 });
  drawLeg(g, ink, [-0.62, 1.82], [-0.84, 0.98], [-0.94, 0.22], { isBack: true, wHip: 0.74, wKnee: 0.54, wAnkle: 0.43, hoofRot: 0.10 });

  // Badan condong ke kiri/bawah
  drawBody(g, ink, 0.26, 2.74, { tilt: 0.14 });

  // Kaki sisi dekat dinamis
  drawLeg(g, ink, [1.92, 2.04], [2.14, 1.06], [2.24, 0.19], { isBack: false, wHip: 0.84, wKnee: 0.58, wAnkle: 0.46, hoofRot: -0.12 });
  drawLeg(g, ink, [-1.16, 1.82], [-1.42, 1.02], [-1.48, 0.19], { isBack: false, wHip: 0.80, wKnee: 0.56, wAnkle: 0.45, hoofRot: 0.14 });

  // Kepala menunduk condong ke kiri (tanduk mengarah ke kiri-depan)
  drawHead(g, ink, -1.78, 3.30, {
    tilt: 0.28,
    earLRot: -18,
    earRRot: -20,
    masked: true,
    crack: 0.12,
    maskRot: 0.02,
  });
}

function drawKena(g, ink) {
  // Badan bergoyang mundur ke kanan; hewan tidak terlihat terluka — yang retak adalah Topeng Senyap
  drawTail(g, ink, 2.52, 2.94, { lift: -0.05, curl: 0.05 });

  // Kaki menapak kuat menahan dorongan ke kanan
  drawLeg(g, ink, [1.66, 1.94], [1.74, 1.02], [1.62, 0.22], { isBack: true, wHip: 0.78, wKnee: 0.56, wAnkle: 0.44, hoofRot: 0.08 });
  drawLeg(g, ink, [-0.36, 1.96], [-0.48, 1.04], [-0.56, 0.22], { isBack: true, wHip: 0.74, wKnee: 0.54, wAnkle: 0.43, hoofRot: 0.10 });

  // Badan sedikit miring ke kanan
  drawBody(g, ink, 0.64, 2.86, { tilt: -0.10 });

  // Kaki sisi dekat
  drawLeg(g, ink, [2.12, 1.92], [2.20, 1.00], [2.08, 0.19], { isBack: false, wHip: 0.84, wKnee: 0.58, wAnkle: 0.46, hoofRot: 0.08 });
  drawLeg(g, ink, [-0.86, 1.98], [-1.04, 1.04], [-1.14, 0.19], { isBack: false, wHip: 0.80, wKnee: 0.56, wAnkle: 0.45, hoofRot: 0.12 });

  // Kepala sedikit terdorong ke kanan-atas, Topeng Senyap retak parah (crack = 0.96)
  drawHead(g, ink, -1.10, 3.98, {
    tilt: -0.16,
    earLRot: -14,
    earRRot: -18,
    masked: true,
    crack: 0.96,
    maskRot: -0.08,
  });
}

function drawJurus(g, ink) {
  // Jurus "Hentakan Kuku": berdiri lebih tegak, satu kaki depan terangkat tinggi siap menghentak,
  // ditambah serpih tanah & garis getar kertas kecil di extras.
  drawTail(g, ink, 2.34, 2.88, { lift: 0.52, curl: 0.24 });

  // Kaki belakang menopang gagah
  drawLeg(g, ink, [1.38, 1.88], [1.50, 1.00], [1.46, 0.22], { isBack: true, wHip: 0.78, wKnee: 0.56, wAnkle: 0.44 });
  // Kaki depan sisi jauh menjejak kokoh menghentak tanah
  drawLeg(g, ink, [-0.66, 2.08], [-0.74, 1.12], [-0.76, 0.22], { isBack: true, wHip: 0.76, wKnee: 0.55, wAnkle: 0.44 });

  // Badan terangkat lebih tegak (miring naik ke kiri-atas)
  drawBody(g, ink, 0.42, 3.04, { tilt: -0.16 });

  // Kaki belakang sisi dekat
  drawLeg(g, ink, [1.88, 1.84], [1.98, 0.96], [1.94, 0.19], { isBack: false, wHip: 0.84, wKnee: 0.58, wAnkle: 0.46 });

  // Kaki depan sisi dekat TERANGKAT TINGGI menekuk siap menghentak!
  drawLeg(g, ink, [-1.04, 2.48], [-1.74, 2.16], [-1.54, 1.38], {
    isBack: false,
    wHip: 0.80,
    wKnee: 0.58,
    wAnkle: 0.46,
    hoofRot: 0.48,
  });

  // Kepala terangkat gagah, Topeng Senyap utuh
  drawHead(g, ink, -1.32, 4.18, {
    tilt: -0.10,
    earLRot: 4,
    earRRot: 2,
    masked: true,
    crack: 0.14,
    maskRot: 0.02,
  });
}

function drawBebas(g, ink) {
  // Pose 05_bebas: wajah banteng asli ramah tanpa topeng, melompat kecil riang,
  // ekor berkibar gembira, 3 potongan Topeng Senyap melayang jatuh lewat extras!
  drawTail(g, ink, 2.24, 3.38, { lift: 0.95, curl: 0.35 });

  // Kaki belakang terangkat melompat ceria (terpisah jelas agar keempat kaki terbaca)
  drawLeg(g, ink, [1.22, 2.16], [1.46, 1.44], [1.66, 0.78], { isBack: true, wHip: 0.76, wKnee: 0.55, wAnkle: 0.43, hoofRot: -0.36 });
  drawLeg(g, ink, [-0.52, 2.12], [-0.94, 1.48], [-1.22, 0.88], { isBack: true, wHip: 0.74, wKnee: 0.54, wAnkle: 0.42, hoofRot: 0.42 });

  // Badan melompat sedikit naik & miring riang
  drawBody(g, ink, 0.38, 3.16, { tilt: -0.06 });

  // Kaki sisi dekat terlipat riang melompat
  drawLeg(g, ink, [1.86, 2.14], [2.16, 1.38], [2.36, 0.68], { isBack: false, wHip: 0.82, wKnee: 0.58, wAnkle: 0.45, hoofRot: -0.44 });
  drawLeg(g, ink, [-1.02, 2.26], [-1.52, 1.70], [-1.72, 1.06], { isBack: false, wHip: 0.78, wKnee: 0.56, wAnkle: 0.44, hoofRot: 0.50 });

  // Kepala asli ramah tanpa topeng: mata besar berkilau, pipi merah muda, senyum ceria
  drawHead(g, ink, -1.42, 4.18, {
    tilt: -0.04,
    earLRot: 12,
    earRRot: 10,
    masked: false,
    happy: true,
  });
}

// ---------------------------------------------------------------------------
// Ekspor kontrak CHARACTER
// ---------------------------------------------------------------------------

export const CHARACTER = {
  id: 'banteng',
  name: 'Banteng',
  frame: 7.35,
  w: 8.6,
  h: 7.6,
  seed: 801,
  poses: [
    {
      id: '01_standby',
      title: '1. Siaga',
      sub: 'Siap Bertahan',
      draw: drawStandby,
    },
    {
      id: '02_serang',
      title: '2. Serang',
      sub: 'Ancang-ancang Menerjang',
      draw: drawSerang,
    },
    {
      id: '03_kena',
      title: '3. Topeng Retak',
      sub: 'Topeng Senyap Retak',
      draw: drawKena,
      extras: [
        makeMaskChipExtra(-2.82, 4.92, 0.44, 0.45),
        makeMaskChipExtra(-0.08, 5.26, 0.38, -0.52),
      ],
    },
    {
      id: '04_jurus',
      title: '4. Hentakan Kuku',
      sub: 'Jurus Hentakan Tanah',
      draw: drawJurus,
      extras: [
        makeShockwaveExtra(-1.58, 0.30, 0.92, 0.04),
        makeDirtShardExtra(-2.36, 0.98, 0.50, 0.38, false),
        makeDirtShardExtra(-1.92, 0.62, 0.42, -0.45, true),
        makeDirtShardExtra(-0.08, 0.56, 0.40, 0.62, false),
      ],
    },
    {
      id: '05_bebas',
      title: '5. Bebas!',
      sub: 'Topeng Robek, Riang Pulang',
      draw: drawBebas,
      extras: [
        makeTopengFragmentExtra(1, -2.92, 5.35, 0.48, 0.36),
        makeTopengFragmentExtra(2, -2.94, 2.38, 0.44, -0.52),
        makeTopengFragmentExtra(3, 0.38, 5.58, 0.44, 0.22),
      ],
    },
  ],
};
