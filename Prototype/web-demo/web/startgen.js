/* Sinh vị trí ban đầu của node và độ uốn ban đầu của dây (startBend) theo độ khó (dễ, vừa, khó, địa ngục).
   Chạy sau levels.js, ghi đè trường start, startBend (và startX của màn gấp) bằng kết quả sinh có hạt giống cố định theo id màn. */
(function (root) {
  'use strict';
  var GN = root.GN || require('./core.js');
  var LEVELS = root.LEVELS || require('./levels.js').LEVELS;

  var TIERS = {
    easy:   { maxFree: 6,  maxBend: 2, dist: [0.12, 0.22], iou: [0.40, 0.70], needle: [0.08, 0.14] },
    medium: { maxFree: 9,  maxBend: 2, dist: [0.20, 0.35], iou: [0.25, 0.50], needle: [0.12, 0.20] },
    hard:   { maxFree: 12, maxBend: 5, dist: [0.26, 0.44], iou: [0.10, 0.30], needle: [0.18, 0.28] },
    hell:   { maxFree: 14, maxBend: 8, dist: [0.34, 0.58], iou: [0.03, 0.16], needle: [0.22, 0.34] }
  };
  // Quy chuẩn công thái học BẮT BUỘC: MIN_SOL_GAP = 0.20 (72px), MIN_GAP lúc đầu màn = 0.20 (72px),
  // MIN_BEND_LEN = 0.28 (100px) cho cạnh bendFree, PIN_CLEAR = 0.06 (vùng hút chốt 0,048), CURVE_EDGE = 0.019 (dây đầu màn lọt trong viền vải).
  var MIN_GAP = 0.20, MIN_SOL_GAP = 0.20, MIN_BEND_LEN = 0.28, PIN_CLEAR = 0.06, EDGE = 0.06, CURVE_EDGE = 0.019, NEEDLE_MIN = 0.25;

  function rng(seedStr) {
    var h = 2166136261;
    for (var i = 0; i < seedStr.length; i++) { h ^= seedStr.charCodeAt(i); h = Math.imul(h, 16777619); }
    return function () { h += 0x6D2B79F5; var t = h; t = Math.imul(t ^ (t >>> 15), t | 1); t ^= t + Math.imul(t ^ (t >>> 7), t | 61); return ((t ^ (t >>> 14)) >>> 0) / 4294967296; };
  }
  function clamp(v, a, b) { return v < a ? a : (v > b ? b : v); }
  function ccw(a, b, c) { return (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]); }
  function edgeCrossings(l, pos) {
    var cnt = 0, ed = l.edges;
    for (var i = 0; i < ed.length; i++) {
      var a = ed[i][0], b = ed[i][1];
      for (var j = i + 1; j < ed.length; j++) {
        var c = ed[j][0], d = ed[j][1];
        if (a === c || a === d || b === c || b === d) continue;
        if (ccw(pos[a], pos[b], pos[c]) * ccw(pos[a], pos[b], pos[d]) < 0 &&
            ccw(pos[c], pos[d], pos[a]) * ccw(pos[c], pos[d], pos[b]) < 0) cnt++;
      }
    }
    return cnt;
  }
  var tmpA = new Uint8Array(GN.N * GN.N), tmpB = new Uint8Array(GN.N * GN.N);
  function mask(l, pos, x, out, bends) {
    GN.region(l, pos, out, bends);
    if (l.fold) {
      var isY = l.fold.axis === 'y';
      var mp = pos.map(function (p) { return isY ? [p[0], 2 * x - p[1]] : [2 * x - p[0], p[1]]; });
      mp._mir = -1;
      GN.region(l, mp, tmpB, bends);
      for (var i = 0; i < out.length; i++) out[i] |= tmpB[i];
    }
    return out;
  }
  function onFold(l, i) { return !!(l.fold && l.fold.chains.some(function (c) { return c[0] === i || c[1] === i; })); }

  function generate(l) {
    var B = TIERS[l.tier]; if (!B || !l.free) return;
    var T = Object.assign({}, B, l.gen || {});
    if (l.free.length > T.maxFree && typeof console !== 'undefined') console.warn('startgen: ' + l.id + ' có ' + l.free.length + ' node kéo, vượt ' + T.maxFree + ' của tier ' + l.tier);
    GN.prepare(l);
    var n = l.sol.length, rand = rng(l.id + ':' + l.tier);
    if (typeof console !== 'undefined') {
      for (var si = 0; si < n; si++) for (var sj = si + 1; sj < n; sj++) {
        var sd = Math.hypot(l.sol[si][0] - l.sol[sj][0], l.sol[si][1] - l.sol[sj][1]);
        if (sd < MIN_SOL_GAP) console.warn('startgen: ' + l.id + ' sol node ' + si + '-' + sj + ' khoảng cách ' + sd.toFixed(3) + ' < ' + MIN_SOL_GAP);
      }
    }
    l.locked = []; for (var i = 0; i < n; i++) if (l.free.indexOf(i) < 0) l.locked.push(i);

    // Khởi tạo startBend: các đoạn cong nổi bật bắt đầu ở trạng thái dây căng thẳng (0) để người chơi trực tiếp kéo dây uốn cong
    l.startBend = l.solBend.slice();
    if (!l.bendFree) {
      var cands = [];
      for (var ek = 0; ek < l.ring.length; ek++) {
        if (!GN.inFoldChain(l, ek)) continue;
        var ea = l.ring[ek], eb = l.ring[(ek + 1) % l.ring.length];
        var sh = Math.abs(l.solBend[ek] || 0);
        if (sh < 0.014) continue;
        if (l.free.indexOf(ea) < 0 && l.free.indexOf(eb) < 0) continue;
        var elen = Math.hypot(l.sol[eb][0] - l.sol[ea][0], l.sol[eb][1] - l.sol[ea][1]);
        if (elen < MIN_BEND_LEN) continue;
        cands.push({ k: ek, score: sh * (0.6 + elen) });
      }
      cands.sort(function (u, v) { return v.score - u.score; });
      l.bendFree = cands.slice(0, T.maxBend || 1).map(function (c) { return c.k; });
    } else if (typeof console !== 'undefined') {
      l.bendFree.forEach(function (ek) {
        var ea = l.ring[ek], eb = l.ring[(ek + 1) % l.ring.length];
        var elen = Math.hypot(l.sol[eb][0] - l.sol[ea][0], l.sol[eb][1] - l.sol[ea][1]);
        if (elen < MIN_BEND_LEN) console.warn('startgen: ' + l.id + ' bendFree edge ' + ek + ' dài ' + elen.toFixed(3) + ' < ' + MIN_BEND_LEN);
      });
    }
    l.bendFree.forEach(function (ek) { l.startBend[ek] = 0; });

    var solX = l.fold ? l.fold.solX : 0;
    var solMask = Uint8Array.from(mask(l, l.sol, solX, tmpA, l.solBend));
    var bPen = GN.bendPenalty(l, l.startBend);
    if (l.keepStart && l.start && l.start.length === n) {
      l.startIou = Math.max(0, GN.iou(mask(l, l.start, solX, tmpA, l.startBend), solMask) - bPen);
      return;
    }
    var hi = Math.min(T.iou[1], (l.winThreshold || 0.92) - 0.08), lo = Math.min(T.iou[0], hi - 0.05);
    var isY = !!(l.fold && l.fold.axis === 'y'), ax = isY ? 1 : 0;
    var lockMax = NEEDLE_MIN; l.locked.forEach(function (k) { if (!onFold(l, k)) lockMax = Math.max(lockMax, l.sol[k][ax] + 0.02); });
    var x0 = l.fold ? Math.min(solX, Math.max(lockMax, solX - (T.needle[0] + rand() * (T.needle[1] - T.needle[0])))) : 0;
    var isHellTier = l.tier === 'hell';
    var eLim = T.edge || EDGE, scale = 1, best = null, bestErr = 9, bestHellScore = -1e9, hellHits = 0, last = null;
    var maxTries = T.tries || (isHellTier ? 2400 : (l.tier === 'hard' ? 900 : 400)), polyTmp = [];
    for (var tries = 0; tries < maxTries; tries++) {
      var pos = l.sol.map(function (p, k) {
        var f = l.free.indexOf(k) >= 0, d = (T.dist[0] + rand() * (T.dist[1] - T.dist[0])) * scale;
        if (onFold(l, k)) {
          if (isY) return [f ? clamp(p[0] + (rand() < 0.5 ? -d : d), eLim, 1 - eLim) : p[0], x0];
          return [x0, f ? clamp(p[1] + (rand() < 0.5 ? -d : d), eLim, 1 - eLim) : p[1]];
        }
        if (!f) return p.slice();
        var a = rand() * Math.PI * 2, q = [clamp(p[0] + Math.cos(a) * d, eLim, 1 - eLim), clamp(p[1] + Math.sin(a) * d, eLim, 1 - eLim)];
        if (l.fold) q[ax] = clamp(q[ax], 2 * x0 - 0.98, x0 - 0.02);
        return q;
      });
      var ok = true;
      for (var a2 = 0; a2 < n && ok; a2++) for (var b2 = a2 + 1; b2 < n; b2++) {
        if (l.free.indexOf(a2) < 0 && l.free.indexOf(b2) < 0) continue;
        if (Math.hypot(pos[a2][0] - pos[b2][0], pos[a2][1] - pos[b2][1]) < MIN_GAP) { ok = false; break; }
      }
      for (var c2 = 0; c2 < l.free.length && ok; c2++) {
        var fp = pos[l.free[c2]];
        for (var j2 = 0; j2 < n; j2++) if (Math.hypot(fp[0] - l.sol[j2][0], fp[1] - l.sol[j2][1]) < PIN_CLEAR) { ok = false; break; }
      }
      for (var ce = 0; ce < l.edges.length && ok; ce++) {
        GN.edgePoly(l, pos, l.edges[ce][0], l.edges[ce][1], 16, polyTmp, l.startBend);
        for (var ci = 0; ci < polyTmp.length; ci += 2) {
          var cx = polyTmp[ci], cy = polyTmp[ci + 1];
          if (cx < CURVE_EDGE || cx > 1 - CURVE_EDGE || cy < CURVE_EDGE || cy > 1 - CURVE_EDGE) { ok = false; break; }
          if (l.fold) {
            var rx = isY ? cx : 2 * x0 - cx, ry = isY ? 2 * x0 - cy : cy;
            if (rx < CURVE_EDGE || rx > 1 - CURVE_EDGE || ry < CURVE_EDGE || ry > 1 - CURVE_EDGE) { ok = false; break; }
          }
        }
      }
      last = pos;
      if (!ok) continue;
      // so khoảng độ khớp của tier với đúng số người chơi thấy trên thanh (đã trừ phạt độ uốn)
      var v = Math.max(0, GN.iou(mask(l, pos, l.fold ? x0 : 0, tmpA, l.startBend), solMask) - bPen);
      var err = v > hi ? v - hi : (v < lo ? lo - v : 0);
      if (isHellTier && err === 0) {
        var hs = edgeCrossings(l, pos) * 10 - v;
        if (bestErr > 0 || hs > bestHellScore) { bestErr = 0; bestHellScore = hs; best = pos; }
        if (++hellHits >= 40) break;
      } else if (err < bestErr) {
        bestErr = err; best = pos;
      }
      if (!isHellTier && err === 0) break;
      scale = clamp(scale * (v > hi ? 1.06 : 0.95), 0.5, 2.5);
    }
    if (typeof console !== 'undefined') {
      if (!best) console.warn('startgen: ' + l.id + ' không có lần thử nào giữ đủ khoảng cách giữa node và tới chốt, dùng lần thử cuối');
      else if (bestErr > 0) console.warn('startgen: ' + l.id + ' độ khớp ban đầu lệch khoảng tier ' + bestErr.toFixed(3));
    }
    if (!best) best = last;
    if (best) { l.start = best; l.startIou = Math.max(0, GN.iou(mask(l, best, l.fold ? x0 : 0, tmpA, l.startBend), solMask) - bPen); }
    if (l.fold) l.fold.startX = x0;
  }

  LEVELS.forEach(generate);
  var api = { TIERS: TIERS, generate: generate };
  if (typeof module !== 'undefined' && module.exports) module.exports = api; else root.GNStartGen = api;
})(this);
