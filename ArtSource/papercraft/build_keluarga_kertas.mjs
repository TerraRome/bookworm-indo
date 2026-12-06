// Builds Captures/keluarga_kertas.png from the 4 final 1024x1024 standby cutout PNGs
// aligned on a shared ground baseline at their exact proportional world heights:
// Tuyul (1.0x), Pahlawan (~1.12x), Genderuwo (~1.4x), Buto (~1.7x).
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { spawn } from 'node:child_process';

const PROJECT = 'H:\\Unity\\GameWordBlock';
const LIB_ROOT = 'H:\\agent-skills\\papercraft\\skills\\papercraft\\assets\\lib';
const EDGE_EXE = 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe';
const EDGE_TMP = path.join(PROJECT, 'ArtSource', 'papercraft', '.edge-tmp-keluarga');
const OUT_FILE = path.join(PROJECT, 'Captures', 'keluarga_kertas.png');

fs.mkdirSync(path.dirname(OUT_FILE), { recursive: true });
fs.mkdirSync(EDGE_TMP, { recursive: true });

const HTML = `<!doctype html>
<html lang="id">
<head><meta charset="utf-8"><title>Keluarga Kertas</title></head>
<body style="margin:0;background:#f4ecdc;">
<canvas id="c" width="2500" height="1080"></canvas>
<script type="module">
import * as P2 from '/papercraft-lib/paperkit-2d.js';

function loadImg(url) {
  return new Promise((resolve, reject) => {
    const img = new Image();
    img.onload = () => resolve(img);
    img.onerror = () => reject(new Error('Gagal memuat ' + url));
    img.src = url;
  });
}

async function run() {
  const c = document.getElementById('c');
  const g = c.getContext('2d');
  const W = c.width, H = c.height;

  // Warm cream cardstock background (#f4ecdc from AGENTS.md palette)
  g.fillStyle = '#f4ecdc';
  g.fillRect(0, 0, W, H);

  // Subtle shared paper fibre sheet
  const sheet = P2.paperSheet({
    size: 512, color: '#fcf8f0', seed: 42,
    fibres: 0.78, mottle: 0.032, grain: 0.024, tooth: 0.042, inclusions: 0.55, direction: 0.35,
  });
  g.save();
  g.globalCompositeOperation = 'multiply';
  g.globalAlpha = 0.75;
  g.fillStyle = g.createPattern(sheet, 'repeat');
  g.fillRect(0, 0, W, H);
  g.restore();

  // Soft paper ground strip & subtle reference height guide lines
  const groundY = 928;
  g.fillStyle = '#e7d9bc';
  g.fillRect(0, groundY - 24, W, H - groundY + 24);
  g.strokeStyle = 'rgba(90, 58, 30, 0.28)';
  g.lineWidth = 3;
  g.beginPath();
  g.moveTo(70, groundY); g.lineTo(W - 70, groundY);
  g.stroke();

  // Title header
  g.fillStyle = '#3a2419';
  g.font = '800 38px "Segoe UI", system-ui, sans-serif';
  g.textAlign = 'center';
  g.fillText('KELUARGA KERTAS — PERBANDINGAN UKURAN & GAYA (BAB 1 JAWA)', W / 2, 66);

  // Exact worldFrame (units per 1024px) for each final PNG so 1 world unit = identical pixels across all 4!
  const pxPerUnit = 98;
  const baselineFrac = 938 / 1024;
  const chars = [
    { name: 'Tuyul',     sub: '1,0x (Acuan Resmi)',    worldFrame: 5.25,  cx: 340,  url: '/img/tuyul_papercraft/cutouts/tuyul_01_standby.png' },
    { name: 'Pahlawan',  sub: '~1,12x (Hadap Kanan)',  worldFrame: 6.50,  cx: 820,  url: '/img/hero_papercraft/cutouts/hero_01_standby.png' },
    { name: 'Genderuwo', sub: '~1,4x (Kunci 2 Ubin)',  worldFrame: 8.10,  cx: 1390, url: '/img/genderuwo_papercraft/cutouts/genderuwo_01_standby.png' },
    { name: 'Buto',      sub: '~1,7x (Boss Bab 1)',    worldFrame: 10.20, cx: 2020, url: '/img/buto_papercraft/cutouts/buto_01_standby.png' },
  ];

  // Dashed horizontal height reference ticks (1.0x Tuyul, 1.4x Genderuwo, 1.7x Buto)
  const tuyulH = 4.22 * pxPerUnit;
  g.save();
  g.setLineDash([8, 10]);
  g.lineWidth = 1.8;
  g.font = '600 18px "Segoe UI", system-ui, sans-serif';
  g.textAlign = 'left';
  for (const [mult, label] of [[1.0, '1,0x'], [1.4, '1,4x'], [1.7, '1,7x']]) {
    const gy = groundY - tuyulH * mult;
    g.strokeStyle = 'rgba(90, 58, 30, 0.16)';
    g.beginPath(); g.moveTo(70, gy); g.lineTo(W - 70, gy); g.stroke();
    g.fillStyle = 'rgba(90, 58, 30, 0.45)';
    g.fillText(label, 76, gy - 6);
  }
  g.restore();

  for (const ch of chars) {
    const img = await loadImg(ch.url);
    const boxPx = ch.worldFrame * pxPerUnit;
    const dx = ch.cx - boxPx * 0.5;
    const dy = groundY - boxPx * baselineFrac;

    // Warm contact shadow ellipse under feet
    g.save();
    g.fillStyle = 'rgba(90, 58, 30, 0.22)';
    g.beginPath();
    g.ellipse(ch.cx, groundY + 4, boxPx * 0.24, 15, 0, 0, Math.PI * 2);
    g.fill();
    g.restore();

    // Soft short layered papercraft drop shadow toward bottom-right
    g.save();
    g.shadowColor = 'rgba(74, 40, 18, 0.30)';
    g.shadowBlur = 18;
    g.shadowOffsetX = 10;
    g.shadowOffsetY = 12;
    g.imageSmoothingEnabled = true;
    g.imageSmoothingQuality = 'high';
    g.drawImage(img, dx, dy, boxPx, boxPx);
    g.restore();

    // Labels under ground line
    g.fillStyle = '#3a2419';
    g.font = '800 30px "Segoe UI", system-ui, sans-serif';
    g.textAlign = 'center';
    g.fillText(ch.name, ch.cx, groundY + 62);

    g.fillStyle = '#6b5341';
    g.font = '600 20px "Segoe UI", system-ui, sans-serif';
    g.fillText(ch.sub, ch.cx, groundY + 94);
  }

  await fetch('/save', { method: 'POST', body: c.toDataURL('image/png') });
  await fetch('/done', { method: 'POST' });
}

run().catch((err) => {
  console.error(err);
  fetch('/error', { method: 'POST', body: String(err.stack || err) });
});
</script>
</body>
</html>`;

let edgeProc = null;
let finished = false;
function cleanup(code = 0) {
  if (finished) return;
  finished = true;
  if (edgeProc && !edgeProc.killed) { try { edgeProc.kill(); } catch {} }
  server.close(() => {
    setTimeout(() => {
      try { fs.rmSync(EDGE_TMP, { recursive: true, force: true }); } catch {}
      process.exit(code);
    }, 300);
  });
}

const server = http.createServer((req, res) => {
  const urlPath = (req.url || '/').split('?')[0];
  if (req.method === 'POST' && urlPath === '/save') {
    const chunks = [];
    req.on('data', (c) => chunks.push(c));
    req.on('end', () => {
      const b64 = Buffer.concat(chunks).toString('utf8').replace(/^data:image\/png;base64,/, '');
      const buf = Buffer.from(b64, 'base64');
      fs.writeFileSync(OUT_FILE, buf);
      console.log(`SAVED Captures/keluarga_kertas.png (${(buf.length / 1024).toFixed(1)} KB)`);
      res.writeHead(200); res.end('ok');
    });
    return;
  }
  if (req.method === 'POST' && urlPath === '/done') {
    res.writeHead(200); res.end('ok');
    setTimeout(() => cleanup(0), 200);
    return;
  }
  if (req.method === 'POST' && urlPath === '/error') {
    const chunks = [];
    req.on('data', (c) => chunks.push(c));
    req.on('end', () => {
      console.error('PAGE ERROR:', Buffer.concat(chunks).toString('utf8'));
      res.writeHead(200); res.end('ok');
      cleanup(1);
    });
    return;
  }
  if (urlPath === '/' || urlPath === '/index.html') {
    res.writeHead(200, { 'Content-Type': 'text/html; charset=utf-8' });
    res.end(HTML);
    return;
  }
  let filePath;
  if (urlPath.startsWith('/papercraft-lib/')) {
    filePath = path.join(LIB_ROOT, urlPath.slice('/papercraft-lib/'.length));
  } else if (urlPath.startsWith('/img/')) {
    filePath = path.join(PROJECT, 'ArtSource', urlPath.slice('/img/'.length));
  } else {
    res.writeHead(404); res.end('not found'); return;
  }
  if (!fs.existsSync(filePath)) { res.writeHead(404); res.end('not found: ' + filePath); return; }
  const ext = path.extname(filePath).toLowerCase();
  const mime = ext === '.js' ? 'application/javascript; charset=utf-8' : 'image/png';
  res.writeHead(200, { 'Content-Type': mime });
  fs.createReadStream(filePath).pipe(res);
});

server.listen(0, '127.0.0.1', () => {
  const { port } = server.address();
  const url = `http://127.0.0.1:${port}/index.html`;
  edgeProc = spawn(EDGE_EXE, [
    '--headless=new', '--disable-gpu', '--disable-extensions',
    '--no-first-run', '--no-default-browser-check',
    `--user-data-dir=${EDGE_TMP}`, '--enable-logging=stderr', '--v=0', url,
  ], { stdio: ['ignore', 'pipe', 'pipe'] });
  setTimeout(() => { if (!finished) { console.error('TIMEOUT'); cleanup(1); } }, 60000);
});
