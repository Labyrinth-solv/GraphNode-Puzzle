/* Đề xuất sản phẩm hell (products-hell-v1). Hình tự thiết kế, không lấy từ game hay sản phẩm khác (AGENTS mục 9).
   Cùng quy ước với products-v1: toạ độ mảnh chuẩn hóa 0–1 theo khung vải, trục dọc hướng xuống, vòng node xếp
   theo chiều kim đồng hồ trên màn hình (pháp tuyến cạnh chỉ vào trong: h âm phồng ra, h dương lõm vào).
   types: 'c' cong, 's' thẳng; locked = node không có trong free (startgen tự suy ra).
   place: [x, y, s] trên sân khấu 300×300 của màn may; build.js co cả sản phẩm cho lọt vòng chỉ bán kính 150.
   decor(s): chuỗi SVG trong hệ toạ độ 0–1 của mảnh; s = cỡ mảnh theo pt để quy đổi nét. */
(function () {
  'use strict';
  var INK = '#4A3B35';
  function sw(px, s) { return (px / s).toFixed(4); }
  function f(v) { return (+v).toFixed(3); }
  function circle(x, y, r, fill, extra) { return '<circle cx="' + f(x) + '" cy="' + f(y) + '" r="' + f(r) + '" fill="' + fill + '"' + (extra || '') + '/>'; }
  function ellipse(x, y, rx, ry, fill, extra) { return '<ellipse cx="' + f(x) + '" cy="' + f(y) + '" rx="' + f(rx) + '" ry="' + f(ry) + '" fill="' + fill + '"' + (extra || '') + '/>'; }
  function path(d, fill, stroke, w, s, extra) {
    return '<path d="' + d + '" fill="' + (fill || 'none') + '"' + (stroke ? ' stroke="' + stroke + '" stroke-width="' + sw(w, s) + '" stroke-linecap="round" stroke-linejoin="round"' : '') + (extra || '') + '/>';
  }
  function poly(pts, fill, extra) { return '<polygon points="' + pts.map(function (p) { return f(p[0]) + ',' + f(p[1]); }).join(' ') + '" fill="' + fill + '"' + (extra || '') + '/>'; }
  function stitch(d, color, s, w) {
    return path(d, 'none', color, w || 1.6, s, ' stroke-dasharray="' + sw(5, s) + ' ' + sw(4, s) + '" opacity="0.85"');
  }
  function heart(x, y, r, fill, s, stroke) {
    var d = 'M' + f(x) + ' ' + f(y + r * 0.9) + ' C' + f(x - r * 1.5) + ' ' + f(y - r * 0.1) + ' ' + f(x - r * 0.7) + ' ' + f(y - r * 1.1) + ' ' + f(x) + ' ' + f(y - r * 0.35) +
      ' C' + f(x + r * 0.7) + ' ' + f(y - r * 1.1) + ' ' + f(x + r * 1.5) + ' ' + f(y - r * 0.1) + ' ' + f(x) + ' ' + f(y + r * 0.9) + ' Z';
    return path(d, fill, stroke || INK, 1.4, s);
  }
  // Gân len dệt: các chữ V nhỏ xếp theo hàng
  function knitRows(x0, x1, y0, y1, step, color, s) {
    var out = '';
    for (var y = y0; y <= y1 + 1e-6; y += step) {
      for (var x = x0; x <= x1 + 1e-6; x += step) {
        out += path('M' + f(x - step * 0.32) + ' ' + f(y - step * 0.22) + ' L' + f(x) + ' ' + f(y + step * 0.22) + ' L' + f(x + step * 0.32) + ' ' + f(y - step * 0.22), 'none', color, 1.3, s, ' opacity="0.5"');
      }
    }
    return out;
  }
  function ribBand(x0, x1, y0, y1, fill, ribColor, s, gap) {
    var out = '<rect x="' + f(x0) + '" y="' + f(y0) + '" width="' + f(x1 - x0) + '" height="' + f(y1 - y0) + '" fill="' + fill + '"/>';
    for (var x = x0 + gap / 2; x < x1; x += gap) out += path('M' + f(x) + ' ' + f(y0 + 0.015) + ' L' + f(x) + ' ' + f(y1 - 0.01), 'none', ribColor, 1.4, s, ' opacity="0.55"');
    return out;
  }

  var PRODUCTS = [
    // ======================== H1. KHINH KHÍ CẦU CHẮP VẢI (hell) ========================
    {
      id: 'balloon', name: 'Khinh khí cầu chắp vải', replaces: 'sản phẩm mới', status: 'approved', // duyệt 2026-12-21
      story: 'Bé Na sắp theo bố mẹ chuyển nhà ra đảo. Cô giáo mẫu giáo đặt một bức treo tường khinh khí cầu để Na treo ở phòng mới, nhớ lớp cũ.',
      stageBg: '#E3ECF2', order: ['balloon_envelope', 'balloon_basket', 'balloon_bunting'],
      pieces: [
        {
          // Bóng khí cầu: đỉnh tròn, thắt dần về cổ; dây lúc đầu căng ở đỉnh và hai sườn dưới
          id: 'balloon_envelope', name: 'Bóng khí cầu', tier: 'hell', winThreshold: 0.98,
          types: ['c', 'c', 'c', 'c', 'c', 's', 's', 'c', 'c', 'c'],
          sol: [[0.34, 0.09], [0.66, 0.09], [0.87, 0.22], [0.93, 0.46], [0.80, 0.70], [0.61, 0.92], [0.39, 0.92], [0.20, 0.70], [0.07, 0.46], [0.13, 0.22]],
          free: [0, 1, 3, 4, 5, 7, 8, 9], bendFree: [0, 4, 6],
          solBendOverride: { '0': -0.045, '4': 0.030, '6': 0.030 },
          fabric: { mat: 'felt', base: '#E3A6A1', light: '#F6CBC6', dark: '#C27E78', line: '#6E3A36' },
          place: [55, 6, 190]
        },
        {
          // Giỏ mây: vành độn bản rộng, thân thuôn đáy tròn
          id: 'balloon_basket', name: 'Giỏ mây', tier: 'hell', winThreshold: 0.98,
          types: ['s', 'c', 's', 's', 's', 'c', 'c', 'c', 's', 's'],
          sol: [[0.06, 0.14], [0.50, 0.09], [0.94, 0.14], [0.94, 0.36], [0.76, 0.50], [0.72, 0.86], [0.50, 0.92], [0.28, 0.86], [0.24, 0.50], [0.06, 0.36]],
          free: [0, 1, 3, 4, 5, 6, 8, 9], bendFree: [0, 1, 4, 7],
          solBendOverride: { '0': -0.030, '1': -0.030, '4': -0.040, '7': -0.040 },
          fabric: { mat: 'felt', base: '#C99A5B', light: '#E6BE85', dark: '#A07440', line: '#5A3A16' },
          place: [108, 206, 84]
        },
        {
          // Dây cờ: dây võng ở trên, bốn lá cờ đuôi nhọn liền nhau
          id: 'balloon_bunting', name: 'Dây cờ', tier: 'hell', winThreshold: 0.98,
          types: ['s', 'c', 's', 's', 's', 's', 's', 's', 's', 's'],
          sol: [[0.06, 0.10], [0.50, 0.14], [0.94, 0.10], [0.84, 0.66], [0.72, 0.36], [0.61, 0.68], [0.50, 0.36], [0.39, 0.68], [0.28, 0.36], [0.16, 0.66]],
          free: [0, 1, 2, 3, 4, 6, 7, 9], bendFree: [0, 1, 4, 7],
          solBendOverride: { '0': 0.030, '1': 0.030, '4': -0.030, '7': -0.030 },
          fabric: { mat: 'felt', base: '#9DB8C9', light: '#C6DAE6', dark: '#7898AC', line: '#34505F' },
          place: [80, 38, 140]
        }
      ],
      decorText: 'bóng chắp ba múi vải (hồng đất, mù tạt, kem) có đường may dọc múi và miếng vá trái tim; bốn dây thừng nối cổ bóng xuống giỏ; giỏ đan ô có vành độn khâu chỉ; dây cờ bốn màu chấm bi, đường chỉ chạy theo dây.',
      seams: 'Bóng nằm dưới cùng; dây cờ vắt ngang bụng bóng; giỏ treo dưới cổ bóng bằng bốn sợi thừng (thừng là decor, không phải mảnh).',
      decor: {
        balloon_envelope: function (s) {
          var out = '';
          // ba múi chắp: múi giữa mù tạt, hai múi bìa màu kem
          out += path('M0.50 0.00 Q0.24 0.45 0.43 1.00 L0.57 1.00 Q0.76 0.45 0.50 0.00 Z', '#E9C46A', null, 0, s, ' opacity="0.95"');
          out += path('M0.00 0.20 Q0.22 0.10 0.36 0.02 Q0.06 0.45 0.30 1.00 L0.00 1.00 Z', '#F6EFE3', null, 0, s, ' opacity="0.9"');
          out += path('M1.00 0.20 Q0.78 0.10 0.64 0.02 Q0.94 0.45 0.70 1.00 L1.00 1.00 Z', '#F6EFE3', null, 0, s, ' opacity="0.9"');
          ['M0.50 0.00 Q0.24 0.45 0.43 1.00', 'M0.50 0.00 Q0.76 0.45 0.57 1.00', 'M0.36 0.02 Q0.06 0.45 0.30 1.00', 'M0.64 0.02 Q0.94 0.45 0.70 1.00'].forEach(function (d) {
            out += stitch(d, '#9C5F58', s, 1.4);
          });
          out += heart(0.50, 0.77, 0.045, '#D97B6C', s);
          out += stitch('M0.38 0.87 L0.62 0.87', '#9C5F58', s, 1.4);
          return out;
        },
        balloon_basket: function (s) {
          var out = '';
          // vành độn
          out += '<rect x="0" y="0.20" width="1" height="0.04" fill="#A07440" opacity="0.35"/>';
          out += stitch('M0.08 0.18 L0.92 0.18', '#F6EFE3', s, 1.4) + stitch('M0.08 0.32 L0.92 0.32', '#F6EFE3', s, 1.4);
          // ô đan
          [0.36, 0.50, 0.64].forEach(function (x) { out += path('M' + x + ' 0.40 L' + x + ' 0.92', 'none', '#8A6030', 1.5, s, ' opacity="0.55"'); });
          [0.58, 0.70, 0.82].forEach(function (y) { out += path('M0.20 ' + y + ' L0.80 ' + y, 'none', '#8A6030', 1.5, s, ' opacity="0.55"'); });
          return out;
        },
        balloon_bunting: function (s) {
          var out = '';
          out += poly([[0.28, 0], [0.28, 0.36], [0.39, 0.68], [0.50, 0.36], [0.50, 0]], '#E3A6A1');
          out += poly([[0.50, 0], [0.50, 0.36], [0.61, 0.68], [0.72, 0.36], [0.72, 0]], '#E9C46A');
          out += poly([[0.72, 0], [0.72, 0.36], [0.84, 0.66], [1, 0.36], [1, 0]], '#A9C1A0');
          [[0.16, 0.34], [0.39, 0.36], [0.61, 0.36], [0.84, 0.34], [0.12, 0.24], [0.21, 0.24], [0.34, 0.25], [0.45, 0.25], [0.56, 0.25], [0.67, 0.25], [0.79, 0.24], [0.88, 0.24]].forEach(function (p) {
            out += circle(p[0], p[1], 0.016, '#FFFDF8', ' opacity="0.85"');
          });
          out += stitch('M0.08 0.16 Q0.50 0.24 0.92 0.16', '#34505F', s, 1.4);
          return out;
        },
        after: {
          balloon_envelope: function (s) {
            // bốn sợi thừng từ cổ bóng xuống vành giỏ (vẽ sau bóng, trước giỏ)
            var out = '';
            [[0.41, 0.92, 0.35, 1.12], [0.47, 0.92, 0.45, 1.11], [0.53, 0.92, 0.55, 1.11], [0.59, 0.92, 0.65, 1.12]].forEach(function (r) {
              out += path('M' + f(r[0]) + ' ' + f(r[1]) + ' L' + f(r[2]) + ' ' + f(r[3]), 'none', '#7A5A3A', 2.0, s);
            });
            return out;
          }
        }
      }
    },

    // ======================== H2. BỘ ĐỒ LEN CHO BÉ (hell) ========================
    {
      // Bị từ chối 2026-12-21 ("quá xấu", cần phong cách casual dễ thương hơn); giữ lại làm lịch sử thiết kế, H3 thay thế.
      id: 'knitset', name: 'Bộ đồ len cho bé', replaces: 'sản phẩm mới', status: 'rejected',
      story: 'Bà Tư muốn đan cho đứa cháu đầu lòng một bộ đồ len đón mùa đông đầu tiên, mà mắt bà đã kém. Bà nhờ tiệm cắt sẵn áo, mũ và găng để bà chỉ việc khâu ghép.',
      stageBg: '#F3E6E0', order: ['knit_sweater', 'knit_mitten', 'knit_beanie'],
      pieces: [
        {
          // Áo len tay raglan: vai dốc nối thẳng ra cổ tay, cổ khoét lõm
          id: 'knit_sweater', name: 'Áo len', tier: 'hell', winThreshold: 0.98,
          types: ['s', 's', 's', 's', 's', 's', 's', 's', 's', 's'],
          sol: [[0.36, 0.12], [0.64, 0.12], [0.96, 0.44], [0.86, 0.66], [0.70, 0.50], [0.72, 0.92], [0.28, 0.92], [0.30, 0.50], [0.14, 0.66], [0.04, 0.44]],
          free: [1, 2, 3, 4, 6, 7, 8, 9], bendFree: [1, 4, 6, 9],
          solBendOverride: { '0': 0.070, '1': -0.045, '4': 0.035, '5': -0.015, '6': 0.035, '9': -0.045 },
          fabric: { mat: 'knit', base: '#A9C1A0', light: '#CFE0C6', dark: '#7F9E76', line: '#3E5638' },
          place: [40, 60, 200]
        },
        {
          // Găng tay một ngón: ngón cái chĩa trái, cổ găng bo len
          id: 'knit_mitten', name: 'Găng tay', tier: 'hell', winThreshold: 0.98,
          types: ['c', 'c', 'c', 's', 's', 's', 's', 'c', 'c', 's', 'c'],
          sol: [[0.62, 0.07], [0.86, 0.24], [0.88, 0.50], [0.80, 0.70], [0.82, 0.93], [0.30, 0.93], [0.28, 0.70], [0.10, 0.54], [0.10, 0.30], [0.32, 0.40], [0.34, 0.18]],
          free: [0, 2, 3, 4, 6, 7, 8, 9, 10], bendFree: [0, 4, 10],
          solBendOverride: { '0': -0.045, '2': 0.025, '4': -0.030, '6': -0.020, '8': -0.035, '10': -0.045 },
          fabric: { mat: 'knit', base: '#E9C46A', light: '#FFE19A', dark: '#C99B32', line: '#6E4E0A' },
          place: [6, 168, 104]
        },
        {
          // Mũ len có quả bông: chóp bông tròn, thân mũ phồng, vành bo len
          id: 'knit_beanie', name: 'Mũ len', tier: 'hell', winThreshold: 0.98,
          types: ['s', 'c', 's', 'c', 's', 's', 's', 's', 's', 'c'],
          sol: [[0.37, 0.25], [0.50, 0.07], [0.63, 0.25], [0.84, 0.46], [0.92, 0.70], [0.92, 0.92], [0.50, 0.94], [0.08, 0.92], [0.08, 0.70], [0.16, 0.46]],
          free: [0, 2, 3, 4, 5, 6, 8, 9], bendFree: [2, 5, 6, 9],
          solBendOverride: { '0': -0.060, '1': -0.060, '2': -0.060, '3': -0.020, '5': -0.025, '6': -0.025, '8': -0.020, '9': -0.060 },
          fabric: { mat: 'knit', base: '#E3A6A1', light: '#F6CBC6', dark: '#C27E78', line: '#6E3A36' },
          place: [186, 14, 104]
        }
      ],
      decorText: 'áo có bo len ở cổ, cổ tay và gấu, trái tim đỏ đất giữa ngực, gân chữ V; găng có cổ bo và bông tuyết khâu chỉ; mũ có vành bo, quả bông màu kem lông xù.',
      seams: 'Áo nằm giữa; găng đặt chéo góc trái dưới, chạm cổ tay áo; mũ đội lệch góc phải trên.',
      decor: {
        knit_sweater: function (s) {
          var out = '';
          out += knitRows(0.38, 0.62, 0.30, 0.74, 0.08, '#7F9E76', s);
          out += ribBand(0, 1, 0.82, 1, '#CFE0C6', '#7F9E76', s, 0.045);
          // bo cổ tay hai bên, song song mép cổ tay
          out += poly([[0.96, 0.44], [0.86, 0.66], [0.80, 0.62], [0.90, 0.40]], '#CFE0C6');
          out += poly([[0.04, 0.44], [0.14, 0.66], [0.20, 0.62], [0.10, 0.40]], '#CFE0C6');
          out += stitch('M0.90 0.40 L0.80 0.62', '#7F9E76', s, 1.3) + stitch('M0.10 0.40 L0.20 0.62', '#7F9E76', s, 1.3);
          // bo cổ
          out += path('M0.33 0.12 Q0.50 0.30 0.67 0.12', 'none', '#CFE0C6', 7, s);
          out += heart(0.50, 0.52, 0.075, '#C9675B', s);
          return out;
        },
        knit_mitten: function (s) {
          var out = '';
          out += ribBand(0, 1, 0.76, 1, '#F6EFE3', '#C99B32', s, 0.06);
          // bông tuyết khâu chỉ trên mu găng
          var cx = 0.60, cy = 0.42, r = 0.11, d = '';
          for (var i = 0; i < 3; i++) {
            var a = i * Math.PI / 3;
            d += 'M' + f(cx - Math.cos(a) * r) + ' ' + f(cy - Math.sin(a) * r) + ' L' + f(cx + Math.cos(a) * r) + ' ' + f(cy + Math.sin(a) * r) + ' ';
          }
          out += path(d, 'none', '#FFFDF8', 2.0, s);
          out += circle(cx, cy, 0.022, '#FFFDF8');
          out += stitch('M0.30 0.42 Q0.26 0.62 0.32 0.70', '#C99B32', s, 1.3);
          return out;
        },
        knit_beanie: function (s) {
          var out = '';
          out += knitRows(0.28, 0.72, 0.40, 0.62, 0.08, '#C27E78', s);
          out += ribBand(0, 1, 0.72, 1, '#F6CBC6', '#C27E78', s, 0.05);
          // quả bông kem
          out += circle(0.50, 0.17, 0.15, '#F6EFE3');
          [[0.44, 0.13], [0.55, 0.11], [0.50, 0.21], [0.41, 0.22], [0.59, 0.21]].forEach(function (p) { out += circle(p[0], p[1], 0.014, '#D9C29C'); });
          return out;
        }
      }
    },

    // ======================== H3. NHÍM CON CHE Ô LÁ PHONG (hell, phong cách casual) ========================
    // Thay H2 bị từ chối. Đề tài tự chọn, không có trong kho ShapeData (đã tra catalog.json: không có nhím, lá phong).
    // Toạ độ gai và lá tính bằng toạ độ cực ở dưới (hedgeBack, leafRing) để giữ nhịp đều, xem cuối file.
    {
      id: 'hedgehog', name: 'Nhím con che ô lá', replaces: 'sản phẩm mới', status: 'proposed', style: 'casual',
      story: 'Bé Su sợ tiếng mưa rơi trên mái tôn. Bố đặt tiệm may một chiếc gối nhím con che ô lá phong để Su ôm khi trời mưa và đếm giọt mưa cho tới lúc ngủ.',
      stageBg: '#DDEBF5', order: ['hedge_leaf', 'hedge_back', 'hedge_face'],
      pieces: [
        {
          // Lưng gai: bốn gai mềm trên vòm lưng, mông tròn phía sau, bụng phẳng
          id: 'hedge_back', name: 'Lưng gai', tier: 'hell', winThreshold: 0.98,
          types: ['c', 's', 's', 's', 's', 's', 's', 's', 'c', 'c'],
          sol: null, hedgeBack: { cx: 0.50, cy: 0.60, R: 0.44, r: 0.28, tips: [170, 125, 80, 35], valleys: [147.5, 102.5, 57.5], front: [0.80, 0.62], bottom: [[0.74, 0.90], [0.14, 0.88]] },
          free: [1, 2, 3, 4, 6, 7, 8, 9], bendFree: [0, 8, 9],
          solBendOverride: { '0': -0.070, '1': -0.015, '2': -0.015, '3': -0.015, '4': -0.015, '5': -0.015, '6': -0.015, '7': -0.030, '8': -0.035, '9': -0.030 },
          fabric: { mat: 'felt', base: '#B5733F', light: '#D69458', dark: '#8A5228', line: '#4F2A10' },
          place: [24, 112, 196]
        },
        {
          // Mặt và bụng nhím: đầu tròn, mõm nhọn chĩa phải, hai bàn chân dưới
          id: 'hedge_face', name: 'Mặt nhím', tier: 'hell', winThreshold: 0.98,
          types: ['c', 'c', 'c', 'c', 's', 'c', 's', 's', 'c', 'c'],
          sol: [[0.10, 0.28], [0.36, 0.10], [0.64, 0.20], [0.82, 0.38], [0.95, 0.54], [0.76, 0.64], [0.66, 0.92], [0.34, 0.92], [0.18, 0.74], [0.06, 0.52]],
          free: [0, 1, 2, 3, 5, 6, 8, 9], bendFree: [0, 1, 5, 6],
          solBendOverride: { '0': -0.050, '1': -0.040, '3': -0.010, '4': -0.015, '5': -0.030, '6': -0.025, '7': -0.020 },
          fabric: { mat: 'felt', base: '#FFD7A3', light: '#FFEACB', dark: '#EDB679', line: '#7A4A1E' },
          place: [152, 146, 146]
        },
        {
          // Ô lá phong: ba thùy lớn ở trên, hai thùy nhỏ ở dưới; cán ô là decor
          id: 'hedge_leaf', name: 'Ô lá phong', tier: 'hell', winThreshold: 0.98,
          types: ['c', 's', 'c', 's', 'c', 's', 'c', 's', 'c', 's'],
          sol: null, leafRing: { cx: 0.50, cy: 0.56, notchR: 0.18, tips: [[90, 0.44], [18, 0.42], [306, 0.34], [234, 0.34], [162, 0.42]], notches: [54, 342, 270, 198, 126] },
          free: [0, 1, 2, 4, 5, 6, 7, 9], bendFree: [0, 1, 7, 8],
          solBendOverride: { '0': -0.045, '1': -0.045, '2': -0.045, '3': -0.030, '4': -0.030, '5': -0.030, '6': -0.030, '7': -0.045, '8': -0.045, '9': -0.045 },
          fabric: { mat: 'felt', base: '#FF8A3D', light: '#FFB066', dark: '#E2621E', line: '#8A3006' },
          place: [160, 8, 136]
        }
      ],
      decorText: 'phong cách casual: nét viền dày cùng tông, mảng tối một phía, vệt bóng trắng; mắt đen có đốm sáng, mũi nâu tròn, má hồng to, miệng cười nhỏ, tai tròn; bàn tay cầm cán ô; gân lá sáng màu; giọt mưa xanh rơi quanh ô.',
      seams: 'Ô lá nằm sau cùng ở góc phải trên, cán ô chạy xuống tay nhím; lưng gai ở trái; mặt nhím đè lên mép trước của lưng gai.',
      decor: {
        hedge_back: function (s) {
          var out = '';
          out += ellipse(0.62, 1.02, 0.55, 0.20, '#8A5228', ' opacity="0.55"');
          [[0.30, 0.50, 0.22, 0.33], [0.46, 0.40, 0.42, 0.24], [0.62, 0.42, 0.66, 0.27], [0.36, 0.66, 0.28, 0.58], [0.54, 0.60, 0.52, 0.50]].forEach(function (l) {
            out += path('M' + f(l[0]) + ' ' + f(l[1]) + ' L' + f(l[2]) + ' ' + f(l[3]), 'none', '#6E3E1C', 3.0, s, ' opacity="0.6"');
          });
          out += ellipse(0.32, 0.36, 0.07, 0.035, '#FFFFFF', ' opacity="0.45" transform="rotate(-35 0.32 0.36)"');
          return out;
        },
        hedge_face: function (s) {
          var out = '';
          out += ellipse(0.40, 1.00, 0.40, 0.20, '#EDB679', ' opacity="0.7"');
          out += ellipse(0.62, 0.40, 0.058, 0.078, '#2A1A12') + circle(0.645, 0.37, 0.022, '#FFFFFF') + circle(0.60, 0.43, 0.010, '#FFFFFF');
          out += ellipse(0.58, 0.57, 0.10, 0.06, '#FF8FA8', ' opacity="0.8"');
          out += circle(0.905, 0.52, 0.045, '#5A3418');
          out += path('M0.76 0.60 Q0.80 0.64 0.84 0.60', 'none', '#5A3418', 2.2, s);
          out += path('M0.42 0.92 L0.42 0.86 M0.58 0.92 L0.58 0.86', 'none', '#C98E55', 2.2, s);
          out += ellipse(0.30, 0.26, 0.07, 0.03, '#FFFFFF', ' opacity="0.6" transform="rotate(-25 0.30 0.26)"');
          return out;
        },
        hedge_leaf: function (s) {
          var out = '';
          out += ellipse(0.62, 0.86, 0.40, 0.16, '#E2621E', ' opacity="0.6"');
          [[0.50, 0.16], [0.88, 0.43], [0.70, 0.83], [0.30, 0.83], [0.12, 0.43]].forEach(function (t) {
            out += path('M0.50 0.64 L' + f(0.50 + (t[0] - 0.50) * 0.8) + ' ' + f(0.64 + (t[1] - 0.64) * 0.8), 'none', '#FFC98A', 2.4, s);
          });
          out += ellipse(0.34, 0.28, 0.07, 0.035, '#FFFFFF', ' opacity="0.55" transform="rotate(-30 0.34 0.28)"');
          return out;
        },
        after: {
          hedge_leaf: function (s) {
            // cán ô xuống tay nhím (vẽ trước lưng và mặt nên bị thân nhím che bớt) và giọt mưa
            var out = path('M0.50 0.64 L0.48 1.62', 'none', '#7A4A1E', 4.5, s) + path('M0.50 0.64 L0.48 1.62', 'none', '#B07A45', 2.2, s);
            [[-0.70, 0.05], [-0.38, -0.02], [-0.95, 0.40], [-0.55, 0.55], [-0.20, 0.30], [-0.85, 0.85]].forEach(function (d) {
              out += path('M' + f(d[0]) + ' ' + f(d[1] - 0.06) + ' Q' + f(d[0] + 0.04) + ' ' + f(d[1] + 0.01) + ' ' + f(d[0]) + ' ' + f(d[1] + 0.03) + ' Q' + f(d[0] - 0.04) + ' ' + f(d[1] + 0.01) + ' ' + f(d[0]) + ' ' + f(d[1] - 0.06) + ' Z', '#7FB8E6', '#3E78A8', 1.6, s);
            });
            return out;
          },
          hedge_face: function (s) {
            // tai tròn trên đỉnh đầu và bàn tay ôm cán ô
            return circle(0.44, 0.13, 0.065, '#FFD7A3', ' stroke="#7A4A1E" stroke-width="' + sw(3, s) + '"') + circle(0.44, 0.14, 0.032, '#FF8FA8') +
              circle(0.70, 0.71, 0.065, '#FFD7A3', ' stroke="#7A4A1E" stroke-width="' + sw(3, s) + '"');
          }
        }
      }
    }
  ];

  // Sinh toạ độ cho hình nhịp đều bằng toạ độ cực (góc theo độ, trục y hướng lên, đổi sang y hướng xuống).
  function polar(cx, cy, deg, r) { var a = deg * Math.PI / 180; return [+(cx + Math.cos(a) * r).toFixed(4), +(cy - Math.sin(a) * r).toFixed(4)]; }
  PRODUCTS.forEach(function (p) {
    p.pieces.forEach(function (pc) {
      if (pc.hedgeBack) {
        // vòng theo chiều kim đồng hồ: mông dưới trái, gai và khe xen kẽ từ sau ra trước, ngực, bụng dưới phải
        var hb = pc.hedgeBack, pts = [hb.bottom[1]];
        for (var i = 0; i < hb.tips.length; i++) {
          pts.push(polar(hb.cx, hb.cy, hb.tips[i], hb.R));
          if (i < hb.valleys.length) pts.push(polar(hb.cx, hb.cy, hb.valleys[i], hb.r));
        }
        pts.push(hb.front); pts.push(hb.bottom[0]);
        pc.sol = pts;
      }
      if (pc.leafRing) {
        var lr = pc.leafRing, lp = [];
        for (var k = 0; k < lr.tips.length; k++) {
          lp.push(polar(lr.cx, lr.cy, lr.tips[k][0], lr.tips[k][1]));
          lp.push(polar(lr.cx, lr.cy, lr.notches[k], lr.notchR));
        }
        pc.sol = lp;
      }
    });
  });

  module.exports = { PRODUCTS: PRODUCTS };
})();
