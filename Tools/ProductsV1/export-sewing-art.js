// Chạy từ repo: node Tools/ProductsV1/export-sewing-art.js
// Dựng art màn may (hình hoàn thiện, mặt nạ, nền sân khấu, các lớp decor có khung hoạt ảnh) cho sản phẩm của các nguồn tự
// thiết kế (SOURCES trong chapters.js: 7 sản phẩm products-v1, Khinh khí cầu của products-hell-v1; H2 bị từ chối thì bỏ qua).
// Hình học lấy từ shapes.json của nguồn, decor và cách tô theo design.js/render.js (bản đã duyệt trên trang duyệt).
// Chrome headless chỉ dùng để rasterize SVG thành PNG, không dựng bản web nào. Không đọc web-v2.
// Đầu ra: Assets/Art/Sprites/<art của nguồn>/*.png + manifest.json, cùng định dạng manifest của SewingWebV2
// (pt theo khung bố cục 390 × 844, PNG ở tỉ lệ 2, decor 10 khung xếp 4 cột × 3 hàng).
'use strict';
const fs = require('fs'), path = require('path'), os = require('os'), crypto = require('crypto'), { spawn } = require('child_process');
const root = path.resolve(__dirname, '../..');
const { SOURCES, STAGE_OVERRIDES } = require('./chapters.js');
const CHROME = 'C:/Program Files/Google/Chrome/Application/chrome.exe', PORT = 9335;
const INK = '#4A3B35', W = 390, H = 844, SCALE = 2, BASE_CX = 195, BASE_CY = 395, BASE_R = 165, THREAD_R = 155;

const mix = (a, b, t) => {
  const p = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));
  const A = p(a), B = p(b);
  return '#' + A.map((v, i) => Math.round(v + (B[i] - v) * t).toString(16).padStart(2, '0')).join('');
};
const n4 = v => (+v).toFixed(4);
const easeBack = t => { const c1 = 1.70158, c3 = c1 + 1; return 1 + c3 * Math.pow(t - 1, 3) + c1 * Math.pow(t - 1, 2); };
const localPath = pts => { let d = ''; for (let i = 0; i < pts.length; i += 2) d += (i ? 'L' : 'M') + n4(pts[i]) + ' ' + n4(pts[i + 1]); return d + 'Z'; };
const svg = (defs, body) => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${W} ${H}" width="${W * SCALE}" height="${H * SCALE}"><defs>${defs}</defs>${body}</svg>`;
// Nét viền giống render.js: dày theo cỡ mảnh, đổi về hệ toạ độ 0–1 của mảnh.
const lineWidth = s => Math.max(1.6, 3.6 * Math.min(1, s / 200)) / s;

function productData(p, DESIGN) {
  const design = DESIGN.find(d => d.id === p.id);
  const pieces = Object.fromEntries(p.pieces.map(pc => {
    const [ox, oy, s] = pc.placeWebV2, xs = [], ys = [];
    for (let i = 0; i < pc.outline.length; i += 2) { xs.push(ox + pc.outline[i] * s); ys.push(oy + pc.outline[i + 1] * s); }
    return [pc.id, { pc, ox, oy, s, d: localPath(pc.outline), box: [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)] }];
  }));
  return { p, design, pieces, order: p.drawOrder };
}

function pieceDefs(P, tag) {
  return P.order.map(id => {
    const { pc, d } = P.pieces[id], f = pc.fabric.deep;
    return `<radialGradient id="${tag}g-${id}" cx="0.32" cy="0.26" r="0.95" fx="0.32" fy="0.26"><stop offset="0" stop-color="${mix(f.light, '#FFF7E8', 0.25)}"/><stop offset="0.5" stop-color="${f.base}"/><stop offset="1" stop-color="${f.dark}"/></radialGradient>` +
      `<clipPath id="${tag}c-${id}" clipPathUnits="userSpaceOnUse"><path d="${d}"/></clipPath>`;
  }).join('');
}
const tf = q => `translate(${n4(q.ox)} ${n4(q.oy)}) scale(${n4(q.s)})`;
function pieceBody(P, id, tag) {
  const q = P.pieces[id], f = q.pc.fabric.deep;
  return `<g transform="${tf(q)}"><path d="${q.d}" fill="${INK}" opacity="0.14" transform="translate(${n4(2.5 / q.s)} ${n4(3.5 / q.s)})"/>` +
    `<path d="${q.d}" fill="url(#${tag}g-${id})"/>` +
    `<path d="${q.d}" fill="none" stroke="${mix(f.line, '#2A2326', 0.28)}" stroke-width="${n4(lineWidth(q.s))}" stroke-linejoin="round"/></g>`;
}
// Lớp decor của một mảnh (phần cắt theo mảnh + phần vẽ đè ngoài mảnh), co giãn quanh điểm at theo tiến độ k.
function decorBody(P, id, tag, at, k) {
  const q = P.pieces[id], dec = P.design.decor || {}, inside = dec[id] ? dec[id](q.s) : '', after = dec.after && dec.after[id] ? dec.after[id](q.s) : '';
  const lx = (at[0] - q.ox) / q.s, ly = (at[1] - q.oy) / q.s;
  const anim = `translate(${n4(lx)} ${n4(ly)}) scale(${n4(k)}) translate(${n4(-lx)} ${n4(-ly)})`;
  return `<g transform="${tf(q)}">` + (inside ? `<g clip-path="url(#${tag}c-${id})"><g transform="${anim}">${inside}</g></g>` : '') +
    (after ? `<g transform="${anim}">${after}</g>` : '') + '</g>';
}
const hasDecor = (P, id) => { const dec = P.design.decor || {}; return !!((dec[id] && dec[id](100)) || (dec.after && dec.after[id] && dec.after[id](100))); };
// Mảnh vẽ sau che decor của mảnh trước: mặt nạ đen ở phần thân và viền, xám nhạt ở bóng đổ.
function occlusion(P, id, tag) {
  const later = P.order.slice(P.order.indexOf(id) + 1);
  return `<mask id="${tag}m-${id}" maskUnits="userSpaceOnUse" x="0" y="0" width="${W}" height="${H}"><rect width="${W}" height="${H}" fill="#FFFFFF"/>` +
    later.map(l => { const q = P.pieces[l]; return `<g transform="${tf(q)}"><path d="${q.d}" fill="#000000" fill-opacity="0.14" transform="translate(${n4(2.5 / q.s)} ${n4(3.5 / q.s)})"/><path d="${q.d}" fill="#000000" stroke="#000000" stroke-width="${n4(lineWidth(q.s))}" stroke-linejoin="round"/></g>`; }).join('') + '</mask>';
}
const scenes = {
  base: P => svg(pieceDefs(P, 'b'), P.order.map(id => pieceBody(P, id, 'b')).join('')),
  mask: P => svg('', P.order.map(id => { const q = P.pieces[id]; return `<path transform="${tf(q)}" d="${q.d}" fill="#FFFFFF"/>`; }).join('')),
  reference: (P, ats) => svg(pieceDefs(P, 'r'), P.order.map(id => pieceBody(P, id, 'r') + (ats[id] ? decorBody(P, id, 'r', ats[id], 1) : '')).join('')),
  layer: (P, id, at, k) => svg(pieceDefs(P, 'd') + occlusion(P, id, 'd'), `<g mask="url(#dm-${id})">${decorBody(P, id, 'd', at, k)}</g>`),
  background: (P, bottom, width) => {
    const stage = STAGE_OVERRIDES[P.p.id] || P.p.stageBg;
    return svg(`<radialGradient id="bg" cx="0.5" cy="0.5" r="0.5"><stop offset="0" stop-color="${mix(stage, '#FFFFFF', 0.37)}"/><stop offset="1" stop-color="${stage}"/></radialGradient>`,
      `<circle cx="${BASE_CX}" cy="${BASE_CY}" r="${BASE_R}" fill="url(#bg)"/>` +
      `<circle cx="${BASE_CX}" cy="${BASE_CY}" r="${THREAD_R}" fill="none" stroke="#FFFFFF" stroke-opacity="0.8" stroke-width="1.8" stroke-dasharray="6 5"/>` +
      `<ellipse cx="${BASE_CX}" cy="${n4(bottom)}" rx="${n4(Math.min(80, Math.max(40, width * 0.3)))}" ry="9.5" fill="${INK}" fill-opacity="0.11"/>`);
  }
};

const page = String.raw`
  window.GNBake = {
    draw: async function (svg) {
      var img = new Image(); img.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(svg); await img.decode();
      var c = document.createElement('canvas'); c.width = 780; c.height = 1688;
      var g = c.getContext('2d', { willReadFrequently: true }); g.drawImage(img, 0, 0); return c;
    },
    bounds: function (c) {
      var p = c.getContext('2d').getImageData(0, 0, c.width, c.height).data, x0 = c.width, y0 = c.height, x1 = -1, y1 = -1;
      for (var y = 0; y < c.height; y++) for (var x = 0; x < c.width; x++) if (p[(y * c.width + x) * 4 + 3] > 0) { if (x < x0) x0 = x; if (y < y0) y0 = y; if (x > x1) x1 = x; if (y > y1) y1 = y; }
      if (x1 < 0) return null;
      return [Math.max(0, x0 - 2), Math.max(0, y0 - 2), Math.min(c.width - 1, x1 + 2), Math.min(c.height - 1, y1 + 2)];
    },
    crop: async function (svg) {
      var c = await this.draw(svg), b = this.bounds(c);
      if (!b) throw new Error('empty image');
      var t = document.createElement('canvas'); t.width = b[2] - b[0] + 1; t.height = b[3] - b[1] + 1; t.getContext('2d').drawImage(c, -b[0], -b[1]);
      return { rect: [b[0] / 2, b[1] / 2, t.width / 2, t.height / 2], png: t.toDataURL('image/png').split(',')[1] };
    },
    sheet: async function (svgs) {
      var frames = [], u = [780, 1688, -1, -1];
      for (var i = 0; i < svgs.length; i++) {
        var c = await this.draw(svgs[i]), b = this.bounds(c); frames.push(c);
        if (b) { u[0] = Math.min(u[0], b[0]); u[1] = Math.min(u[1], b[1]); u[2] = Math.max(u[2], b[2]); u[3] = Math.max(u[3], b[3]); }
      }
      if (u[2] < 0) throw new Error('empty decor');
      // bề rộng và cao chẵn để rect (pt) là số nửa nguyên khớp đúng lưới cắt khung trong Unity
      var w = u[2] - u[0] + 1, h = u[3] - u[1] + 1; w += w % 2; h += h % 2;
      var s = document.createElement('canvas'); s.width = w * 4; s.height = h * 3; var g = s.getContext('2d');
      frames.forEach(function (f, i) { g.drawImage(f, u[0], u[1], w, h, (i % 4) * w, Math.floor(i / 4) * h, w, h); });
      return { rect: [u[0] / 2, u[1] / 2, w / 2, h / 2], png: s.toDataURL('image/png').split(',')[1] };
    }
  };`;

const delay = n => new Promise(r => setTimeout(r, n));
(async () => {
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'graphnode-products-v1-'));
  const chrome = spawn(CHROME, ['--headless=new', `--remote-debugging-port=${PORT}`, '--user-data-dir=' + profile, '--force-device-scale-factor=1', 'about:blank'], { windowsHide: true, stdio: 'ignore' });
  let ws;
  try {
    let targets;
    for (let i = 0; i < 80; i++) { try { targets = await (await fetch(`http://127.0.0.1:${PORT}/json`)).json(); break; } catch { await delay(100); } }
    if (!targets) throw Error('Headless Chrome did not start');
    ws = new WebSocket(targets.find(t => t.type === 'page').webSocketDebuggerUrl); await new Promise(r => ws.addEventListener('open', r));
    let id = 0; const pending = new Map();
    ws.addEventListener('message', m => { const d = JSON.parse(m.data); if (pending.has(d.id)) { pending.get(d.id)(d); pending.delete(d.id); } });
    const send = (method, params = {}) => new Promise(r => { const i = ++id; pending.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
    const evaluate = async expression => {
      const d = await send('Runtime.evaluate', { expression, awaitPromise: true, returnByValue: true });
      if (d.result?.exceptionDetails) throw Error(JSON.stringify(d.result.exceptionDetails).slice(0, 1200));
      return d.result.result.value;
    };
    await evaluate(page);
    const sha = b => crypto.createHash('sha256').update(b).digest('hex');
    for (const [source, set] of Object.entries(SOURCES)) {
      const src = path.join(root, source), out = path.join(root, 'Assets/Art/Sprites', set.art);
      const shapesRaw = fs.readFileSync(path.join(src, 'shapes.json')), designRaw = fs.readFileSync(path.join(src, 'design.js'));
      const shapes = JSON.parse(shapesRaw.toString('utf8'));
      const { PRODUCTS: DESIGN } = require(path.join(src, 'design.js'));
      fs.mkdirSync(out, { recursive: true });
      const save = (name, data) => { fs.writeFileSync(path.join(out, name + '.png'), Buffer.from(data.png, 'base64')); return { name, rect: data.rect }; };
      const products = [];
      for (const p of shapes.products) {
        if (set.rejected[p.id]) continue;
        const P = productData(p, DESIGN);
        const boxes = Object.values(P.pieces).map(q => q.box);
        const top = Math.min(...boxes.map(b => b[1])), bottom = Math.max(...boxes.map(b => b[3]));
        const width = Math.max(...boxes.map(b => b[2])) - Math.min(...boxes.map(b => b[0]));
        const ats = {}, decor = [];
        for (const pid of P.order) {
          if (!hasDecor(P, pid)) continue;
          // điểm bung của lớp: tâm khung bao lớp decor ở trạng thái cuối
          const full = await evaluate(`GNBake.crop(${JSON.stringify(scenes.layer(P, pid, [0, 0], 1))})`);
          ats[pid] = [full.rect[0] + full.rect[2] / 2, full.rect[1] + full.rect[3] / 2].map(v => Math.round(v * 1e3) / 1e3);
          const frames = [...Array(10).keys()].map(f => scenes.layer(P, pid, ats[pid], easeBack((f + 1) / 10)));
          const sheet = await evaluate(`GNBake.sheet(${JSON.stringify(frames)})`);
          decor.push({ ...save(`${p.id}_decor_${decor.length}`, sheet), at: ats[pid], global: false, frames: 10, columns: 4, piece: pid });
        }
        const result = { id: p.id, top, bottom };
        result.base = save(p.id + '_base', await evaluate(`GNBake.crop(${JSON.stringify(scenes.base(P))})`));
        result.mask = save(p.id + '_mask', await evaluate(`GNBake.crop(${JSON.stringify(scenes.mask(P))})`));
        result.background = save(p.id + '_background', await evaluate(`GNBake.crop(${JSON.stringify(scenes.background(P, bottom, width))})`));
        result.reference = save(p.id + '_reference', await evaluate(`GNBake.crop(${JSON.stringify(scenes.reference(P, ats))})`));
        result.decor = decor;
        products.push(result);
        console.log(`baked ${p.id}: ${decor.length} decor layers`);
      }
      fs.writeFileSync(path.join(out, 'manifest.json'), JSON.stringify({
        source, generatedBy: 'Tools/ProductsV1/export-sewing-art.js',
        hashes: { 'shapes.json': sha(shapesRaw), 'design.js': sha(designRaw) }, scale: SCALE, products
      }, null, 2) + '\n');
      console.log(`Wrote ${products.length} products to ${path.relative(root, out)}.`);
    }
  } finally { if (ws) ws.close(); chrome.kill(); }
})().catch(e => { console.error(e); process.exitCode = 1; });
