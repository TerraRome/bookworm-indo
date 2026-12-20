// Builds peta/peta_banten_data.json from Natural Earth 10m admin-1 (public domain).
// Usage: node tools/extract_banten.mjs <ne_10m_admin_1_states_provinces.geojson>
// Source: https://github.com/nvkelso/natural-earth-vector/blob/master/geojson/ne_10m_admin_1_states_provinces.geojson
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const src = process.argv[2];
if (!src) { console.error('usage: node tools/extract_banten.mjs <geojson>'); process.exit(2); }
const fc = JSON.parse(fs.readFileSync(src, 'utf8'));

const W = 1080, H = 1920, LON0 = 105.0, LON1 = 106.86;  // whole Banten fits the width with a small margin
const pxPerDeg = W / (LON1 - LON0), LAT_TOP = -4.90;    // top edge shows the Lampung (Sumatra) tip across Selat Sunda; Banten sits mid-sheet
const coslat = Math.cos(6.4 * Math.PI / 180);
const proj = ([lon, lat]) => [+((lon - LON0) * pxPerDeg).toFixed(1), +((LAT_TOP - lat) * pxPerDeg / coslat).toFixed(1)];

function dp(pts, eps) { // Douglas-Peucker on pixel coords
  if (pts.length < 3) return pts;
  const [a, b] = [pts[0], pts[pts.length - 1]]; let md = -1, mi = 0;
  for (let i = 1; i < pts.length - 1; i++) {
    const [x, y] = pts[i], dx = b[0] - a[0], dy = b[1] - a[1], L = Math.hypot(dx, dy) || 1;
    const d = Math.abs(dy * x - dx * y + b[0] * a[1] - b[1] * a[0]) / L; if (d > md) { md = d; mi = i; }
  }
  return md > eps ? [...dp(pts.slice(0, mi + 1), eps).slice(0, -1), ...dp(pts.slice(mi), eps)] : [a, b];
}
// closed ring: first==last makes a zero-length base line, so simplify the two halves separately
const dpRing = (r, eps) => { const m = r.length >> 1; return [...dp(r.slice(0, m + 1), eps).slice(0, -1), ...dp(r.slice(m), eps)]; };
const inView = (ring) => ring.some(([x, y]) => x > -200 && x < W + 200 && y > -200 && y < H + 200);
function rings(iso) {
  const f = fc.features.find((f) => f.properties.iso_3166_2 === iso);
  if (!f) throw new Error('missing ' + iso);
  const polys = f.geometry.type === 'Polygon' ? [f.geometry.coordinates] : f.geometry.coordinates;
  return polys.map((p) => dpRing(p[0].map(proj), 1.2)).filter((r) => r.length >= 4 && inView(r));
}

// lon/lat of real places; px nudged a little where two nodes would overlap (see "nudge")
const places = [
  { id: 'ujung_kulon', name: 'Ujung Kulon', stage: 1, geo: [105.40, -6.76] },
  { id: 'pulau_peucang', name: 'Pulau Peucang', stage: 2, geo: [105.26, -6.74] },
  { id: 'tanjung_lesung', name: 'Tanjung Lesung', stage: 3, geo: [105.66, -6.48] },
  { id: 'pandeglang', name: 'Pandeglang', stage: 4, geo: [105.95, -6.40], nudge: 'regency area south-west of the town, keeps it apart from Gunung Karang' },
  { id: 'gunung_karang', name: 'Gunung Karang', stage: 5, geo: [106.04, -6.27], elite: true },
  { id: 'banten_lama', name: 'Banten Lama', stage: 6, geo: [106.15, -6.04], penjaga: true },
];
const out = {
  source: 'Natural Earth 10m admin-1 states/provinces v5 (public domain, naturalearthdata.com), Douglas-Peucker 1.2 px',
  canvas: [W, H],
  projection: { type: 'equirectangular', lon0: LON0, lat_top: LAT_TOP, px_per_deg: +pxPerDeg.toFixed(3), coslat: +coslat.toFixed(5) },
  banten: rings('ID-BT'),
  neighbours: { lampung: rings('ID-LA'), jawa_barat: rings('ID-JB'), jakarta: rings('ID-JK') },
  nodes: places.map((p) => ({ ...p, px: proj(p.geo) })),
  markers: [{ id: 'rumah_sulah_nyanda', name: 'Rumah Sulah Nyanda (Lebak)', geo: [106.25, -6.58], px: proj([106.25, -6.58]) }],
};
fs.mkdirSync(path.join(ROOT, 'peta'), { recursive: true });
fs.writeFileSync(path.join(ROOT, 'peta', 'peta_banten_data.json'), JSON.stringify(out, null, 1));
const all = out.banten.flat(), ys = all.map((p) => p[1]), xs = all.map((p) => p[0]);
console.log('banten rings', out.banten.length, 'pts', all.length, 'x', Math.min(...xs), Math.max(...xs), 'y', Math.min(...ys), Math.max(...ys));
console.log(out.nodes.map((n) => `${n.stage} ${n.name} ${n.px}`).join('\n'));
