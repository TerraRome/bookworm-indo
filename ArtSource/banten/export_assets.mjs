// Headless exporter for the Banten pilot art (TASK-007). Repeatable: same seeds -> same PNGs.
// Usage (from anywhere):  node ArtSource/banten/export_assets.mjs <page.html> [<page2.html> ...]
//   e.g. node ArtSource/banten/export_assets.mjs karakter.html latar.html ikon.html peta.html komik.html qa.html
// A page renders with ?export=1, POSTs each PNG/JSON to /save/<path under ArtSource/banten>, then POSTs /done.
// Pages may read other ArtSource art (e.g. hero cutouts) via /artsource/<path>.
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { spawn } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const ROOT = path.dirname(fileURLToPath(import.meta.url));
const ART = path.resolve(ROOT, '..');
const EDGE_EXE = process.env.EDGE_EXE || 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe';
const MIME = { '.html': 'text/html; charset=utf-8', '.js': 'application/javascript; charset=utf-8', '.mjs': 'application/javascript; charset=utf-8', '.json': 'application/json', '.png': 'image/png' };

const pages = process.argv.slice(2);
if (!pages.length) { console.error('usage: node export_assets.mjs <page.html> ...'); process.exit(2); }

function exportPage(page) {
  return new Promise((resolve) => {
    // own profile dir per run so several exports can run side by side
    const edgeTmp = fs.mkdtempSync(path.join(ROOT, '.edge-tmp-'));
    let edge = null, done = false;
    const finish = (code) => {
      if (done) return; done = true;
      try { edge && edge.kill(); } catch {}
      server.close(() => setTimeout(() => { try { fs.rmSync(edgeTmp, { recursive: true, force: true }); } catch {} resolve(code); }, 400));
    };
    const body = (req) => new Promise((ok) => { const ch = []; req.on('data', (c) => ch.push(c)); req.on('end', () => ok(Buffer.concat(ch))); });
    const server = http.createServer(async (req, res) => {
      const url = decodeURIComponent((req.url || '/').split('?')[0]);
      if (req.method === 'POST' && url.startsWith('/save/')) {
        const rel = url.slice(6).replace(/[^a-zA-Z0-9_./-]/g, '');
        const target = path.resolve(ROOT, rel);
        if (!target.startsWith(ROOT + path.sep) || rel.includes('..')) { res.writeHead(403); res.end(); return; }
        const raw = await body(req);
        const txt = raw.toString('utf8');
        const buf = txt.startsWith('data:image/png;base64,') ? Buffer.from(txt.slice(22), 'base64') : raw;
        fs.mkdirSync(path.dirname(target), { recursive: true });
        fs.writeFileSync(target, buf);
        console.log(`SAVED ${rel} (${(buf.length / 1024).toFixed(1)} KB)`);
        res.writeHead(200); res.end('ok'); return;
      }
      if (req.method === 'POST' && url === '/log') { console.log('PAGE:', (await body(req)).toString('utf8')); res.writeHead(200); res.end('ok'); return; }
      if (req.method === 'POST' && url === '/done') { console.log(`DONE ${page}`); res.writeHead(200); res.end('ok'); setTimeout(() => finish(0), 200); return; }
      if (req.method === 'POST' && url === '/error') { console.error(`PAGE ERROR (${page}):`, (await body(req)).toString('utf8')); res.writeHead(200); res.end('ok'); finish(1); return; }
      let file;
      if (url.startsWith('/papercraft-lib/')) file = path.join(ROOT, 'lib', url.slice(16));
      else if (url.startsWith('/artsource/')) file = path.join(ART, url.slice(11));
      else file = path.join(ROOT, url === '/' ? 'index.html' : url.slice(1));
      file = path.resolve(file);
      if (!file.startsWith(ART + path.sep) || !fs.existsSync(file) || fs.statSync(file).isDirectory()) { res.writeHead(404); res.end('not found: ' + url); return; }
      res.writeHead(200, { 'Content-Type': MIME[path.extname(file).toLowerCase()] || 'application/octet-stream' });
      fs.createReadStream(file).pipe(res);
    });
    server.listen(0, '127.0.0.1', () => {
      const url = `http://127.0.0.1:${server.address().port}/${page}${page.includes("?") ? "&" : "?"}export=1`;
      console.log('Exporting', url);
      edge = spawn(EDGE_EXE, ['--headless=new', '--disable-gpu', '--disable-extensions', '--no-first-run', '--no-default-browser-check',
        `--user-data-dir=${edgeTmp}`, '--enable-logging=stderr', '--v=0', url], { stdio: ['ignore', 'pipe', 'pipe'] });
      edge.stderr.on('data', (d) => { const s = d.toString(); if (/CONSOLE|Uncaught|SyntaxError|ReferenceError|TypeError/.test(s)) process.stderr.write(s); });
      setTimeout(() => { if (!done) { console.error(`TIMEOUT (${page})`); finish(1); } }, Number(process.env.EXPORT_TIMEOUT_MS || 300000));
    });
  });
}

let failed = 0;
for (const p of pages) failed += (await exportPage(p)) ? 1 : 0;
process.exit(failed ? 1 : 0);
