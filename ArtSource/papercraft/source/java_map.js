// Papercraft map of Chapter 1 Jawa on the REAL coastline (Natural Earth, public domain; see peta_jawa_data.json).
// Wide map (3 phone screens) that scrolls sideways; west (Ujung Kulon) left, east (Bromo) right.
import { paperSheet, rgba, rng } from './lib/paperkit-2d.js';
import { props } from './world.js';

const canvas = (w, h) => { const c = document.createElement('canvas'); c.width = w; c.height = h; return c; };
const ell = (g, x, y, rx, ry, rot = 0) => { g.beginPath(); g.ellipse(x, y, rx, ry, rot, 0, Math.PI * 2); g.fill(); };
const SH = '#5a3a1e', INK = '#5a3418';
let SHEET; const sheet = () => (SHEET ||= paperSheet({ size: 512, color: '#f4ecdc', seed: 21, mottle: 0.04, grain: 0.028, tooth: 0.04 }));
const ringPath = (g, pts) => { g.beginPath(); pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.closePath(); };

function put(g, c, x, y, k = 1, shadow = 0.35) { // printed card, base centre at (x,y)
  const w = c.canvas.width * k, h = c.canvas.height * k, left = x + c.box.x0 * c.pxPerUnit * k, top = y - c.box.y1 * c.pxPerUnit * k;
  const s = canvas(c.canvas.width, c.canvas.height), sg = s.getContext('2d');
  sg.drawImage(c.canvas, 0, 0); sg.globalCompositeOperation = 'source-in'; sg.fillStyle = SH; sg.fillRect(0, 0, s.width, s.height);
  g.save(); g.globalAlpha = shadow; g.filter = 'blur(6px)'; g.drawImage(s, left + 7, top + 9, w, h); g.restore();
  g.drawImage(c.canvas, left, top, w, h);
}
function stand(g, img, x, y, k) { if (!img) return; const w = img.width * k, h = img.height * k;
  const s = canvas(img.width, img.height), q = s.getContext('2d'); q.drawImage(img, 0, 0); q.globalCompositeOperation = 'source-in'; q.fillStyle = SH; q.fillRect(0, 0, s.width, s.height);
  g.save(); g.globalAlpha = 0.35; g.filter = 'blur(6px)'; g.drawImage(s, x - w / 2 + 8, y - h + 10, w, h); g.restore(); g.drawImage(img, x - w / 2, y - h, w, h); }
function star(g, x, y, R) { g.beginPath(); for (let i = 0; i < 10; i++) { const a = -Math.PI / 2 + i * Math.PI / 5, rr = i % 2 ? R * 0.45 : R; g.lineTo(x + Math.cos(a) * rr, y + Math.sin(a) * rr); } g.closePath(); g.fill(); }
function lock(g, x, y, s) { g.strokeStyle = '#8a6a3a'; g.lineWidth = 5 * s; g.beginPath(); g.arc(x, y - 6 * s, 9 * s, Math.PI, 0); g.stroke();
  g.fillStyle = '#c99a3c'; g.fillRect(x - 13 * s, y - 6 * s, 26 * s, 20 * s); g.fillStyle = '#6a4a20'; ell(g, x, y + 3 * s, 3 * s, 4 * s); }
function tag(g, text, x, y, big) { g.font = `700 ${big ? 34 : 26}px "Baloo 2", system-ui, sans-serif`; const w = g.measureText(text).width + 28, h = big ? 48 : 38;
  g.save(); g.fillStyle = 'rgba(90,58,30,0.35)'; g.filter = 'blur(4px)'; g.fillRect(x - w / 2 + 4, y + 6, w, h); g.restore();
  g.fillStyle = big ? '#f7efe0' : '#e6dac2'; g.fillRect(x - w / 2, y, w, h); g.strokeStyle = '#8a5a30'; g.lineWidth = 2; g.strokeRect(x - w / 2 + 0.5, y + 0.5, w - 1, h - 1);
  g.fillStyle = big ? INK : '#7a6650'; g.textAlign = 'center'; g.textBaseline = 'middle'; g.fillText(text, x, y + h / 2 + 2); }

export function javaMap({ data, chars = {}, current = 1, bare = false }) { // bare: road + dressing only, nodes/labels/enemies drawn by the game
  const [W, H] = data.canvas, r = rng(41), c = canvas(W, H), g = c.getContext('2d');
  const sea = g.createLinearGradient(0, 0, 0, H); sea.addColorStop(0, '#8ec3cf'); sea.addColorStop(1, '#6aa7b8'); g.fillStyle = sea; g.fillRect(0, 0, W, H);
  g.strokeStyle = 'rgba(240,250,245,0.45)'; g.lineWidth = 4; g.lineCap = 'round';
  for (let i = 0; i < 200; i++) { const x = r() * W, y = r() * H; g.beginPath(); g.arc(x, y, 14, Math.PI * 1.15, Math.PI * 1.85); g.stroke(); }
  // island card: sand rim (thick stroke) + grass, paper texture, soft drop shadow
  const isl = canvas(W, H), q = isl.getContext('2d'); q.lineJoin = 'round';
  for (const ring of data.coast) { ringPath(q, ring); q.fillStyle = q.strokeStyle = '#f1e2b8'; q.lineWidth = 34; q.stroke(); q.fill(); }
  for (const ring of data.coast) { ringPath(q, ring); q.fillStyle = '#b9c785'; q.fill(); }
  q.save(); q.globalCompositeOperation = 'source-atop';
  for (let i = 0; i < 140; i++) { const x = r() * W, y = 300 + r() * 1300, rr = 90 + r() * 160, gr = q.createRadialGradient(x, y, 0, x, y, rr);
    const col = r() < 0.5 ? '#a8bd74' : '#c9cf92'; gr.addColorStop(0, rgba(col, 0.6)); gr.addColorStop(1, rgba(col, 0)); q.fillStyle = gr; q.fillRect(x - rr, y - rr, rr * 2, rr * 2); }
  q.globalCompositeOperation = 'multiply'; q.fillStyle = q.createPattern(sheet(), 'repeat'); q.fillRect(0, 0, W, H); q.restore();
  // mask on its own canvas: under destination-in every single draw call clips, so stroke+fill must be one image
  const m = canvas(W, H), mg = m.getContext('2d'); mg.lineJoin = 'round'; mg.fillStyle = mg.strokeStyle = '#000'; mg.lineWidth = 34;
  for (const ring of data.coast) { ringPath(mg, ring); mg.stroke(); mg.fill(); }
  q.save(); q.globalCompositeOperation = 'destination-in'; q.drawImage(m, 0, 0); q.restore();
  g.save(); g.filter = 'blur(10px)'; g.globalAlpha = 0.45; g.drawImage(isl, 10, 16); g.restore(); g.drawImage(isl, 0, 0);
  const N = data.nodes, P = (id) => N.find((n) => n.id === id).px;
  // road through every node, west to east
  const road = () => { g.beginPath(); g.moveTo(...N[0].px); for (let i = 1; i < N.length; i++) { const [x0, y0] = N[i - 1].px, [x1, y1] = N[i].px; g.quadraticCurveTo((x0 + x1) / 2, (y0 + y1) / 2 + (i % 2 ? 40 : -40), x1, y1); } };
  g.save(); g.strokeStyle = '#e8d19a'; g.lineWidth = 26; g.lineJoin = g.lineCap = 'round'; g.shadowColor = 'rgba(90,58,30,0.35)'; g.shadowOffsetY = 6; g.shadowBlur = 8; road(); g.stroke(); g.restore();
  g.save(); g.strokeStyle = '#b48a52'; g.setLineDash([4, 22]); g.lineWidth = 7; g.lineCap = 'round'; road(); g.stroke(); g.restore();
  // dressing tied to real places (offsets keep nodes readable)
  const at = (id, dx, dy) => { const [x, y] = P(id); return [x + dx, y + dy]; };
  const dress = [
    [props.volcano(4), ...at('bromo', 150, -10), 0.5], [props.smoke(9), ...at('bromo', 160, -190), 0.35],
    [props.volcano(14), ...at('tangkuban_perahu', 40, -60), 0.38], [props.volcano(24), ...at('lawu', 10, -70), 0.42], [props.volcano(34), ...at('prambanan', -40, -150), 0.36], // Merapi
    [props.candi(5), ...at('borobudur', -130, 30), 0.6], [props.candi(15), ...at('prambanan', 110, 40), 0.42],
    [props.banyan(8), ...at('borobudur', 260, -30), 0.45], [props.terraces(12, 6), ...at('pelabuhan_ratu', 230, 20), 0.55], [props.terraces(13, 5), ...at('dieng', 40, 120), 0.45],
    [props.joglo(6), ...at('sunda_kelapa', 120, 40), 0.5], [props.joglo(61), ...at('surabaya', -110, 40), 0.45], [props.joglo(62), ...at('cirebon', 90, 50), 0.4],
    [props.palm(62, 0.5), ...at('ujung_kulon', 90, 20), 0.45], [props.palm(63, -0.4), ...at('ujung_kulon', -30, 90), 0.4], [props.palm(64, 0.3), ...at('surabaya', 120, -10), 0.4],
    [props.bush(65, '#7f9a52', 3), ...at('cirebon', -150, 60), 0.5], [props.bush(66, '#8fa35e', 2.6), ...at('lawu', 140, 90), 0.5], [props.bush(68, '#6f8a4a', 3.2), ...at('dieng', -170, 30), 0.5],
  ].sort((a, b) => a[2] - b[2]);
  for (const [cd, x, y, k] of dress) put(g, cd, x, y, k);
  if (!bare) {
  // enemies by their pilot stage
  stand(g, chars.tuyul, ...at('sunda_kelapa', -10, -70), 0.15); stand(g, chars.genderuwo, ...at('borobudur', 175, 40), 0.14); stand(g, chars.buto, ...at('bromo', -175, 40), 0.18);
  // nodes: pilot stages coloured, the rest locked for now
  for (const n of N) { const [x, y] = n.px, s = n.pilot_stage, boss = s === 3, R = s ? (boss ? 58 : 46) : 30;
    const done = s && s < current, here = s === current;
    g.save(); g.fillStyle = 'rgba(90,58,30,0.4)'; g.filter = 'blur(5px)'; ell(g, x + 5, y + 9, R, R * 0.92); g.restore();
    g.fillStyle = '#7a4e2a'; ell(g, x, y + 6, R, R * 0.92);
    g.fillStyle = !s ? '#cfc3aa' : boss ? '#c4473a' : done ? '#e2ae45' : here ? '#f7efe0' : '#d9cdb5'; ell(g, x, y, R, R * 0.92);
    g.fillStyle = 'rgba(255,248,232,0.6)'; ell(g, x - R * 0.25, y - R * 0.3, R * 0.45, R * 0.22, -0.4);
    if (!s) lock(g, x, y + 2, 0.9);
    else { g.fillStyle = boss ? '#fff3dc' : INK; g.font = `800 ${boss ? 38 : 36}px "Baloo 2", system-ui, sans-serif`; g.textAlign = 'center'; g.textBaseline = 'middle'; g.fillText(boss ? 'BOS' : String(s), x, y + 3); }
    if (here) { g.strokeStyle = '#f7d77a'; g.lineWidth = 6; g.beginPath(); g.ellipse(x, y, R + 12, (R + 12) * 0.92, 0, 0, Math.PI * 2); g.stroke(); }
    if (done) { g.fillStyle = '#f7d77a'; for (let k = -1; k <= 1; k++) star(g, x + k * 26, y - R - 12 + Math.abs(k) * 6, 11); }
    tag(g, n.name, x, y + R + 14, !!s);
  }
  }
  g.globalCompositeOperation = 'multiply'; g.fillStyle = g.createPattern(sheet(), 'repeat'); g.globalAlpha = 0.6; g.fillRect(0, 0, W, H); g.globalAlpha = 1; g.globalCompositeOperation = 'source-over';
  return c;
}

// phone view (1080x1920): a slice of the wide map + paper banner + a tiny whole-island minimap
export function phoneView(map, data, { x0 = 0, title = 'BAB 1 · JAWA' } = {}) {
  const Wp = 1080, Hp = 1920, c = canvas(Wp, Hp), g = c.getContext('2d');
  g.drawImage(map, x0, 0, Wp, Hp, 0, 0, Wp, Hp);
  const bw = 640, bx = (Wp - bw) / 2, by = 70, poly = (pts) => { g.beginPath(); pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.closePath(); g.fill(); };
  g.save(); g.fillStyle = 'rgba(90,58,30,0.4)'; g.filter = 'blur(6px)'; g.fillRect(bx + 6, by + 10, bw, 110); g.restore();
  g.fillStyle = '#b5533a'; poly([[bx - 40, by + 26], [bx, by + 26], [bx, by + 120], [bx - 40, by + 120], [bx - 15, by + 73]]); poly([[bx + bw + 40, by + 26], [bx + bw, by + 26], [bx + bw, by + 120], [bx + bw + 40, by + 120], [bx + bw + 15, by + 73]]);
  g.fillStyle = '#f4e6c6'; g.fillRect(bx, by, bw, 110); g.fillStyle = '#e8d4a8'; g.fillRect(bx, by + 92, bw, 18);
  g.fillStyle = INK; g.font = '800 60px "Baloo 2", system-ui, sans-serif'; g.textAlign = 'center'; g.textBaseline = 'middle'; g.fillText(title, Wp / 2, by + 52);
  // minimap card bottom: whole island, viewport box
  const mw = 900, mh = mw * data.canvas[1] / data.canvas[0], mx = 90, my = Hp - mh - 70;
  g.save(); g.fillStyle = 'rgba(90,58,30,0.4)'; g.filter = 'blur(6px)'; g.fillRect(mx + 6, my + 10, mw, mh); g.restore();
  g.drawImage(map, 0, 0, data.canvas[0], data.canvas[1], mx, my, mw, mh);
  g.strokeStyle = '#f4ecdc'; g.lineWidth = 8; g.strokeRect(mx, my, mw, mh); g.strokeStyle = '#8a5a30'; g.lineWidth = 2; g.strokeRect(mx - 4, my - 4, mw + 8, mh + 8);
  const k = mw / data.canvas[0]; g.strokeStyle = '#c4473a'; g.lineWidth = 5; g.strokeRect(mx + x0 * k, my, Wp * k, mh);
  return c;
}
