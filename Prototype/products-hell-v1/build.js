/* Dựng và kiểm tra đề xuất products-hell-v1 (chép từ products-v1/build.js, thêm cổng hell).
   Chạy: node Prototype/products-hell-v1/build.js [thư mục xem thử]
   Dùng core.js và startgen.js của web-v2 ở chế độ chỉ đọc (require, không ghi gì vào web-v2).
   Ghi ra: shapes.json (dữ liệu hình thô + số đo) và preview.html (trang xem SVG).
   Bộ sản phẩm: --set=main (mặc định, H1 + H2, ghi shapes.json) hoặc --set=h3 (H3, ghi shapes-h3.json để không chạm
   shapes.json mà session nhập Unity đang đọc). --json=<đường dẫn> ghi dữ liệu ra chỗ khác (dùng để so từng byte). */
'use strict';
const fs = require('fs');
const path = require('path');
const V2 = path.join(__dirname, '..', 'web-v2');
const GN = require(path.join(V2, 'core.js'));
const quiet = console.warn; console.warn = () => {};
const SG = require(path.join(V2, 'startgen.js'));
console.warn = quiet;
const ALL = require('./design.js').PRODUCTS;
const opts = {}, pos = [];
process.argv.slice(2).forEach(a => { const m = /^--([a-z]+)=(.*)$/.exec(a); if (m) opts[m[1]] = m[2]; else pos.push(a); });
const SETS = { main: { ids: ['balloon', 'knitset'], file: 'shapes.json', tag: 'h1' }, h3: { ids: ['hedgehog'], file: 'shapes-h3.json', tag: 'h3' } };
const SET = SETS[opts.set || 'main'];
if (!SET) throw new Error('không có bộ ' + opts.set);
const PRODUCTS = SET.ids.map(id => ALL.find(p => p.id === id));

// Cổng kiểm tra giống check.js của web-v2 (mục "Cổng kiểm tra bắt buộc khi làm nội dung mới" trong đặc tả)
// Cổng riêng của tier hell: ≥2 node khóa có cặp cách ≥0,25; ≥8 node kéo; ≥3 cạnh bendFree; ngưỡng ≥98%
const HELL = { minLocked: 2, lockedPair: 0.25, minFree: 8, minBend: 3, minThreshold: 0.98 };
const MIN_NODE_DIST = 0.20, MIN_BEND_LEN = 0.28, MIN_FABRIC_MARGIN = 0.030, MIN_START_MARGIN = 0.018;
const STAGE_X = 45, STAGE_Y = 245, BASE_CX = 195, BASE_CY = 395, BASE_FIT_R = 150;

function curveMargin(l, pos, bends) {
  let minX = 9, maxX = -9, minY = 9, maxY = -9;
  for (const e of l.edges) {
    const poly = GN.edgePoly(l, pos, e[0], e[1], 32, [], bends);
    for (let i = 0; i < poly.length; i += 2) {
      minX = Math.min(minX, poly[i]); maxX = Math.max(maxX, poly[i]);
      minY = Math.min(minY, poly[i + 1]); maxY = Math.max(maxY, poly[i + 1]);
    }
  }
  return { min: Math.min(minX, minY, 1 - maxX, 1 - maxY), box: [minX, minY, maxX, maxY] };
}
function mask(l, pos, bends) { const out = new Uint8Array(GN.N * GN.N); GN.region(l, pos, out, bends); return out; }
const r4 = v => Math.round(v * 10000) / 10000;
const pct = v => (v * 100).toFixed(1);

const fails = [], report = [];
const built = PRODUCTS.map(p => {
  const pieces = p.pieces.map(pc => {
    const n = pc.sol.length;
    const l = {
      id: pc.id, name: pc.name, tier: pc.tier, winThreshold: pc.winThreshold,
      free: pc.free.slice(), bendFree: pc.bendFree.slice(), solBendOverride: pc.solBendOverride || undefined,
      types: pc.types.slice(), ring: [...Array(n).keys()], inner: [], locked: [],
      sol: pc.sol.map(q => q.slice())
    };
    if (!l.solBendOverride) delete l.solBendOverride;
    if (l.types.length !== n) fails.push(pc.id + ': types dài ' + l.types.length + ' khác số node ' + n);
    const warns = [];
    console.warn = (...a) => warns.push(a.join(' '));
    SG.generate(l);
    console.warn = quiet;
    warns.forEach(w => fails.push(w));
    const sol = mask(l, l.sol, l.solBend);
    const self = GN.iou(mask(l, l.sol, l.solBend), sol) - GN.bendPenalty(l, l.solBend);
    const pinsOnly = GN.iou(mask(l, l.sol, l.startBend), sol) - GN.bendPenalty(l, l.startBend);
    let seed = 7; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647; const vals = [];
    for (let i = 0; i < 120; i++) {
      const pos = l.sol.map((q, k) => l.free.includes(k) ? [q[0] + (rnd() * 2 - 1) * 0.015, q[1] + (rnd() * 2 - 1) * 0.015] : q.slice());
      vals.push(GN.iou(mask(l, pos, l.solBend), sol) - GN.bendPenalty(l, l.solBend));
    }
    vals.sort((a, b) => a - b);
    let minD = 9, pair = '', minStartD = 9, sPair = '';
    for (let i = 0; i < n; i++) for (let j = i + 1; j < n; j++) {
      const d = Math.hypot(l.sol[i][0] - l.sol[j][0], l.sol[i][1] - l.sol[j][1]);
      if (d < minD) { minD = d; pair = i + '-' + j; }
      if (l.free.includes(i) || l.free.includes(j)) {
        const sd = Math.hypot(l.start[i][0] - l.start[j][0], l.start[i][1] - l.start[j][1]);
        if (sd < minStartD) { minStartD = sd; sPair = i + '-' + j; }
      }
    }
    const bendLens = l.bendFree.map(k => {
      const a = l.sol[l.ring[k]], b = l.sol[l.ring[(k + 1) % n]];
      const d = Math.hypot(a[0] - b[0], a[1] - b[1]);
      if (d < MIN_BEND_LEN) fails.push(pc.id + ': bendFree[' + k + '] dài ' + d.toFixed(3) + ' < ' + MIN_BEND_LEN);
      return d;
    });
    const sm = curveMargin(l, l.sol, l.solBend), tm = curveMargin(l, l.start, l.startBend);
    if (sm.min < MIN_FABRIC_MARGIN) fails.push(pc.id + ': lề viền lời giải ' + sm.min.toFixed(3) + ' < ' + MIN_FABRIC_MARGIN);
    if (tm.min < MIN_START_MARGIN) fails.push(pc.id + ': lề dây lúc đầu ' + tm.min.toFixed(3) + ' < ' + MIN_START_MARGIN);
    if (minD < MIN_NODE_DIST) fails.push(pc.id + ': sol minNN(' + pair + ') = ' + minD.toFixed(3));
    if (minStartD < MIN_NODE_DIST) fails.push(pc.id + ': start minNN(' + sPair + ') = ' + minStartD.toFixed(3));
    if (l.bendFree.length && pinsOnly >= l.winThreshold) fails.push(pc.id + ': cắm đủ chốt chưa uốn ' + pct(pinsOnly) + '% >= ngưỡng');
    if (self < 0.999) fails.push(pc.id + ': lời giải tự chấm ' + pct(self) + '%');
    let lockedPair = 0;
    for (let i = 0; i < l.locked.length; i++) for (let j = i + 1; j < l.locked.length; j++) {
      const a = l.sol[l.locked[i]], b = l.sol[l.locked[j]];
      lockedPair = Math.max(lockedPair, Math.hypot(a[0] - b[0], a[1] - b[1]));
    }
    if (l.tier === 'hell') {
      if (l.locked.length < HELL.minLocked) fails.push(pc.id + ': hell cần ≥' + HELL.minLocked + ' node khóa, có ' + l.locked.length);
      if (lockedPair < HELL.lockedPair) fails.push(pc.id + ': hell cần cặp khóa cách ≥' + HELL.lockedPair + ', xa nhất ' + lockedPair.toFixed(3));
      if (l.free.length < HELL.minFree) fails.push(pc.id + ': hell cần ≥' + HELL.minFree + ' node kéo, có ' + l.free.length);
      if (l.bendFree.length < HELL.minBend) fails.push(pc.id + ': hell cần ≥' + HELL.minBend + ' cạnh uốn, có ' + l.bendFree.length);
      if (l.winThreshold < HELL.minThreshold) fails.push(pc.id + ': hell cần ngưỡng ≥' + HELL.minThreshold);
    }
    const outline = GN.ringPath(l, l.sol, 24, l.solBend).pts.map(r4);
    const startOutline = GN.ringPath(l, l.start, 24, l.startBend).pts.map(r4);
    const metrics = {
      nodes: n, free: l.free.length, locked: l.locked.length, bendFree: l.bendFree.length,
      lockedPair: r4(lockedPair), startIou: r4(l.startIou), pinsOnly: r4(pinsOnly), self: r4(self), jitterP10: r4(vals[12]),
      minNodeDist: r4(minD), minStartDist: r4(minStartD), solMargin: r4(sm.min), startMargin: r4(tm.min),
      bendChords: bendLens.map(r4)
    };
    report.push([pc.id.padEnd(15), pc.tier.padEnd(6), 'thr ' + pct(l.winThreshold), 'n ' + n, 'free ' + l.free.length, 'bend ' + l.bendFree.length, 'lk ' + lockedPair.toFixed(2),
      'start ' + pct(l.startIou), 'pins ' + pct(pinsOnly), 'self ' + pct(self), 'p10 ' + pct(vals[12]),
      'NN ' + minD.toFixed(3), 'sNN ' + minStartD.toFixed(3), 'pad ' + sm.min.toFixed(3) + '/' + tm.min.toFixed(3)].join(' | '));
    return {
      level: {
        id: l.id, name: l.name, product: p.id, tier: l.tier, winThreshold: l.winThreshold,
        free: l.free, locked: l.locked, bendFree: l.bendFree,
        solBendOverride: pc.solBendOverride || undefined,
        types: l.types, ring: l.ring, inner: [], sol: l.sol.map(q => q.map(r4)),
        start: l.start.map(q => q.map(r4)),
        solBend: l.solBend.map(r4), startBend: l.startBend.map(r4),
        fabric: { mat: pc.fabric.mat, deep: { base: pc.fabric.base, light: pc.fabric.light, dark: pc.fabric.dark, line: pc.fabric.line } }
      },
      place: pc.place, outline, startOutline, metrics
    };
  });
  // Co cả sản phẩm cho lọt vòng chỉ vải nền, đúng cách fitProductPlaces của web-v2 (co đều quanh tâm khung bao)
  const stat = () => {
    let maxR = 0, minX = 1e9, maxX = -1e9, minY = 1e9, maxY = -1e9;
    pieces.forEach(pc => {
      const [x, y, s] = pc.place;
      for (let i = 0; i < pc.outline.length; i += 2) {
        const cx = STAGE_X + x + pc.outline[i] * s, cy = STAGE_Y + y + pc.outline[i + 1] * s;
        maxR = Math.max(maxR, Math.hypot(cx - BASE_CX, cy - BASE_CY));
        minX = Math.min(minX, cx); maxX = Math.max(maxX, cx); minY = Math.min(minY, cy); maxY = Math.max(maxY, cy);
      }
    });
    return { maxR, cx: (minX + maxX) / 2, cy: (minY + maxY) / 2 };
  };
  let st = stat();
  const rawR = st.maxR;
  if (st.maxR > BASE_FIT_R + 1) {
    let rC = 0;
    pieces.forEach(pc => { const [x, y, s] = pc.place; for (let i = 0; i < pc.outline.length; i += 2) rC = Math.max(rC, Math.hypot(STAGE_X + x + pc.outline[i] * s - st.cx, STAGE_Y + y + pc.outline[i + 1] * s - st.cy)); });
    const k = BASE_FIT_R / rC;
    pieces.forEach(pc => {
      const [x, y, s] = pc.place;
      pc.place = [r4((BASE_CX + (STAGE_X + x - st.cx) * k) - STAGE_X), r4((BASE_CY + (STAGE_Y + y - st.cy) * k) - STAGE_Y), r4(s * k)];
    });
    st = stat();
  }
  return { p, pieces, maxR: st.maxR, rawR };
});

console.log(report.join('\n'));
built.forEach(b => console.log(b.p.id.padEnd(12), 'bán kính thô ' + b.rawR.toFixed(1) + ' -> ' + b.maxR.toFixed(1) + ' / vòng chỉ ' + BASE_FIT_R));
const tierCount = {};
built.forEach(b => b.pieces.forEach(pc => { tierCount[pc.level.tier] = (tierCount[pc.level.tier] || 0) + 1; }));
console.log('Tổng mảnh theo tier:', JSON.stringify(tierCount));

// ---------- shapes.json ----------
const shapes = {
  schema: 'graphnode-products-proposal/1', set: 'products-hell-v1',
  note: 'Đề xuất sản phẩm hell chờ duyệt. Hình tự thiết kế. Toạ độ chuẩn hóa 0–1, trục dọc hướng xuống. start/startBend sinh bằng startgen.js của web-v2. place = [x, y, s] trên sân khấu 300×300; placeWebV2 = [ox, oy, s] theo canvas 390×844 của web-v2.',
  generatedBy: 'Prototype/products-hell-v1/build.js',
  products: built.map(b => ({
    id: b.p.id, name: b.p.name, replaces: b.p.replaces, story: b.p.story, stageBg: b.p.stageBg,
    playOrder: b.p.pieces.map(pc => pc.id), drawOrder: b.p.order, seams: b.p.seams,
    stageFitRadius: r4(b.maxR),
    pieces: b.pieces.map(pc => Object.assign({}, pc.level, {
      place: pc.place, placeWebV2: [STAGE_X + pc.place[0], STAGE_Y + pc.place[1], pc.place[2]],
      outline: pc.outline, metrics: pc.metrics
    }))
  }))
};
fs.writeFileSync(opts.json || path.join(__dirname, SET.file), JSON.stringify(shapes, null, 1) + '\n');

// ---------- trang xem (chỉ ghi khi có thư mục đầu ra: node build.js <thư mục>) ----------
const outDir = pos[0];
if (outDir) {
  const r = require('./render.js')(built, { STAGE_X, STAGE_Y, BASE_CX, BASE_CY, BASE_FIT_R, GN, tag: pos[1] || SET.tag });
  fs.mkdirSync(outDir, { recursive: true });
  fs.writeFileSync(path.join(outDir, 'preview.html'), r.preview);
  fs.writeFileSync(path.join(outDir, 'rows.json'), JSON.stringify(r.rows));
}

if (fails.length) { console.error('\nVI PHẠM:\n - ' + fails.join('\n - ')); process.exitCode = 1; }
else console.log('\nĐạt toàn bộ cổng kiểm tra cho ' + report.length + ' mảnh.');
