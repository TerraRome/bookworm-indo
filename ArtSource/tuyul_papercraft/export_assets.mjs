// One-shot headless exporter: serves tuyul_papercraft + papercraft/lib locally,
// renders all 5 transparent 1024x1024 PNGs + contact sheet in headless Edge, writes to H:, exits cleanly.
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { spawn } from 'node:child_process';

const ROOT = 'H:\\Unity\\GameWordBlock\\ArtSource\\tuyul_papercraft';
const LIB_ROOT = 'H:\\agent-skills\\papercraft\\skills\\papercraft\\assets\\lib';
const EDGE_EXE = 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe';
const EDGE_TMP = path.join(ROOT, '.edge-tmp');

fs.mkdirSync(path.join(ROOT, 'cutouts'), { recursive: true });
fs.mkdirSync(EDGE_TMP, { recursive: true });

const MIME = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'application/javascript; charset=utf-8',
  '.mjs': 'application/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
};

let edgeProc = null;
let finished = false;

function cleanup(code = 0) {
  if (finished) return;
  finished = true;
  if (edgeProc && !edgeProc.killed) {
    try { edgeProc.kill(); } catch {}
  }
  server.close(() => {
    setTimeout(() => {
      try { fs.rmSync(EDGE_TMP, { recursive: true, force: true }); } catch {}
      process.exit(code);
    }, 300);
  });
}

const server = http.createServer((req, res) => {
  const urlPath = (req.url || '/').split('?')[0];
  console.log(`HTTP ${req.method} ${urlPath}`);

  if (req.method === 'POST' && urlPath.startsWith('/save/')) {
    const rel = urlPath.slice('/save/'.length).replace(/[^a-zA-Z0-9_./-]/g, '');
    const target = path.resolve(ROOT, rel);
    if (!target.startsWith(path.resolve(ROOT))) {
      res.writeHead(403); res.end('forbidden'); return;
    }
    const chunks = [];
    req.on('data', (c) => chunks.push(c));
    req.on('end', () => {
      const body = Buffer.concat(chunks).toString('utf8');
      const b64 = body.replace(/^data:image\/png;base64,/, '');
      const buf = Buffer.from(b64, 'base64');
      fs.mkdirSync(path.dirname(target), { recursive: true });
      fs.writeFileSync(target, buf);
      console.log(`SAVED ${rel} (${(buf.length / 1024).toFixed(1)} KB)`);
      res.writeHead(200); res.end('ok');
    });
    return;
  }

  if (req.method === 'POST' && urlPath === '/done') {
    console.log('ALL EXPORTS DONE');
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

  let filePath;
  if (urlPath.startsWith('/papercraft-lib/')) {
    filePath = path.join(LIB_ROOT, urlPath.slice('/papercraft-lib/'.length));
  } else {
    filePath = path.join(ROOT, urlPath === '/' ? 'index.html' : urlPath.slice(1));
  }

  if (!fs.existsSync(filePath) || fs.statSync(filePath).isDirectory()) {
    res.writeHead(404); res.end('not found: ' + urlPath); return;
  }

  const ext = path.extname(filePath).toLowerCase();
  res.writeHead(200, { 'Content-Type': MIME[ext] || 'application/octet-stream' });
  fs.createReadStream(filePath).pipe(res);
});

server.listen(0, '127.0.0.1', () => {
  const { port } = server.address();
  const url = `http://127.0.0.1:${port}/index.html?export=1`;
  console.log('Exporting via headless Edge:', url);
  edgeProc = spawn(EDGE_EXE, [
    '--headless=new',
    '--disable-gpu',
    '--disable-extensions',
    '--no-first-run',
    '--no-default-browser-check',
    `--user-data-dir=${EDGE_TMP}`,
    '--enable-logging=stderr',
    '--v=0',
    url,
  ], { stdio: ['ignore', 'pipe', 'pipe'] });

  edgeProc.stderr.on('data', (d) => {
    const s = d.toString();
    if (s.includes('CONSOLE') || s.includes('Uncaught') || s.includes('SyntaxError') || s.includes('ReferenceError')) {
      process.stderr.write(s);
    }
  });

  setTimeout(() => {
    if (!finished) {
      console.error('TIMEOUT waiting for Edge export');
      cleanup(1);
    }
  }, 60000);
});
