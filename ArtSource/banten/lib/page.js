// Shared page helpers for the Banten export pages. Every page: `run(async () => { ...; await save('x.png', canvas); })`.
export const exporting = new URLSearchParams(location.search).get('export') === '1';

export function canvas(w, h) { const c = document.createElement('canvas'); c.width = w; c.height = h; return c; }

// Save a canvas as PNG, or any other value as pretty JSON, to ArtSource/banten/<rel> (only in export mode).
export async function save(rel, value) {
  if (!exporting) return;
  const bodyText = value instanceof HTMLCanvasElement ? value.toDataURL('image/png') : JSON.stringify(value, null, 1);
  const r = await fetch('/save/' + rel, { method: 'POST', body: bodyText });
  if (!r.ok) throw new Error('save failed: ' + rel + ' ' + r.status);
}

export function show(c, label = '') { // on-screen preview when opened without ?export=1
  const d = document.createElement('figure'); d.style.cssText = 'display:inline-block;margin:8px;text-align:center;font:12px sans-serif';
  c.style.cssText = 'max-width:320px;height:auto;background:repeating-conic-gradient(#ddd 0 25%,#fff 0 50%) 0 0/16px 16px';
  d.append(c, Object.assign(document.createElement('figcaption'), { textContent: label })); document.body.append(d);
}

export function loadImage(src) { // e.g. loadImage('/artsource/hero_papercraft/cutouts/hero_01_standby.png') -> canvas
  return new Promise((ok, no) => { const i = new Image(); i.onload = () => { const c = canvas(i.width, i.height); c.getContext('2d').drawImage(i, 0, 0); ok(c); }; i.onerror = () => no(new Error('load ' + src)); i.src = src; });
}

export function run(fn) {
  fn().then(async () => { if (exporting) await fetch('/done', { method: 'POST' }); document.title = 'EXPORT_COMPLETE'; })
    .catch(async (e) => { console.error(e); document.title = 'ERROR'; if (exporting) await fetch('/error', { method: 'POST', body: String(e.stack || e) }); });
}
