// Si Kapuk & Si Kumbang — Penjaga Legenda Sultan Banten (papercraft 5 pose, 1 kartu duo).
// Si Kapuk (kiri, depan): macan putih krem #f1e6cf, loreng jelas #a8957a.
// Si Kumbang (kanan, belakang): macan kumbang hitam kebiruan #2f3446, kilau #47506a, tutul roset #232838.

import { INK } from './karakter_common.js';
import { drawTopeng, drawTopengFragment } from './topeng_senyap.js';

const PAL = {
  // Si Kapuk (macan putih krem)
  kapukBase: '#f1e6cf',
  kapukLight: '#faf4e6',
  kapukShade: '#dfd0b4',
  kapukStripe: '#a8957a',
  kapukStripeDark: '#8f7c62',
  kapukEarInner: '#dca498',
  kapukEarSpot: '#fcf7ec',
  kapukNose: '#bd6d68',
  kapukEye: '#2e9e94',
  kapukEyeDeep: '#196660',

  // Si Kumbang (macan kumbang hitam kebiruan)
  kumbangBase: '#2f3446',
  kumbangDark: '#232838',
  kumbangSpotCore: '#1a1e2c',
  kumbangSheen: '#47506a',
  kumbangFaceHalo: '#5a6584',
  kumbangMuzzle: '#707da0',
  kumbangEarInner: '#6b647d',
  kumbangEarSpot: '#8d99b8',
  kumbangNose: '#8a606c',
  kumbangEye: '#f2b33d',
  kumbangEyeDeep: '#b57312',
  kumbangMaskRim: '#4a4458',
  kumbangMaskGlow: '#74638c',

  // Selendang merah sederhana & detail bersama
  scarf: '#a8392e',
  scarfLight: '#c44b3e',
  scarfDark: '#7a251d',
  cheek: '#e36c62',
  sclera: '#fcf8ee',
  mouthDark: '#5b2a26',
  tongue: '#df7b78',

  // Gelombang Auman Senyap (pose 04_jurus)
  wavePurple: '#7b6f93',
  waveGrey: '#9c97aa',
  waveLight: '#b9b4c7',
  waveDark: '#5a5070',

  // Serpih retak topeng (pose 03_kena)
  maskEdge: '#3a3440',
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

// Telapak kaki macan besar dan tebal (3 lipatan jari anak macan)
function drawBigPaw(g, ink, x, y, rx, ry, baseCol, padLineCol, rot = 0) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.fillStyle = ink(baseCol);
  g.beginPath();
  g.moveTo(-rx, -ry * 0.30);
  g.bezierCurveTo(-rx * 1.08, ry * 0.72, -rx * 0.40, ry * 1.08, rx * 0.14, ry * 1.00);
  g.bezierCurveTo(rx * 0.86, ry * 0.88, rx * 1.08, ry * 0.22, rx * 0.96, -ry * 0.40);
  g.bezierCurveTo(rx * 0.58, -ry * 0.86, -rx * 0.66, -ry * 0.86, -rx, -ry * 0.30);
  g.closePath();
  g.fill();

  // Tiga garis jari besar khas anak macan (print)
  g.strokeStyle = ink(padLineCol, 'print');
  g.lineWidth = 0.048;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-rx * 0.52, -ry * 0.62); g.lineTo(-rx * 0.42, -ry * 0.02);
  g.moveTo(-rx * 0.12, -ry * 0.72); g.lineTo(-rx * 0.06, -ry * 0.06);
  g.moveTo(rx * 0.28, -ry * 0.66);  g.lineTo(rx * 0.30, -ry * 0.08);
  g.stroke();
  g.restore();
}

// Telinga macan bulat kecil + bintik putih ocelli di belakang
function drawTigerEar(g, ink, x, y, r, rot, outerCol, innerCol, spotCol, isBack = false) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.fillStyle = ink(outerCol);
  g.beginPath();
  g.ellipse(0, 0, r * 1.02, r * 0.92, 0, 0, Math.PI * 2);
  g.fill();

  // Bintik putih khas belakang telinga macan (kelihatan di sisi luar telinga)
  g.fillStyle = ink(spotCol, 'print');
  fillEllipse(g, isBack ? -r * 0.34 : r * 0.36, r * 0.18, r * 0.34, r * 0.26, isBack ? 0.3 : -0.3);

  // Daun telinga dalam
  g.fillStyle = ink(innerCol);
  g.beginPath();
  g.ellipse(isBack ? r * 0.12 : -r * 0.12, -r * 0.08, r * 0.50, r * 0.48, 0, 0, Math.PI * 2);
  g.fill();
  g.restore();
}

// Kepala macan lebar dengan pipi bercambang mengembang ke samping (3/4 kiri)
function traceTigerHead(g, facingShift = -0.14) {
  const sx = facingShift;
  g.beginPath();
  // Dahi lebar
  g.moveTo(sx, 1.24);
  // Sisi kanan kepala (lebih penuh karena 3/4 menghadap kiri) -> pipi bercambang mengembang
  g.bezierCurveTo(0.84 + sx * 0.3, 1.22, 1.38, 0.80, 1.44, 0.20);
  // Rumbai pipi kanan atas
  g.bezierCurveTo(1.66, 0.08, 1.72, -0.14, 1.56, -0.30);
  // Rumbai pipi kanan bawah
  g.bezierCurveTo(1.66, -0.46, 1.50, -0.74, 1.20, -0.82);
  // Dagu bulat tebal
  g.bezierCurveTo(0.76, -1.16, 0.22, -1.24, sx - 0.10, -1.22);
  // Sisi kiri (menghadap kiri, pipi bercambang sedikit lebih ringkas karena perspektif 3/4)
  g.bezierCurveTo(-0.76, -1.20, -1.26, -0.94, -1.42, -0.66);
  // Rumbai pipi kiri
  g.bezierCurveTo(-1.60, -0.50, -1.58, -0.24, -1.42, -0.12);
  g.bezierCurveTo(-1.54, 0.08, -1.46, 0.42, -1.26, 0.72);
  g.bezierCurveTo(-1.04, 1.06, -0.64, 1.24, sx, 1.24);
  g.closePath();
}

// Loreng macan melengkung tebal-tipis (print)
function drawTigerStripe(g, ink, x, y, len, thick, angle, curve = 0.14, col = PAL.kapukStripe) {
  g.save();
  g.translate(x, y);
  g.rotate(angle);
  g.fillStyle = ink(col, 'print');
  g.beginPath();
  g.moveTo(-len * 0.5, 0);
  g.quadraticCurveTo(0, thick + curve, len * 0.5, -curve * 0.3);
  g.quadraticCurveTo(0, -thick * 0.55 + curve * 0.8, -len * 0.5, 0);
  g.closePath();
  g.fill();
  g.restore();
}

// Tutul roset macan kumbang (#232838 + cincin gelap samar di tepi, print)
function drawPantherRosette(g, ink, x, y, r, rot = 0.25) {
  g.save();
  g.translate(x, y);
  g.rotate(rot);
  g.fillStyle = ink(PAL.kumbangDark, 'print');
  fillEllipse(g, 0, 0, r * 1.18, r * 0.92, 0);
  // Cincin roset terputus samar
  g.strokeStyle = ink(PAL.kumbangSpotCore, 'print');
  g.lineWidth = r * 0.26;
  g.lineCap = 'round';
  g.beginPath();
  g.arc(0, 0, r * 0.76, 0.2, 2.3);
  g.stroke();
  g.beginPath();
  g.arc(0, 0, r * 0.76, 3.0, 5.4);
  g.stroke();
  g.restore();
}

// Dada berbulu tebal membusung (berlapis seperti surai dada anak macan)
function drawChestRuff(g, ink, cx, cy, rx, ry, col) {
  g.save();
  g.translate(cx, cy);
  g.fillStyle = ink(col);
  g.beginPath();
  g.moveTo(0, ry);
  g.bezierCurveTo(rx * 0.75, ry * 0.92, rx * 1.06, ry * 0.32, rx * 0.96, -ry * 0.26);
  g.quadraticCurveTo(rx * 0.72, -ry * 0.76, rx * 0.34, -ry * 0.94);
  g.lineTo(0.06, -ry * 1.08);
  g.lineTo(-0.24, -ry * 0.94);
  g.quadraticCurveTo(-rx * 0.72, -ry * 0.74, -rx * 0.96, -ry * 0.22);
  g.bezierCurveTo(-rx * 1.06, ry * 0.34, -rx * 0.72, ry * 0.92, 0, ry);
  g.closePath();
  g.fill();
  g.restore();
}

// Selendang kain merah sederhana di leher (tanpa simbol kerajaan nyata)
function drawScarf(g, ink, cx, cy, w, tilt = 0, tailSide = 1, flutter = 0) {
  g.save();
  g.translate(cx, cy);
  g.rotate(tilt);

  g.fillStyle = ink(PAL.scarfDark);
  g.beginPath();
  g.moveTo(tailSide * w * 0.36, -0.04);
  g.quadraticCurveTo(tailSide * (w * 0.68 + flutter * 0.12), -0.22 + flutter * 0.15, tailSide * (w * 0.86 + flutter * 0.2), -0.58 + flutter * 0.22);
  g.lineTo(tailSide * (w * 0.60 + flutter * 0.14), -0.74 + flutter * 0.18);
  g.quadraticCurveTo(tailSide * w * 0.42, -0.40, tailSide * w * 0.20, -0.16);
  g.closePath();
  g.fill();

  g.fillStyle = ink(PAL.scarf);
  g.beginPath();
  g.moveTo(tailSide * w * 0.30, 0.02);
  g.quadraticCurveTo(tailSide * (w * 0.56 + flutter * 0.10), -0.34 + flutter * 0.10, tailSide * (w * 0.66 + flutter * 0.16), -0.80 + flutter * 0.16);
  g.lineTo(tailSide * (w * 0.40 + flutter * 0.10), -0.86 + flutter * 0.14);
  g.quadraticCurveTo(tailSide * w * 0.26, -0.44, tailSide * w * 0.12, -0.10);
  g.closePath();
  g.fill();

  g.fillStyle = ink(PAL.scarf);
  g.beginPath();
  g.moveTo(-w * 0.54, 0.18);
  g.quadraticCurveTo(0, -0.08, w * 0.54, 0.18);
  g.bezierCurveTo(w * 0.60, -0.02, w * 0.56, -0.26, w * 0.44, -0.32);
  g.quadraticCurveTo(0, -0.50, -w * 0.44, -0.32);
  g.bezierCurveTo(-w * 0.56, -0.26, -w * 0.60, -0.02, -w * 0.54, 0.18);
  g.closePath();
  g.fill();

  g.strokeStyle = ink(PAL.scarfLight, 'print');
  g.lineWidth = 0.055;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(-w * 0.40, -0.04);
  g.quadraticCurveTo(0, -0.24, w * 0.36, -0.04);
  g.stroke();

  g.fillStyle = ink(PAL.scarfLight);
  fillEllipse(g, tailSide * w * 0.30, -0.15, 0.23, 0.18, tailSide * 0.25);

  g.restore();
}

// Wajah ceria tanpa topeng untuk pose 05_bebas (moncong lebar anak macan + hidung segitiga)
function drawHappyTigerFace(g, ink, {
  eyeCol,
  eyeDeep,
  noseCol,
  muzzleCol,
  whiskerCol,
  mouthCol = PAL.mouthDark,
}) {
  const fx = -0.24; // 3/4 menghadap kiri

  // Bantalan kumis lebar khas anak macan
  g.fillStyle = ink(muzzleCol);
  fillEllipse(g, fx - 0.32, -0.38, 0.44, 0.32, 0.08);
  fillEllipse(g, fx + 0.30, -0.38, 0.44, 0.32, -0.08);
  // Dagu lembut
  fillEllipse(g, fx, -0.68, 0.44, 0.24, 0);

  // Titik folikel kumis halus (print)
  g.fillStyle = ink(whiskerCol, 'print');
  for (const [dx, dy] of [[-0.44, -0.36], [-0.30, -0.44], [0.42, -0.36], [0.28, -0.44]]) {
    fillEllipse(g, fx + dx, dy, 0.036, 0.036, 0);
  }

  // Pipi merah muda
  g.fillStyle = ink(PAL.cheek);
  fillEllipse(g, fx - 0.80, -0.24, 0.26, 0.16, 0.14);
  fillEllipse(g, fx + 0.78, -0.24, 0.25, 0.16, -0.14);

  // Dua mata besar bersinar ramah
  const eyes = [
    { ex: fx - 0.46, ey: 0.20, rx: 0.30, ry: 0.32 },
    { ex: fx + 0.44, ey: 0.21, rx: 0.33, ry: 0.34 },
  ];
  for (const e of eyes) {
    g.fillStyle = ink(PAL.sclera);
    fillEllipse(g, e.ex, e.ey, e.rx, e.ry, 0);

    g.fillStyle = ink(eyeCol, 'print');
    fillEllipse(g, e.ex - 0.04, e.ey - 0.01, e.rx * 0.74, e.ry * 0.78, 0);

    g.fillStyle = ink(eyeDeep, 'print');
    fillEllipse(g, e.ex - 0.05, e.ey - 0.02, e.rx * 0.42, e.ry * 0.46, 0);

    g.fillStyle = ink(PAL.sclera, 'print');
    fillEllipse(g, e.ex - 0.11, e.ey + 0.10, e.rx * 0.26, e.ry * 0.24, 0);
    fillEllipse(g, e.ex + 0.06, e.ey - 0.10, e.rx * 0.12, e.ry * 0.12, 0);

    g.strokeStyle = ink(INK, 'print');
    g.lineWidth = 0.055;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(e.ex - e.rx * 0.96, e.ey + 0.06);
    g.quadraticCurveTo(e.ex, e.ey + e.ry * 1.24, e.ex + e.rx * 0.96, e.ey + 0.08);
    g.stroke();
  }

  // Hidung segitiga besar merah muda-coklat khas macan
  g.fillStyle = ink(noseCol);
  g.beginPath();
  g.moveTo(fx - 0.24, -0.12);
  g.quadraticCurveTo(fx, -0.05, fx + 0.24, -0.12);
  g.quadraticCurveTo(fx + 0.18, -0.28, fx, -0.34);
  g.quadraticCurveTo(fx - 0.18, -0.28, fx - 0.24, -0.12);
  g.closePath();
  g.fill();

  // Senyum lebar ramah + lidah kecil
  g.fillStyle = ink(mouthCol);
  g.beginPath();
  g.moveTo(fx - 0.34, -0.48);
  g.quadraticCurveTo(fx, -0.44, fx + 0.34, -0.48);
  g.bezierCurveTo(fx + 0.30, -0.76, fx + 0.14, -0.82, fx, -0.80);
  g.bezierCurveTo(fx - 0.14, -0.82, fx - 0.30, -0.76, fx - 0.34, -0.48);
  g.closePath();
  g.fill();

  g.fillStyle = ink(PAL.tongue, 'print');
  fillEllipse(g, fx, -0.70, 0.18, 0.09, 0);

  g.strokeStyle = ink(INK, 'print');
  g.lineWidth = 0.044;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(fx, -0.34);
  g.lineTo(fx, -0.46);
  g.moveTo(fx - 0.42, -0.44);
  g.quadraticCurveTo(fx - 0.20, -0.60, fx, -0.46);
  g.quadraticCurveTo(fx + 0.20, -0.60, fx + 0.42, -0.44);
  g.stroke();

  // Kumis macan (print)
  g.strokeStyle = ink(whiskerCol, 'print');
  g.lineWidth = 0.036;
  g.lineCap = 'round';
  g.beginPath();
  g.moveTo(fx - 0.62, -0.30); g.quadraticCurveTo(fx - 0.94, -0.25, fx - 1.22, -0.18);
  g.moveTo(fx - 0.64, -0.43); g.quadraticCurveTo(fx - 0.96, -0.46, fx - 1.22, -0.50);
  g.moveTo(fx + 0.60, -0.30); g.quadraticCurveTo(fx + 0.96, -0.25, fx + 1.24, -0.18);
  g.moveTo(fx + 0.62, -0.43); g.quadraticCurveTo(fx + 0.96, -0.46, fx + 1.24, -0.50);
  g.stroke();
}

// Serpih kertas tambahan di tepi topeng saat crack tinggi (pose 03_kena)
function drawMaskSplinters(g, ink, cx, cy, s) {
  g.save();
  g.translate(cx, cy);
  g.fillStyle = ink(PAL.maskEdge);
  g.beginPath();
  g.moveTo(-0.78 * s, 0.62 * s);
  g.lineTo(-1.12 * s, 0.84 * s);
  g.lineTo(-0.62 * s, 0.84 * s);
  g.closePath();
  g.fill();

  g.fillStyle = ink(PAL.maskCrack);
  g.beginPath();
  g.moveTo(0.84 * s, -0.42 * s);
  g.lineTo(1.16 * s, -0.56 * s);
  g.lineTo(0.76 * s, -0.68 * s);
  g.closePath();
  g.fill();
  g.restore();
}

// ---------------------------------------------------------------------------
// Si Kumbang (kanan, sedikit di belakang) — macan kumbang hitam kebiruan
// ---------------------------------------------------------------------------
function drawKumbang(g, ink, pose = 'standby') {
  const isSerang = pose === 'serang';
  const isKena = pose === 'kena';
  const isJurus = pose === 'jurus';
  const isBebas = pose === 'bebas';

  const bx = isSerang ? 0.92 : isKena ? 1.30 : isJurus ? 1.48 : 1.10;
  const by = isSerang ? 2.26 : isKena ? 2.30 : isJurus ? 2.36 : 2.36;
  const bodyTilt = isSerang ? 0.16 : isKena ? -0.12 : isJurus ? 0.10 : 0.04;

  // Ekor tebal macan kumbang melingkar ke kanan
  g.fillStyle = ink(PAL.kumbangBase);
  if (isSerang) {
    fillCurvedLimb(g, [bx + 0.82, 1.18], [bx + 2.08, 1.48], [bx + 2.48, 2.76], 0.56, 0.48, 0.42);
    g.fillStyle = ink(PAL.kumbangSheen, 'print');
    fillEllipse(g, bx + 2.42, 2.76, 0.16, 0.18, -0.3);
  } else if (isKena) {
    fillCurvedLimb(g, [bx + 0.76, 1.06], [bx + 1.88, 1.00], [bx + 2.20, 2.18], 0.56, 0.48, 0.42);
  } else if (isJurus) {
    fillCurvedLimb(g, [bx + 0.76, 1.20], [bx + 1.82, 1.66], [bx + 2.08, 2.94], 0.56, 0.48, 0.42);
  } else {
    fillCurvedLimb(g, [bx + 0.78, 1.06], [bx + 2.18, 1.10], [bx + 2.42, 2.52], 0.58, 0.50, 0.44);
    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx + 2.42, 2.52], [bx + 2.38, 3.16], [bx + 1.88, 3.04], 0.44, 0.40, 0.38);
    g.fillStyle = ink(PAL.kumbangSheen, 'print');
    fillEllipse(g, bx + 1.90, 3.04, 0.15, 0.15, 0);
  }

  // Paha belakang tebal kanan + telapak besar
  g.fillStyle = ink(PAL.kumbangDark);
  fillEllipse(g, bx + 0.74, 1.20, 1.02, 0.96, -0.18);
  drawBigPaw(g, ink, bx + 0.98, 0.35, 0.62, 0.36, PAL.kumbangBase, PAL.kumbangSheen, 0.04);

  // Badan gagah, bahu lebar & dada tebal membusung (3/4 menghadap kiri)
  g.save();
  g.translate(bx, by);
  g.rotate(bodyTilt);

  g.fillStyle = ink(PAL.kumbangBase);
  g.beginPath();
  g.moveTo(-0.08, 1.68);
  // Bahu kanan lebar & punggung melengkung gagah
  g.bezierCurveTo(1.12, 1.64, 1.54, 0.84, 1.44, -0.34);
  g.bezierCurveTo(1.34, -1.32, 0.72, -1.84, -0.16, -1.82);
  g.bezierCurveTo(-1.12, -1.80, -1.52, -1.06, -1.48, -0.10);
  // Dada kiri membusung ke kiri
  g.bezierCurveTo(-1.44, 0.88, -1.00, 1.70, -0.08, 1.68);
  g.closePath();
  g.fill();

  // Dada berbulu tebal membusung ke arah kiri (3/4)
  drawChestRuff(g, ink, -0.52, 0.32, 0.82, 1.06, PAL.kumbangSheen);

  // Tutul roset samar macan kumbang (#232838) di bahu, punggung & pinggang
  drawPantherRosette(g, ink, 0.48, 0.84, 0.25, 0.2);
  drawPantherRosette(g, ink, 0.92, 0.26, 0.27, -0.1);
  drawPantherRosette(g, ink, 0.54, -0.32, 0.26, 0.4);
  drawPantherRosette(g, ink, 0.86, -0.92, 0.25, -0.2);
  drawPantherRosette(g, ink, 0.14, -1.18, 0.22, 0.1);

  g.restore();

  // Kaki depan tebal & telapak besar anak macan
  if (isJurus) {
    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx - 0.50, 2.66], [bx - 1.18, 3.16], [bx - 1.54, 2.74], 0.68, 0.58, 0.50);
    drawBigPaw(g, ink, bx - 1.58, 2.70, 0.48, 0.38, PAL.kumbangSheen, PAL.kumbangDark, 0.48);
    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx + 0.24, 2.40], [bx + 0.24, 1.30], [bx + 0.12, 0.38], 0.72, 0.60, 0.52);
    drawPantherRosette(g, ink, bx + 0.22, 1.55, 0.18, 0.2);
    drawBigPaw(g, ink, bx - 0.04, 0.34, 0.60, 0.36, PAL.kumbangSheen, PAL.kumbangDark, 0);
  } else if (isSerang) {
    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx - 0.44, 2.50], [bx - 1.08, 2.34], [bx - 1.40, 1.72], 0.66, 0.56, 0.48);
    drawBigPaw(g, ink, bx - 1.46, 1.68, 0.48, 0.38, PAL.kumbangSheen, PAL.kumbangDark, 0.34);
    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx + 0.28, 2.30], [bx + 0.30, 1.24], [bx + 0.16, 0.38], 0.72, 0.60, 0.52);
    drawPantherRosette(g, ink, bx + 0.26, 1.50, 0.18, 0.2);
    drawBigPaw(g, ink, bx + 0.02, 0.34, 0.60, 0.36, PAL.kumbangSheen, PAL.kumbangDark, 0);
  } else if (isKena) {
    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx - 0.44, 2.44], [bx - 0.94, 2.54], [bx - 1.12, 2.08], 0.64, 0.54, 0.48);
    drawBigPaw(g, ink, bx - 1.16, 2.04, 0.44, 0.35, PAL.kumbangSheen, PAL.kumbangDark, 0.35);
    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx + 0.24, 2.34], [bx + 0.28, 1.26], [bx + 0.20, 0.38], 0.72, 0.60, 0.52);
    drawPantherRosette(g, ink, bx + 0.24, 1.52, 0.18, 0.2);
    drawBigPaw(g, ink, bx + 0.04, 0.34, 0.60, 0.36, PAL.kumbangSheen, PAL.kumbangDark, 0);
  } else {
    // Standby & Bebas: kaki depan kiri maju sedikit (3/4 kiri), kaki kanan menapak kokoh
    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx - 0.56, 2.48], [bx - 0.68, 1.36], [bx - 0.64, 0.38], 0.66, 0.56, 0.48);
    drawPantherRosette(g, ink, bx - 0.62, 1.52, 0.16, -0.2);
    drawBigPaw(g, ink, bx - 0.80, 0.34, 0.58, 0.35, PAL.kumbangSheen, PAL.kumbangDark, 0);

    g.fillStyle = ink(PAL.kumbangBase);
    fillCurvedLimb(g, [bx + 0.30, 2.46], [bx + 0.26, 1.34], [bx + 0.18, 0.38], 0.72, 0.60, 0.52);
    drawPantherRosette(g, ink, bx + 0.24, 1.56, 0.18, 0.3);
    drawBigPaw(g, ink, bx + 0.02, 0.34, 0.60, 0.36, PAL.kumbangSheen, PAL.kumbangDark, 0);
  }

  // Selendang merah di leher tebal Kumbang
  drawScarf(
    g,
    ink,
    bx - (isSerang ? 0.18 : isJurus ? 0.14 : 0.08),
    by + 1.46,
    1.70,
    bodyTilt * 0.6,
    1,
    isSerang || isJurus ? 0.8 : isKena ? -0.4 : 0.2,
  );

  // Kepala macan kumbang lebar bercambang (3/4 menghadap kiri)
  const hx = isSerang ? bx - 0.36 : isKena ? bx + 0.10 : isJurus ? bx - 0.28 : bx - 0.08;
  const hy = isSerang ? 4.72 : isKena ? 4.90 : isJurus ? 5.10 : 4.96;
  const headTilt = isSerang ? 0.16 : isKena ? -0.18 : isJurus ? -0.24 : 0.03;

  g.save();
  g.translate(hx, hy);
  g.rotate(headTilt);

  // Telinga bulat kecil khas macan + bintik belakang (telinga kiri sedikit lebih kecil krn 3/4)
  const earBack = isSerang ? -0.16 : isKena ? -0.24 : isJurus ? -0.12 : 0;
  drawTigerEar(g, ink, -0.92, 1.02, 0.38, 0.26 - earBack, PAL.kumbangBase, PAL.kumbangEarInner, PAL.kumbangEarSpot, true);
  drawTigerEar(g, ink, 0.88, 1.00, 0.42, -0.24 + earBack, PAL.kumbangBase, PAL.kumbangEarInner, PAL.kumbangEarSpot, false);

  // Bentuk kepala macan lebar dengan pipi bercambang
  g.fillStyle = ink(PAL.kumbangBase);
  traceTigerHead(g, -0.16);
  g.fill();

  // Kilau biru di ubun-ubun
  g.fillStyle = ink(PAL.kumbangSheen, 'print');
  fillEllipse(g, -0.34, 0.82, 0.66, 0.28, 0.16);

  // Tutul roset di pipi kanan & dahi
  drawPantherRosette(g, ink, 0.96, 0.40, 0.17, 0.1);
  drawPantherRosette(g, ink, 1.12, -0.18, 0.18, -0.2);
  drawPantherRosette(g, ink, 0.80, -0.68, 0.16, 0.3);

  // Bulu wajah lebih biru terang #5a6584 di sekitar topeng/moncong agar topeng hitam kontras tajam!
  g.fillStyle = ink(PAL.kumbangFaceHalo);
  fillEllipse(g, -0.28, -0.14, 1.24, 0.94, 0.04);

  if (isBebas) {
    drawHappyTigerFace(g, ink, {
      eyeCol: PAL.kumbangEye,
      eyeDeep: PAL.kumbangEyeDeep,
      noseCol: PAL.kumbangNose,
      muzzleCol: PAL.kumbangMuzzle,
      whiskerCol: '#9aa9cc',
    });
  } else {
    // Bantalan moncong lebar biru terang menyembul di bawah topeng
    g.fillStyle = ink(PAL.kumbangMuzzle);
    fillEllipse(g, -0.58, -0.68, 0.42, 0.28, 0.08);
    fillEllipse(g, 0.00, -0.68, 0.40, 0.28, -0.08);

    // Kumis macan (print)
    g.strokeStyle = ink('#a5b4d6', 'print');
    g.lineWidth = 0.036;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.88, -0.46); g.lineTo(-1.42, -0.36);
    g.moveTo(-0.90, -0.62); g.lineTo(-1.42, -0.68);
    g.moveTo(0.46, -0.46);  g.lineTo(1.12, -0.38);
    g.moveTo(0.46, -0.62);  g.lineTo(1.12, -0.68);
    g.stroke();

    // Posisi topeng 3/4 menghadap kiri + tepi terang #4a4458 & cahaya ungu kusam agar sangat terbaca
    const mx = -0.30;
    const my = 0.04;
    const ms = 0.94;

    // Cahaya ungu kusam tipis di sekeliling tepi topeng Kumbang
    g.fillStyle = ink(PAL.kumbangMaskGlow);
    fillEllipse(g, mx, my, ms * 1.11, ms * 0.99, 0.03);

    // Tepi kertas topeng lebih terang #4a4458 yang tebal
    g.fillStyle = ink(PAL.kumbangMaskRim);
    fillEllipse(g, mx, my, ms * 1.05, ms * 0.94, 0.03);

    const crack = isKena ? 0.94 : isJurus ? 0.22 : 0.10;
    drawTopeng(g, ink, mx, my, ms, { rot: 0.03, crack });
    if (isKena) drawMaskSplinters(g, ink, mx, my, ms);
  }

  g.restore();
}

// ---------------------------------------------------------------------------
// Si Kapuk (kiri, lebih depan) — macan putih krem #f1e6cf, loreng #a8957a
// ---------------------------------------------------------------------------
function drawKapuk(g, ink, pose = 'standby') {
  const isSerang = pose === 'serang';
  const isKena = pose === 'kena';
  const isJurus = pose === 'jurus';
  const isBebas = pose === 'bebas';

  const bx = isSerang ? -1.30 : isKena ? -0.94 : isJurus ? -0.94 : -1.10;
  const by = isSerang ? 2.06 : isKena ? 2.08 : isJurus ? 2.16 : 2.12;
  const bodyTilt = isSerang ? 0.18 : isKena ? -0.12 : isJurus ? 0.12 : 0.04;

  // Ekor tebal macan putih berbelang jelas ke kiri
  g.fillStyle = ink(PAL.kapukBase);
  if (isSerang) {
    fillCurvedLimb(g, [bx - 0.78, 1.12], [bx - 1.90, 1.58], [bx - 2.16, 2.78], 0.56, 0.48, 0.42);
    drawTigerStripe(g, ink, bx - 1.48, 1.44, 0.46, 0.11, -0.95, 0.08);
    drawTigerStripe(g, ink, bx - 1.84, 1.88, 0.44, 0.11, -0.55, 0.08);
    drawTigerStripe(g, ink, bx - 2.06, 2.34, 0.40, 0.11, -0.20, 0.08);
    g.fillStyle = ink(PAL.kapukStripeDark, 'print');
    fillEllipse(g, bx - 2.16, 2.78, 0.18, 0.18, 0);
  } else if (isJurus) {
    fillCurvedLimb(g, [bx - 0.74, 0.98], [bx - 1.66, 0.94], [bx - 1.82, 1.88], 0.54, 0.46, 0.40);
    drawTigerStripe(g, ink, bx - 1.38, 1.02, 0.44, 0.11, -1.0, 0.08);
    drawTigerStripe(g, ink, bx - 1.72, 1.44, 0.42, 0.11, -0.2, 0.08);
    g.fillStyle = ink(PAL.kapukStripeDark, 'print');
    fillEllipse(g, bx - 1.82, 1.88, 0.17, 0.17, 0);
  } else if (isBebas) {
    fillCurvedLimb(g, [bx - 0.78, 1.00], [bx - 2.14, 0.92], [bx - 2.36, 2.14], 0.58, 0.50, 0.42);
    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx - 2.36, 2.14], [bx - 2.38, 2.66], [bx - 1.98, 2.58], 0.42, 0.38, 0.36);
    drawTigerStripe(g, ink, bx - 1.42, 1.02, 0.46, 0.11, 1.25, 0.08);
    drawTigerStripe(g, ink, bx - 1.94, 1.26, 0.46, 0.11, 0.70, 0.08);
    drawTigerStripe(g, ink, bx - 2.26, 1.74, 0.44, 0.11, 0.20, 0.08);
    drawTigerStripe(g, ink, bx - 2.36, 2.24, 0.40, 0.11, -0.15, 0.08);
    g.fillStyle = ink(PAL.kapukStripeDark, 'print');
    fillEllipse(g, bx - 1.98, 2.58, 0.16, 0.16, 0);
  } else {
    fillCurvedLimb(g, [bx - 0.78, 1.00], [bx - 2.14, 1.08], [bx - 2.36, 2.40], 0.58, 0.50, 0.44);
    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx - 2.36, 2.40], [bx - 2.30, 3.00], [bx - 1.80, 2.90], 0.44, 0.40, 0.38);
    drawTigerStripe(g, ink, bx - 1.44, 1.12, 0.48, 0.12, 1.20, 0.08);
    drawTigerStripe(g, ink, bx - 1.96, 1.44, 0.46, 0.12, 0.65, 0.08);
    drawTigerStripe(g, ink, bx - 2.26, 1.94, 0.44, 0.11, 0.18, 0.08);
    drawTigerStripe(g, ink, bx - 2.34, 2.48, 0.40, 0.11, -0.22, 0.08);
    g.fillStyle = ink(PAL.kapukStripeDark, 'print');
    fillEllipse(g, bx - 1.80, 2.90, 0.17, 0.17, 0);
  }

  // Paha belakang tebal kanan + loreng + telapak besar
  g.fillStyle = ink(PAL.kapukShade);
  fillEllipse(g, bx + 0.76, 1.14, 0.98, 0.92, -0.16);
  drawTigerStripe(g, ink, bx + 1.16, 1.34, 0.58, 0.12, -0.28, 0.10);
  drawTigerStripe(g, ink, bx + 1.22, 0.92, 0.54, 0.11, -0.18, 0.08);
  drawBigPaw(g, ink, bx + 0.98, 0.32, 0.58, 0.34, PAL.kapukBase, PAL.kapukStripeDark, 0.04);

  // Badan gagah, bahu lebar & dada tebal membusung (3/4 menghadap kiri)
  g.save();
  g.translate(bx, by);
  g.rotate(bodyTilt);

  g.fillStyle = ink(PAL.kapukBase);
  g.beginPath();
  g.moveTo(-0.08, 1.60);
  g.bezierCurveTo(1.08, 1.56, 1.48, 0.78, 1.38, -0.34);
  g.bezierCurveTo(1.28, -1.28, 0.68, -1.78, -0.14, -1.76);
  g.bezierCurveTo(-1.06, -1.74, -1.46, -1.02, -1.42, -0.10);
  g.bezierCurveTo(-1.38, 0.84, -0.96, 1.62, -0.08, 1.60);
  g.closePath();
  g.fill();

  // Dada berbulu putih krem tebal membusung ke kiri (3/4)
  drawChestRuff(g, ink, -0.48, 0.24, 0.78, 1.04, PAL.kapukLight);

  // Loreng macan jelas (#a8957a) melengkung di punggung & sisi tubuh
  drawTigerStripe(g, ink, 0.72, 0.92, 0.74, 0.15, -0.32, 0.14);
  drawTigerStripe(g, ink, 0.92, 0.42, 0.84, 0.16, -0.22, 0.14);
  drawTigerStripe(g, ink, 0.94, -0.10, 0.84, 0.16, -0.14, 0.12);
  drawTigerStripe(g, ink, 0.80, -0.62, 0.74, 0.14, -0.10, 0.10);
  drawTigerStripe(g, ink, 0.52, -1.10, 0.62, 0.13, -0.06, 0.08);
  // Loreng di sisi bahu kiri
  drawTigerStripe(g, ink, -1.04, 0.44, 0.52, 0.12, 0.26, -0.10);
  drawTigerStripe(g, ink, -1.10, -0.08, 0.56, 0.12, 0.18, -0.10);

  g.restore();

  // Kaki depan tebal & telapak besar anak macan + loreng kaki
  if (isJurus) {
    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx - 0.50, 2.52], [bx - 1.18, 3.04], [bx - 1.52, 2.60], 0.66, 0.56, 0.48);
    drawTigerStripe(g, ink, bx - 0.96, 2.74, 0.44, 0.10, 0.85, 0.06);
    drawBigPaw(g, ink, bx - 1.58, 2.56, 0.48, 0.38, PAL.kapukLight, PAL.kapukStripeDark, 0.50);

    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx + 0.24, 2.28], [bx + 0.22, 1.22], [bx + 0.12, 0.34], 0.70, 0.58, 0.50);
    drawTigerStripe(g, ink, bx + 0.24, 1.64, 0.48, 0.11, -0.08, 0.06);
    drawTigerStripe(g, ink, bx + 0.20, 1.12, 0.46, 0.10, -0.06, 0.06);
    drawBigPaw(g, ink, bx - 0.02, 0.30, 0.60, 0.35, PAL.kapukLight, PAL.kapukStripeDark, 0);
  } else if (isSerang) {
    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx - 0.46, 2.38], [bx - 1.22, 2.12], [bx - 1.66, 1.50], 0.66, 0.56, 0.48);
    drawTigerStripe(g, ink, bx - 1.04, 2.02, 0.46, 0.11, 0.72, 0.06);
    drawBigPaw(g, ink, bx - 1.72, 1.46, 0.48, 0.38, PAL.kapukLight, PAL.kapukStripeDark, 0.38);

    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx + 0.28, 2.20], [bx + 0.26, 1.16], [bx + 0.12, 0.34], 0.70, 0.58, 0.50);
    drawTigerStripe(g, ink, bx + 0.26, 1.56, 0.48, 0.11, -0.08, 0.06);
    drawTigerStripe(g, ink, bx + 0.22, 1.04, 0.46, 0.10, -0.06, 0.06);
    drawBigPaw(g, ink, bx - 0.02, 0.30, 0.60, 0.35, PAL.kapukLight, PAL.kapukStripeDark, 0);
  } else if (isKena) {
    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx - 0.48, 2.34], [bx - 1.04, 2.42], [bx - 1.24, 1.94], 0.64, 0.54, 0.46);
    drawTigerStripe(g, ink, bx - 0.90, 2.26, 0.42, 0.10, 0.85, 0.06);
    drawBigPaw(g, ink, bx - 1.28, 1.90, 0.44, 0.35, PAL.kapukLight, PAL.kapukStripeDark, 0.38);

    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx + 0.24, 2.24], [bx + 0.24, 1.18], [bx + 0.16, 0.34], 0.70, 0.58, 0.50);
    drawTigerStripe(g, ink, bx + 0.24, 1.58, 0.48, 0.11, -0.08, 0.06);
    drawTigerStripe(g, ink, bx + 0.22, 1.06, 0.46, 0.10, -0.06, 0.06);
    drawBigPaw(g, ink, bx + 0.02, 0.30, 0.60, 0.35, PAL.kapukLight, PAL.kapukStripeDark, 0);
  } else if (isBebas) {
    // Melambai ceria dengan kaki & paw anak macan besar!
    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx - 0.58, 2.48], [bx - 1.32, 2.94], [bx - 1.60, 3.66], 0.64, 0.54, 0.46);
    drawTigerStripe(g, ink, bx - 1.18, 2.94, 0.44, 0.10, -0.65, 0.06);
    drawBigPaw(g, ink, bx - 1.64, 3.74, 0.46, 0.38, PAL.kapukLight, PAL.kapukStripeDark, 0.46);

    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx + 0.26, 2.30], [bx + 0.22, 1.24], [bx + 0.10, 0.34], 0.70, 0.58, 0.50);
    drawTigerStripe(g, ink, bx + 0.22, 1.64, 0.48, 0.11, -0.08, 0.06);
    drawTigerStripe(g, ink, bx + 0.18, 1.12, 0.46, 0.10, -0.06, 0.06);
    drawBigPaw(g, ink, bx - 0.04, 0.30, 0.60, 0.35, PAL.kapukLight, PAL.kapukStripeDark, 0);
  } else {
    // Standby: kaki depan kiri sedikit maju (3/4 kiri), kaki kanan kokoh dengan loreng
    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx - 0.56, 2.34], [bx - 0.66, 1.26], [bx - 0.62, 0.34], 0.64, 0.56, 0.48);
    drawTigerStripe(g, ink, bx - 0.62, 1.56, 0.44, 0.10, 0.10, 0.06);
    drawTigerStripe(g, ink, bx - 0.64, 1.06, 0.42, 0.10, 0.08, 0.06);
    drawBigPaw(g, ink, bx - 0.78, 0.30, 0.58, 0.34, PAL.kapukLight, PAL.kapukStripeDark, 0);

    g.fillStyle = ink(PAL.kapukBase);
    fillCurvedLimb(g, [bx + 0.30, 2.32], [bx + 0.26, 1.24], [bx + 0.18, 0.34], 0.70, 0.58, 0.50);
    drawTigerStripe(g, ink, bx + 0.26, 1.62, 0.48, 0.11, -0.08, 0.06);
    drawTigerStripe(g, ink, bx + 0.22, 1.10, 0.46, 0.10, -0.06, 0.06);
    drawBigPaw(g, ink, bx + 0.02, 0.30, 0.60, 0.35, PAL.kapukLight, PAL.kapukStripeDark, 0);
  }

  // Selendang merah di leher tebal Kapuk
  drawScarf(
    g,
    ink,
    bx - (isSerang ? 0.18 : isJurus ? 0.14 : 0.08),
    by + 1.38,
    1.64,
    bodyTilt * 0.6,
    -1,
    isSerang || isJurus ? -0.5 : 0.1,
  );

  // Kepala macan putih lebar bercambang (3/4 menghadap kiri)
  const hx = isSerang ? bx - 0.38 : isKena ? bx + 0.12 : isJurus ? bx - 0.30 : bx - 0.10;
  const hy = isSerang ? 4.40 : isKena ? 4.54 : isJurus ? 4.74 : 4.62;
  const headTilt = isSerang ? 0.18 : isKena ? -0.18 : isJurus ? -0.26 : 0.04;

  g.save();
  g.translate(hx, hy);
  g.rotate(headTilt);

  // Telinga bulat kecil khas macan + bintik putih di belakang
  const earBack = isSerang ? -0.16 : isKena ? -0.24 : isJurus ? -0.12 : 0;
  drawTigerEar(g, ink, -0.90, 0.98, 0.37, 0.26 - earBack, PAL.kapukBase, PAL.kapukEarInner, PAL.kapukEarSpot, true);
  drawTigerEar(g, ink, 0.86, 0.96, 0.41, -0.24 + earBack, PAL.kapukBase, PAL.kapukEarInner, PAL.kapukEarSpot, false);

  // Kepala lebar bercambang
  g.fillStyle = ink(PAL.kapukBase);
  traceTigerHead(g, -0.16);
  g.fill();

  // Loreng dahi tegas (pola klasik macan) + loreng pipi bercambang
  drawTigerStripe(g, ink, -0.22, 1.02, 0.56, 0.12, 0.04, 0.10);
  drawTigerStripe(g, ink, -0.22, 0.78, 0.72, 0.12, 0.04, 0.10);
  drawTigerStripe(g, ink, -0.22, 0.56, 0.44, 0.10, 0.04, 0.06);
  // Pipi kanan bercambang (lebar krn 3/4 kiri)
  drawTigerStripe(g, ink, 1.06, 0.30, 0.72, 0.13, -0.26, 0.10);
  drawTigerStripe(g, ink, 1.16, -0.10, 0.76, 0.14, -0.12, 0.10);
  drawTigerStripe(g, ink, 1.02, -0.52, 0.66, 0.13, 0.08, 0.08);
  // Pipi kiri
  drawTigerStripe(g, ink, -1.16, 0.24, 0.52, 0.11, 0.24, -0.08);
  drawTigerStripe(g, ink, -1.20, -0.16, 0.54, 0.11, 0.12, -0.08);

  if (isBebas) {
    drawHappyTigerFace(g, ink, {
      eyeCol: PAL.kapukEye,
      eyeDeep: PAL.kapukEyeDeep,
      noseCol: PAL.kapukNose,
      muzzleCol: PAL.kapukLight,
      whiskerCol: '#8b7458',
    });
  } else {
    // Moncong lebar putih krem menyembul di bawah topeng
    g.fillStyle = ink(PAL.kapukLight);
    fillEllipse(g, -0.56, -0.66, 0.42, 0.28, 0.08);
    fillEllipse(g, 0.02, -0.66, 0.40, 0.28, -0.08);

    // Kumis macan (print)
    g.strokeStyle = ink('#8b7458', 'print');
    g.lineWidth = 0.036;
    g.lineCap = 'round';
    g.beginPath();
    g.moveTo(-0.86, -0.46); g.lineTo(-1.40, -0.36);
    g.moveTo(-0.88, -0.62); g.lineTo(-1.40, -0.68);
    g.moveTo(0.46, -0.46);  g.lineTo(1.10, -0.38);
    g.moveTo(0.46, -0.62);  g.lineTo(1.10, -0.68);
    g.stroke();

    // Topeng diposisikan 3/4 kiri
    const mx = -0.28;
    const my = 0.04;
    const ms = 0.92;
    const crack = isKena ? 0.92 : isJurus ? 0.20 : 0.08;
    drawTopeng(g, ink, mx, my, ms, { rot: 0.04, crack });
    if (isKena) drawMaskSplinters(g, ink, mx, my, ms);
  }

  g.restore();
}

// ---------------------------------------------------------------------------
// Gelombang kertas Auman Senyap / Bayang Hitam (menempel ke kartu di pose 04)
// ---------------------------------------------------------------------------
function drawRoarWaves(g, ink) {
  g.fillStyle = ink(PAL.waveDark);
  g.beginPath();
  g.moveTo(-2.22, 4.98);
  g.quadraticCurveTo(-2.98, 4.88, -3.56, 4.74);
  g.lineTo(-3.56, 3.70);
  g.quadraticCurveTo(-2.98, 3.82, -2.22, 3.94);
  g.closePath();
  g.fill();

  const arcs = [
    { xPeak: -2.66, r: 0.96, thick: 0.28, col: PAL.waveLight,  trim: PAL.wavePurple, yC: 4.36, span: 0.84 },
    { xPeak: -3.16, r: 1.32, thick: 0.30, col: PAL.waveGrey,   trim: PAL.waveDark,   yC: 4.30, span: 0.92 },
    { xPeak: -3.68, r: 1.66, thick: 0.32, col: PAL.wavePurple, trim: PAL.waveLight,  yC: 4.24, span: 0.96 },
  ];

  for (const a of arcs) {
    const a1 = Math.PI - a.span;
    const a2 = Math.PI + a.span;
    const cx = a.xPeak + a.r;
    const cy = a.yC;
    const rOut = a.r + a.thick * 0.5;
    const rIn = a.r - a.thick * 0.5;

    g.fillStyle = ink(a.col);
    g.beginPath();
    g.arc(cx, cy, rOut, a1, a2, false);
    g.arc(cx, cy, rIn, a2, a1, true);
    g.closePath();
    g.fill();

    g.strokeStyle = ink(a.trim, 'print');
    g.lineWidth = 0.045;
    g.lineCap = 'round';
    g.beginPath();
    g.arc(cx, cy, a.r, a1 + 0.14, a2 - 0.14, false);
    g.stroke();
  }
}

// ---------------------------------------------------------------------------
// Ekspor kontrak CHARACTER
// ---------------------------------------------------------------------------
export const CHARACTER = {
  id: 'macan',
  name: 'Si Kapuk & Si Kumbang',
  frame: 8.4,
  w: 9.6,
  h: 8.2,
  seed: 901,
  poses: [
    {
      id: '01_standby',
      title: '1. Siaga',
      sub: 'Penjaga Gerbang Banten',
      draw(g, ink) {
        drawKumbang(g, ink, 'standby');
        drawKapuk(g, ink, 'standby');
      },
    },
    {
      id: '02_serang',
      title: '2. Serang',
      sub: 'Menerkam Bersama',
      draw(g, ink) {
        drawKumbang(g, ink, 'serang');
        drawKapuk(g, ink, 'serang');
      },
    },
    {
      id: '03_kena',
      title: '3. Topeng Retak',
      sub: 'Topeng Senyap Mulai Sobek',
      draw(g, ink) {
        drawKumbang(g, ink, 'kena');
        drawKapuk(g, ink, 'kena');
      },
    },
    {
      id: '04_jurus',
      title: '4. Auman Senyap',
      sub: 'Gelombang Bayang Hitam',
      draw(g, ink) {
        drawKumbang(g, ink, 'jurus');
        drawKapuk(g, ink, 'jurus');
        drawRoarWaves(g, ink);
      },
    },
    {
      id: '05_bebas',
      title: '5. Bebas!',
      sub: 'Penjaga Kembali Ceria',
      draw(g, ink) {
        drawKumbang(g, ink, 'bebas');
        drawKapuk(g, ink, 'bebas');
      },
      extras: [
        {
          x: -2.96,
          y: 5.56,
          rot: 0.42,
          w: 1.5,
          h: 1.5,
          draw(g, ink) {
            drawTopengFragment(g, ink, 1, 0, 0, 0.54, 0);
          },
        },
        {
          x: -0.62,
          y: 6.46,
          rot: -0.32,
          w: 1.4,
          h: 1.4,
          draw(g, ink) {
            drawTopengFragment(g, ink, 2, 0, 0, 0.48, 0);
          },
        },
        {
          x: 3.18,
          y: 4.90,
          rot: -0.58,
          w: 1.5,
          h: 1.5,
          draw(g, ink) {
            drawTopengFragment(g, ink, 3, 0, 0, 0.50, 0);
          },
        },
      ],
    },
  ],
};
