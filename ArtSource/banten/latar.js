// Papercraft battle backdrops for Banten pilot (TASK-007 part 2):
// 1. bg_ujungkulon_*  — coastal forest of Ujung Kulon (stage 1-5), bright daytime
// 2. bg_banten_lama_* — ruins of Old Banten (stage 6, guardian), warm dusk
// Each backdrop has 5 layers (1080x720): 1_langit (opaque), 2_gunung..5_depan (transparent).
// Hero stands left (x~260), enemy right (x~820), feet y~610, ground top edge y~515.
// Layer 5 stays clear of x 180..900 above y 640.
import {
  printCard, fromDrawing, paperSheet, fillLeaf, fillLimb,
  shape, shade, mix, rgba, rng, roughen,
} from '/papercraft-lib/paperkit-2d.js';

const ell = (g, x, y, rx, ry, rot = 0) => {
  g.beginPath(); g.ellipse(x, y, rx, ry, rot, 0, Math.PI * 2); g.fill();
};
const poly = (g, pts) => {
  g.beginPath();
  pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y)));
  g.closePath();
  g.fill();
};
const makeCanvas = (w, h) => {
  const c = document.createElement('canvas');
  c.width = w; c.height = h;
  return c;
};
const SH = '#5a3a1e';

let SHEET;
const sheet = () => (SHEET ||= paperSheet({
  size: 512, color: '#f4ecdc', seed: 21, mottle: 0.04, grain: 0.028, tooth: 0.04,
}));
const card = (pts, paint, ppu = 56, seed = 1) =>
  printCard(pts, { pxPerUnit: ppu, sheet: sheet(), seed, paint, tooth: 0.22 });
const drawn = (fn, w, h, name, res = 60) =>
  fromDrawing(fn, { w, h, res, simplify: 0.7, name });

// Place a printed card with its base centre at (x, y) px, scale k; soft stacked-paper shadow first.
function put(g, c, x, y, { k = 1, shadow = 0.38, dx = 7, dy = 9, blur = 6, flip = false } = {}) {
  const w = c.canvas.width * k, h = c.canvas.height * k;
  const left = flip ? x - c.box.x1 * c.pxPerUnit * k : x + c.box.x0 * c.pxPerUnit * k;
  const top = y - c.box.y1 * c.pxPerUnit * k;
  const s = makeCanvas(c.canvas.width, c.canvas.height), sg = s.getContext('2d');
  sg.drawImage(c.canvas, 0, 0);
  sg.globalCompositeOperation = 'source-in';
  sg.fillStyle = SH;
  sg.fillRect(0, 0, s.width, s.height);
  g.save();
  if (flip) { g.translate(left + w, 0); g.scale(-1, 1); g.translate(-left, 0); }
  if (shadow) {
    g.save();
    g.globalAlpha = shadow;
    g.filter = `blur(${blur}px)`;
    g.drawImage(s, left + (flip ? -dx : dx), top + dy, w, h);
    g.restore();
  }
  g.drawImage(c.canvas, left, top, w, h);
  g.restore();
}

// =================================================================================================
// Shared & Scene-Specific Papercraft Props
// =================================================================================================
export const props = {
  // --- Sky props ---
  cloud(seed, w = 5, h = 1.9, c0 = '#fffaf0', c1 = '#e9dcc6') {
    return card(shape.cloud(rng(seed), { w, h, puffs: 5 }), (P) => {
      P.gradient(c0, c1);
      P.innerShade('#8a6a4a', { alpha: 0.2, blurPx: 10 });
      P.rim({ dark: '#4a2812' });
    }, 60, seed);
  },

  sun(seed = 3) {
    const pts = shape.radial(rng(seed), { rx: 1.4, ry: 1.4, lobes: 12, depth: 0.12, spiky: true })
      .map(([x, y]) => [x, y + 1.5]);
    return card(pts, (P) => {
      P.gradient('#ffe7a0', '#f2b24a');
      P.parts((g, ink) => {
        g.fillStyle = ink('#f7cf6a'); ell(g, 0, 1.5, 0.95, 0.95);
        g.fillStyle = ink('#fff0c4'); ell(g, -0.25, 1.75, 0.35, 0.25, 0.5);
      });
      P.rim({ dark: '#5a3418' });
    }, 60, seed);
  },

  crescentMoon(seed = 71) {
    const draw = (g) => {
      g.beginPath();
      g.arc(0, 1.4, 1.15, 0, Math.PI * 2);
      g.fill();
      g.globalCompositeOperation = 'destination-out';
      g.beginPath();
      g.arc(0.52, 1.62, 0.96, 0, Math.PI * 2);
      g.fill();
      g.globalCompositeOperation = 'source-over';
    };
    const pts = drawn(draw, 3.0, 3.0, 'crescentMoon', 80);
    return card(pts, (P) => {
      P.gradient('#fff6d4', '#f2cf7c');
      P.parts((g, ink) => {
        g.fillStyle = ink('#fffbe8', 'print'); ell(g, -0.55, 1.55, 0.18, 0.36, 0.35);
      });
      P.innerShade('#6e4c28', { alpha: 0.22, blurPx: 8 });
      P.rim({ dark: '#5a3a22' });
    }, 64, seed);
  },

  paperStar(seed = 72, rOuter = 0.38) {
    const pts = [];
    for (let i = 0; i < 8; i++) {
      const a = (i * Math.PI) / 4 - Math.PI / 2;
      const rad = i % 2 === 0 ? rOuter : rOuter * 0.44;
      pts.push([Math.cos(a) * rad, Math.sin(a) * rad + rOuter]);
    }
    return card(pts, (P) => {
      P.gradient('#fff7d6', '#f2cf7a');
      P.rim({ dark: '#5a3a22', width: 0.04 * rOuter });
    }, 70, seed);
  },

  // --- Ujung Kulon props ---
  seaStrip(seed, c0, c1, w = 23, h = 0.95, crests = 16) {
    // Calm horizon sea with gentle low paper wave scallops (flat base y=0)
    const rr = rng(seed);
    const top = [];
    const n = 180;
    for (let i = 0; i <= n; i++) {
      const u = i / n;
      const ph = (u * crests) % 1;
      const y = h * (0.72 + 0.28 * Math.pow(Math.sin(ph * Math.PI), 0.75));
      top.push([-w / 2 + u * w, y]);
    }
    const pts = [[-w / 2, 0], ...top, [w / 2, 0]];
    return card(pts, (P) => {
      P.gradient(c0, c1);
      P.parts((g, ink) => {
        g.fillStyle = ink(mix(c0, '#fff7e8', 0.55), 'print');
        for (let i = 0; i < 16; i++) {
          const x = -w * 0.46 + (i / 15) * w * 0.92 + (rr() - 0.5) * 0.35;
          const y = h * (0.28 + (i % 3) * 0.18);
          ell(g, x, y, 0.5 + rr() * 0.35, 0.055);
        }
      }, { depth: 0.35 });
      P.innerShade('#2c4a56', { alpha: 0.16, blurPx: 10 });
      P.rim({ color: '#edf6f1', dark: '#3e5c64', width: 0.03 * h });
    }, 54, seed);
  },

  // Gunung Payung: broad rounded forested dome ridge (not a volcano, no smoke)
  gunungPayung(seed = 14) {
    const draw = (g) => {
      g.beginPath();
      g.moveTo(-7.2, 0);
      g.bezierCurveTo(-5.8, 1.5, -3.6, 2.85, -1.0, 2.95);
      g.bezierCurveTo(1.2, 3.02, 2.6, 2.7, 4.4, 1.95);
      g.bezierCurveTo(5.8, 1.35, 6.7, 0.65, 7.2, 0);
      g.closePath();
      g.fill();
    };
    const pts = roughen(drawn(draw, 15.2, 3.6, 'gunungPayung', 64), rng(seed), { amp: 0.03, step: 0.2, keepBase: true });
    return card(pts, (P) => {
      P.gradient('#9db0cc', '#7888ab');
      P.parts((g, ink) => {
        // soft forested ridge folds
        g.fillStyle = ink('#8b9dbb');
        poly(g, [[-4.8, 0], [-2.5, 2.1], [-0.4, 2.55], [1.9, 1.8], [3.5, 0]]);
        g.fillStyle = ink('#7e8fae');
        poly(g, [[-1.6, 0], [0.6, 1.95], [3.1, 2.15], [5.8, 0]]);
        // subtle misty treetop puffs along the broad crest
        g.fillStyle = ink('#aebed6', 'print');
        for (const [cx, cy, rx] of [[-2.4, 2.35, 1.1], [-0.6, 2.65, 1.3], [1.4, 2.42, 1.15], [3.2, 1.85, 0.9]]) {
          ell(g, cx, cy, rx, 0.22);
        }
      }, { depth: 0.5 });
      P.innerShade('#3b4668', { alpha: 0.24, blurPx: 16 });
      P.rim({ dark: '#4a4e68' });
    }, 56, seed);
  },

  // Gentle coastal mound tapering smoothly to y=0 at both ends (no vertical cliff edge mid-frame)
  coastalHill(seed, col, w = 12, h = 2.0) {
    const pts = shape.mound(rng(seed), { w, h, lobes: 3, depth: 0.12 });
    return card(pts, (P) => {
      P.gradient(mix(col, '#fff2d0', 0.16), shade(col, -0.18));
      P.parts((g, ink) => {
        g.fillStyle = ink(shade(col, -0.09));
        for (let i = 0; i < 3; i++) {
          fillLimb(g, -w * 0.46, h * (0.18 + i * 0.17), 0, h * (0.34 + i * 0.16), w * 0.46, h * (0.18 + i * 0.15), 0.09, 0.09);
        }
      }, { depth: 0.5 });
      P.innerShade('#2e1608', { alpha: 0.2, blurPx: 12 });
      P.rim();
    }, 54, seed);
  },

  hills(seed, col, w = 20, h = 2.8, bumps = 2) {
    return card(shape.hill(rng(seed), { w, h, bumps }), (P) => {
      P.gradient(mix(col, '#fff2d0', 0.16), shade(col, -0.18));
      P.parts((g, ink) => {
        g.fillStyle = ink(shade(col, -0.09));
        for (let i = 0; i < 3; i++) {
          fillLimb(g, -w / 2, h * (0.2 + i * 0.16), 0, h * (0.35 + i * 0.14), w / 2, h * (0.18 + i * 0.14), 0.1, 0.1);
        }
      }, { depth: 0.55 });
      P.innerShade('#2e1608', { alpha: 0.2, blurPx: 14 });
      P.rim();
    }, 54, seed);
  },

  // Pohon langkap: slender ringed coastal palm with large dense fan-pinnate fronds
  langkap(seed, lean = 0.45, trunkH = 4.6) {
    const top = [lean, trunkH];
    const fronds = [
      [-0.3, 2.35], [0.15, 2.75], [0.58, 2.85], [1.02, 2.55], [1.5, 2.25],
      [2.02, 2.45], [2.48, 2.8], [2.94, 2.7], [3.4, 2.25],
    ];
    const draw = (g) => {
      fillLimb(g, 0, 0, lean * 0.25, trunkH * 0.52, top[0], top[1], 0.36, 0.22);
      for (const [a, L] of fronds) {
        fillLeaf(g, top[0], top[1], L, a, 0.24);
      }
      ell(g, top[0], top[1] + 0.1, 0.55, 0.48);
    };
    return card(drawn(draw, 7.6, trunkH + 3.4, 'langkap', 60), (P) => {
      P.gradient('#8eb25c', '#4e7535');
      P.parts((g, ink) => {
        // slender ringed trunk
        g.fillStyle = ink('#967c58');
        fillLimb(g, 0, 0, lean * 0.25, trunkH * 0.52, top[0], top[1], 0.34, 0.2);
        g.fillStyle = ink('#72583a', 'print');
        for (let i = 1; i < 10; i++) {
          const t = i / 10;
          const x = 2 * (1 - t) * t * lean * 0.25 + t * t * top[0];
          const y = 2 * (1 - t) * t * trunkH * 0.52 + t * t * top[1];
          g.fillRect(x - 0.16, y, 0.32, 0.055);
        }
        // back fronds darker
        g.fillStyle = ink('#5d843e');
        for (const [a, L] of [[-0.3, 2.3], [1.02, 2.5], [2.02, 2.4], [3.4, 2.2]]) {
          fillLeaf(g, top[0], top[1], L * 0.95, a, 0.2);
        }
        // front lit fronds
        g.fillStyle = ink('#9ec068');
        for (const [a, L] of [[0.15, 2.65], [0.58, 2.75], [1.5, 2.15], [2.48, 2.7], [2.94, 2.6]]) {
          fillLeaf(g, top[0], top[1], L * 0.92, a, 0.17);
        }
        // frond midribs
        g.strokeStyle = ink('#d5df92', 'print');
        g.lineWidth = 0.05;
        for (const [a, L] of fronds) {
          g.beginPath(); g.moveTo(top[0], top[1]);
          g.lineTo(top[0] + Math.cos(a) * L * 0.82, top[1] + Math.sin(a) * L * 0.82);
          g.stroke();
        }
      });
      P.innerShade('#253816', { alpha: 0.24, blurPx: 10 });
      P.rim({ dark: '#3e2915' });
    }, 54, seed);
  },

  // Rumpun nipah: stemless palm cluster — long arching fronds growing straight from y=0 (NO trunk)
  nipah(seed = 51, flipDir = 1) {
    const specs = [
      [1.38, 4.3, 0.2], [1.14, 4.65, 0.21], [0.88, 4.2, 0.2],
      [1.64, 3.85, 0.2], [0.62, 3.45, 0.19], [1.88, 3.25, 0.19],
    ];
    const draw = (g) => {
      // basal tuft kept >= y=0 so nothing clips below box
      ell(g, 0, 0.5, 1.05, 0.48);
      for (const [ang, L, wf] of specs) {
        const a = flipDir > 0 ? ang : Math.PI - ang;
        fillLeaf(g, 0, 0.2, L, a, wf);
      }
    };
    return card(drawn(draw, 10.6, 6.2, 'nipah', 60), (P) => {
      P.gradient('#86aa54', '#466a30');
      P.parts((g, ink) => {
        // back darker fronds
        g.fillStyle = ink('#517838');
        for (const [ang, L, wf] of [specs[3], specs[4], specs[5]]) {
          const a = flipDir > 0 ? ang : Math.PI - ang;
          fillLeaf(g, 0, 0.12, L * 0.96, a, wf * 0.92);
        }
        // front sunlit fronds
        g.fillStyle = ink('#97ba62');
        for (const [ang, L, wf] of [specs[0], specs[1], specs[2]]) {
          const a = flipDir > 0 ? ang : Math.PI - ang;
          fillLeaf(g, 0, 0.12, L * 0.94, a, wf * 0.85);
        }
        // bright center ribs
        g.strokeStyle = ink('#d4e095', 'print');
        g.lineWidth = 0.06;
        for (const [ang, L] of specs) {
          const a = flipDir > 0 ? ang : Math.PI - ang;
          g.beginPath(); g.moveTo(0, 0.15);
          g.lineTo(Math.cos(a) * L * 0.86, 0.15 + Math.sin(a) * L * 0.86);
          g.stroke();
        }
        // grounded root clump
        g.fillStyle = ink('#685236');
        ell(g, 0, 0.2, 0.82, 0.32);
      });
      P.innerShade('#1f3012', { alpha: 0.28, blurPx: 10 });
      P.rim({ dark: '#3a2414' });
    }, 56, seed);
  },

  bush(seed, c0 = '#8fa35e', w = 3, berries = true) {
    return card(shape.mound(rng(seed), { w, h: w * 0.48, lobes: 6, depth: 0.2 }), (P) => {
      P.gradient(mix(c0, '#fff2d0', 0.14), shade(c0, -0.22));
      P.parts((g, ink) => {
        g.fillStyle = ink(shade(c0, -0.12));
        for (let i = 0; i < 8; i++) {
          fillLeaf(g, -w * 0.38 + (i % 4) * w * 0.25, 0.15 + Math.floor(i / 4) * w * 0.14, w * 0.16, 1.2 + (i % 3) * 0.32, 0.28);
        }
        if (berries) {
          g.fillStyle = ink('#e9986a');
          for (let i = 0; i < 3; i++) ell(g, -w * 0.28 + i * w * 0.28, w * 0.26 + (i % 2) * w * 0.08, 0.1, 0.1);
        }
      });
      P.innerShade('#2e1608', { alpha: 0.26 });
      P.rim();
    }, 54, seed);
  },

  coralRock(seed, w = 1.6) {
    return card(shape.mound(rng(seed), { w, h: w * 0.48, lobes: 4, depth: 0.14 }), (P) => {
      P.gradient('#d6c6a8', '#9c8b70');
      P.parts((g, ink) => {
        g.fillStyle = ink('#e7d9bf'); ell(g, -w * 0.18, w * 0.28, w * 0.22, w * 0.09, 0.2);
        g.fillStyle = ink('#827058', 'print');
        ell(g, w * 0.14, w * 0.2, 0.08, 0.06);
        ell(g, -w * 0.05, w * 0.14, 0.06, 0.05);
        ell(g, w * 0.24, w * 0.12, 0.05, 0.04);
      });
      P.innerShade('#3a2414', { alpha: 0.3 });
      P.rim();
    }, 56, seed);
  },

  seashell(seed = 58, w = 0.9) {
    const draw = (g) => {
      g.beginPath();
      g.moveTo(-w * 0.22, 0);
      g.lineTo(-w * 0.5, w * 0.36);
      g.arc(0, w * 0.36, w * 0.5, Math.PI, 0, true);
      g.lineTo(w * 0.22, 0);
      g.closePath();
      g.fill();
    };
    return card(drawn(draw, w + 0.4, w + 0.3, 'seashell', 80), (P) => {
      P.gradient('#f7e4d0', '#dfa688');
      P.parts((g, ink) => {
        g.strokeStyle = ink('#b8785c', 'print');
        g.lineWidth = 0.045;
        for (const dx of [-0.26, -0.12, 0.0, 0.12, 0.26]) {
          g.beginPath(); g.moveTo(0, 0.06); g.lineTo(dx * w * 1.4, w * 0.72); g.stroke();
        }
      });
      P.innerShade('#5a301e', { alpha: 0.22, blurPx: 6 });
      P.rim({ dark: '#5a341e' });
    }, 64, seed);
  },

  // --- Banten Lama props ---
  // Inspired distant old-city silhouette: sturdy octagonal tapering 2-tier mosque tower (muted off-white)
  // + stacked 4-tier Nusantara hipped roof (atap tumpang) beside it. Simple dusk silhouette, not a literal copy.
  bantenSkyline(seed = 81) {
    const draw = (g) => {
      // low distant town/wall base
      g.fillRect(-6.8, 0, 13.6, 0.85);
      // center-left: stacked 4-tier hipped roof (atap tumpang bersusun), framed cleanly in the gate opening
      const roofs = [
        [-3.2, 0.7, 3.6, 0.65],
        [-2.85, 1.3, 2.9, 0.58],
        [-2.5, 1.82, 2.2, 0.52],
        [-2.15, 2.28, 1.5, 0.48],
      ];
      for (const [x, y, rw, rh] of roofs) {
        poly(g, [[x, y], [x + rw, y], [x + rw * 0.84, y + rh], [x + rw * 0.16, y + rh]]);
      }
      // small finial on top tier
      poly(g, [[-1.48, 2.72], [-1.32, 2.72], [-1.4, 3.12]]);

      // center-right: inspired sturdy octagonal tapering tower (2 stories + railings + small cupola)
      const tx = 1.15;
      // wide stepped octagonal base
      poly(g, [[tx - 1.22, 0], [tx + 1.22, 0], [tx + 0.96, 1.35], [tx - 0.96, 1.35]]);
      // lower shaft
      poly(g, [[tx - 0.88, 1.3], [tx + 0.88, 1.3], [tx + 0.74, 2.95], [tx - 0.74, 2.95]]);
      // 1st balcony / railing
      g.fillRect(tx - 1.0, 2.88, 2.0, 0.24);
      // upper shaft
      poly(g, [[tx - 0.7, 3.08], [tx + 0.7, 3.08], [tx + 0.6, 4.15], [tx - 0.6, 4.15]]);
      // 2nd balcony / railing
      g.fillRect(tx - 0.82, 4.08, 1.64, 0.22);
      // lantern drum + small dome
      g.fillRect(tx - 0.42, 4.26, 0.84, 0.52);
      ell(g, tx, 4.82, 0.46, 0.44);
      poly(g, [[tx - 0.06, 5.18], [tx + 0.06, 5.18], [tx, 5.58]]);

      // right low pavilion silhouette
      poly(g, [[3.6, 0.75], [6.2, 0.75], [5.65, 1.35], [4.15, 1.35]]);
    };
    const pts = drawn(draw, 14.4, 6.1, 'bantenSkyline', 64);
    return card(pts, (P) => {
      P.gradient('#857ca3', '#5c557a');
      P.parts((g, ink) => {
        // stacked 4-tier roof in dusk indigo-violet with warm lit eaves
        const roofs = [
          [-3.2, 0.7, 3.6, 0.65],
          [-2.85, 1.3, 2.9, 0.58],
          [-2.5, 1.82, 2.2, 0.52],
          [-2.15, 2.28, 1.5, 0.48],
        ];
        for (const [x, y, rw, rh] of roofs) {
          g.fillStyle = ink('#686086');
          poly(g, [[x, y], [x + rw, y], [x + rw * 0.84, y + rh], [x + rw * 0.16, y + rh]]);
          g.fillStyle = ink('#a496b5', 'print');
          g.fillRect(x + rw * 0.14, y + rh - 0.08, rw * 0.72, 0.07);
        }
        // inspired muted off-white octagonal tower (tinted by dusk)
        const tx = 1.15;
        g.fillStyle = ink('#cfc7d4');
        poly(g, [[tx - 1.2, 0], [tx + 1.2, 0], [tx + 0.94, 1.35], [tx - 0.94, 1.35]]);
        g.fillStyle = ink('#dcd4de');
        poly(g, [[tx - 0.86, 1.3], [tx + 0.86, 1.3], [tx + 0.72, 2.95], [tx - 0.72, 2.95]]);
        poly(g, [[tx - 0.68, 3.08], [tx + 0.68, 3.08], [tx + 0.58, 4.15], [tx - 0.58, 4.15]]);
        // right shaded facets (octagonal feel)
        g.fillStyle = ink('#b5adc2', 'print');
        poly(g, [[tx + 0.22, 1.3], [tx + 0.86, 1.3], [tx + 0.72, 2.95], [tx + 0.18, 2.95]]);
        poly(g, [[tx + 0.18, 3.08], [tx + 0.68, 3.08], [tx + 0.58, 4.15], [tx + 0.14, 4.15]]);
        // railings
        g.fillStyle = ink('#b8afc4');
        g.fillRect(tx - 0.98, 2.88, 1.96, 0.22);
        g.fillRect(tx - 0.8, 4.08, 1.6, 0.2);
        // cupola & small arched openings
        g.fillStyle = ink('#cfc6d6');
        g.fillRect(tx - 0.4, 4.26, 0.8, 0.5);
        g.fillStyle = ink('#b0a6be');
        ell(g, tx, 4.82, 0.44, 0.42);
        g.fillStyle = ink('#5d5478', 'print');
        g.fillRect(tx - 0.12, 3.45, 0.24, 0.36);
        g.fillRect(tx - 0.12, 2.15, 0.24, 0.36);
      }, { depth: 0.45 });
      P.innerShade('#32294a', { alpha: 0.24, blurPx: 12 });
      P.rim({ color: '#e6d8e0', dark: '#463b5c' });
    }, 56, seed);
  },

  // Low crumbling red-brick ruin wall (#a8503a)
  brickWall(seed = 84, w = 6.2, h = 1.9, flipBroken = false) {
    const draw = (g) => {
      // stepped crumbling brick top profile
      const steps = [
        [-w / 2, h * 0.92], [-w * 0.34, h * 0.92], [-w * 0.34, h * 0.74],
        [-w * 0.12, h * 0.74], [-w * 0.12, h * 1.0], [w * 0.14, h * 1.0],
        [w * 0.14, h * 0.68], [w * 0.36, h * 0.68], [w * 0.36, h * 0.48],
        [w / 2, h * 0.48],
      ];
      if (flipBroken) steps.reverse().forEach((p) => { p[0] = -p[0]; });
      poly(g, [[-w / 2, 0], ...steps, [w / 2, 0]]);
    };
    const pts = roughen(drawn(draw, w + 0.6, h + 0.5, 'brickWall', 64), rng(seed), { amp: 0.025, step: 0.14, keepBase: true });
    return card(pts, (P) => {
      P.gradient('#ba6148', '#8f3f2c');
      P.marks('brick', { color: '#6b2c1d', alpha: 0.34, size: 0.13, width: 1.5 });
      P.parts((g, ink) => {
        // accent bricks + mossy patches
        const rr = rng(seed + 10);
        for (let i = 0; i < 8; i++) {
          g.fillStyle = ink(i % 2 ? '#c77054' : '#944330', 'print');
          g.fillRect(-w * 0.44 + rr() * w * 0.82, 0.15 + rr() * h * 0.55, 0.42, 0.18);
        }
        g.fillStyle = ink('#6e7d4e');
        ell(g, -w * 0.25, 0.12, 0.5, 0.18);
        ell(g, w * 0.22, 0.1, 0.45, 0.15);
      }, { depth: 0.4 });
      P.innerShade('#3b180e', { alpha: 0.32, blurPx: 10 });
      P.rim({ dark: '#4a2216' });
    }, 56, seed);
  },

  // Simple red-brick gate: two sturdy pillars with stepped Nusantara-style brick tops
  brickGate(seed = 86) {
    const draw = (g) => {
      // left pillar + stepped crown (wider opening to frame distant tower & stacked roof)
      g.fillRect(-4.0, 0, 1.35, 3.05);
      g.fillRect(-4.2, 2.9, 1.75, 0.36);
      g.fillRect(-3.98, 3.23, 1.3, 0.34);
      g.fillRect(-3.72, 3.53, 0.78, 0.32);
      // right pillar + stepped crown
      g.fillRect(2.65, 0, 1.35, 3.05);
      g.fillRect(2.45, 2.9, 1.75, 0.36);
      g.fillRect(2.68, 3.23, 1.3, 0.34);
      g.fillRect(2.94, 3.53, 0.78, 0.32);
      // low connecting threshold sill at the base so it cuts as one sturdy card
      g.fillRect(-4.0, 0, 8.0, 0.4);
    };
    const pts = roughen(drawn(draw, 9.0, 4.4, 'brickGate', 64), rng(seed), { amp: 0.02, step: 0.14, keepBase: true });
    return card(pts, (P) => {
      P.gradient('#bd6249', '#8d3e2b');
      P.marks('brick', { color: '#682b1c', alpha: 0.35, size: 0.08, width: 1.4 });
      P.parts((g, ink) => {
        // sunlit upper ledges on the stepped tops
        g.fillStyle = ink('#d68466');
        for (const x of [-4.2, 2.45]) g.fillRect(x, 3.15, 1.75, 0.11);
        for (const x of [-3.98, 2.68]) g.fillRect(x, 3.47, 1.3, 0.1);
        for (const x of [-3.72, 2.94]) g.fillRect(x, 3.77, 0.78, 0.09);
        // recessed ornamental panels on pillars
        g.fillStyle = ink('#7e3625', 'print');
        g.fillRect(-3.62, 0.72, 0.6, 1.82);
        g.fillRect(3.02, 0.72, 0.6, 1.82);
      }, { depth: 0.45 });
      P.innerShade('#3b180e', { alpha: 0.34, blurPx: 12 });
      P.rim({ dark: '#4a2216' });
    }, 56, seed);
  },

  // Small kamboja (frangipani) tree with gnarled branches and cream-yellow flowers
  kamboja(seed = 88) {
    const draw = (g) => {
      fillLimb(g, 0, 0, -0.05, 0.9, -0.1, 1.65, 0.42, 0.28);
      fillLimb(g, -0.1, 1.45, -0.65, 1.9, -1.15, 2.35, 0.24, 0.14);
      fillLimb(g, -0.05, 1.5, 0.55, 1.95, 1.05, 2.4, 0.24, 0.14);
      fillLimb(g, -0.05, 1.55, 0.05, 2.15, 0.1, 2.65, 0.2, 0.13);
      // rounded leaf canopy clusters
      ell(g, -1.15, 2.45, 0.9, 0.62);
      ell(g, 1.05, 2.5, 0.88, 0.6);
      ell(g, 0.05, 2.85, 0.95, 0.65);
    };
    return card(drawn(draw, 4.6, 4.0, 'kamboja', 64), (P) => {
      P.gradient('#6d8c52', '#445e36');
      P.parts((g, ink) => {
        // pale greyish-brown trunk & branches
        g.fillStyle = ink('#9c8a78');
        fillLimb(g, 0, 0, -0.05, 0.9, -0.1, 1.65, 0.38, 0.25);
        fillLimb(g, -0.1, 1.45, -0.65, 1.9, -1.15, 2.35, 0.2, 0.12);
        fillLimb(g, -0.05, 1.5, 0.55, 1.95, 1.05, 2.4, 0.2, 0.12);
        fillLimb(g, -0.05, 1.55, 0.05, 2.15, 0.1, 2.65, 0.18, 0.11);
        // lighter leaf highlights
        g.fillStyle = ink('#82a262');
        ell(g, -1.25, 2.58, 0.62, 0.4);
        ell(g, 0.95, 2.64, 0.6, 0.38);
        ell(g, -0.05, 2.98, 0.68, 0.42);
        // cute frangipani blossoms (white-cream petals, golden centers)
        const flowers = [[-1.3, 2.62], [-0.82, 2.32], [-0.2, 3.05], [0.32, 2.84], [1.15, 2.64], [0.75, 2.35]];
        for (const [fx, fy] of flowers) {
          g.fillStyle = ink('#fff6d8', 'print');
          for (let k = 0; k < 5; k++) {
            const a = (k / 5) * Math.PI * 2;
            ell(g, fx + Math.cos(a) * 0.11, fy + Math.sin(a) * 0.11, 0.09, 0.09);
          }
          g.fillStyle = ink('#f2c24e', 'print');
          ell(g, fx, fy, 0.075, 0.075);
        }
      });
      P.innerShade('#222e18', { alpha: 0.26, blurPx: 8 });
      P.rim({ dark: '#3e2918' });
    }, 56, seed);
  },

  // Small warm dusk paper lantern (optional foreground accent)
  lantern(seed = 92) {
    const draw = (g) => {
      g.fillRect(-0.34, 0, 0.68, 0.18);
      g.fillRect(-0.26, 0.16, 0.52, 0.68);
      poly(g, [[-0.42, 0.82], [0.42, 0.82], [0.16, 1.12], [-0.16, 1.12]]);
      ell(g, 0, 1.16, 0.1, 0.08);
    };
    return card(drawn(draw, 1.2, 1.4, 'lantern', 80), (P) => {
      P.gradient('#8a5234', '#5c341e');
      P.parts((g, ink) => {
        g.fillStyle = ink('#ffd87a');
        g.fillRect(-0.2, 0.22, 0.4, 0.56);
        g.fillStyle = ink('#fff4c4', 'print');
        ell(g, 0, 0.5, 0.14, 0.18);
      });
      P.innerShade('#3a1c0e', { alpha: 0.25, blurPx: 5 });
      P.rim({ dark: '#4a2614' });
    }, 64, seed);
  },
};

// =================================================================================================
// Latar 1: Ujung Kulon (stage 1-5), siang cerah — 5 layers 1080x720
// =================================================================================================
export function ujungKulonBackdrop({ Wp = 1080, Hp = 720 } = {}) {
  const r = rng(107), layers = {};
  const L = (name, fn) => { const c = makeCanvas(Wp, Hp), g = c.getContext('2d'); fn(g); layers[name] = c; };

  // 1_langit: opaque bright coastal sky
  L('1_langit', (g) => {
    const gr = g.createLinearGradient(0, 0, 0, Hp);
    gr.addColorStop(0, '#9fc9dc');
    gr.addColorStop(0.54, '#d9e6d8');
    gr.addColorStop(1, '#f3e2bd');
    g.fillStyle = gr;
    g.fillRect(0, 0, Wp, Hp);
    g.globalCompositeOperation = 'multiply';
    g.fillStyle = g.createPattern(sheet(), 'repeat');
    g.fillRect(0, 0, Wp, Hp);
    g.globalCompositeOperation = 'source-over';
    put(g, props.sun(3), 850, 188, { k: 0.98, shadow: 0.2 });
    put(g, props.cloud(111, 5.0, 1.75), 215, 148, { k: 0.85, shadow: 0.2 });
    put(g, props.cloud(112, 4.1, 1.45), 625, 112, { k: 0.72, shadow: 0.2 });
    put(g, props.cloud(113, 3.3, 1.25), 985, 275, { k: 0.68, shadow: 0.2 });
  });

  // 2_gunung: distant Gunung Payung (broad rounded hill, no smoke) + calm blue-green sea with paper wave strips
  L('2_gunung', (g) => {
    // Gunung Payung rising gently behind the bay
    put(g, props.gunungPayung(14), 560, 488, { k: 1.04, shadow: 0.18 });
    // calm blue-green sea strips with gentle paper waves across the full horizon
    put(g, props.seaStrip(122, '#6ca9b6', '#568d9b', 23, 0.98, 16), 540, 526, { k: 1.05, shadow: 0.22 });
    put(g, props.seaStrip(123, '#82bec6', '#67a3b0', 23, 0.76, 18), 558, 536, { k: 1.05, shadow: 0.2 });
  });

  // 3_bukit: coastal forest — smooth low green hills, dense langkap palms & coastal bushes
  L('3_bukit', (g) => {
    // smooth tapered coastal forest hills on right & left, leaving central sea & Gunung Payung open
    put(g, props.coastalHill(131, '#9cb866', 12.5, 2.1), 905, 536, { k: 1.05, shadow: 0.26 });
    put(g, props.coastalHill(132, '#8fae5c', 9.5, 1.65), 115, 536, { k: 0.95, shadow: 0.24 });
    // dense langkap palm cluster on right coast
    put(g, props.langkap(141, -0.35, 4.9), 775, 526, { k: 0.62, shadow: 0.3 });
    put(g, props.langkap(142, 0.5, 4.3), 875, 528, { k: 0.68, shadow: 0.32 });
    put(g, props.langkap(143, -0.25, 4.7), 975, 530, { k: 0.72, shadow: 0.32 });
    // smaller langkap cluster on left coast
    put(g, props.langkap(144, 0.45, 4.6), 145, 528, { k: 0.66, shadow: 0.3 });
    put(g, props.langkap(145, -0.3, 3.9), 235, 526, { k: 0.54, shadow: 0.28 });
    // coastal bushes framing the palms
    put(g, props.bush(146, '#849e52', 3.1, true), 920, 535, { k: 0.78, shadow: 0.28 });
    put(g, props.bush(147, '#94ad5e', 2.6, false), 725, 532, { k: 0.65, shadow: 0.25 });
    put(g, props.bush(148, '#87a256', 2.8, true), 185, 534, { k: 0.72, shadow: 0.28 });
  });

  // 4_tanah: sandy beach #e3cd98 + coastal grass #a9b06e/#9cb866 + gentle foam on back-left
  L('4_tanah', (g) => {
    const top = 515;
    const gg = makeCanvas(Wp, Hp), q = gg.getContext('2d');
    const edgeY = (x) => top + 6 * Math.sin(x * 0.017 + 0.5);

    // base warm sandy beach across the whole ground strip
    q.fillStyle = '#e3cd98';
    q.beginPath();
    q.moveTo(0, edgeY(0));
    for (let x = 0; x <= Wp; x += 18) q.lineTo(x, edgeY(x) + (r() - 0.5) * 3);
    q.lineTo(Wp, Hp); q.lineTo(0, Hp); q.closePath(); q.fill();

    // gentle wet sand & seafoam lapping on the back-left shore
    q.fillStyle = '#d4bc84';
    q.beginPath();
    q.moveTo(0, top); q.lineTo(395, top);
    q.bezierCurveTo(330, top + 46, 175, top + 72, 0, top + 84);
    q.closePath(); q.fill();

    q.fillStyle = '#8cc2c8';
    q.beginPath();
    q.moveTo(0, top); q.lineTo(345, top);
    q.bezierCurveTo(280, top + 34, 145, top + 54, 0, top + 62);
    q.closePath(); q.fill();

    // scalloped white-cream foam edge
    q.fillStyle = '#f2f7f0';
    for (let i = 0; i < 15; i++) {
      const t = i / 14;
      const fx = t * 345;
      const fy = top + (1 - t) * (1 - t) * 58 + 2 * t * (1 - t) * 32 + 4 * Math.sin(i * 1.4);
      ell(q, fx, fy, 16 + (i % 3) * 5, 6.5, -0.16);
    }

    // coastal grass patches along the right flank and far-left bottom edge
    q.fillStyle = '#a9b06e';
    q.beginPath();
    q.moveTo(770, top); q.lineTo(Wp, top); q.lineTo(Wp, 650);
    q.bezierCurveTo(960, 622, 855, 578, 770, top);
    q.closePath(); q.fill();

    q.fillStyle = '#9cb866';
    q.beginPath();
    q.moveTo(860, top); q.lineTo(Wp, top); q.lineTo(Wp, 610);
    q.bezierCurveTo(980, 588, 920, 550, 860, top);
    q.closePath(); q.fill();

    // subtle sand pebbles/dabs (mostly outside hero/enemy feet, low contrast)
    q.fillStyle = '#d5ba82';
    for (let i = 0; i < 36; i++) {
      const x = r() * Wp, y = 575 + r() * 135;
      ell(q, x, y, 4 + r() * 6, 2.2 + r() * 2.8);
    }
    // grass tufts on right grass area
    q.fillStyle = '#829a50';
    for (let i = 0; i < 28; i++) {
      const x = 835 + r() * 230, y = top + 18 + r() * 88;
      for (let k = 0; k < 3; k++) fillLeaf(q, x + k * 5, y, 13, -Math.PI / 2 + (k - 1) * 0.38, 0.22);
    }

    // multiply paper texture and clip cleanly to torn ground strip
    q.globalCompositeOperation = 'multiply';
    q.fillStyle = q.createPattern(sheet(), 'repeat');
    q.fillRect(0, 0, Wp, Hp);
    q.globalCompositeOperation = 'destination-in';
    q.fillStyle = '#000';
    q.beginPath();
    q.moveTo(0, edgeY(0));
    for (let x = 0; x <= Wp; x += 18) q.lineTo(x, edgeY(x));
    q.lineTo(Wp, Hp); q.lineTo(0, Hp); q.closePath(); q.fill();

    g.save(); g.filter = 'blur(6px)'; g.globalAlpha = 0.34; g.drawImage(gg, 4, -7); g.restore();
    g.drawImage(gg, 0, 0);
  });

  // 5_depan: stemless nipah clumps in left/right corners + small coral rocks & shells below y=640
  // MUST NOT cover x 180..900 above y 640
  L('5_depan', (g) => {
    // left & right corner nipah clumps (shifted toward outer edges so fronds stay outside x 180..900)
    put(g, props.nipah(151, 1), 22, 742, { k: 0.78, shadow: 0.4 });
    put(g, props.nipah(152, -1), 1058, 742, { k: 0.78, shadow: 0.4 });
    // small coral rocks & cute seashells well below y=640 (bottom y~700..715, height ~45-55px -> top ~650+)
    put(g, props.coralRock(155, 1.5), 145, 712, { k: 0.72, shadow: 0.36 });
    put(g, props.coralRock(156, 1.35), 945, 712, { k: 0.68, shadow: 0.36 });
    put(g, props.coralRock(157, 1.15), 425, 706, { k: 0.56, shadow: 0.32 });
    put(g, props.seashell(158, 0.85), 675, 706, { k: 0.62, shadow: 0.3 });
    put(g, props.seashell(159, 0.75), 355, 714, { k: 0.52, shadow: 0.28, flip: true });
  });

  const full = makeCanvas(Wp, Hp), fg = full.getContext('2d');
  for (const k of Object.keys(layers).sort()) fg.drawImage(layers[k], 0, 0);
  return { layers, full };
}

// =================================================================================================
// Latar 2: Reruntuhan Banten Lama (stage 6, penjaga), senja hangat — 5 layers 1080x720
// =================================================================================================
export function bantenLamaBackdrop({ Wp = 1080, Hp = 720 } = {}) {
  const r = rng(209), layers = {};
  const L = (name, fn) => { const c = makeCanvas(Wp, Hp), g = c.getContext('2d'); fn(g); layers[name] = c; };

  // 1_langit: opaque warm dusk sky (#6e6a9c -> #f0b27a), crescent moon, small stars, dusk clouds
  L('1_langit', (g) => {
    const gr = g.createLinearGradient(0, 0, 0, Hp);
    gr.addColorStop(0, '#6e6a9c');
    gr.addColorStop(0.45, '#a87d98');
    gr.addColorStop(0.78, '#df9d7c');
    gr.addColorStop(1, '#f0b27a');
    g.fillStyle = gr;
    g.fillRect(0, 0, Wp, Hp);
    g.globalCompositeOperation = 'multiply';
    g.fillStyle = g.createPattern(sheet(), 'repeat');
    g.fillRect(0, 0, Wp, Hp);
    g.globalCompositeOperation = 'source-over';

    // crescent moon & small friendly paper stars
    put(g, props.crescentMoon(210), 210, 178, { k: 0.88, shadow: 0.22 });
    const stars = [[110, 92, 0.65], [345, 78, 0.55], [495, 118, 0.7], [715, 74, 0.58], [895, 102, 0.68], [985, 165, 0.5]];
    stars.forEach(([sx, sy, sk], idx) => {
      put(g, props.paperStar(211 + idx, 0.36), sx, sy, { k: sk, shadow: 0.16 });
    });

    // soft warm dusk clouds near mid/horizon
    put(g, props.cloud(221, 4.8, 1.55, '#f4cfb2', '#c89ca8'), 785, 228, { k: 0.82, shadow: 0.18 });
    put(g, props.cloud(222, 3.8, 1.3, '#f2c7a8', '#be93a3'), 420, 265, { k: 0.66, shadow: 0.16 });
    put(g, props.cloud(223, 3.4, 1.2, '#f0c4a2', '#b98fa0'), 95, 310, { k: 0.62, shadow: 0.16 });
  });

  // 2_gunung: distant Old Banten silhouette — inspired octagonal 2-tier mosque tower + 4-tier hipped roof
  L('2_gunung', (g) => {
    put(g, props.hills(231, '#797096', 22, 1.65, 3), 240, 522, { k: 1.0, shadow: 0.18 });
    put(g, props.hills(232, '#71688e', 22, 1.55, 2), 860, 524, { k: 1.0, shadow: 0.18 });
    put(g, props.bantenSkyline(233), 545, 514, { k: 0.9, shadow: 0.22 });
  });

  // 3_bukit: low red-brick ruins (#a8503a), simple brick gate, small kamboja trees, dusk grass
  L('3_bukit', (g) => {
    put(g, props.hills(241, '#758258', 22, 1.75, 2), 260, 540, { k: 1.02, shadow: 0.24 });
    put(g, props.hills(242, '#69774e', 22, 1.65, 2), 840, 542, { k: 1.02, shadow: 0.24 });
    // crumbling low red-brick walls on left and right
    put(g, props.brickWall(243, 6.2, 1.85, false), 175, 528, { k: 0.88, shadow: 0.34 });
    put(g, props.brickWall(244, 6.0, 1.8, true), 905, 528, { k: 0.88, shadow: 0.34 });
    // central brick gate framing the distant skyline
    put(g, props.brickGate(245), 540, 526, { k: 0.82, shadow: 0.36 });
    // small kamboja (frangipani) trees beside the ruins
    put(g, props.kamboja(246), 275, 528, { k: 0.66, shadow: 0.3 });
    put(g, props.kamboja(247), 805, 528, { k: 0.62, shadow: 0.3, flip: true });
    // low dusk bushes along wall base
    put(g, props.bush(248, '#66784c', 2.6, false), 110, 535, { k: 0.72, shadow: 0.28 });
    put(g, props.bush(249, '#627448', 2.5, false), 980, 535, { k: 0.7, shadow: 0.28 });
  });

  // 4_tanah: dusk grassy courtyard + faded red-brick path in the center
  L('4_tanah', (g) => {
    const top = 515;
    const gg = makeCanvas(Wp, Hp), q = gg.getContext('2d');
    const edgeY = (x) => top + 5 * Math.sin(x * 0.019 + 1.1);

    // dusk grassy ground base
    q.fillStyle = '#828d62';
    q.beginPath();
    q.moveTo(0, edgeY(0));
    for (let x = 0; x <= Wp; x += 18) q.lineTo(x, edgeY(x) + (r() - 0.5) * 3);
    q.lineTo(Wp, Hp); q.lineTo(0, Hp); q.closePath(); q.fill();

    // faded red-brick courtyard path widening from the gate across the fighting area
    q.fillStyle = '#c2967c';
    q.beginPath();
    q.moveTo(435, top + 2); q.lineTo(645, top + 2);
    q.bezierCurveTo(720, 588, 960, 635, 1080, 668);
    q.lineTo(1080, Hp); q.lineTo(0, Hp); q.lineTo(0, 668);
    q.bezierCurveTo(120, 635, 360, 588, 435, top + 2);
    q.closePath(); q.fill();

    // worn brick flagstones (soft low-contrast pattern so fighters read cleanly)
    for (let row = 0; row < 6; row++) {
      const y = 552 + row * 28;
      const bw = 38 + row * 8, bh = 16 + row * 2;
      const span = 210 + row * 125;
      for (let x = 540 - span; x < 540 + span; x += bw + 8) {
        if (r() < 0.22) continue;
        q.fillStyle = r() < 0.5 ? '#b38167' : '#cca38a';
        q.fillRect(x + (row % 2) * (bw * 0.45), y, bw, bh);
      }
    }

    // dusk grass tufts on left and right grassy flanks
    q.fillStyle = '#657249';
    for (let i = 0; i < 42; i++) {
      const leftSide = i % 2 === 0;
      const x = leftSide ? 25 + r() * 290 : 765 + r() * 290;
      const y = top + 16 + r() * 78;
      for (let k = 0; k < 3; k++) fillLeaf(q, x + k * 5, y, 13, -Math.PI / 2 + (k - 1) * 0.36, 0.22);
    }

    // multiply paper texture and clip to torn edge
    q.globalCompositeOperation = 'multiply';
    q.fillStyle = q.createPattern(sheet(), 'repeat');
    q.fillRect(0, 0, Wp, Hp);
    q.globalCompositeOperation = 'destination-in';
    q.fillStyle = '#000';
    q.beginPath();
    q.moveTo(0, edgeY(0));
    for (let x = 0; x <= Wp; x += 18) q.lineTo(x, edgeY(x));
    q.lineTo(Wp, Hp); q.lineTo(0, Hp); q.closePath(); q.fill();

    g.save(); g.filter = 'blur(6px)'; g.globalAlpha = 0.36; g.drawImage(gg, 4, -7); g.restore();
    g.drawImage(gg, 0, 0);
  });

  // 5_depan: small brick wall stubs & dusk bushes in left/right corners + warm paper lanterns
  // MUST NOT cover x 180..900 above y 640
  L('5_depan', (g) => {
    put(g, props.brickWall(251, 3.0, 1.55, false), 58, 725, { k: 0.78, shadow: 0.4 });
    put(g, props.brickWall(252, 3.0, 1.55, true), 1022, 725, { k: 0.78, shadow: 0.4 });
    put(g, props.bush(253, '#5c6e46', 2.4, false), 118, 722, { k: 0.72, shadow: 0.36 });
    put(g, props.bush(254, '#5a6c44', 2.4, false), 962, 722, { k: 0.72, shadow: 0.36 });
    // warm small paper lanterns perched on the corner stubs (outside x 180..900)
    put(g, props.lantern(255), 88, 652, { k: 0.74, shadow: 0.32 });
    put(g, props.lantern(256), 992, 652, { k: 0.74, shadow: 0.32 });
    // tiny fallen stones/bricks below y=640
    put(g, props.coralRock(257, 1.15), 395, 710, { k: 0.55, shadow: 0.32 });
    put(g, props.coralRock(258, 1.05), 695, 712, { k: 0.52, shadow: 0.3 });
  });

  const full = makeCanvas(Wp, Hp), fg = full.getContext('2d');
  for (const k of Object.keys(layers).sort()) fg.drawImage(layers[k], 0, 0);
  return { layers, full };
}

// =================================================================================================
// Preview sheet: two full composites stacked, with hero (left x~260) and enemy (right x~820), feet y~610
// No text labels.
// =================================================================================================
function findBottomOpaqueY(img) {
  const c = makeCanvas(img.width, img.height), g = c.getContext('2d');
  g.drawImage(img, 0, 0);
  const d = g.getImageData(0, 0, img.width, img.height).data;
  for (let y = img.height - 1; y >= 0; y--) {
    for (let x = 0; x < img.width; x++) {
      if (d[(y * img.width + x) * 4 + 3] > 20) return y;
    }
  }
  return img.height - 1;
}

function drawFighter(g, img, footX, footY, targetH = 300) {
  if (!img) return;
  const bottomY = findBottomOpaqueY(img);
  const k = targetH / img.height;
  const w = img.width * k, h = img.height * k;
  const left = footX - w / 2;
  const top = footY - bottomY * k;
  // ground contact oval shadow
  g.save();
  g.fillStyle = 'rgba(58, 36, 20, 0.28)';
  ell(g, footX + 6, footY + 4, w * 0.28, 14);
  g.restore();
  g.drawImage(img, left, top, w, h);
}

export function renderPreview(ujungFull, bantenFull, { heroImg = null, enemyImg = null } = {}) {
  const Wp = ujungFull.width, Hp = ujungFull.height, gap = 8;
  const c = makeCanvas(Wp, Hp * 2 + gap), g = c.getContext('2d');
  g.fillStyle = '#f4ecdc';
  g.fillRect(0, 0, c.width, c.height);

  // Top: Ujung Kulon
  g.drawImage(ujungFull, 0, 0);
  drawFighter(g, heroImg, 260, 610, 290);
  drawFighter(g, enemyImg, 820, 610, 325);

  // Bottom: Banten Lama
  g.save();
  g.translate(0, Hp + gap);
  g.drawImage(bantenFull, 0, 0);
  drawFighter(g, heroImg, 260, 610, 290);
  drawFighter(g, enemyImg, 820, 610, 325);
  g.restore();

  return c;
}
