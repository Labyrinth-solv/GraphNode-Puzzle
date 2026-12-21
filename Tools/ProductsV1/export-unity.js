// Chạy từ repo: node Tools/ProductsV1/export-unity.js
// Chuyển sản phẩm đã duyệt trong các nguồn tự thiết kế (SOURCES trong chapters.js: Prototype/products-v1 7 sản phẩm,
// Prototype/products-hell-v1 chỉ Khinh khí cầu) thành level JSON, vải và sản phẩm cho Unity, mỗi nguồn một cặp file.
// Chạy lại cho ra cùng kết quả. Không ghi gì vào web-v2: core.js/startgen.js chỉ được require (như build.js) để sinh lại
// vị trí đầu ở độ chính xác đầy đủ, vì shapes.json làm tròn 4 chữ số còn LevelValidator đòi tái tạo trong 2e-5.
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const root = path.resolve(__dirname, '../..');
const { CHAPTERS, RETIRED, TIER_OVERRIDES, SOURCES, STAGE_OVERRIDES } = require('./chapters.js');
const V2 = path.join(root, 'Prototype/web-v2');
require(path.join(V2, 'core.js'));
const quiet = console.warn; console.warn = () => {};
const SG = require(path.join(V2, 'startgen.js'));
console.warn = quiet;
function generate(pc, tier, winThreshold) {
  const l = { id: pc.id, name: pc.name, tier, winThreshold, free: pc.free.slice(), bendFree: pc.bendFree.slice(),
    types: pc.types.slice(), ring: pc.ring.slice(), inner: [], locked: [], sol: pc.sol.map(q => q.slice()) };
  if (pc.solBendOverride) l.solBendOverride = pc.solBendOverride;
  const warns = []; console.warn = (...a) => warns.push(a.join(' '));
  SG.generate(l); console.warn = quiet;
  if (warns.length) throw Error(pc.id + ': ' + warns.join('; '));
  return l;
}
// Sinh lại vị trí đầu đúng như build.js đã làm khi duyệt, rồi đối chiếu với số đã làm tròn trong shapes.json. Mảnh có tier
// ghi đè (chapters.js) sinh tiếp theo tier mới; vị trí cuối cùng vẫn do trình sinh Unity quyết khi nhập (luật medium/easy lệch).
function regenerate(pc) {
  const l = generate(pc, pc.tier, pc.winThreshold);
  l.start.forEach((q, i) => q.forEach((v, k) => { if (Math.abs(v - pc.start[i][k]) > 6e-5) throw Error(`${pc.id}: start ${i} differs from shapes.json; rerun Prototype/products-v1/build.js`); }));
  l.startBend.forEach((v, k) => { if (Math.abs(v - pc.startBend[k]) > 6e-5) throw Error(`${pc.id}: startBend ${k} differs from shapes.json`); });
  sameList(l.locked, pc.locked, pc.id + ' locked');
  const o = TIER_OVERRIDES[pc.id];
  if (!o || (o.tier === pc.tier && o.winThreshold === pc.winThreshold)) return l;
  const g = generate(pc, o.tier, o.winThreshold);
  sameList(g.locked, pc.locked, pc.id + ' locked');
  return g;
}
function sameList(a, b, what) { if (JSON.stringify(a) !== JSON.stringify(b)) throw Error(what + ' differs'); }

const content = path.join(root, 'Assets/Content');
const levelDir = path.join(content, 'Levels/Chapter01');
const write = (file, value) => { fs.mkdirSync(path.dirname(file), { recursive: true }); fs.writeFileSync(file, JSON.stringify(value, null, 2) + '\n'); };
const r6 = n => Math.round(n * 1e6) / 1e6, array = a => a.map(r6);
// Nét viền đậm hơn màu line gốc một chút, cùng công thức exporter web-v2 để hai nguồn đồng bộ.
const mix = (a, b, t) => '#' + [1, 3, 5].map(i => Math.round(parseInt(a.slice(i, i + 2), 16) * (1 - t) + parseInt(b.slice(i, i + 2), 16) * t).toString(16).padStart(2, '0')).join('').toUpperCase();

const chapterOf = id => {
  const i = CHAPTERS.findIndex(c => c.id === id);
  if (i < 0) throw Error(`product ${id} is not in Tools/ProductsV1/chapters.js`);
  return 'ch' + String(i + 1).padStart(2, '0');
};

let levels = 0, exported = 0;
for (const [source, set] of Object.entries(SOURCES)) {
  const raw = fs.readFileSync(path.join(root, source, 'shapes.json'));
  const shapes = JSON.parse(raw.toString('utf8'));
  const hash = crypto.createHash('sha256').update(raw).digest('hex');
  const fabrics = [], products = [];
  for (const p of shapes.products) {
    if (set.rejected[p.id]) continue;
    const entry = CHAPTERS.find(c => c.id === p.id);
    if (!entry) throw Error(`${p.id} (${source}) is neither in CHAPTERS nor rejected in chapters.js`);
    if (entry.source !== source) throw Error(`${p.id}: chapters.js lists another source`);
    const byId = Object.fromEntries(p.pieces.map(pc => [pc.id, pc]));
    p.playOrder.forEach((levelId, slotIndex) => {
      const l = byId[levelId];
      if (!l) throw Error(`${p.id}: piece ${levelId} missing`);
      const n = l.ring.length, g = regenerate(l);
      if (l.metrics.self < 0.999) throw Error(`${levelId}: solution scores ${l.metrics.self}`);
      const level = {
        schemaVersion: 2, ruleset: 'web-v2', id: l.id, displayName: l.name,
        chapterId: chapterOf(p.id), productId: p.id, slotIndex,
        difficulty: g.tier, winThreshold: g.winThreshold, startSeed: 0, keepStart: false,
        nodes: l.sol.map((q, i) => ({ id: i, type: l.types[i], locked: l.locked.includes(i), solutionPos: array(q), startPos: array(g.start[i]) })),
        ring: l.ring, innerEdges: l.inner, bendFree: l.bendFree, startBend: array(g.startBend.slice(0, n)), fabricId: l.id
      };
      if (l.solBendOverride) level.solBendOverride = l.solBendOverride;
      write(path.join(levelDir, l.id + '.json'), level);
      levels++;
      const f = l.fabric.deep;
      fabrics.push({ id: l.id, base: f.base, light: f.light, dark: f.dark, line: mix(f.line, '#2A2326', 0.28) });
    });
    products.push({
      id: p.id, displayName: p.name,
      pieces: p.playOrder.map(id => ({ levelId: id, origin: byId[id].placeWebV2.slice(0, 2).map(r6), scale: r6(byId[id].placeWebV2[2]) })),
      backToFront: p.drawOrder, stage: STAGE_OVERRIDES[p.id] || p.stageBg
    });
  }
  const hashes = { 'shapes.json': hash };
  write(path.join(content, `Fabrics/${set.slug}-fabrics.json`), { source, hashes, fabrics });
  write(path.join(content, `Products/${set.slug}.json`), { source, hashes, products });
  exported += products.length;
}
write(path.join(content, 'Products/chapter-order.json'), {
  note: 'Thứ tự chương (ch01…) và nguồn của từng sản phẩm. Sinh bởi Tools/ProductsV1/export-unity.js từ Tools/ProductsV1/chapters.js.',
  chapters: CHAPTERS.map((c, i) => ({ chapterId: 'ch' + String(i + 1).padStart(2, '0'), productId: c.id, source: c.source })),
  retired: RETIRED,
  // importer Unity áp cho mọi nguồn (Kem lấy từ web-v2 nên không ghi đè được ở đây), rồi sinh lại vị trí đầu
  tierOverrides: Object.entries(TIER_OVERRIDES).map(([levelId, o]) => ({ levelId, difficulty: o.tier, winThreshold: o.winThreshold, reason: o.reason }))
});

// Sản phẩm đã thay khỏi file nội dung của nguồn web-v2, để importer và test không còn thấy chúng.
const retiredLevels = new Set();
const webProducts = path.join(content, 'Products/web-products.json'), webFabrics = path.join(content, 'Fabrics/web-fabrics.json');
if (fs.existsSync(webProducts)) {
  const data = JSON.parse(fs.readFileSync(webProducts, 'utf8'));
  data.products.filter(p => RETIRED.includes(p.id)).forEach(p => p.pieces.forEach(pc => retiredLevels.add(pc.levelId)));
  data.products = data.products.filter(p => !RETIRED.includes(p.id));
  write(webProducts, data);
}
if (fs.existsSync(webFabrics)) {
  const data = JSON.parse(fs.readFileSync(webFabrics, 'utf8'));
  data.fabrics = data.fabrics.filter(f => !retiredLevels.has(f.id));
  write(webFabrics, data);
}
// Manifest art màn may của web-v2 cũng bỏ sản phẩm đã thay (PNG của chúng đã chuyển ra output/removed-colorpage-products).
const sewingManifest = path.join(root, 'Assets/Art/Sprites/SewingWebV2/manifest.json');
if (fs.existsSync(sewingManifest)) {
  const data = JSON.parse(fs.readFileSync(sewingManifest, 'utf8'));
  data.products = data.products.filter(p => !RETIRED.includes(p.id));
  write(sewingManifest, data);
}
console.log(`Exported from ${Object.keys(SOURCES).join(', ')}: ${levels} levels/fabrics, ${exported} products; chapter order ${CHAPTERS.map(c => c.id).join(' > ')}.`);
