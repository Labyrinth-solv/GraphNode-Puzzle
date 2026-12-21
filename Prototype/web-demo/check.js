// Kiểm tra hàng loạt dữ liệu màn: ngưỡng, độ khớp ban đầu, độ khớp khi cắm đủ chốt mà chưa uốn dây, độ nhạy, quy chuẩn khoảng cách
// Chạy: node check.js [thư mục chứa core.js, levels.js, startgen.js]
const dir = process.argv[2] || (require('fs').existsSync(require('path').join(__dirname, 'web')) ? require('path').join(__dirname, 'web') : __dirname);
const GN = require(dir + '/core.js');
const LEVELS = require(dir + '/levels.js').LEVELS;
const sgWarns = [];
const _origWarn = console.warn;
console.warn = (...a) => { sgWarns.push(a.join(' ')); _origWarn(...a); };
require(dir + '/startgen.js');
console.warn = _origWarn;
const MIN_NODE_DIST = 0.20, MIN_BEND_LEN = 0.28, MIN_FABRIC_MARGIN = 0.030, MIN_START_MARGIN = 0.018;
const HELL_MIN_LOCKED = 2, HELL_MIN_LOCKED_DIST = 0.25, HELL_MIN_FREE = 8, HELL_MIN_BEND = 3, HELL_MIN_THR = 0.98;
function curveMargin(l, pos, bends, foldX) {
  let minX = 9, maxX = -9, minY = 9, maxY = -9;
  for (const e of l.edges) {
    const poly = GN.edgePoly(l, pos, e[0], e[1], 32, [], bends);
    for (let i = 0; i < poly.length; i += 2) {
      const x = poly[i], y = poly[i + 1];
      minX = Math.min(minX, x); maxX = Math.max(maxX, x);
      minY = Math.min(minY, y); maxY = Math.max(maxY, y);
      if (l.fold) {
        const isY = l.fold.axis === 'y';
        const rx = isY ? x : 2 * foldX - x, ry = isY ? 2 * foldX - y : y;
        minX = Math.min(minX, rx); maxX = Math.max(maxX, rx);
        minY = Math.min(minY, ry); maxY = Math.max(maxY, ry);
      }
    }
  }
  return { minMargin: Math.min(minX, minY, 1 - maxX, 1 - maxY), minX, minY, maxX, maxY };
}
const fails = [];
const N = GN.N, tmpB = new Uint8Array(N * N);
function mask(l, pos, x, bends) {
  const out = new Uint8Array(N * N); GN.region(l, pos, out, bends);
  if (l.fold) {
    const isY = l.fold.axis === 'y';
    const mp = pos.map(p => isY ? [p[0], 2 * x - p[1]] : [2 * x - p[0], p[1]]); mp._mir = -1;
    GN.region(l, mp, tmpB, bends); for (let i = 0; i < out.length; i++) out[i] |= tmpB[i];
  }
  return out;
}
const f3 = v => (v * 100).toFixed(1);
for (const l of LEVELS) {
  const x = l.fold ? l.fold.solX : 0;
  const sol = mask(l, l.sol, x, l.solBend);
  const self = GN.iou(mask(l, l.sol, x, l.solBend), sol) - GN.bendPenalty(l, l.solBend);
  const pinsOnly = GN.iou(mask(l, l.sol, x, l.startBend), sol) - GN.bendPenalty(l, l.startBend);
  // jitter node tự do ±0.015 quanh lời giải, dây đúng độ uốn
  let seed = 7; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647; const vals = [];
  for (let i = 0; i < 200; i++) {
    const pos = l.sol.map((p, k) => l.free.includes(k) ? [p[0] + (rnd() * 2 - 1) * 0.015, p[1] + (rnd() * 2 - 1) * 0.015] : p.slice());
    vals.push(GN.iou(mask(l, pos, x, l.solBend), sol) - GN.bendPenalty(l, l.solBend));
  }
  vals.sort((a, b) => a - b);
  // Quy chuẩn công thái học BẮT BUỘC: khoảng cách node-node ở sol & start >= 0.20 (72px), cạnh bendFree >= 0.28 (100px), viền hình sol lọt trong mảnh vải [0.030, 0.970]
  let minD = 9, pair = '', minStartD = 9, sPair = '';
  for (let i = 0; i < l.sol.length; i++) for (let j = i + 1; j < l.sol.length; j++) {
    const d = Math.hypot(l.sol[i][0] - l.sol[j][0], l.sol[i][1] - l.sol[j][1]);
    if (d < minD) { minD = d; pair = i + '-' + j; }
    if (l.free.includes(i) || l.free.includes(j)) {
      const sd = Math.hypot(l.start[i][0] - l.start[j][0], l.start[i][1] - l.start[j][1]);
      if (sd < minStartD) { minStartD = sd; sPair = i + '-' + j; }
    }
  }
  const bl = (l.bendFree || []).map(k => {
    const a = l.sol[l.ring[k]], b = l.sol[l.ring[(k + 1) % l.ring.length]];
    const d = Math.hypot(a[0] - b[0], a[1] - b[1]);
    if (d < MIN_BEND_LEN) fails.push(l.id + ': bendFree[' + k + '] dài ' + d.toFixed(3) + ' < ' + MIN_BEND_LEN);
    return k + ':' + d.toFixed(2);
  });
  const sb = curveMargin(l, l.sol, l.solBend, l.fold ? l.fold.solX : 0);
  if (sb.minMargin < MIN_FABRIC_MARGIN) {
    fails.push(l.id + ': viền hình sol tràn sát/ra ngoài mảnh vải (minMargin ' + sb.minMargin.toFixed(4) + ' < ' + MIN_FABRIC_MARGIN + ', bbox [' + sb.minX.toFixed(3) + ',' + sb.minY.toFixed(3) + '..' + sb.maxX.toFixed(3) + ',' + sb.maxY.toFixed(3) + '])');
  }
  const tb = curveMargin(l, l.start, l.startBend, l.fold ? l.fold.startX : 0);
  if (tb.minMargin < MIN_START_MARGIN) {
    fails.push(l.id + ': dây ban đầu tràn sát/ra ngoài mảnh vải (startMargin ' + tb.minMargin.toFixed(4) + ' < ' + MIN_START_MARGIN + ', bbox [' + tb.minX.toFixed(3) + ',' + tb.minY.toFixed(3) + '..' + tb.maxX.toFixed(3) + ',' + tb.maxY.toFixed(3) + '])');
  }
  if (l.tier === 'hell') {
    if (l.locked.length < HELL_MIN_LOCKED) fails.push(l.id + ': hell cần >= ' + HELL_MIN_LOCKED + ' chốt khóa để neo tỷ lệ (hiện có ' + l.locked.length + ')');
    else {
      let maxLockD = 0;
      for (let i = 0; i < l.locked.length; i++) for (let j = i + 1; j < l.locked.length; j++) {
        maxLockD = Math.max(maxLockD, Math.hypot(l.sol[l.locked[i]][0] - l.sol[l.locked[j]][0], l.sol[l.locked[i]][1] - l.sol[l.locked[j]][1]));
      }
      if (maxLockD < HELL_MIN_LOCKED_DIST) fails.push(l.id + ': 2 chốt khóa hell quá gần nhau (' + maxLockD.toFixed(3) + ' < ' + HELL_MIN_LOCKED_DIST + ')');
    }
    if (l.free.length < HELL_MIN_FREE) fails.push(l.id + ': hell cần >= ' + HELL_MIN_FREE + ' node kéo (hiện có ' + l.free.length + ')');
    if ((l.bendFree || []).length < HELL_MIN_BEND) fails.push(l.id + ': hell cần >= ' + HELL_MIN_BEND + ' cạnh uốn tự do');
    if (l.winThreshold < HELL_MIN_THR) fails.push(l.id + ': hell yêu cầu winThreshold >= ' + HELL_MIN_THR + ' (hiện ' + l.winThreshold + ')');
  }
  if (minD < MIN_NODE_DIST) fails.push(l.id + ': sol minNN(' + pair + ') = ' + minD.toFixed(3) + ' < ' + MIN_NODE_DIST);
  if (minStartD < MIN_NODE_DIST) fails.push(l.id + ': start minStartNN(' + sPair + ') = ' + minStartD.toFixed(3) + ' < ' + MIN_NODE_DIST);
  if ((l.bendFree || []).length && pinsOnly >= l.winThreshold) fails.push(l.id + ': pinsOnly ' + f3(pinsOnly) + '% >= thr ' + f3(l.winThreshold) + '%');
  if (self < 0.999) fails.push(l.id + ': self ' + f3(self) + '% < 100%');
  console.log([l.id.padEnd(17), l.tier.padEnd(6), 'thr ' + f3(l.winThreshold), 'free ' + l.free.length, 'start ' + f3(l.startIou),
    'pinsOnly ' + f3(pinsOnly), 'self ' + f3(self), 'jit p10 ' + f3(vals[20]),
    'minNN ' + minD.toFixed(3) + '(' + pair + ')', 'startNN ' + minStartD.toFixed(3) + '(' + sPair + ')',
    'pad ' + sb.minMargin.toFixed(3) + '/' + tb.minMargin.toFixed(3), 'bend [' + bl.join(' ') + ']'].join(' | '));
}
if (sgWarns.length) sgWarns.forEach(w => fails.push(w));
if (fails.length) {
  console.error('\n❌ VI PHẠM QUY CHUẨN BẮT BUỘC:\n - ' + fails.join('\n - '));
  process.exit(1);
}
console.log('\n✅ Toàn bộ ' + LEVELS.length + ' màn đạt chuẩn BẮT BUỘC (sol minNN >= ' + MIN_NODE_DIST + ', start minStartNN >= ' + MIN_NODE_DIST + ', bendFree >= ' + MIN_BEND_LEN + ', lề sol >= ' + MIN_FABRIC_MARGIN + ', lề dây >= ' + MIN_START_MARGIN + '; hell: >=2 chốt khóa, >=8 free, >=3 uốn, thr >=98%).');
