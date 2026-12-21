// Thứ tự chương của bản 1.0 (2026-12-20) và nguồn nội dung của từng sản phẩm.
// Dùng chung cho Tools/ProductsV1/export-unity.js và Tools/WebV2/export-unity.js.
// Lý do thứ tự (số lấy từ bảng trong Prototype/products-v1/proposal.md; tier sau TIER_OVERRIDES bên dưới):
// - ch01 Kem (easy): màn hướng dẫn.
// - ch02 Ốc sên (medium): màn làm quen duy nhất; ít cạnh uốn nhất (2 + 1 + 0), độ khớp khi rung cao (94–97%).
// - ch03 Túi tote (hard): hard đầu tiên, mở đầu bằng mảnh không uốn; Quai túi nhạy (rung p10 93,3%).
// - ch04 Gối mây (hard): Ngôi sao 10 node dạy luật thứ tự vòng.
// - ch05 Áo ủ ấm trà (hard): mảnh nào cũng có 2 cạnh uốn, Núm hoa tạo hoàn toàn bằng uốn cạnh.
// - ch06 Cá voi: hard thiết kế sẵn đầu tiên, 3 mảnh, độ rung đều quanh 95%.
// - ch07 Tất Noel: 4 mảnh hard, khay 4 mảnh như Bonsai cũ.
// - ch08 Cú mèo: có mảnh hard khó nhất (Cành cây 9 node, rung p10 92,3%).
// - ch09 Mèo trong hộp: 3 mảnh hell, mỗi mảnh 6 cạnh uốn nhưng dễ đặt hơn (rung p10 96,4–97,2%, điểm đầu 11,8–15,9%).
// - ch10 Khinh khí cầu (products-hell-v1, duyệt 2026-12-21): 3 mảnh hell khó nhất bộ, đặt cuối. Điểm đầu trung bình 12,3%
//   (mèo 14,4%) và Dây cờ là mảnh nhạy nhất game (rung p10 92,7%, điểm đầu 6,7%) dù ít cạnh uốn hơn (3–4).
'use strict';
module.exports = {
  CHAPTERS: [
    { id: 'icecream', source: 'Prototype/web-v2' },
    { id: 'snail', source: 'Prototype/products-v1' },
    { id: 'peartote', source: 'Prototype/products-v1' },
    { id: 'cloudpillow', source: 'Prototype/products-v1' },
    { id: 'teacozy', source: 'Prototype/products-v1' },
    { id: 'whale', source: 'Prototype/products-v1' },
    { id: 'stocking', source: 'Prototype/products-v1' },
    { id: 'owl', source: 'Prototype/products-v1' },
    { id: 'catbox', source: 'Prototype/web-v2' },
    { id: 'balloon', source: 'Prototype/products-hell-v1' }
  ],
  // Nguồn tự thiết kế (cùng schema shapes.json) mà Tools/ProductsV1 xuất: tên file nội dung, thư mục art màn may, và sản
  // phẩm có trong nguồn nhưng không nhập (bắt buộc ghi lý do, để exporter báo lỗi nếu nguồn có sản phẩm lạ).
  SOURCES: {
    'Prototype/products-v1': { slug: 'products-v1', art: 'SewingProductsV1', rejected: {} },
    'Prototype/products-hell-v1': { slug: 'products-hell-v1', art: 'SewingProductsHellV1',
      rejected: { knitset: 'H2 Bộ đồ len cho bé: chủ dự án từ chối 2026-12-21' } }
  },
  // Nền sân khấu màn may thay cho stageBg trong nguồn (nguồn giữ đúng bản đã duyệt). Khinh khí cầu là cảnh trời: lấy xanh
  // trời của Gối mây (#E6ECF5) trong bảng màu 7 sản phẩm v1 thay #E3ECF2 đề xuất, cách xa ch04 nên không trùng cảnh kề nhau.
  STAGE_OVERRIDES: { balloon: '#E6ECF5' },
  // Sản phẩm vẽ theo hình của game khác, đã thay (không nhập lại vào Unity).
  RETIRED: ['cupcake', 'duck', 'mushroom', 'acorn', 'sunflower', 'bonsai', 'strawberry'],
  // Phân bổ độ khó bộ 1.0 (người dùng chốt 2026-12-21): easy chỉ cho màn hướng dẫn, medium là màn làm quen, đa số hard–hell.
  // Ghi đè ở đây chứ không sửa nguồn: shapes.json giữ đúng bản đã duyệt (số đo, hash) và web-v2 không được sửa. Exporter
  // products-v1 và importer Unity (qua chapter-order.json) áp tier/ngưỡng này rồi để trình sinh Unity sinh lại vị trí đầu.
  // Ngưỡng: hard dùng 97% như mọi mảnh hard đã duyệt; Kem easy giữ 94% đã chốt của nó (ngưỡng trong level ưu tiên hơn số dự phòng của tier).
  TIER_OVERRIDES: {
    scoop: { tier: 'easy', winThreshold: 0.94, reason: 'Kem là màn hướng dẫn' },
    cone: { tier: 'easy', winThreshold: 0.94, reason: 'Kem là màn hướng dẫn' },
    tote_bag: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' },
    tote_handle: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' },
    tote_pear: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' },
    cloud_body: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' },
    cloud_moon: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' },
    cloud_star: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' },
    cozy_dome: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' },
    cozy_spout: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' },
    cozy_bud: { tier: 'hard', winThreshold: 0.97, reason: 'đa số màn là hard' }
  }
};
