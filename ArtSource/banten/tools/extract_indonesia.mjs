// Builds peta/peta_indonesia_data.json (7 regions) from Natural Earth 10m admin-1 (public domain).
// Usage: node tools/extract_indonesia.mjs <ne_10m_admin_1_states_provinces.geojson>
// Used by TASK-009 (peta Indonesia "Segera hadir"): real coastlines, grouped per region.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const src = process.argv[2];
if (!src) { console.error('usage: node tools/extract_indonesia.mjs <geojson>'); process.exit(2); }
const fc = JSON.parse(fs.readFileSync(src, 'utf8'));

const W = 1080, H = 460, LON0 = 94.6, LON1 = 141.4, LAT_TOP = 6.6;
const pxPerDeg = W / (LON1 - LON0);
const proj = ([lon, lat]) => [+((lon - LON0) * pxPerDeg).toFixed(1), +((LAT_TOP - lat) * pxPerDeg).toFixed(1)];

function dp(pts, eps) {
  if (pts.length < 3) return pts;
  const [a, b] = [pts[0], pts[pts.length - 1]]; let md = -1, mi = 0;
  for (let i = 1; i < pts.length - 1; i++) {
    const [x, y] = pts[i], dx = b[0] - a[0], dy = b[1] - a[1], L = Math.hypot(dx, dy) || 1;
    const d = Math.abs(dy * x - dx * y + b[0] * a[1] - b[1] * a[0]) / L; if (d > md) { md = d; mi = i; }
  }
  return md > eps ? [...dp(pts.slice(0, mi + 1), eps).slice(0, -1), ...dp(pts.slice(mi), eps)] : [a, b];
}
const dpRing = (r, eps) => { const m = r.length >> 1; return [...dp(r.slice(0, m + 1), eps).slice(0, -1), ...dp(r.slice(m), eps)]; };
const area = (r) => Math.abs(r.reduce((s, [x, y], i) => { const [x2, y2] = r[(i + 1) % r.length]; return s + x * y2 - x2 * y; }, 0) / 2);

// order = album pages; provinsi = jumlah provinsi resmi (38) walau Natural Earth masih memakai batas lama
const REGIONS = [
  { id: 'jawa', nama: 'Jawa', provinsi: 6, iso: ['BT', 'JK', 'JB', 'JT', 'YO', 'JI'] },
  { id: 'sumatra', nama: 'Sumatra', provinsi: 10, iso: ['AC', 'SU', 'SB', 'RI', 'KR', 'JA', 'BE', 'SS', 'BB', 'LA'] },
  { id: 'kalimantan', nama: 'Kalimantan', provinsi: 5, iso: ['KB', 'KT', 'KS', 'KI', 'KU'] },
  { id: 'sulawesi', nama: 'Sulawesi', provinsi: 6, iso: ['SA', 'GO', 'ST', 'SR', 'SN', 'SG'] },
  { id: 'bali_nusa', nama: 'Bali & Nusa Tenggara', provinsi: 3, iso: ['BA', 'NB', 'NT'] },
  { id: 'maluku', nama: 'Maluku', provinsi: 2, iso: ['MA', 'MU'] },
  { id: 'papua', nama: 'Papua', provinsi: 6, iso: ['PA', 'PB', 'PS', 'PT', 'PE', 'PD'] },
];

const NUDGE = { kalimantan: [-25, 0], sulawesi: [0, -10], maluku: [20, -30], papua: [15, 60] };

const regions = REGIONS.map((reg) => {
  const rings = [];
  let sx = 0, sy = 0, sa = 0;
  for (const f of fc.features) {
    const iso = f.properties.iso_3166_2 || '';
    if (f.properties.adm0_a3 !== 'IDN' || !reg.iso.includes(iso.replace('ID-', ''))) continue;
    const polys = f.geometry.type === 'Polygon' ? [f.geometry.coordinates] : f.geometry.coordinates;
    for (const p of polys) {
      const ring = dpRing(p[0].map(proj), 0.6);
      const a = area(ring);
      if (ring.length < 4 || a < 6) continue; // drop specks
      rings.push(ring);
      for (const [x, y] of ring) { sx += x * a / ring.length; sy += y * a / ring.length; }
      sa += a;
    }
  }
  const [nx, ny] = NUDGE[reg.id] || [0, 0]; // keep label pills apart where centroids sit close
  return { id: reg.id, nama: reg.nama, provinsi: reg.provinsi, label: [+(sx / sa + nx).toFixed(1), +(sy / sa + ny).toFixed(1)], rings };
});

const out = {
  source: 'Natural Earth 10m admin-1 states/provinces v5 (public domain, naturalearthdata.com), Douglas-Peucker 0.6 px',
  canvas: [W, H],
  projection: { type: 'equirectangular', lon0: LON0, lat_top: LAT_TOP, px_per_deg: +pxPerDeg.toFixed(3) },
  regions,
};
fs.writeFileSync(path.join(ROOT, 'peta', 'peta_indonesia_data.json'), JSON.stringify(out));
console.log(regions.map((r) => `${r.id}: ${r.rings.length} rings, label ${r.label}`).join('\n'));
