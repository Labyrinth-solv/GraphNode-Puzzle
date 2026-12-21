/* Ngưỡng thắng (winThreshold) là số người dùng chỉnh tay trên bản web và chốt 2026-11-06 / 2026-11-07.
   Dữ liệu màn: tier = độ khó (easy, medium, hard, hell), free = node kéo được; startgen.js sinh vị trí đầu theo tier
   và khóa các node còn lại ở đúng lời giải (trường start, locked, startX bên dưới chỉ là giá trị dự phòng).
   Dữ liệu màn: mỗi sản phẩm gồm 2–3 mảnh. Toạ độ chuẩn hóa 0–1 theo khung vải, trục dọc hướng xuống. */
// fabric: vải hướng D (màu thật, vân theo chất liệu: knit len đan, felt nỉ, rib len gân), chốt 2026-11-09; pattern giữ làm dự phòng.
// deep: bảng màu đậm kiểu tranh tô màu để so (2026-11-11, đang thử, số tự đặt): nền tông trung bình, tông tối đậm hẳn và lệch sắc, line là màu viền thẫm của chính mảnh.
// Màu tươi sáng (2026-11-11): bảng màu đã duyệt ở web-v2 mục 20, nền bão hòa, tông sáng gần trắng, tông tối không xỉn.
(function (root) {
  var LEVELS = [
    {
      // Màn 1 - Mảnh 1 (index 0): Viên kem
      id: 'scoop', name: 'Viên kem', winThreshold: 0.94, tier: 'easy', free: [0, 1, 3, 5],
      pattern: { kind: 'sprinkles', base: '#A9C4D6', deep: '#86A9C0', accent: '#FFFFFF' },
      fabric: { mat: 'felt', base: '#FF7B9B', light: '#FFAEC0', dark: '#E05878', deep: { base: '#F2557E', light: '#FF97B0', dark: '#C42E5C', line: '#8A1F42' } },
      types: ['c', 'c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6], inner: [], locked: [2],
      sol:   [[0.12, 0.60], [0.20, 0.30], [0.50, 0.14], [0.80, 0.30], [0.88, 0.60], [0.64, 0.73], [0.38, 0.65]],
      start: [[0.060, 0.832], [0.200, 0.300], [0.500, 0.140], [0.488, 0.405], [0.880, 0.600], [0.846, 0.921], [0.380, 0.650]]
    },
    {
      // Màn 1 - Mảnh 2 (index 1): Ốc quế
      id: 'cone', name: 'Ốc quế', winThreshold: 0.94, tier: 'easy', free: [0, 1],
      pattern: { kind: 'waffle', base: '#E4BC80', deep: '#D6A35C', accent: '#B98446' },
      fabric: { mat: 'felt', base: '#E2A855', light: '#F5C880', dark: '#C48A35', detail: 'waffle', deep: { base: '#E0943A', light: '#F5B867', dark: '#B06A1E', line: '#6E3F0E' } },
      types: ['s', 's', 's'],
      ring: [0, 1, 2], inner: [], locked: [2],
      sol:   [[0.20, 0.16], [0.80, 0.16], [0.50, 0.90]],
      start: [[0.34, 0.42], [0.72, 0.62], [0.50, 0.90]]
    },
    {
      // Màn 2 - Mảnh 1 (index 2): Đế bánh cupcake (từ IconCupcakeHeart.png Color Page)
      id: 'cupcake_base', name: 'Đế bánh', winThreshold: 0.94, tier: 'medium',
      free: [0, 2, 3, 5], bendFree: [],
      solBendOverride: { '2': 0, '3': -0.008, '4': -0.008, '5': 0 },
      pattern: { kind: 'rib', base: '#D858A8', deep: '#B8368B', accent: '#F79AD5' },
      fabric: {
        mat: 'felt', base: '#DC329E', light: '#F474C4', dark: '#A61E76', line: '#5E0C3E',
        deep: { base: '#D62898', light: '#F068BE', dark: '#961264', line: '#5E0C3E' }
      },
      types: ['s', 's', 's', 'c', 'c', 's'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [1, 4],
      sol:   [[0.162, 0.333], [0.500, 0.342], [0.838, 0.333], [0.754, 0.630], [0.500, 0.640], [0.246, 0.630]],
      start: [[0.280, 0.560], [0.500, 0.342], [0.720, 0.560], [0.790, 0.780], [0.500, 0.640], [0.210, 0.780]]
    },
    {
      // Màn 2 - Mảnh 2 (index 3): Kem bánh cupcake (từ IconCupcakeHeart.png Color Page)
      id: 'cupcake_frosting', name: 'Kem bánh', winThreshold: 0.94, tier: 'medium',
      free: [0, 2, 4, 5], bendFree: [0, 2],
      solBendOverride: { '0': -0.050, '1': -0.019, '2': -0.062, '3': -0.039, '4': 0.015, '5': -0.017 },
      pattern: { kind: 'dots', base: '#F4A262', deep: '#DB7B3E', accent: '#FFD4A4' },
      fabric: {
        mat: 'felt', base: '#FA9A56', light: '#FFC58C', dark: '#CF6B2E', line: '#7A3310',
        deep: { base: '#FA9654', light: '#FFC284', dark: '#C86026', line: '#7A3310' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [1, 3],
      sol: [
        [0.090, 0.597], [0.295, 0.365], [0.546, 0.384],
        [0.910, 0.561], [0.632, 0.625], [0.340, 0.620]
      ],
      start: [
        [0.060, 0.290], [0.295, 0.365], [0.321, 0.138],
        [0.910, 0.561], [0.372, 0.786], [0.527, 0.940]
      ]
    },
    {
      // Màn 2 - Mảnh 3 (index 4): Trái tim đỏ (từ IconCupcakeHeart.png Color Page)
      id: 'cupcake_heart', name: 'Trái tim', winThreshold: 0.94, tier: 'medium',
      free: [0, 1, 2, 3], bendFree: [1, 4],
      solBendOverride: { '0': -0.0825, '1': -0.042, '2': -0.042, '3': -0.048, '4': -0.072, '5': -0.093 },
      pattern: { kind: 'dots', base: '#E43A40', deep: '#BC1C22', accent: '#FF8A8E' },
      fabric: {
        mat: 'felt', base: '#EA242B', light: '#FF6A70', dark: '#B40E15', line: '#68060C',
        deep: { base: '#E61E24', light: '#FF5E66', dark: '#AC0A12', line: '#68060C' }
      },
      types: ['s', 'c', 'c', 'c', 'c', 's'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [4, 5],
      sol: [
        [0.608, 0.358], [0.890, 0.371], [0.854, 0.736],
        [0.254, 0.885], [0.110, 0.476], [0.306, 0.110]
      ],
      start: [
        [0.365, 0.307], [0.606, 0.438], [0.940, 0.650],
        [0.622, 0.783], [0.110, 0.476], [0.306, 0.110]
      ]
    },
    {
      // Màn 3 - Mảnh 1 (index 5): Thân vịt vàng (từ ICON-duck.png Color Page)
      id: 'duck_body', name: 'Thân vịt', winThreshold: 0.94, tier: 'medium',
      free: [0, 2, 3, 4, 5], bendFree: [3, 4],
      solBendOverride: { '0': 0.042, '1': -0.005, '2': -0.028, '3': -0.029, '4': 0.0, '5': -0.040 },
      pattern: { kind: 'dots', base: '#EACC3A', deep: '#CFA61A', accent: '#FFF2A0' },
      fabric: {
        mat: 'felt', base: '#F5D61E', light: '#FFED66', dark: '#C89E0E', line: '#705204',
        deep: { base: '#F2D218', light: '#FFE95C', dark: '#BE9408', line: '#705204' }
      },
      types: ['c', 's', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [1],
      sol: [
        [0.070, 0.427], [0.361, 0.420], [0.710, 0.285],
        [0.907, 0.629], [0.482, 0.713], [0.108, 0.675]
      ],
      start: [
        [0.184, 0.803], [0.361, 0.420], [0.424, 0.060],
        [0.940, 0.469], [0.775, 0.940], [0.482, 0.771]
      ]
    },
    {
      // Màn 3 - Mảnh 2 (index 6): Đầu & mỏ vịt (từ ICON-duck.png Color Page)
      id: 'duck_head', name: 'Đầu vịt', winThreshold: 0.94, tier: 'medium',
      free: [1, 3, 4, 5], bendFree: [1, 2],
      solBendOverride: { '0': -0.045, '1': -0.087, '2': -0.096, '3': 0.020, '4': -0.044, '5': -0.052 },
      pattern: { kind: 'dots', base: '#EED246', deep: '#D2AA1C', accent: '#FFF4A8' },
      fabric: {
        mat: 'felt', base: '#F5D61E', light: '#FFED66', dark: '#C89E0E', line: '#705204',
        deep: { base: '#F2D218', light: '#FFE95C', dark: '#BE9408', line: '#705204' }
      },
      types: ['c', 'c', 'c', 's', 's', 'c'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [0, 2],
      sol: [
        [0.384, 0.780], [0.150, 0.460], [0.396, 0.160],
        [0.720, 0.360], [0.904, 0.570], [0.626, 0.680]
      ],
      start: [
        [0.384, 0.780], [0.060, 0.284], [0.396, 0.160],
        [0.331, 0.527], [0.940, 0.553], [0.521, 0.371]
      ]
    },
    {
      // Màn 3 - Mảnh 3 (index 7): Sóng nước xanh (từ ICON-duck.png Color Page, gợn sóng bo tròn nằm gọn vòng tròn sân khấu)
      id: 'duck_waves', name: 'Sóng nước', winThreshold: 0.92, tier: 'medium',
      free: [1, 2, 4, 5], bendFree: [0, 1],
      solBendOverride: { '0': -0.048, '1': -0.054, '2': -0.048, '3': -0.028, '4': -0.022, '5': -0.028 },
      pattern: { kind: 'rib', base: '#2C64B8', deep: '#124698', accent: '#6CA2EC' },
      fabric: {
        mat: 'felt', base: '#124AA8', light: '#4482DE', dark: '#08327A', line: '#041C48',
        deep: { base: '#0C46A4', light: '#3A7AD8', dark: '#062C6E', line: '#041C48' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [0, 3],
      sol: [
        [0.065, 0.470], [0.355, 0.460], [0.645, 0.460],
        [0.935, 0.470], [0.780, 0.675], [0.220, 0.675]
      ],
      start: [
        [0.065, 0.470], [0.359, 0.086], [0.307, 0.400],
        [0.935, 0.470], [0.565, 0.494], [0.412, 0.855]
      ]
    },
    // --- Màn 4 (indices 8..10): Cây nấm đỏ Color Page (từ ICON-mushroom.png, tách 3 mảnh ghép khít viền gốc) ---
    {
      id: 'mushroom_stem',
      name: 'Thân nấm',
      winThreshold: 0.95,
      tier: 'medium',
      free: [1, 2, 4, 5],
      bendFree: [3],
      solBendOverride: { '2': -0.068, '3': -0.150, '4': -0.065 },
      pattern: { kind: 'rib', base: '#EFE0AC', deep: '#C8B892', accent: '#FAF2D4' },
      fabric: {
        mat: 'knit', base: '#EFE0AC', light: '#FAF0CC', dark: '#BCAC88', line: '#3F3426',
        deep: { base: '#E3D19B', light: '#F8ECBE', dark: '#AE9D78', line: '#362B1F' }
      },
      types: ['s', 's', 'c', 's', 's', 'c'],
      ring: [0, 1, 2, 3, 4, 5],
      inner: [],
      locked: [0, 3],
      sol: [
        [0.160, 0.150], [0.840, 0.150], [0.850, 0.495],
        [0.840, 0.780], [0.160, 0.780], [0.145, 0.490]
      ],
      start: [
        [0.160, 0.150], [0.735, 0.060], [0.516, 0.506],
        [0.840, 0.780], [0.159, 0.511], [0.237, 0.845]
      ]
    },
    {
      id: 'mushroom_cap',
      name: 'Mũ nấm đỏ',
      winThreshold: 0.95,
      tier: 'medium',
      free: [1, 2, 4],
      bendFree: [2],
      solBendOverride: { '0': -0.057, '1': -0.034, '2': -0.110, '3': -0.028, '4': -0.057 },
      pattern: { kind: 'dots', base: '#F4141C', deep: '#BC040C', accent: '#FFFFFF' },
      fabric: {
        mat: 'felt', base: '#F2141E', light: '#FF565E', dark: '#BC040C', line: '#2E1114',
        deep: { base: '#EA121C', light: '#FF4E56', dark: '#A6040A', line: '#290D10' }
      },
      types: ['c', 'c', 's', 's', 'c'],
      ring: [0, 1, 2, 3, 4],
      inner: [],
      locked: [0, 3],
      sol: [
        [0.500, 0.225], [0.860, 0.415], [0.915, 0.670], [0.095, 0.670], [0.140, 0.415]
      ],
      start: [
        [0.500, 0.225], [0.940, 0.599], [0.593, 0.681], [0.095, 0.670], [0.375, 0.618]
      ]
    },
    {
      id: 'mushroom_grass',
      name: 'Cụm cỏ',
      winThreshold: 0.94,
      tier: 'medium',
      free: [0, 2, 3],
      bendFree: [2],
      solBendOverride: { '0': -0.015, '1': -0.064, '2': -0.210, '3': -0.067, '4': -0.015 },
      pattern: { kind: 'stripes', base: '#34AC3A', deep: '#248828', accent: '#62D468' },
      fabric: {
        mat: 'flat', base: '#36AC3E', light: '#5AD060', dark: '#228426', line: '#1D331B',
        deep: { base: '#2FA236', light: '#54CA5A', dark: '#1D7822', line: '#182C16' }
      },
      types: ['s', 's', 's', 's', 's'],
      ring: [0, 1, 2, 3, 4],
      inner: [],
      locked: [1, 4],
      sol: [
        [0.500, 0.310], [0.665, 0.500], [0.915, 0.450], [0.085, 0.450], [0.335, 0.505]
      ],
      start: [
        [0.453, 0.060], [0.665, 0.500], [0.537, 0.271], [0.216, 0.188], [0.335, 0.505]
      ]
    },
    // --- Màn 5 (indices 11..13): Hạt dẻ & Lá sồi Color Page (từ ICON-acorn.png & acorn.json, tách 3 mảnh khít viền gốc) ---
    {
      id: 'oak_leaf',
      name: 'Lá sồi',
      winThreshold: 0.94,
      tier: 'medium',
      free: [1, 3, 4, 6, 7],
      bendFree: [0, 2],
      solBendOverride: {
        '0': 0.024, '1': -0.012, '2': -0.035, '3': 0.002,
        '4': 0.028, '5': -0.028, '6': -0.046, '7': 0.022
      },
      pattern: { kind: 'stripes', base: '#4FA10D', deep: '#3A7C00', accent: '#72C228' },
      fabric: {
        mat: 'felt', base: '#4FA10D', light: '#74C42C', dark: '#3A7C00', line: '#1D3E04',
        deep: { base: '#47940A', light: '#68B624', dark: '#326A00', line: '#183403' }
      },
      types: ['c', 's', 'c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7],
      inner: [],
      locked: [0, 2, 5],
      sol: [
        [0.420, 0.060], [0.864, 0.094], [0.800, 0.316], [0.566, 0.874],
        [0.244, 0.910], [0.084, 0.634], [0.240, 0.470], [0.180, 0.260]
      ],
      start: [
        [0.420, 0.060], [0.610, 0.128], [0.800, 0.316], [0.337, 0.588],
        [0.073, 0.940], [0.084, 0.634], [0.588, 0.731], [0.060, 0.300]
      ]
    },
    {
      id: 'acorn_nut',
      name: 'Hạt dẻ',
      winThreshold: 0.95,
      tier: 'medium',
      free: [1, 2, 4, 5],
      bendFree: [1, 2],
      solBendOverride: { '0': -0.045, '1': -0.063, '2': -0.047, '3': -0.045, '4': -0.025, '5': -0.023 },
      pattern: { kind: 'rib', base: '#EA8F2C', deep: '#CE6B08', accent: '#FAB86E' },
      fabric: {
        mat: 'felt', base: '#EA8F2C', light: '#FAB86E', dark: '#CE6B08', line: '#5A2A04',
        deep: { base: '#DE8220', light: '#F7AF60', dark: '#B85D06', line: '#4E2302' }
      },
      types: ['c', 'c', 'c', 'c', 's', 'c'],
      ring: [0, 1, 2, 3, 4, 5],
      inner: [],
      locked: [0, 3],
      sol: [
        [0.500, 0.123], [0.890, 0.417], [0.700, 0.820],
        [0.308, 0.815], [0.090, 0.528], [0.148, 0.215]
      ],
      start: [
        [0.500, 0.123], [0.522, 0.540], [0.882, 0.696],
        [0.308, 0.815], [0.060, 0.131], [0.079, 0.589]
      ]
    },
    {
      id: 'acorn_cap',
      name: 'Mũ hạt dẻ',
      winThreshold: 0.94,
      tier: 'medium',
      free: [1, 3, 4, 5, 6],
      bendFree: [4, 5],
      solBendOverride: {
        '0': 0.060, '1': 0.045, '2': -0.025, '3': -0.032,
        '4': -0.026, '5': -0.012, '6': -0.105
      },
      pattern: { kind: 'knit', base: '#9C3910', deep: '#752B0A', accent: '#C25624' },
      fabric: {
        mat: 'knit', base: '#9C3910', light: '#BE5422', dark: '#752B0A', line: '#3F1604',
        deep: { base: '#90330D', light: '#B44B1B', dark: '#652407', line: '#361203' }
      },
      types: ['c', 's', 'c', 'c', 's', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6],
      inner: [],
      locked: [0, 2],
      sol: [
        [0.380, 0.230], [0.690, 0.100], [0.745, 0.345], [0.940, 0.555],
        [0.775, 0.770], [0.460, 0.510], [0.090, 0.480]
      ],
      start: [
        [0.380, 0.230], [0.940, 0.060], [0.745, 0.345], [0.940, 0.437],
        [0.489, 0.551], [0.124, 0.599], [0.391, 0.726]
      ]
    },
    // --- Màn 6 (indices 14..16): Hoa hướng dương Color Page (từ IconSunflower.png & sunflower.json, tách 3 mảnh ghép khít viền gốc) [Hard] ---
    {
      id: 'sunflower_leaves',
      name: 'Đôi lá xanh',
      winThreshold: 0.97,
      tier: 'hard',
      free: [0, 1, 2, 3, 4, 6, 7],
      bendFree: [2, 7],
      solBendOverride: {
        '0': -0.0239, '1': -0.0067, '2': -0.0859, '3': -0.0124,
        '4': 0.0611,  '5': 0.0048,  '6': -0.0162, '7': -0.0783
      },
      pattern: { kind: 'stripes', base: '#129A38', deep: '#067626', accent: '#48C858' },
      fabric: {
        mat: 'felt', base: '#129A38', light: '#4AC858', dark: '#067626', line: '#0A3314',
        deep: { base: '#0E8C30', light: '#3EB84A', dark: '#04641E', line: '#07280E' }
      },
      types: ['s', 's', 's', 'c', 'c', 'c', 'c', 's'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7],
      inner: [],
      locked: [5],
      sol: [
        [0.1806, 0.3776], [0.4385, 0.3867], [0.8348, 0.4158], [0.9017, 0.7567],
        [0.6328, 0.6880], [0.4557, 0.5907], [0.3160, 0.7405], [0.0804, 0.7500]
      ],
      start: [
        [0.555, 0.216], [0.440, 0.390], [0.718, 0.091], [0.925, 0.767],
        [0.702, 0.940], [0.458, 0.590], [0.334, 0.940], [0.065, 0.760]
      ]
    },
    {
      id: 'sunflower_petals',
      name: 'Vòng cánh hoa',
      winThreshold: 0.97,
      tier: 'hard',
      gen: { edge: 0.08, tries: 4000 },
      free: [0, 2, 3, 4, 5, 6, 7],
      bendFree: [3, 5],
      solBendOverride: {
        '0': -0.1448, '1': -0.1514, '2': -0.1514, '3': -0.1601,
        '4': -0.1448, '5': -0.1557, '6': -0.1404, '7': -0.1514
      },
      pattern: { kind: 'rib', base: '#FFD030', deep: '#F29A18', accent: '#FFF08A' },
      fabric: {
        mat: 'felt', base: '#FFD030', light: '#FFEE7A', dark: '#F29A18', line: '#6E3C06',
        deep: { base: '#F7C21E', light: '#FFE45E', dark: '#DD840E', line: '#5B3004' }
      },
      types: ['s', 's', 's', 's', 's', 's', 's', 's'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7],
      inner: [],
      locked: [1],
      sol: [
        [0.3792, 0.1803], [0.6127, 0.1737], [0.8130, 0.3482], [0.8046, 0.6158],
        [0.6119, 0.8326], [0.3767, 0.8135], [0.1822, 0.6108], [0.1781, 0.3723]
      ],
      start: [
        [0.507, 0.353], [0.641, 0.105], [0.788, 0.601], [0.900, 0.920],
        [0.697, 0.940], [0.357, 0.875], [0.060, 0.745], [0.060, 0.087]
      ]
    },
    {
      id: 'sunflower_center',
      name: 'Nhụy hoa',
      winThreshold: 0.97,
      tier: 'hard',
      free: [0, 2, 3, 4, 5],
      bendFree: [0, 1, 2, 3, 4],
      solBendOverride: {
        '0': -0.048, '1': -0.048, '2': -0.048,
        '3': -0.048, '4': -0.048, '5': -0.048
      },
      pattern: { kind: 'dots', base: '#9A2E1A', deep: '#6A190C', accent: '#C65638' },
      fabric: {
        mat: 'knit', base: '#9A2E1A', light: '#BE4A30', dark: '#6A190C', line: '#3E0C05',
        deep: { base: '#8B2614', light: '#B04028', dark: '#591408', line: '#330903' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5],
      inner: [],
      locked: [1],
      sol: [
        [0.499, 0.218], [0.760, 0.360], [0.760, 0.642],
        [0.499, 0.783], [0.239, 0.642], [0.239, 0.360]
      ],
      start: [
        [0.300, 0.122], [0.760, 0.360], [0.940, 0.681],
        [0.499, 0.783], [0.421, 0.439], [0.060, 0.167]
      ]
    },
    // ======================== MÀN 7: CHẬU CÂY BONSAI ========================
    { // 17 - Chậu gốm (Bonsai) [Hard]
      id: 'bonsai_pot', name: 'Chậu gốm', winThreshold: 0.97, tier: 'hard',
      free: [0, 2, 3, 4], bendFree: [2, 4],
      solBendOverride: { '2': -0.048, '3': -0.015, '4': -0.042 },
      pattern: { kind: 'rib', base: '#FFCF6C', deep: '#DEAC39', accent: '#FFE69E' },
      fabric: {
        mat: 'felt', base: '#FFCF6C', light: '#FFE69E', dark: '#C89222', line: '#5E3E08',
        deep: { base: '#F0BC4E', light: '#FFDA7A', dark: '#AE7D18', line: '#4E3205' }
      },
      types: ['s', 's', 's', 'c', 'c'], ring: [0, 1, 2, 3, 4], inner: [], locked: [1],
      sol: [
        [0.070, 0.390], [0.537, 0.405], [0.930, 0.395],
        [0.750, 0.615], [0.240, 0.615]
      ],
      start: [
        [0.060, 0.060], [0.537, 0.405], [0.940, 0.652],
        [0.940, 0.940], [0.136, 0.874]
      ]
    },
    { // 18 - Thân gỗ (Bonsai) [Hard]
      id: 'bonsai_trunk', name: 'Thân gỗ', winThreshold: 0.97, tier: 'hard',
      free: [0, 1, 2, 3, 4, 5, 7], bendFree: [3, 4],
      solBendOverride: { '0': -0.006, '1': -0.005, '2': -0.063, '3': 0.045, '4': 0.062, '5': 0, '6': 0.002, '7': -0.008 },
      pattern: { kind: 'stripes', base: '#BD6B4A', deep: '#924426', accent: '#D88B68' },
      fabric: {
        mat: 'felt', base: '#BD6B4A', light: '#D88B68', dark: '#8C3F21', line: '#4A1E0C',
        deep: { base: '#AB5B3B', light: '#CA7A58', dark: '#773318', line: '#3C1709' }
      },
      types: ['c', 's', 's', 's', 'c', 's', 's', 'c'], ring: [0, 1, 2, 3, 4, 5, 6, 7], inner: [], locked: [6],
      sol: [
        [0.180, 0.120], [0.525, 0.335], [0.695, 0.180], [0.930, 0.200],
        [0.650, 0.570], [0.680, 0.890], [0.130, 0.890], [0.335, 0.440]
      ],
      start: [
        [0.060, 0.177], [0.234, 0.574], [0.695, 0.180], [0.884, 0.060],
        [0.438, 0.380], [0.637, 0.940], [0.130, 0.890], [0.717, 0.435]
      ]
    },
    { // 19 - Cụm rêu (Bonsai) [Hard]
      id: 'bonsai_moss', name: 'Cụm rêu', winThreshold: 0.97, tier: 'hard',
      free: [1, 2, 3, 4], bendFree: [0, 1, 2, 4],
      solBendOverride: { '0': -0.0554, '1': -0.0952, '2': -0.0654, '3': 0.010, '4': -0.0466 },
      pattern: { kind: 'dots', base: '#4EA832', deep: '#357D1B', accent: '#7AD456' },
      fabric: {
        mat: 'knit', base: '#4EA832', light: '#7AD456', dark: '#2E7217', line: '#123A07',
        deep: { base: '#429527', light: '#6BC247', dark: '#245F11', line: '#0E2E05' }
      },
      types: ['s', 'c', 'c', 's', 's'], ring: [0, 1, 2, 3, 4], inner: [], locked: [0],
      sol: [
        [0.083, 0.611], [0.390, 0.415], [0.720, 0.472],
        [0.926, 0.673], [0.531, 0.650]
      ],
      start: [
        [0.083, 0.611], [0.621, 0.474], [0.940, 0.408],
        [0.926, 0.673], [0.312, 0.820]
      ]
    },
    { // 20 - Tán lá (Bonsai) [Hard]
      id: 'bonsai_canopy', name: 'Tán lá', winThreshold: 0.97, tier: 'hard',
      free: [1, 2, 3, 4, 5], bendFree: [4],
      solBendOverride: { '0': 0.0322, '1': -0.005, '2': -0.047, '3': -0.0044, '4': -0.080, '5': -0.005 },
      pattern: { kind: 'dots', base: '#6BBD5A', deep: '#41A428', accent: '#9AE084' },
      fabric: {
        mat: 'felt', base: '#6BBD5A', light: '#9AE084', dark: '#399222', line: '#174B0D',
        deep: { base: '#59AC48', light: '#88D472', dark: '#2E7C19', line: '#123D09' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c'], ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [0],
      sol: [
        [0.242, 0.350], [0.491, 0.310], [0.842, 0.430],
        [0.890, 0.690], [0.337, 0.708], [0.073, 0.572]
      ],
      start: [
        [0.242, 0.350], [0.580, 0.648], [0.940, 0.246],
        [0.940, 0.539], [0.337, 0.708], [0.060, 0.534]
      ]
    },
    {
      // Màn 8 - Mảnh 1 (index 21): Quả dâu tây chín đỏ (từ IconStrawberry.png Color Page) [Hard]
      id: 'strawberry_berry', name: 'Quả dâu', product: 'strawberry', winThreshold: 0.97, tier: 'hard',
      free: [0, 1, 2, 3, 5], bendFree: [1, 2, 3, 4], seed: 1,
      solBendOverride: { '0': -0.0461, '1': -0.0250, '2': -0.0360, '3': -0.0392, '4': -0.0732, '5': 0.0122 },
      pattern: { kind: 'dots', base: '#FF152D', deep: '#B80014', accent: '#FF465E' },
      fabric: {
        mat: 'felt', base: '#FF152D', light: '#DA0015', dark: '#B80014', line: '#5E0610',
        deep: { base: '#FA122B', light: '#DC0016', dark: '#B40014', line: '#5E0610' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [4],
      sol: [
        [0.136, 0.280], [0.379, 0.160], [0.712, 0.362],
        [0.861, 0.618], [0.451, 0.815], [0.086, 0.684]
      ],
      start: [
        [0.274, 0.497], [0.640, 0.139], [0.905, 0.560],
        [0.940, 0.940], [0.451, 0.815], [0.086, 0.684]
      ]
    },
    {
      // Màn 8 - Mảnh 2 (index 22): Đài lá xanh (từ IconStrawberry.png Color Page) [Hard]
      id: 'strawberry_leaves', name: 'Đài lá', product: 'strawberry', winThreshold: 0.97, tier: 'hard',
      free: [0, 2, 3, 4, 5], bendFree: [0, 4, 5], seed: 1,
      solBendOverride: { '0': 0.0290, '1': 0.0155, '2': 0.0200, '3': 0.0308, '4': 0.0240, '5': 0.0348 },
      pattern: { kind: 'rib', base: '#009C00', deep: '#007200', accent: '#54DC42' },
      fabric: {
        mat: 'felt', base: '#009E00', light: '#48D438', dark: '#007200', line: '#063C06',
        deep: { base: '#029A02', light: '#4CD63C', dark: '#006E00', line: '#063C06' }
      },
      types: ['s', 'c', 's', 'c', 's', 'c'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [1],
      sol: [
        [0.634, 0.112], [0.515, 0.378], [0.246, 0.465],
        [0.488, 0.643], [0.452, 0.883], [0.765, 0.605]
      ],
      start: [
        [0.634, 0.112], [0.515, 0.378], [0.271, 0.253],
        [0.804, 0.689], [0.301, 0.940], [0.743, 0.394]
      ]
    },
    {
      // Màn 8 - Mảnh 3 (index 23): Lớp sô-cô-la tan chảy (từ IconStrawberry.png Color Page) [Hard]
      id: 'strawberry_choc', name: 'Sô-cô-la', product: 'strawberry', winThreshold: 0.97, tier: 'hard',
      free: [0, 1, 2, 4, 5, 6, 7], bendFree: [0], seed: 1,
      solBendOverride: { '0': -0.0280, '1': -0.0380, '2': -0.0060, '3': -0.0160, '4': -0.0160, '6': 0.0060, '7': -0.0280 },
      pattern: { kind: 'dots', base: '#541817', deep: '#350D0D', accent: '#7D3A33' },
      fabric: {
        mat: 'felt', base: '#541817', light: '#360808', dark: '#350D0D', line: '#1E0707',
        deep: { base: '#521716', light: '#340808', dark: '#330C0C', line: '#1E0707' }
      },
      types: ['c', 'c', 'c', 'c', 's', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7], inner: [], locked: [3],
      sol: [
        [0.356, 0.058], [0.608, 0.258], [0.696, 0.488], [0.520, 0.954],
        [0.456, 0.624], [0.336, 0.840], [0.280, 0.496], [0.320, 0.282]
      ],
      start: [
        [0.592, 0.162], [0.850, 0.207], [0.696, 0.488], [0.520, 0.954],
        [0.373, 0.379], [0.189, 0.940], [0.060, 0.547], [0.060, 0.121]
      ]
    },
    // ── 24. Mèo trong hộp — Chiếc hộp (Hell) ───────────────────────────────
    {
      id: 'catbox_box', name: 'Chiếc hộp', product: 'catbox',
      winThreshold: 0.98, tier: 'hell',
      free: [0, 1, 3, 4, 5, 6, 7, 9],
      bendFree: [0, 1, 2, 4, 6, 8],
      seed: 101,
      solBendOverride: { '0': 0.045, '1': -0.028, '2': 0.045, '3': -0.008, '4': -0.029, '5': -0.022, '6': -0.029, '7': -0.020, '8': -0.029, '9': -0.008 },
      pattern: { kind: 'dots', base: '#1FABD4', deep: '#08A4C5', accent: '#4CD2F2' },
      fabric: {
        mat: 'felt', base: '#1FABD4', light: '#31BDE6', dark: '#08A4C5', line: '#0B5E73',
        deep: { base: '#19A0C9', light: '#2BB2DC', dark: '#088EAD', line: '#084D5E' }
      },
      types: ['s', 'c', 'c', 's', 'c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9], inner: [], locked: [2, 8],
      sol: [
        [0.09, 0.22], [0.37, 0.34], [0.65, 0.32], [0.92, 0.22], [0.95, 0.52],
        [0.90, 0.81], [0.66, 0.92], [0.35, 0.92], [0.11, 0.81], [0.07, 0.50]
      ],
      start: [
        [0.321, 0.634], [0.845, 0.598], [0.650, 0.320], [0.827, 0.873], [0.279, 0.096],
        [0.529, 0.544], [0.185, 0.293], [0.888, 0.153], [0.110, 0.810], [0.676, 0.108]
      ]
    },
    // ── 25. Mèo trong hộp — Thân mèo (Hell) ────────────────────────────────
    {
      id: 'catbox_body', name: 'Thân mèo', product: 'catbox',
      winThreshold: 0.98, tier: 'hell',
      free: [0, 1, 3, 4, 5, 6, 8, 9],
      bendFree: [0, 2, 3, 5, 6, 8],
      seed: 202,
      solBendOverride: { '0': -0.029, '2': -0.032, '3': -0.030, '5': -0.032, '6': -0.032, '8': -0.030 },
      pattern: { kind: 'dots', base: '#FFA431', deep: '#D3781D', accent: '#FFB95A' },
      fabric: {
        mat: 'felt', base: '#FFA431', light: '#EE8B20', dark: '#D3781D', line: '#7B2807',
        deep: { base: '#F59B29', light: '#E3821A', dark: '#C76E15', line: '#6A2105' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9], inner: [], locked: [2, 7],
      sol: [
        [0.21, 0.13], [0.50, 0.07], [0.79, 0.13], [0.92, 0.40], [0.95, 0.71],
        [0.82, 0.90], [0.50, 0.94], [0.18, 0.90], [0.06, 0.71], [0.09, 0.40]
      ],
      start: [
        [0.652, 0.297], [0.571, 0.832], [0.790, 0.130], [0.358, 0.520], [0.088, 0.548],
        [0.864, 0.429], [0.206, 0.376], [0.180, 0.900], [0.102, 0.068], [0.605, 0.498]
      ]
    },
    // ── 26. Mèo trong hộp — Đầu mèo (Hell) ─────────────────────────────────
    {
      id: 'catbox_head', name: 'Đầu mèo', product: 'catbox',
      winThreshold: 0.98, tier: 'hell',
      free: [1, 2, 3, 4, 6, 7, 8, 9],
      bendFree: [0, 1, 3, 4, 7, 8],
      seed: 303,
      solBendOverride: { '0': 0.032, '1': 0.032, '2': -0.020, '3': -0.029, '4': -0.031, '7': -0.029, '8': -0.029, '9': -0.020 },
      pattern: { kind: 'dots', base: '#FFA431', deep: '#E0841D', accent: '#FFB95A' },
      fabric: {
        mat: 'felt', base: '#FFA431', light: '#EE8B20', dark: '#D3781D', line: '#7B2807',
        deep: { base: '#F59B29', light: '#E3821A', dark: '#C76E15', line: '#6A2105' }
      },
      types: ['s', 'c', 's', 'c', 'c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9], inner: [], locked: [0, 5],
      sol: [
        [0.24, 0.06], [0.50, 0.18], [0.76, 0.06], [0.89, 0.35], [0.94, 0.64],
        [0.73, 0.88], [0.49, 0.92], [0.26, 0.87], [0.06, 0.63], [0.11, 0.34]
      ],
      start: [
        [0.240, 0.060], [0.155, 0.613], [0.878, 0.443], [0.402, 0.771], [0.825, 0.248],
        [0.730, 0.880], [0.578, 0.196], [0.869, 0.676], [0.497, 0.437], [0.145, 0.819]
      ]
    },
    // ======================== MÀN 10: CÁO NHỎ QUẤN KHĂN ========================
    {
      // Màn 10 - Mảnh 1 (index 27): Đuôi cáo xù [Hard]
      id: 'fox_tail', name: 'Đuôi xù', product: 'fox',
      winThreshold: 0.97, tier: 'hard',
      free: [1, 2, 3, 4, 5],
      bendFree: [0, 1, 2, 4],
      seed: 401,
      solBendOverride: { '0': -0.036, '1': -0.042, '2': -0.038, '3': -0.032, '4': 0.016, '5': 0.016 },
      pattern: { kind: 'dots', base: '#EB6A2B', deep: '#C44D18', accent: '#FF985E' },
      fabric: {
        mat: 'felt', base: '#EB6A2B', light: '#FF985E', dark: '#C44D18', line: '#7A280A',
        deep: { base: '#DE5E22', light: '#F5884E', dark: '#B34312', line: '#682006' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [0],
      sol: [
        [0.68, 0.72], [0.42, 0.88], [0.12, 0.62],
        [0.16, 0.22], [0.45, 0.16], [0.56, 0.45]
      ],
      start: [
        [0.680, 0.720], [0.220, 0.560], [0.480, 0.200],
        [0.740, 0.360], [0.160, 0.800], [0.840, 0.580]
      ]
    },
    {
      // Màn 10 - Mảnh 2 (index 28): Thân cáo ngồi [Hard]
      id: 'fox_body', name: 'Thân cáo', product: 'fox',
      winThreshold: 0.97, tier: 'hard',
      free: [1, 2, 3, 4, 5],
      bendFree: [1, 2, 3, 4],
      seed: 402,
      solBendOverride: { '1': -0.034, '2': -0.030, '3': -0.032, '4': -0.030, '5': -0.034 },
      pattern: { kind: 'dots', base: '#F57B32', deep: '#CC5819', accent: '#FFA566' },
      fabric: {
        mat: 'felt', base: '#F57B32', light: '#FFA566', dark: '#CC5819', line: '#7A280A',
        deep: { base: '#EB6F27', light: '#F69658', dark: '#B84D13', line: '#682006' }
      },
      types: ['s', 's', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5], inner: [], locked: [0],
      sol: [
        [0.32, 0.16], [0.68, 0.16], [0.84, 0.48],
        [0.76, 0.86], [0.24, 0.86], [0.16, 0.48]
      ],
      start: [
        [0.320, 0.160], [0.820, 0.420], [0.240, 0.680],
        [0.540, 0.280], [0.760, 0.820], [0.180, 0.880]
      ]
    },
    {
      // Màn 10 - Mảnh 3 (index 29): Khăn quàng len [Hard]
      id: 'fox_scarf', name: 'Khăn len', product: 'fox',
      winThreshold: 0.97, tier: 'hard',
      free: [1, 3, 4, 5, 6],
      bendFree: [0, 3, 5, 6],
      seed: 403,
      solBendOverride: { '0': 0.030, '1': 0.028, '2': -0.026, '3': -0.032, '4': -0.014, '5': -0.030, '6': -0.034 },
      pattern: { kind: 'rib', base: '#2F9E84', deep: '#1D7460', accent: '#5CC9AD' },
      fabric: {
        mat: 'rib', base: '#2F9E84', light: '#5CC9AD', dark: '#1D7460', line: '#104438',
        deep: { base: '#278E76', light: '#4BB89D', dark: '#186453', line: '#0D382E' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6], inner: [], locked: [0, 2],
      sol: [
        [0.15, 0.16], [0.50, 0.23], [0.86, 0.16],
        [0.84, 0.46], [0.72, 0.88], [0.44, 0.82], [0.46, 0.48]
      ],
      start: [
        [0.150, 0.160], [0.640, 0.540], [0.860, 0.160],
        [0.240, 0.660], [0.840, 0.840], [0.560, 0.220], [0.300, 0.420]
      ]
    },
    {
      // Màn 10 - Mảnh 4 (index 30): Đầu cáo nhỏ [Hard]
      id: 'fox_head', name: 'Đầu cáo', product: 'fox',
      winThreshold: 0.97, tier: 'hard',
      free: [1, 2, 3, 4, 6, 7],
      bendFree: [3, 4, 5, 6],
      seed: 404,
      solBendOverride: { '0': 0.012, '1': 0.012, '2': -0.016, '3': -0.034, '4': -0.030, '5': -0.030, '6': -0.034, '7': -0.016 },
      pattern: { kind: 'dots', base: '#F98236', deep: '#D15B19', accent: '#FFB174' },
      fabric: {
        mat: 'felt', base: '#F98236', light: '#FFB174', dark: '#D15B19', line: '#7A280A',
        deep: { base: '#EE762C', light: '#F8A364', dark: '#BD4F14', line: '#682006' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7], inner: [], locked: [0, 5],
      sol: [
        [0.18, 0.08], [0.50, 0.22], [0.82, 0.08], [0.88, 0.39],
        [0.92, 0.67], [0.50, 0.90], [0.08, 0.67], [0.12, 0.39]
      ],
      start: [
        [0.180, 0.080], [0.760, 0.380], [0.280, 0.460], [0.860, 0.780],
        [0.640, 0.140], [0.500, 0.900], [0.160, 0.840], [0.460, 0.560]
      ]
    },
    // ======================== MÀN 11: CÚN CON TRONG GIỎ (Color Page: dogBasket) ========================
    {
      // Màn 11 - Mảnh 1 (index 31): Quai giỏ vòng cung [Hard]
      id: 'dog_handle', name: 'Quai giỏ', product: 'dogbasket',
      winThreshold: 0.97, tier: 'hard',
      free: [1, 2, 3, 4, 5, 6, 7],
      bendFree: [0, 1, 2, 3, 5, 6],
      seed: 421,
      solBendOverride: { '0': -0.032, '1': -0.044, '2': -0.044, '3': -0.032, '5': 0.036, '6': 0.036 },
      pattern: { kind: 'dots', base: '#844219', deep: '#5E2B0D', accent: '#A86234' },
      fabric: {
        mat: 'felt', base: '#844219', light: '#A86234', dark: '#5E2B0D', line: '#421C07',
        deep: { base: '#7B3C15', light: '#9E592C', dark: '#54250A', line: '#381604' }
      },
      types: ['s', 'c', 'c', 'c', 's', 's', 'c', 's'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7], inner: [], locked: [0],
      sol: [
        [0.12, 0.74], [0.18, 0.34], [0.50, 0.08], [0.82, 0.34],
        [0.88, 0.74], [0.65, 0.74], [0.50, 0.36], [0.35, 0.74]
      ],
      start: [
        [0.120, 0.740], [0.180, 0.340], [0.500, 0.080], [0.820, 0.340],
        [0.880, 0.740], [0.650, 0.740], [0.500, 0.360], [0.350, 0.740]
      ]
    },
    {
      // Màn 11 - Mảnh 2 (index 32): Chú cún vàng [Hard]
      id: 'dog_puppy', name: 'Chú cún', product: 'dogbasket',
      winThreshold: 0.97, tier: 'hard',
      free: [1, 2, 3, 4, 5, 6, 7],
      bendFree: [0, 6, 7],
      seed: 422,
      solBendOverride: { '0': -0.036, '1': -0.010, '2': -0.014, '3': -0.016, '4': 0.010, '6': -0.032, '7': -0.040 },
      pattern: { kind: 'dots', base: '#F5C55C', deep: '#CA9731', accent: '#FFE396' },
      fabric: {
        mat: 'felt', base: '#F5C55C', light: '#FFE396', dark: '#CA9731', line: '#5E380B',
        deep: { base: '#EEBB4D', light: '#FFDC85', dark: '#BD8A24', line: '#4E2D07' }
      },
      types: ['c', 'c', 'c', 'c', 'c', 's', 's', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7], inner: [], locked: [0],
      sol: [
        [0.38, 0.12], [0.63, 0.29], [0.91, 0.34], [0.83, 0.54],
        [0.57, 0.57], [0.59, 0.84], [0.14, 0.84], [0.13, 0.42]
      ],
      start: [
        [0.380, 0.120], [0.630, 0.290], [0.910, 0.340], [0.830, 0.540],
        [0.570, 0.570], [0.590, 0.840], [0.140, 0.840], [0.130, 0.420]
      ]
    },
    {
      // Màn 11 - Mảnh 3 (index 33): Thân giỏ nâu [Hard]
      id: 'dog_basket', name: 'Thân giỏ', product: 'dogbasket',
      winThreshold: 0.97, tier: 'hard',
      free: [0, 2, 3, 4, 5, 6, 7],
      bendFree: [2, 3, 4, 5, 6, 7],
      seed: 423,
      solBendOverride: { '2': -0.030, '3': -0.032, '4': -0.032, '5': -0.032, '6': -0.032, '7': -0.030 },
      pattern: { kind: 'dots', base: '#9E542B', deep: '#75310F', accent: '#BF7347' },
      fabric: {
        mat: 'felt', base: '#9E542B', light: '#BF7347', dark: '#75310F', line: '#4A1D08',
        deep: { base: '#934C24', light: '#B3683E', dark: '#6B2B0B', line: '#3E1705' }
      },
      types: ['s', 's', 's', 'c', 'c', 'c', 'c', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6, 7], inner: [], locked: [1],
      sol: [
        [0.07, 0.16], [0.50, 0.15], [0.93, 0.16], [0.90, 0.46],
        [0.81, 0.74], [0.50, 0.79], [0.19, 0.74], [0.10, 0.46]
      ],
      start: [
        [0.070, 0.160], [0.500, 0.150], [0.930, 0.160], [0.900, 0.460],
        [0.810, 0.740], [0.500, 0.790], [0.190, 0.740], [0.100, 0.460]
      ]
    },
    {
      // Màn 11 - Mảnh 4 (index 34): Nắp gài xanh [Hard]
      id: 'dog_flap', name: 'Nắp giỏ', product: 'dogbasket',
      winThreshold: 0.97, tier: 'hard',
      free: [0, 2, 3, 4, 5, 6],
      bendFree: [2, 6],
      seed: 424,
      solBendOverride: { '0': -0.008, '1': -0.008, '2': -0.052, '3': 0.012, '4': -0.016, '5': 0.012, '6': -0.052 },
      pattern: { kind: 'dots', base: '#3DC1E2', deep: '#169ABB', accent: '#77DFF5' },
      fabric: {
        mat: 'felt', base: '#3DC1E2', light: '#77DFF5', dark: '#169ABB', line: '#0D5A70',
        deep: { base: '#34B7D8', light: '#6CD5EC', dark: '#118CAE', line: '#0A4B5E' }
      },
      types: ['s', 's', 's', 'c', 's', 's', 'c'],
      ring: [0, 1, 2, 3, 4, 5, 6], inner: [], locked: [1],
      sol: [
        [0.07, 0.22], [0.50, 0.22], [0.93, 0.22],
        [0.69, 0.50], [0.63, 0.74], [0.37, 0.74], [0.31, 0.50]
      ],
      start: [
        [0.070, 0.220], [0.500, 0.220], [0.930, 0.220],
        [0.690, 0.500], [0.630, 0.740], [0.370, 0.740], [0.310, 0.500]
      ]
    }
  ];
  // Sản phẩm: các mảnh theo thứ tự chơi; order = thứ tự vẽ ở màn thưởng (sau cùng nằm trên);
  // place = [ox, oy, tỉ lệ] của từng mảnh trên khung; seams = [mảnh, node đầu, node cuối] trên vòng (node cuối 0 = hết vòng).
  var PRODUCTS = [
    { id: 'icecream', label: 'Màn 1', levels: [0, 1], order: [1, 0], seams: [[0, 4, 0]],
      place: { 0: [70, 210, 250], 1: [70, 315, 250] } },
    { id: 'cupcake', label: 'Màn 2', levels: [2, 3, 4], order: [2, 3, 4], seams: [[2, 0, 0], [3, 0, 0], [4, 0, 0]],
      place: { 2: [53.2, 319.6, 280], 3: [60.3, 250.2, 270.1], 4: [196.7, 272.9, 106.9] } },
    { id: 'duck', label: 'Màn 3', levels: [5, 6, 7], order: [5, 6, 7], seams: [[5, 0, 0], [6, 0, 0], [7, 0, 0]],
      place: { 5: [68.2, 304.5, 239.1], 6: [149.1, 246.0, 180.0], 7: [59.7, 332.2, 270.6] } },
    { id: 'mushroom', label: 'Màn 4', levels: [8, 9, 10], order: [8, 9, 10], seams: [[8, 0, 0], [9, 0, 0], [10, 0, 0]],
      place: { 8: [122.8, 362.4, 144.5], 9: [64.4, 189.3, 258.8], 10: [98.4, 401.1, 187.7] } },
    { id: 'acorn', label: 'Màn 5', levels: [11, 12, 13], order: [11, 12, 13], seams: [[11, 0, 0], [12, 0, 0], [13, 0, 0]],
      place: { 11: [50.2, 258.0, 277.2], 12: [125.0, 333.9, 184.5], 13: [135.6, 276.2, 190.7] } },
    { id: 'sunflower', label: 'Màn 6', levels: [14, 15, 16], order: [14, 15, 16], seams: [[14, 0, 0], [15, 0, 0], [16, 0, 0]],
      place: { 14: [86.0, 334.6, 222.9], 15: [84.3, 257.0, 230.6], 16: [113.9, 289.2, 166.7] } },
    { id: 'bonsai', label: 'Màn 7', levels: [17, 18, 19, 20], order: [18, 19, 17, 20], seams: [[17, 0, 0], [18, 0, 0], [19, 0, 0], [20, 0, 0]],
      place: { 17: [47.8, 347.3, 269.1], 18: [100.2, 351.6, 116.6], 19: [184.9, 390.4, 101.0], 20: [48.8, 165.9, 295.7] } },
    { id: 'strawberry', label: 'Màn 8', levels: [21, 22, 23], order: [22, 21, 23], seams: [[21, 0, 0], [22, 0, 0], [23, 0, 0]],
      place: { 21: [93.7, 233.8, 263.0], 22: [22.8, 274.8, 142.4], 23: [162.8, 285.4, 244.4] } },
    { id: 'catbox', label: 'Màn 9', levels: [24, 25, 26], order: [24, 25, 26], seams: [[24, 0, 0], [25, 0, 0], [26, 0, 0]],
      place: { 24: [130.5, 401.7, 138.0], 25: [87.9, 276.6, 212.0], 26: [103.8, 248.2, 180.0] } },
    { id: 'fox', label: 'Màn 10', levels: [27, 28, 29, 30], order: [27, 28, 29, 30], seams: [[27, 0, 0], [28, 0, 0], [29, 0, 0], [30, 0, 0]],
      place: { 27: [65.0, 362.0, 160.0], 28: [109.0, 349.0, 192.0], 29: [133.0, 355.0, 144.0], 30: [122.0, 244.0, 166.0] } },
    { id: 'dogbasket', label: 'Màn 11', levels: [31, 32, 33, 34], order: [31, 32, 33, 34], seams: [[31, 0, 0], [32, 0, 0], [33, 0, 0], [34, 0, 0]],
      place: { 31: [83.3, 256.7, 202.2], 32: [184.4, 288.6, 143.6], 33: [72.6, 352.4, 228.8], 34: [93.9, 348.7, 186.2] } }
  ];
  if (typeof module !== 'undefined' && module.exports) module.exports = { LEVELS: LEVELS, PRODUCTS: PRODUCTS };
  else { root.LEVELS = LEVELS; root.PRODUCTS = PRODUCTS; }
})(this);
