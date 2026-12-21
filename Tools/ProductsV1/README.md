# products-v1, products-hell-v1 → Unity

Nguồn: `Prototype/products-v1` (7 sản phẩm tự thiết kế, người dùng duyệt 2026-12-20) và `Prototype/products-hell-v1` (chỉ H1 Khinh khí cầu chắp vải, duyệt 2026-12-21; H2 Bộ đồ len cho bé bị từ chối, ghi trong `SOURCES[...].rejected` của `chapters.js` nên exporter bỏ qua). Mỗi nguồn ghi một cặp file nội dung (`<slug>-fabrics.json`, `<slug>.json`) và một thư mục art (`SewingProductsV1`, `SewingProductsHellV1`). Không có bản web cho bộ này và không dựng bản web mới. `Prototype/web-v2` chỉ được `require` ở chế độ đọc (`core.js`, `startgen.js`), không bị sửa.

Từ thư mục gốc repository:

```powershell
node Prototype/products-v1/build.js
```

```powershell
node Tools/ProductsV1/export-unity.js
```

```powershell
node Tools/ProductsV1/export-sewing-art.js
```

Sau đó trong Unity (qua menu hoặc MCP, không cần Play Mode):

1. **GraphNode → Content → Import Products V1 Sewing Art**: nhập PNG (sprite, ASTC 6×6, cắt 10 khung decor), dựng prefab `Assets/Prefabs/UI/Sewing/Products/<id>.prefab` cùng cấu trúc prefab web-v2 (`Background`, `Product`, `Decoration<n>`, `SheenMask`, `ProductRevealView`), rồi chỉ đồng bộ ổ sản phẩm của `SewingScreen.prefab` theo thứ tự chương. Không dựng lại bàn ép, hạt hay bố cục.
2. **GraphNode → Content → Import Product Content**: sinh lại vị trí đầu medium nếu cần (xem dưới), kiểm tra mọi level bằng `LevelValidator`, tạo/cập nhật vải, dựng `LevelCatalog`, `ProductDefinition`, `ProductCatalog` theo `chapter-order.json`.
3. Chạy EditMode (`ProductsV1ContentTests`, `LevelCatalogTests`, `WebV2ContentTests`, `SewingPresentationTests`).

## File

| File | Việc |
| --- | --- |
| `chapters.js` | Thứ tự chương 1.0, nguồn từng sản phẩm, nguồn tự thiết kế và sản phẩm bị từ chối (`SOURCES`), nền sân khấu thay cho nguồn (`STAGE_OVERRIDES`), danh sách sản phẩm đã thay (`RETIRED`), tier ghi đè (`TIER_OVERRIDES`). Dùng chung với `Tools/WebV2`. Lý do thứ tự ghi trong file. |
| `export-unity.js` | `shapes.json` → 22 level JSON (`Assets/Content/Levels/Chapter01`, schema 2, `ruleset: "web-v2"`), `Content/Fabrics/products-v1-fabrics.json`, `Content/Products/products-v1.json`, `Content/Products/chapter-order.json`. Sinh lại vị trí đầu bằng `startgen.js` (như `build.js`) để có độ chính xác đầy đủ và đối chiếu với số làm tròn trong `shapes.json`. Gỡ sản phẩm `RETIRED` khỏi `web-products.json`, `web-fabrics.json` và `Art/Sprites/SewingWebV2/manifest.json`. |
| `export-sewing-art.js` | Art màn may từ `shapes.json` + `design.js` theo cách tô của trang duyệt (`render.js`): `<id>_base`, `_mask`, `_background`, `_reference`, `_decor_<n>` (10 khung, 4 cột × 3 hàng) và `manifest.json` (pt theo khung 390 × 844, PNG tỉ lệ 2). Chrome headless chỉ rasterize SVG. Chạy lại ra cùng từng byte. |

## Ghi chú

- **Vị trí đầu medium:** `build.js` dùng `startgen.js` hiện tại của web-v2, nơi medium đã đổi sang điểm đầu 15–32%. Unity giữ luật medium đã chốt trong đặc tả (25–50%), nên menu Import Product Content cho trình sinh Unity sinh lại `startPos`/`startBend` của 12 mảnh medium và ghi đè JSON. Chạy lại exporter sẽ ghi số của web trước, rồi menu nhập lại sinh lại đúng số đó. Mảnh hard tái tạo được nên giữ nguyên. Việc chốt luật medium nằm trong mục "Cần chốt" của đặc tả.
- **Decor:** mỗi mảnh có decor là một lớp bung (gộp decor cắt theo mảnh và phần `after` vẽ đè ngoài mảnh). Mảnh vẽ sau che decor của mảnh trước bằng mặt nạ (thân và viền che hẳn, bóng đổ giảm 14%).
- Asset của 7 sản phẩm cũ (Cupcake, Vịt, Nấm, Hạt dẻ gồm `oak_leaf`, Hướng dương, Bonsai, Dâu) nằm ở `output/removed-colorpage-products/` kèm `.meta` và `guid-list.txt`.

## Phân bổ độ khó (2026-12-21)

`chapters.js` có bảng `TIER_OVERRIDES` (mảnh → tier, ngưỡng, lý do): Kem `easy`, Túi tote/Gối mây/Áo ủ ấm trà `hard` 97%.
`shapes.json` và `Prototype/web-v2` giữ nguyên. Exporter ghi tier mới vào level JSON và xuất bảng vào `tierOverrides` của
`chapter-order.json`; menu **Import Product Content** áp bảng cho mọi nguồn (Kem từ web-v2), sinh lại vị trí đầu bằng trình
sinh Unity và coi mọi cảnh báo validator của mảnh đổi tier là lỗi.
