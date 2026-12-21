/* Đề xuất 7 sản phẩm thay thế (products-v1). Hình tự thiết kế, không lấy từ ColorPageData hay game khác.
   Toạ độ mảnh chuẩn hóa 0–1 theo khung vải, trục dọc hướng xuống (cùng quy ước levels.js của web-v2).
   types: 'c' cong, 's' thẳng; locked = node không có trong free (startgen tự suy ra).
   place: [x, y, s] trên sân khấu 300×300 của màn may (gốc sân khấu = điểm (45, 245) của canvas 390×844 web-v2).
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
  function stitch(d, color, s, w) {
    return path(d, 'none', color, w || 1.6, s, ' stroke-dasharray="' + sw(5, s) + ' ' + sw(4, s) + '" opacity="0.85"');
  }
  function happyEye(x, y, r, s, color) {
    return path('M' + f(x - r) + ' ' + f(y) + ' Q' + f(x) + ' ' + f(y - r * 1.1) + ' ' + f(x + r) + ' ' + f(y), 'none', color || INK, 2.6, s);
  }
  function sleepyEye(x, y, r, s, color) {
    return path('M' + f(x - r) + ' ' + f(y) + ' Q' + f(x) + ' ' + f(y + r * 1.1) + ' ' + f(x + r) + ' ' + f(y), 'none', color || INK, 2.6, s);
  }
  function dotEye(x, y, r, s) {
    return circle(x, y, r, INK) + circle(x - r * 0.35, y - r * 0.35, r * 0.32, '#FFFFFF');
  }
  function blush(x, y, rx, ry, color) { return ellipse(x, y, rx, ry, color || '#F29A93', ' opacity="0.55"'); }
  function smile(x, y, r, s, color) {
    return path('M' + f(x - r) + ' ' + f(y) + ' Q' + f(x) + ' ' + f(y + r * 0.9) + ' ' + f(x + r) + ' ' + f(y), 'none', color || INK, 2.2, s);
  }
  function button(x, y, r, s, fill, hole) {
    return circle(x, y, r, fill, ' stroke="' + INK + '" stroke-width="' + sw(1.6, s) + '"') +
      circle(x - r * 0.33, y - r * 0.15, r * 0.16, hole || INK) + circle(x + r * 0.33, y - r * 0.15, r * 0.16, hole || INK) +
      circle(x - r * 0.33, y + r * 0.35, r * 0.16, hole || INK) + circle(x + r * 0.33, y + r * 0.35, r * 0.16, hole || INK);
  }

  var PRODUCTS = [
    // ======================== 1. GỐI MÂY NGỦ NGON (medium) ========================
    {
      id: 'cloudpillow', name: 'Gối mây ngủ ngon', replaces: 'Cupcake',
      story: 'Bé Bông hay giật mình lúc nửa đêm; mẹ bé đặt một chiếc gối mây có trăng và sao để ôm ngủ.',
      stageBg: '#E6ECF5', order: ['cloud_body', 'cloud_moon', 'cloud_star'],
      pieces: [
        {
          id: 'cloud_body', name: 'Đám mây', tier: 'medium', winThreshold: 0.94,
          types: ['s', 'c', 'c', 'c', 'c', 's'],
          sol: [[0.12, 0.76], [0.18, 0.47], [0.36, 0.29], [0.66, 0.28], [0.82, 0.46], [0.88, 0.76]],
          free: [1, 2, 3, 4], bendFree: [0, 2],
          solBendOverride: { '0': -0.090, '1': -0.100, '2': -0.140, '3': -0.100, '4': -0.090, '5': 0.010 },
          fabric: { mat: 'felt', base: '#F4F6FB', light: '#FFFFFF', dark: '#C9D3E6', line: '#5B6A8A' },
          place: [22, 96, 256]
        },
        {
          id: 'cloud_moon', name: 'Trăng khuyết', tier: 'medium', winThreshold: 0.94,
          types: ['s', 'c', 's', 'c', 'c', 'c'],
          sol: [[0.70, 0.12], [0.46, 0.50], [0.70, 0.88], [0.30, 0.86], [0.11, 0.50], [0.30, 0.14]],
          free: [1, 2, 3, 5], bendFree: [0, 1],
          solBendOverride: { '0': 0.050, '1': 0.050, '2': -0.060, '5': -0.060 },
          fabric: { mat: 'felt', base: '#F2C14E', light: '#FFE08A', dark: '#D39A22', line: '#7A5208' },
          place: [168, 6, 112]
        },
        {
          id: 'cloud_star', name: 'Ngôi sao', tier: 'medium', winThreshold: 0.95,
          types: ['s', 'c', 's', 'c', 's', 'c', 's', 'c', 's', 'c'],
          sol: null, // sinh ở dưới: sao năm cánh phồng, cánh ngoài r=0,42, chân cánh r=0,21
          star: { cx: 0.5, cy: 0.53, R: 0.42, r: 0.215 },
          free: [0, 2, 4, 6, 8], bendFree: [],
          fabric: { mat: 'felt', base: '#F7D46B', light: '#FFEBA6', dark: '#D9A932', line: '#7A5A0E' },
          place: [36, 40, 76]
        }
      ],
      decorText: 'mắt ngủ khép, má hồng, miệng cười trên mây; trăng nhắm mắt; sao có mặt cười; đường chỉ chạy dọc đáy mây.',
      seams: 'Mây nằm dưới; trăng gối lên mép phải trên của mây; sao nhỏ treo góc trái trên.',
      decor: {
        cloud_body: function (s) {
          return sleepyEye(0.36, 0.56, 0.045, s) + sleepyEye(0.62, 0.56, 0.045, s) +
            blush(0.29, 0.63, 0.045, 0.025) + blush(0.69, 0.63, 0.045, 0.025) +
            smile(0.49, 0.62, 0.03, s) +
            stitch('M0.16 0.70 L0.84 0.70', '#9AA8C6', s, 1.4);
        },
        cloud_moon: function (s) {
          return sleepyEye(0.36, 0.48, 0.07, s) + blush(0.33, 0.60, 0.07, 0.04, '#F0956A') +
            // mũ ngủ nhỏ trên đỉnh trăng
            '';
        },
        cloud_star: function (s) {
          return circle(0.42, 0.52, 0.035, INK) + circle(0.58, 0.52, 0.035, INK) + smile(0.50, 0.60, 0.05, s);
        },
        after: function (s) {
          // chữ z bay và hai sợi chỉ treo sao
          return '';
        }
      }
    },

    // ======================== 2. Ủ ẤM TRÀ (medium) ========================
    {
      id: 'teacozy', name: 'Áo ủ ấm trà', replaces: 'Vịt vàng',
      story: 'Ông Bảy pha trà mỗi sáng mà trà nguội nhanh; ông đặt một chiếc áo ủ len cho ấm trà gốm.',
      stageBg: '#F1E8DA', order: ['cozy_spout', 'cozy_dome', 'cozy_bud'],
      pieces: [
        {
          id: 'cozy_dome', name: 'Vỏ ủ', tier: 'medium', winThreshold: 0.94,
          types: ['s', 'c', 'c', 'c', 's'],
          sol: [[0.08, 0.86], [0.10, 0.48], [0.50, 0.12], [0.90, 0.48], [0.92, 0.86]],
          free: [1, 2, 3, 4], bendFree: [1, 2],
          solBendOverride: { '0': -0.030, '1': -0.085, '2': -0.085, '3': -0.030 },
          fabric: { mat: 'knit', base: '#D97B6C', light: '#F2A597', dark: '#B5584A', line: '#6B2A20' },
          place: [62, 60, 200]
        },
        {
          id: 'cozy_spout', name: 'Vòi ấm', tier: 'medium', winThreshold: 0.94,
          types: ['s', 's', 'c', 's', 's', 'c'],
          sol: [[0.86, 0.84], [0.86, 0.46], [0.52, 0.40], [0.22, 0.12], [0.10, 0.32], [0.38, 0.72]],
          free: [1, 2, 3, 4], bendFree: [2, 4],
          solBendOverride: { '1': 0.030, '2': 0.035, '4': -0.040, '5': -0.030 },
          fabric: { mat: 'felt', base: '#8FB3C4', light: '#BAD5E2', dark: '#6A93A6', line: '#2F5262' },
          place: [8, 128, 112]
        },
        {
          id: 'cozy_bud', name: 'Núm hoa len', tier: 'medium', winThreshold: 0.94,
          types: ['c', 'c', 'c', 'c', 'c'],
          sol: null, flower: { cx: 0.5, cy: 0.52, r: 0.245, petals: 5, bulge: -0.150 },
          free: [0, 1, 3], bendFree: [0, 2],
          fabric: { mat: 'felt', base: '#E9C46A', light: '#FFE19A', dark: '#C99B32', line: '#6E4E0A' },
          place: [123, 22, 78]
        }
      ],
      decorText: 'ba gân len dọc trên vỏ ủ, viền bo kem có hai đường chỉ, cúc gỗ xanh xám; nhụy hồng đất cho núm hoa; vệt sáng trên vòi.',
      seams: 'Vòi ló ra sau mép trái của vỏ ủ; núm hoa đính trên đỉnh vỏ.',
      decor: {
        cozy_dome: function (s) {
          var out = '';
          // gân len dọc và viền bo dưới
          [0.30, 0.50, 0.70].forEach(function (x) { out += path('M' + x + ' 0.24 Q' + (x + (x - 0.5) * 0.25) + ' 0.55 ' + x + ' 0.80', 'none', '#B5584A', 1.6, s, ' opacity="0.45"'); });
          out += '<rect x="0.04" y="0.74" width="0.92" height="0.16" fill="#F3E4C8" opacity="0.95"/>';
          out += stitch('M0.08 0.78 L0.92 0.78', '#C98F5E', s, 1.4) + stitch('M0.08 0.86 L0.92 0.86', '#C98F5E', s, 1.4);
          out += button(0.80, 0.82, 0.04, s, '#8FB3C4');
          return out;
        },
        cozy_spout: function (s) {
          return path('M0.30 0.26 Q0.46 0.44 0.70 0.52', 'none', '#BAD5E2', 2.4, s, ' opacity="0.8"');
        },
        cozy_bud: function (s) {
          return circle(0.5, 0.52, 0.13, '#D97B6C', ' stroke="' + INK + '" stroke-width="' + sw(1.6, s) + '"') + circle(0.46, 0.48, 0.04, '#F2A597');
        }
      }
    },

    // ======================== 3. TÚI TOTE QUẢ LÊ (medium) ========================
    {
      id: 'peartote', name: 'Túi tote quả lê', replaces: 'Nấm đỏ',
      story: 'Chị Lan đi chợ phiên cuối tuần, muốn một chiếc túi vải bố có quả lê đắp nổi.',
      stageBg: '#ECEFE2', order: ['tote_handle', 'tote_bag', 'tote_pear'],
      pieces: [
        {
          id: 'tote_bag', name: 'Thân túi', tier: 'medium', winThreshold: 0.95,
          types: ['s', 's', 'c', 'c', 'c'],
          sol: [[0.12, 0.12], [0.88, 0.12], [0.90, 0.80], [0.50, 0.90], [0.10, 0.80]],
          free: [0, 2, 3, 4], bendFree: [],
          solBendOverride: { '1': -0.010, '4': -0.010 },
          fabric: { mat: 'felt', base: '#E8D8B8', light: '#F7EDD6', dark: '#CDB78E', line: '#6B5430' },
          place: [40, 100, 220]
        },
        {
          id: 'tote_handle', name: 'Quai túi', tier: 'medium', winThreshold: 0.94,
          types: ['s', 'c', 's', 's', 'c', 's'],
          sol: [[0.10, 0.90], [0.50, 0.08], [0.90, 0.90], [0.68, 0.90], [0.50, 0.30], [0.32, 0.90]],
          free: [0, 1, 3, 4], bendFree: [0, 3],
          solBendOverride: { '0': -0.150, '1': -0.150, '3': 0.100, '4': 0.100 },
          fabric: { mat: 'rib', base: '#9DB8C9', light: '#C5D7E2', dark: '#7596AB', line: '#30495A' },
          place: [80, 14, 140]
        },
        {
          id: 'tote_pear', name: 'Quả lê', tier: 'medium', winThreshold: 0.94,
          types: ['c', 'c', 'c', 'c', 'c', 'c', 'c'],
          sol: [[0.50, 0.08], [0.68, 0.34], [0.88, 0.62], [0.68, 0.90], [0.32, 0.90], [0.12, 0.62], [0.32, 0.34]],
          free: [1, 2, 3, 5, 6], bendFree: [1, 5],
          fabric: { mat: 'felt', base: '#A9C46A', light: '#CFE39A', dark: '#83A046', line: '#3E5418' },
          place: [92, 150, 116]
        }
      ],
      decorText: 'nẹp miệng túi và đường chỉ, nhãn vải hồng ở mép phải; cuống và lá trên quả lê, vệt sáng, má hồng; chỉ kem chạy giữa quai.',
      seams: 'Quai nằm sau thân túi, hai chân quai lọt dưới mép miệng túi; quả lê đắp giữa thân.',
      decor: {
        tote_bag: function (s) {
          return '<rect x="0.10" y="0.10" width="0.80" height="0.10" fill="#D7C49C" opacity="0.8"/>' +
            stitch('M0.14 0.22 L0.86 0.22', '#A88E5E', s, 1.4) +
            // nhãn vải nhỏ ở mép phải
            '<rect x="0.80" y="0.44" width="0.10" height="0.16" rx="0.01" fill="#E3A6A1" stroke="' + INK + '" stroke-width="' + sw(1.2, s) + '"/>';
        },
        tote_handle: function (s) {
          return stitch('M0.24 0.86 Q0.24 0.24 0.50 0.24 Q0.76 0.24 0.76 0.86', '#F6EFE3', s, 1.4);
        },
        tote_pear: function (s) {
          return ellipse(0.36, 0.62, 0.05, 0.10, '#E5F2C4', ' opacity="0.7" transform="rotate(-18 0.36 0.62)"') +
            blush(0.66, 0.72, 0.07, 0.05, '#F2A28F');
        },
        after: {
          tote_pear: function (s) {
            return path('M0.50 0.10 Q0.51 0.00 0.57 -0.06', 'none', '#7A5230', 3.2, s) +
              path('M0.55 0.02 Q0.74 -0.08 0.82 0.06 Q0.66 0.12 0.55 0.02 Z', '#7FA34C', INK, 1.4, s);
          }
        }

      }
    },

    // ======================== 4. ỐC SÊN LEN (medium) ========================
    {
      id: 'snail', name: 'Ốc sên len', replaces: 'Hạt dẻ',
      story: 'Bé Mơ thích ngắm ốc sên sau mưa; bố bé đặt một chú ốc sên bông bò trên lá cải.',
      stageBg: '#E9F0E1', order: ['snail_leaf', 'snail_body', 'snail_shell'],
      pieces: [
        {
          id: 'snail_leaf', name: 'Lá cải', tier: 'medium', winThreshold: 0.94,
          types: ['s', 'c', 'c', 's', 'c', 'c'],
          sol: [[0.08, 0.58], [0.30, 0.30], [0.64, 0.26], [0.92, 0.48], [0.64, 0.76], [0.30, 0.80]],
          free: [1, 2, 4, 5], bendFree: [1, 4],
          solBendOverride: { '0': -0.040, '2': -0.040, '3': -0.040, '5': -0.040 },
          fabric: { mat: 'felt', base: '#8DBA7B', light: '#B8D9A6', dark: '#6A9858', line: '#2D4E22' },
          place: [10, 168, 280]
        },
        {
          id: 'snail_body', name: 'Thân ốc', tier: 'medium', winThreshold: 0.94,
          types: ['s', 'c', 'c', 'c', 'c', 'c'],
          sol: [[0.08, 0.82], [0.60, 0.52], [0.78, 0.16], [0.94, 0.42], [0.80, 0.68], [0.48, 0.90]],
          free: [1, 2, 3, 5], bendFree: [0],
          solBendOverride: { '0': 0.030, '5': -0.020 },
          fabric: { mat: 'felt', base: '#F0C9A0', light: '#FFE6C9', dark: '#D4A574', line: '#6E4420' },
          place: [44, 92, 210]
        },
        {
          id: 'snail_shell', name: 'Vỏ ốc', tier: 'medium', winThreshold: 0.95,
          types: ['c', 'c', 'c', 'c', 'c'],
          sol: [[0.50, 0.10], [0.88, 0.40], [0.74, 0.86], [0.26, 0.86], [0.12, 0.40]],
          free: [0, 1, 3], bendFree: [],
          fabric: { mat: 'felt', base: '#C98B6B', light: '#E8B395', dark: '#A56A4C', line: '#5A2E18' },
          place: [42, 102, 150]
        }
      ],
      decorText: 'vòng xoắn trên vỏ, mắt, miệng cười, má hồng và hai râu thêu; gân lá cải.',
      seams: 'Lá nằm dưới cùng; thân ốc bò trên lá; vỏ ốc che lưng thân.',
      decor: {
        snail_leaf: function (s) {
          return path('M0.10 0.58 Q0.50 0.50 0.88 0.48', 'none', '#B8D9A6', 2.6, s) +
            path('M0.34 0.56 L0.42 0.40 M0.52 0.53 L0.60 0.36 M0.38 0.56 L0.46 0.70 M0.58 0.52 L0.66 0.66', 'none', '#B8D9A6', 1.8, s);
        },
        snail_body: function (s) {
          return dotEye(0.82, 0.34, 0.03, s) + smile(0.86, 0.46, 0.035, s) + blush(0.76, 0.46, 0.035, 0.02);
        },
        snail_shell: function (s) {
          return path('M0.50 0.52 Q0.58 0.46 0.56 0.40 Q0.50 0.30 0.40 0.38 Q0.30 0.50 0.42 0.62 Q0.58 0.74 0.70 0.56 Q0.80 0.34 0.62 0.24 Q0.42 0.14 0.26 0.32', 'none', '#5A2E18', 3.0, s, ' opacity="0.75"');
        },
        after: {
          // râu ốc vẽ trên thân (ngoài viền mảnh) nên không cắt theo mảnh
          snail_body: function (s) {
            return path('M0.80 0.20 Q0.76 0.06 0.70 0.00', 'none', '#6E4420', 2.4, s) + circle(0.70, 0.00, 0.025, '#6E4420') +
              path('M0.86 0.22 Q0.90 0.08 0.96 0.03', 'none', '#6E4420', 2.4, s) + circle(0.96, 0.03, 0.025, '#6E4420');
          }
        }
      }
    },

    // ======================== 5. TẤT NOEL (hard, 4 mảnh) ========================
    {
      id: 'stocking', name: 'Tất Noel', replaces: 'Bonsai',
      story: 'Hai chị em nhà bên muốn treo một chiếc tất len đỏ cạnh cửa sổ để chờ quà Giáng sinh.',
      stageBg: '#F4E4E1', order: ['stocking_leg', 'stocking_heel', 'stocking_toe', 'stocking_cuff'],
      pieces: [
        {
          id: 'stocking_leg', name: 'Thân tất', tier: 'hard', winThreshold: 0.97,
          types: ['s', 's', 'c', 'c', 'c', 'c', 'c', 'c'],
          sol: [[0.36, 0.08], [0.80, 0.08], [0.80, 0.58], [0.70, 0.88], [0.30, 0.90], [0.07, 0.78], [0.16, 0.56], [0.38, 0.50]],
          free: [1, 2, 3, 4, 5, 6], bendFree: [2, 3],
          solBendOverride: { '1': -0.012, '7': -0.010 },
          fabric: { mat: 'knit', base: '#C8524A', light: '#E7827A', dark: '#A03A33', line: '#5A1712' },
          place: [40, 40, 240]
        },
        {
          id: 'stocking_cuff', name: 'Cổ tất', tier: 'hard', winThreshold: 0.97,
          types: ['s', 's', 'c', 'c', 'c', 'c'],
          sol: [[0.06, 0.26], [0.94, 0.26], [0.94, 0.70], [0.64, 0.74], [0.36, 0.74], [0.06, 0.70]],
          free: [1, 2, 3, 4, 5], bendFree: [2, 3, 4],
          solBendOverride: { '1': -0.020, '2': -0.060, '3': -0.060, '4': -0.060, '5': -0.020 },
          fabric: { mat: 'rib', base: '#F5EEDF', light: '#FFFFFF', dark: '#DDD2BB', line: '#6E6250' },
          place: [114, 22, 144]
        },
        {
          id: 'stocking_heel', name: 'Miếng gót', tier: 'hard', winThreshold: 0.97,
          types: ['s', 'c', 'c', 's', 'c'],
          sol: [[0.92, 0.16], [0.86, 0.66], [0.56, 0.90], [0.20, 0.86], [0.48, 0.42]],
          free: [0, 1, 2, 4], bendFree: [3, 4],
          solBendOverride: { '0': -0.030, '2': -0.030, '3': -0.040, '4': -0.040 },
          fabric: { mat: 'felt', base: '#A9C1A0', light: '#CBDDC3', dark: '#82A57C', line: '#2E4A29' },
          place: [152.8, 174.4, 76.8]
        },
        {
          id: 'stocking_toe', name: 'Miếng mũi', tier: 'hard', winThreshold: 0.97,
          types: ['s', 's', 'c', 'c', 'c'],
          sol: [[0.82, 0.14], [0.84, 0.86], [0.44, 0.86], [0.14, 0.56], [0.40, 0.22]],
          free: [1, 2, 3, 4], bendFree: [2, 3],
          solBendOverride: { '0': 0.010, '1': -0.030, '4': -0.040 },
          fabric: { mat: 'felt', base: '#A9C1A0', light: '#CBDDC3', dark: '#82A57C', line: '#2E4A29' },
          place: [54.4, 167.2, 86.4]
        }
      ],
      decorText: 'ba bông tuyết thêu trên thân tất, gân len và cúc đỏ trên cổ tất, quai treo đỏ; đường chỉ kem trên miếng gót và mũi.',
      seams: 'Thân tất dưới cùng; miếng gót và mũi đắp lên góc gót, góc mũi; cổ tất trắng phủ miệng tất.',
      decor: {
        stocking_leg: function (s) {
          var out = '';
          [[0.58, 0.40], [0.44, 0.64], [0.66, 0.70]].forEach(function (p, i) {
            var r = 0.035 + (i === 0 ? 0.01 : 0);
            out += path('M' + f(p[0] - r) + ' ' + f(p[1]) + ' L' + f(p[0] + r) + ' ' + f(p[1]) + ' M' + f(p[0]) + ' ' + f(p[1] - r) + ' L' + f(p[0]) + ' ' + f(p[1] + r) +
              ' M' + f(p[0] - r * 0.7) + ' ' + f(p[1] - r * 0.7) + ' L' + f(p[0] + r * 0.7) + ' ' + f(p[1] + r * 0.7) + ' M' + f(p[0] - r * 0.7) + ' ' + f(p[1] + r * 0.7) + ' L' + f(p[0] + r * 0.7) + ' ' + f(p[1] - r * 0.7),
              'none', '#F5EEDF', 1.8, s);
          });
          return out;
        },
        stocking_cuff: function (s) {
          var out = '';
          for (var x = 0.16; x < 0.9; x += 0.1) out += path('M' + f(x) + ' 0.32 L' + f(x) + ' 0.66', 'none', '#DDD2BB', 2.2, s);
          return out + button(0.80, 0.50, 0.07, s, '#C8524A', '#F5EEDF');
        },
        stocking_heel: function (s) { return stitch('M0.30 0.78 Q0.44 0.50 0.82 0.26', '#F5EEDF', s, 1.6); },
        stocking_toe: function (s) { return stitch('M0.72 0.22 L0.74 0.80', '#F5EEDF', s, 1.6); },
        after: {
          stocking_cuff: function (s) {
            // quai treo
            return path('M0.14 0.28 Q0.04 -0.10 0.26 -0.06 Q0.34 0.00 0.26 0.28', 'none', '#C8524A', 4.2, s);
          }
        }
      }
    },

    // ======================== 6. CÁ VOI BÔNG (hard) ========================
    {
      id: 'whale', name: 'Cá voi bông', replaces: 'Hướng dương',
      story: 'Cậu Bin sợ đi bơi; cô giáo bơi đặt tặng cậu một chú cá voi bông phun nước làm bạn.',
      stageBg: '#E2EEF2', order: ['whale_body', 'whale_belly', 'whale_fin'],
      pieces: [
        {
          id: 'whale_body', name: 'Thân cá voi', tier: 'hard', winThreshold: 0.97,
          types: ['c', 'c', 'c', 'c', 's', 's', 'c', 'c'],
          sol: [[0.20, 0.84], [0.06, 0.58], [0.26, 0.30], [0.56, 0.42], [0.76, 0.26], [0.95, 0.36], [0.80, 0.58], [0.52, 0.84]],
          free: [1, 2, 3, 4, 5, 6], bendFree: [1, 2, 6],
          solBendOverride: { '3': 0.035, '4': 0.060, '5': 0.035 },
          fabric: { mat: 'felt', base: '#6F9DB5', light: '#9DC2D4', dark: '#4F7E97', line: '#1F3F52' },
          place: [10, 70, 280]
        },
        {
          id: 'whale_belly', name: 'Bụng sọc', tier: 'hard', winThreshold: 0.97,
          types: ['s', 'c', 'c', 's', 'c', 'c'],
          sol: [[0.08, 0.40], [0.36, 0.30], [0.66, 0.36], [0.92, 0.52], [0.62, 0.74], [0.30, 0.70]],
          free: [1, 2, 3, 4, 5], bendFree: [1, 4],
          solBendOverride: { '0': -0.020, '2': -0.030, '3': -0.040, '5': -0.030 },
          fabric: { mat: 'felt', base: '#F3EADB', light: '#FFFFFF', dark: '#D8CBB4', line: '#5E5242' },
          place: [36, 196, 150]
        },
        {
          id: 'whale_fin', name: 'Vây', tier: 'hard', winThreshold: 0.97,
          types: ['s', 's', 'c', 'c', 'c'],
          sol: [[0.10, 0.34], [0.38, 0.12], [0.76, 0.56], [0.82, 0.88], [0.44, 0.70]],
          free: [1, 2, 3, 4], bendFree: [1, 4],
          solBendOverride: { '0': -0.020, '1': -0.050, '4': -0.060 },
          fabric: { mat: 'felt', base: '#5C8AA3', light: '#8DB4C8', dark: '#3F6C85', line: '#1A3546' },
          place: [127, 199, 96]
        }
      ],
      decorText: 'mắt, má hồng, miệng cười, hai đốm sáng trên lưng; ba sọc bụng; vệt sáng trên vây; tia nước thêu phun trên đầu.',
      seams: 'Thân dưới cùng; bụng sọc kem đắp dọc bụng; vây đắp lên sườn, đè mép bụng.',
      decor: {
        whale_body: function (s) {
          return dotEye(0.26, 0.56, 0.028, s) + blush(0.20, 0.66, 0.045, 0.025) + smile(0.14, 0.66, 0.03, s) +
            circle(0.44, 0.44, 0.02, '#9DC2D4') + circle(0.50, 0.40, 0.014, '#9DC2D4');
        },
        whale_belly: function (s) {
          var out = '';
          [0.40, 0.52, 0.64].forEach(function (y, i) { out += path('M' + f(0.20 + i * 0.03) + ' ' + f(y) + ' Q0.52 ' + f(y + 0.05) + ' ' + f(0.80 - i * 0.06) + ' ' + f(y + 0.02), 'none', '#D8CBB4', 2.2, s); });
          return out;
        },
        whale_fin: function (s) {
          return path('M0.30 0.30 Q0.52 0.48 0.74 0.76', 'none', '#8DB4C8', 2.0, s, ' opacity="0.8"');
        },
        after: {
          whale_body: function (s) {
            // tia nước phun trên đỉnh đầu (thêu chỉ, không phải mảnh cắt)
            var o = '';
            [[-0.10, 'M0.30 0.27 Q0.24 0.17 0.16 0.15'], [0, 'M0.32 0.26 Q0.33 0.16 0.31 0.10'], [0.1, 'M0.34 0.27 Q0.41 0.17 0.48 0.15']].forEach(function (d) { o += path(d[1], 'none', '#7FB8CC', 3.4, s); });
            return o + circle(0.16, 0.15, 0.02, '#9DD0DF') + circle(0.31, 0.10, 0.02, '#9DD0DF') + circle(0.48, 0.15, 0.02, '#9DD0DF');
          }
        }
      }
    },

    // ======================== 7. CÚ MÈO TRÊN CÀNH (hard) ========================
    {
      id: 'owl', name: 'Cú mèo trên cành', replaces: 'Dâu tây sô-cô-la',
      story: 'Thầy giáo về hưu thích đọc sách đêm khuya, nhờ tiệm may một chú cú bông đậu cành để trên giá sách.',
      stageBg: '#EFE8DA', order: ['owl_branch', 'owl_body', 'owl_face'],
      pieces: [
        {
          id: 'owl_branch', name: 'Cành cây', tier: 'hard', winThreshold: 0.97,
          types: ['c', 'c', 'c', 's', 'c', 'c', 'c', 'c', 'c'],
          sol: [[0.06, 0.54], [0.34, 0.44], [0.56, 0.42], [0.72, 0.14], [0.78, 0.40], [0.94, 0.54], [0.70, 0.62], [0.46, 0.62], [0.22, 0.67]],
          free: [1, 2, 3, 4, 5, 6, 7], bendFree: [0, 2],
          solBendOverride: { '2': 0.030, '3': 0.030 },
          fabric: { mat: 'felt', base: '#9A7458', light: '#BE9878', dark: '#7A563C', line: '#3E2614' },
          place: [10, 110, 280]
        },
        {
          id: 'owl_body', name: 'Thân cú', tier: 'hard', winThreshold: 0.97,
          types: ['s', 'c', 's', 'c', 'c', 'c', 'c'],
          sol: [[0.18, 0.10], [0.50, 0.22], [0.82, 0.10], [0.88, 0.52], [0.70, 0.88], [0.30, 0.88], [0.12, 0.52]],
          free: [1, 3, 4, 5, 6], bendFree: [0, 1, 4],
          solBendOverride: { '0': 0.020, '1': 0.020, '2': -0.040, '6': -0.040 },
          fabric: { mat: 'felt', base: '#C99A6B', light: '#E6BF95', dark: '#A77850', line: '#56351A' },
          place: [65, 89, 170]
        },
        {
          id: 'owl_face', name: 'Mặt cú', tier: 'hard', winThreshold: 0.97,
          types: ['s', 'c', 'c', 'c', 's', 'c', 'c', 'c'],
          sol: [[0.50, 0.34], [0.24, 0.16], [0.08, 0.48], [0.28, 0.80], [0.50, 0.66], [0.72, 0.80], [0.92, 0.48], [0.76, 0.16]],
          free: [1, 2, 3, 5, 6, 7], bendFree: [0, 7],
          solBendOverride: { '0': -0.030, '3': 0.020, '4': 0.020, '7': -0.030 },
          fabric: { mat: 'felt', base: '#F3E3C6', light: '#FFF6E6', dark: '#D9C29C', line: '#5E4A2A' },
          place: [90.5, 100.5, 119]
        }
      ],
      decorText: 'hai mắt tròn và mỏ cam trên mặt cú, vảy lông ngực; vân gỗ và mắt gỗ trên cành, chiếc lá non ở đầu nhánh.',
      seams: 'Cành dưới cùng; thân cú đậu lên cành; mặt cú đắp phần trên thân.',
      decor: {
        owl_branch: function (s) {
          return path('M0.18 0.56 Q0.30 0.52 0.40 0.55 M0.60 0.50 Q0.70 0.47 0.80 0.50', 'none', '#7A563C', 2.0, s) +
            ellipse(0.10, 0.55, 0.022, 0.035, '#7A563C', ' opacity="0.7"');
        },
        owl_body: function (s) {
          var out = '';
          [[0.40, 0.70], [0.60, 0.70], [0.50, 0.80], [0.30, 0.80], [0.70, 0.80]].forEach(function (p) {
            out += path('M' + f(p[0] - 0.06) + ' ' + f(p[1]) + ' Q' + f(p[0]) + ' ' + f(p[1] + 0.07) + ' ' + f(p[0] + 0.06) + ' ' + f(p[1]), 'none', '#A77850', 2.0, s);
          });
          return out;
        },
        owl_face: function (s) {
          return circle(0.30, 0.46, 0.13, '#FFFFFF', ' stroke="#D9C29C" stroke-width="' + sw(1.6, s) + '"') +
            circle(0.70, 0.46, 0.13, '#FFFFFF', ' stroke="#D9C29C" stroke-width="' + sw(1.6, s) + '"') +
            dotEye(0.32, 0.47, 0.06, s) + dotEye(0.68, 0.47, 0.06, s) +
            path('M0.45 0.58 L0.55 0.58 L0.50 0.70 Z', '#E9A33E', INK, 1.4, s);
        },
        after: {
          owl_branch: function (s) {
            // lá non trên nhánh con
            return path('M0.72 0.15 Q0.86 0.00 0.96 0.10 Q0.84 0.22 0.72 0.15 Z', '#8DBA7B', INK, 1.6, s);
          }
        }
      }
    }
  ];

  // Sinh toạ độ cho các hình đều (sao, hoa) để giữ đối xứng chính xác.
  PRODUCTS.forEach(function (p) {
    p.pieces.forEach(function (pc) {
      if (pc.star) {
        var st = pc.star, pts = [];
        for (var i = 0; i < 10; i++) {
          var a = -Math.PI / 2 + i * Math.PI / 5, rr = i % 2 === 0 ? st.R : st.r;
          pts.push([+(st.cx + Math.cos(a) * rr).toFixed(4), +(st.cy + Math.sin(a) * rr).toFixed(4)]);
        }
        pc.sol = pts;
      }
      if (pc.flower) {
        var fl = pc.flower, pp = [], ov = {};
        for (var k = 0; k < fl.petals; k++) {
          var b = -Math.PI / 2 + Math.PI / fl.petals + k * 2 * Math.PI / fl.petals;
          pp.push([+(fl.cx + Math.cos(b) * fl.r).toFixed(4), +(fl.cy + Math.sin(b) * fl.r).toFixed(4)]);
          ov[String(k)] = fl.bulge;
        }
        pc.sol = pp; pc.solBendOverride = ov;
      }
    });
  });

  module.exports = { PRODUCTS: PRODUCTS };
})();
