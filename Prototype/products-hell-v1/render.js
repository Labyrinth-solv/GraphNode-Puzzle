/* Chép từ products-v1/render.js cho bộ hell (ô lúc đầu ở khó/địa ngục ẩn hình mẫu, còn ghim). Vẽ SVG cho trang duyệt: mỗi sản phẩm một hàng (sản phẩm hoàn chỉnh, câu chuyện, từng mảnh với lời giải và lúc đầu). */
'use strict';
const { PRODUCTS } = require('./design.js');
const TIER_VI = { easy: 'dễ', medium: 'vừa', hard: 'khó', hell: 'địa ngục' };
const INK = '#4A3B35';

function mix(a, b, t) {
  const p = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));
  const A = p(a), B = p(b);
  return '#' + A.map((v, i) => Math.round(v + (B[i] - v) * t).toString(16).padStart(2, '0')).join('');
}
const n2 = v => (+v).toFixed(2);
const n4 = v => (+v).toFixed(4);
function pathD(pts, sx, ox, oy) {
  let d = '', q = sx < 10 ? n4 : n2;
  for (let i = 0; i < pts.length; i += 2) d += (i ? 'L' : 'M') + q(ox + pts[i] * sx) + ' ' + q(oy + pts[i + 1] * sx);
  return d + 'Z';
}
function edgeD(GN, l, pos, k, bends, sx, ox, oy) {
  const n = l.ring.length, poly = GN.edgePoly(l, pos, l.ring[k], l.ring[(k + 1) % n], 24, [], bends);
  let d = '';
  for (let i = 0; i < poly.length; i += 2) d += (i ? 'L' : 'M') + n2(ox + poly[i] * sx) + ' ' + n2(oy + poly[i + 1] * sx);
  return d;
}
// casual: màu phẳng sáng (gần như không chuyển tối), mảng tối và vệt bóng do decor vẽ, viền dày cùng tông
function gradient(id, fab, casual) {
  if (casual) return '<linearGradient id="' + id + '" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="' + mix(fab.base, fab.light, 0.45) + '"/><stop offset="0.6" stop-color="' + fab.base + '"/></linearGradient>';
  return '<radialGradient id="' + id + '" cx="0.32" cy="0.26" r="0.95" fx="0.32" fy="0.26">' +
    '<stop offset="0" stop-color="' + mix(fab.light, '#FFF7E8', 0.25) + '"/><stop offset="0.5" stop-color="' + fab.base + '"/><stop offset="1" stop-color="' + fab.dark + '"/></radialGradient>';
}

module.exports = function render(built, C) {
  const GN = C.GN;
  const tag = C.tag || 'h1';

  function productSvg(b, size, tg) {
    tg = tg || tag;
    const p = b.p, dp = PRODUCTS.find(x => x.id === p.id), k = size / 300;
    let defs = '', body = '';
    body += '<circle cx="150" cy="150" r="' + C.BASE_FIT_R + '" fill="' + p.stageBg + '"/>';
    body += '<circle cx="150" cy="150" r="' + (C.BASE_FIT_R - 7) + '" fill="none" stroke="' + mix(p.stageBg, INK, 0.25) + '" stroke-width="1.4" stroke-dasharray="6 5"/>';
    // bóng tiếp đất
    body += '<ellipse cx="150" cy="268" rx="96" ry="9" fill="' + INK + '" opacity="0.10"/>';
    const byId = {}; b.pieces.forEach(pc => { byId[pc.level.id] = pc; });
    p.order.forEach(id => {
      const pc = byId[id], [x, y, s] = pc.place, fab = pc.level.fabric.deep, gid = tg + '-' + id + '-g', cid = tg + '-' + id + '-c';
      const casual = dp.style === 'casual';
      defs += gradient(gid, fab, casual);
      const local = pathD(pc.outline, 1, 0, 0);
      defs += '<clipPath id="' + cid + '" clipPathUnits="userSpaceOnUse"><path d="' + local + '"/></clipPath>';
      const lw = (casual ? Math.max(3.0, 5.0 * Math.min(1, s / 180)) : Math.max(1.6, 3.6 * Math.min(1, s / 200))) / s;
      body += '<g transform="translate(' + x + ' ' + y + ') scale(' + s + ')">';
      body += '<path d="' + local + '" fill="' + INK + '" opacity="0.14" transform="translate(' + n2(2.5 / s) + ' ' + n2(3.5 / s) + ')"/>';
      body += '<path d="' + local + '" fill="url(#' + gid + ')"/>';
      const dec = dp.decor && dp.decor[id];
      if (dec) body += '<g clip-path="url(#' + cid + ')">' + dec(s) + '</g>';
      body += '<path d="' + local + '" fill="none" stroke="' + (casual ? fab.line : mix(fab.line, '#2A2326', 0.28)) + '" stroke-width="' + (lw).toFixed(4) + '" stroke-linejoin="round"/>';
      const aft = dp.decor && dp.decor.after && dp.decor.after[id];
      if (aft) body += aft(s);
      body += '</g>';
    });
    return '<svg viewBox="0 0 300 300" width="' + size + '" height="' + size + '" role="img" aria-label="' + p.name + ' hoàn chỉnh"><defs>' + defs + '</defs>' + body + '</svg>';
  }

  function piecePanel(pc, mode, P) {
    const l = Object.assign({}, pc.level); // cần ringPos/edges cho edgePoly
    GN.prepare(l); l.solBend = pc.level.solBend.slice();
    const m = 10, S = P - 2 * m, fab = pc.level.fabric.deep;
    let svg = '<svg viewBox="0 0 ' + P + ' ' + P + '" width="' + P + '" height="' + P + '" role="img" aria-label="' + pc.level.name + (mode === 'sol' ? ' lời giải' : ' lúc đầu') + '">';
    svg += '<rect x="2" y="2" width="' + (P - 4) + '" height="' + (P - 4) + '" rx="10" fill="#F3DED6"/>';
    svg += '<rect x="6" y="6" width="' + (P - 12) + '" height="' + (P - 12) + '" rx="7" fill="none" stroke="#C29C90" stroke-width="1" stroke-dasharray="4 3"/>';
    const target = pathD(pc.outline, S, m, m);
    if (mode === 'sol') {
      svg += '<path d="' + target + '" fill="' + fab.base + '" opacity="0.9" stroke="' + mix(fab.line, '#2A2326', 0.28) + '" stroke-width="1.6" stroke-linejoin="round"/>';
      pc.level.bendFree.forEach(k => { svg += '<path d="' + edgeD(GN, l, l.sol, k, l.solBend, S, m, m) + '" fill="none" stroke="#E9C46A" stroke-width="5" stroke-linecap="round" opacity="0.95"/>'; });
      pc.level.sol.forEach((q, i) => {
        const cx = m + q[0] * S, cy = m + q[1] * S, locked = pc.level.locked.includes(i);
        svg += '<circle cx="' + n2(cx) + '" cy="' + n2(cy) + '" r="5.2" fill="' + (locked ? '#B7AAA2' : '#FFFDF8') + '" stroke="' + INK + '" stroke-width="1.5"/>';
        if (locked) svg += '<circle cx="' + n2(cx) + '" cy="' + n2(cy) + '" r="1.9" fill="' + INK + '"/>';
      });
    } else {
      // khó/địa ngục: hình mẫu ẩn khi chơi, chỉ còn ghim khóa (vẽ cùng các node lúc đầu bên dưới)
      if (pc.level.tier !== 'hard' && pc.level.tier !== 'hell') {
        svg += '<path d="' + target + '" fill="#FFFFFF" opacity="0.35" stroke="' + INK + '" stroke-width="1.2" stroke-dasharray="4 3" stroke-linejoin="round"/>';
        pc.level.sol.forEach(q => {
          const cx = m + q[0] * S, cy = m + q[1] * S;
          svg += '<path d="M' + n2(cx - 3) + ' ' + n2(cy - 3) + 'L' + n2(cx + 3) + ' ' + n2(cy + 3) + 'M' + n2(cx - 3) + ' ' + n2(cy + 3) + 'L' + n2(cx + 3) + ' ' + n2(cy - 3) + '" stroke="#B5584A" stroke-width="1.5" stroke-linecap="round"/>';
        });
      }
      const st = pc.level.start;
      for (let k = 0; k < l.ring.length; k++) svg += '<path d="' + edgeD(GN, l, st, k, pc.level.startBend, S, m, m) + '" fill="none" stroke="' + (pc.level.bendFree.includes(k) ? '#CF9F3A' : INK) + '" stroke-width="' + (pc.level.bendFree.includes(k) ? 2.6 : 1.6) + '" stroke-linecap="round"/>';
      st.forEach((q, i) => {
        const cx = m + q[0] * S, cy = m + q[1] * S, locked = pc.level.locked.includes(i);
        svg += '<circle cx="' + n2(cx) + '" cy="' + n2(cy) + '" r="5.2" fill="' + (locked ? '#B7AAA2' : '#E3A6A1') + '" stroke="' + INK + '" stroke-width="1.5"/>';
        if (locked) svg += '<circle cx="' + n2(cx) + '" cy="' + n2(cy) + '" r="1.9" fill="' + INK + '"/>';
      });
    }
    return svg + '</svg>';
  }

  const pc1 = v => (v * 100).toFixed(1).replace('.', ',') + '%';
  const nv = (v, d) => v.toFixed(d || 2).replace('.', ',');
  function pieceCard(pc, idx) {
    const L = pc.level, M = pc.metrics, fab = L.fabric.deep;
    return '<div style="display: flex; flex-direction: column; gap: 8px; width: 316px; padding: 14px; background: #FFFDF8; border-radius: 14px; box-sizing: border-box">' +
      '<div style="display: flex; align-items: center; gap: 8px"><span style="width: 18px; height: 18px; border-radius: 9px; background: ' + fab.base + '; border: 1.5px solid ' + INK + '; flex: none"></span>' +
      '<strong style="font-size: 17px; line-height: 1.2">' + (idx + 1) + '. ' + L.name + '</strong>' +
      '<span style="margin-left: auto; font-size: 13px; padding: 2px 8px; border-radius: 8px; ' + (L.tier === 'hell' ? 'background: #4A3B35; color: #FFF4EC' : 'background: ' + (L.tier === 'hard' ? '#F2D6D2' : '#E4ECDF')) + '">' + TIER_VI[L.tier] + ' · ' + Math.round(L.winThreshold * 100) + '%</span></div>' +
      '<div style="display: flex; gap: 8px"><div style="display: flex; flex-direction: column; gap: 2px; align-items: center">' + piecePanel(pc, 'sol', 140) + '<span style="font-size: 13px">Lời giải</span></div>' +
      '<div style="display: flex; flex-direction: column; gap: 2px; align-items: center">' + piecePanel(pc, 'start', 140) + '<span style="font-size: 13px">' + (L.tier === 'hell' || L.tier === 'hard' ? 'Lúc đầu: ẩn mẫu, còn ghim' : 'Lúc đầu (startgen)') + '</span></div></div>' +
      '<div style="font-size: 13px; line-height: 1.45; color: #5A4A43">' +
      M.nodes + ' node: ' + M.free + ' kéo, ' + M.locked + ' ghim khóa · ' + M.bendFree + ' cạnh uốn<br>' +
      'Điểm đầu ' + pc1(M.startIou) + ' · cắm đủ chốt chưa uốn ' + pc1(M.pinsOnly) + '<br>' +
      'Cặp ghim xa nhất ' + nv(M.lockedPair) + ' · node gần nhất ' + nv(M.minNodeDist) + '<br>' +
      'Lề viền ' + nv(M.solMargin, 3) + ' · dây uốn ' + M.bendChords.map(v => nv(v)).join(' / ') + '</div></div>';
  }

  function productRow(b) {
    const p = b.p, dp = PRODUCTS.find(x => x.id === p.id);
    const tiers = {}; b.pieces.forEach(pc => { tiers[pc.level.tier] = (tiers[pc.level.tier] || 0) + 1; });
    const tierTxt = Object.keys(tiers).map(t => tiers[t] + ' ' + TIER_VI[t]).join(', ');
    return '<div style="display: flex; gap: 28px; align-items: flex-start; padding: 28px; box-sizing: border-box; background: #F6EFE3; font-family: \'Baloo 2\', system-ui, sans-serif; color: ' + INK + '">' +
      '<div style="flex: none; background: #FBF7EF; border-radius: 20px; padding: 10px">' + productSvg(b, 340) + '</div>' +
      '<div style="flex: none; width: 300px; display: flex; flex-direction: column; gap: 10px">' +
      '<h2 style="margin: 0; font-size: 34px; line-height: 1.05">' + p.name + '</h2>' +
      '<div style="font-size: 14px; color: #6B5B53">Sản phẩm mới · ' + b.pieces.length + ' mảnh (' + tierTxt + ')</div>' +
      '<p style="margin: 0; font-size: 16px; line-height: 1.45">' + p.story + '</p>' +
      '<p style="margin: 0; font-size: 14px; line-height: 1.45; color: #5A4A43"><strong>Ghép:</strong> ' + p.seams + '</p>' +
      '<p style="margin: 0; font-size: 14px; line-height: 1.45; color: #5A4A43"><strong>Decor khi hoàn thiện:</strong> ' + (dp.decorText || '') + '</p>' +
      '</div>' +
      '<div style="display: flex; gap: 14px; flex-wrap: wrap">' + b.pieces.map(pieceCard).join('') + '</div></div>';
  }

  const rows = built.map(b => ({ id: b.p.id, name: b.p.name, pieces: b.pieces.length, mini: productSvg(b, 230, tag + 'o'), html: productRow(b), w: 28 * 2 + 360 + 28 + 300 + 28 + b.pieces.length * 316 + (b.pieces.length - 1) * 14 }));
  const preview = '<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"><title>Đề xuất sản phẩm hell</title>' +
    '<link href="https://fonts.googleapis.com/css2?family=Baloo+2:wght@400;600;700&display=swap" rel="stylesheet">' +
    '<style>body{margin:0;background:#E9E1D3}</style></head><body>' + rows.map(r => '<div style="width:' + r.w + 'px;margin:0 0 16px">' + r.html + '</div>').join('') + '</body></html>';
  return { preview, rows };
};
