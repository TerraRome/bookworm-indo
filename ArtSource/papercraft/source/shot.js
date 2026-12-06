const { chromium } = require('playwright'); const fs = require('fs');
(async () => {
  const b = await chromium.launch(); const p = await b.newPage();
  p.on('console', m => console.log('console:', m.text())); p.on('pageerror', e => console.log('ERR', e.message));
  await p.goto('http://localhost:8765/' + (process.argv[2] || 'index.html'));
  await p.waitForFunction(() => window.done !== undefined, null, { timeout: 100000 });
  const out = await p.evaluate(() => window.out); console.log('ms', await p.evaluate(() => window.done));
  const dir = process.argv[3] || '/tmp/claude-0/pc/out'; fs.mkdirSync(dir, { recursive: true });
  for (const [k, v] of Object.entries(out)) {
    if (typeof v === 'string' && v.startsWith('data:image')) fs.writeFileSync(`${dir}/${k}.png`, Buffer.from(v.split(',')[1], 'base64'));
    else fs.writeFileSync(`${dir}/${k}.json`, JSON.stringify(v, null, 1));
  }
  await b.close();
})();
