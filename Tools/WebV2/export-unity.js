// Chạy từ repo: node Tools/WebV2/export-unity.js. Chỉ đọc web-v2; xuất content và fixture Unity.
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const root = path.resolve(__dirname, '../..'), source = path.join(root, 'Prototype/web-v2');
const GN = require(path.join(source, 'core.js'));
const { LEVELS, PRODUCTS } = require(path.join(source, 'levels.js'));
// Chỉ sản phẩm có nguồn web-v2 trong thứ tự chương 1.0 được xuất vào nội dung game; fixture vẫn xuất đủ để đối chiếu lõi.
const { CHAPTERS } = require(path.join(root, 'Tools/ProductsV1/chapters.js'));
const chapterOf = id => { const i = CHAPTERS.findIndex(c => c.id === id && c.source === 'Prototype/web-v2'); return i < 0 ? null : 'ch' + String(i + 1).padStart(2, '0'); };
const designerBends = new Set(LEVELS.filter(l => l.bendFree).map(l => l.id));
const warnings = [], warn = console.warn;
console.warn = (...args) => warnings.push(args.join(' '));
require(path.join(source, 'startgen.js'));
console.warn = warn;
if (warnings.length) throw Error(warnings.join('\n'));

const content = path.join(root, 'Assets/Content');
const fixtures = path.join(root, 'Assets/Tests/EditMode/Fixtures/WebV2');
const levelDir = path.join(content, 'Levels/Chapter01');
const write = (file, value) => { fs.mkdirSync(path.dirname(file), { recursive: true }); fs.writeFileSync(file, JSON.stringify(value, null, 2) + '\n'); };
const r6 = n => Math.round(n * 1e6) / 1e6, array = a => a.map(r6);
const expected = { source: 'Prototype/web-v2', grid: { n: GN.N, lo: GN.LO, hi: GN.HI }, hashes: {}, levels: {} };
for (const f of ['core.js', 'levels.js', 'startgen.js', 'game.js'])
  expected.hashes[f] = crypto.createHash('sha256').update(fs.readFileSync(path.join(source, f))).digest('hex');
const tmp = new Uint8Array(GN.N * GN.N);
function mask(l, pos, x, bends) {
  const out = new Uint8Array(GN.N * GN.N); GN.region(l, pos, out, bends);
  if (l.fold) {
    const isY = l.fold.axis === 'y';
    const mirrored = pos.map(p => isY ? [p[0], 2 * x - p[1]] : [2 * x - p[0], p[1]]); mirrored._mir = -1;
    GN.region(l, mirrored, tmp, bends);
    for (let i = 0; i < out.length; i++) out[i] |= tmp[i];
  }
  return out;
}
const count = m => m.reduce((sum, n) => sum + n, 0);
const mix = (a, b, t) => '#' + [1, 3, 5].map(i => Math.round(parseInt(a.slice(i, i + 2), 16) * (1 - t) + parseInt(b.slice(i, i + 2), 16) * t).toString(16).padStart(2, '0')).join('').toUpperCase();
const fabrics = [];
for (const [pi, product] of PRODUCTS.entries()) for (const [slotIndex, li] of product.levels.entries()) {
  const l = LEVELS[li], n = l.ring.length;
  const level = {
    schemaVersion: 2, ruleset: 'web-v2', id: l.id, displayName: l.name,
    chapterId: chapterOf(product.id) || 'ch' + String(pi + 1).padStart(2, '0'), productId: product.id, slotIndex,
    difficulty: l.tier, winThreshold: l.winThreshold, startSeed: 0, keepStart: !!l.keepStart,
    nodes: l.sol.map((p, i) => ({ id: i, type: l.types ? l.types[i] : 'c', locked: l.locked.includes(i), solutionPos: array(p), startPos: array(l.start[i]) })),
    ring: l.ring, innerEdges: l.inner, bendFree: l.bendFree || [], startBend: array(l.startBend.slice(0, n)), fabricId: l.id
  };
  if (l.gen) level.startGenOverride = l.gen;
  if (l.straight) level.straightEdges = l.straight;
  if (l.solBendOverride) level.solBendOverride = l.solBendOverride;
  if (l.fold) level.fold = { axis: l.fold.axis || 'x', solX: l.fold.solX, startX: l.fold.startX, chains: l.fold.chains };
  const shipped = chapterOf(product.id) !== null;
  if (shipped) write(path.join(levelDir, l.id + '.json'), level);
  write(path.join(fixtures, l.id + '.level.json'), level);
  const solX = l.fold ? l.fold.solX : 0, startX = l.fold ? l.fold.startX : 0;
  const sol = mask(l, l.sol, solX, l.solBend), start = mask(l, l.start, startX, l.startBend), pins = mask(l, l.sol, solX, l.startBend);
  expected.levels[l.id] = {
    solBend: array(l.solBend.slice(0, n)), wasCurved: l.wasCurved.slice(0, n), bendFreeByDesigner: designerBends.has(l.id),
    startScore: r6(l.startIou), startLine: startX, maskAreaSol: count(sol), maskAreaStart: count(start),
    bendPenaltyStart: r6(GN.bendPenalty(l, l.startBend)), scoreSelf: r6(GN.iou(sol, sol) - GN.bendPenalty(l, l.solBend)),
    scoreStart: r6(GN.iou(start, sol) - GN.bendPenalty(l, l.startBend)), scorePinsOnly: r6(GN.iou(pins, sol) - GN.bendPenalty(l, l.startBend)),
    edges24: l.ring.map((a, k) => ({ k, sol: array(GN.edgePoly(l, l.sol, a, l.ring[(k + 1) % n], 24, [], l.solBend)), start: array(GN.edgePoly(l, l.start, a, l.ring[(k + 1) % n], 24, [], l.startBend)) }))
  };
  const f = l.fabric, tone = f.deep || f;
  if (shipped) fabrics.push({ id: l.id, base: tone.base, light: tone.light, dark: tone.dark, line: mix(tone.line || (f.mat === 'flat' ? '#5E1222' : f.line) || '#2A2326', '#2A2326', 0.28) });
}
const stage = {}, js = fs.readFileSync(path.join(source, 'game.js'), 'utf8');
const block = /var STAGE_BG = \{([^}]*)\}/.exec(js);
if (!block) throw Error('STAGE_BG not found in web-v2/game.js');
block[1].replace(/(\w+):\s*'(#[0-9A-Fa-f]{6})'/g, (_, id, color) => { stage[id] = color; });
const products = PRODUCTS.filter(p => chapterOf(p.id) !== null).map(p => ({ id: p.id, displayName: p.label,
  pieces: p.levels.map(li => ({ levelId: LEVELS[li].id, origin: p.place[li].slice(0, 2), scale: p.place[li][2] || 250 })),
  backToFront: p.order.map(li => LEVELS[li].id), stage: stage[p.id]
}));
write(path.join(content, 'Fabrics/web-fabrics.json'), { source: expected.source, hashes: expected.hashes, fabrics });
write(path.join(content, 'Products/web-products.json'), { source: expected.source, hashes: expected.hashes, products });
write(path.join(fixtures, 'expected.json'), expected);
console.log(`Exported directly from web-v2: ${LEVELS.length} levels/fabrics/fixtures, ${products.length} products.`);
