# Web v2 → Unity

> **2026-12-21:** bộ 1.0 chỉ còn Kem và Mèo trong hộp lấy từ web-v2; 7 sản phẩm khác lấy từ `Prototype/products-v1` (xem `Tools/ProductsV1/README.md`). Cả `export-unity.js` và `export-sewing-art.js` ở đây chỉ xuất sản phẩm web-v2 có trong `Tools/ProductsV1/chapters.js` (fixture `Fixtures/WebV2` vẫn xuất đủ để đối chiếu lõi), và `chapterId` lấy theo thứ tự chương đó. Menu nhập gộp là **GraphNode → Content → Import Product Content** (menu cũ Import Web V2 Content làm cùng việc). Không chạy lại hai script này khi chưa cần resync Kem/Mèo: web-v2 đã đổi sau snapshot 2026-11-12.

Nguồn chuẩn: `Prototype/web-v2`. Không sửa v2 và không đọc dữ liệu từ web-demo.

Từ thư mục gốc repository:

```powershell
node Prototype/web-v2/check.js
node Tools/WebV2/export-unity.js
```

Sau đó trong Unity chạy **GraphNode → Content → Import Web V2 Content**, rồi chạy EditMode.

Script xuất sau bước `startgen.js`:

- `Assets/Content/Levels/Chapter01/*.json`: hình học, node khóa/tự do, độ uốn, vị trí đầu, ngưỡng, sản phẩm/chương/ô và override generator.
- `Assets/Content/Fabrics/web-fabrics.json`: màu vải.
- `Assets/Content/Products/web-products.json`: thứ tự chơi, vị trí ghép, lớp sau–trước và nền sân khấu.
- `Assets/Tests/EditMode/Fixtures/WebV2`: level đối chiếu và `expected.json` với số đo/hashes nguồn. Hai bộ fixture cũ giữ nguyên để regression.

Importer kiểm tra level trước khi sửa asset và cập nhật catalog qua Unity Editor, giữ GUID đã có. Chạy lại exporter sẽ ghi đè JSON cùng id; không tự xóa level khác.

Snapshot 2026-11-12: **9 sản phẩm, 27 mảnh** (14 Medium, 10 Hard, 3 Hell). Số đo/hash thay đổi khi source v2 thay đổi; kiểm tra hash trong EditMode sẽ báo cần xuất lại.

HUD giữ vị trí thanh Độ khớp và Bộ vải ghép của Unity. Header là nested prefab lưu sẵn tại `GameplayHud/Content/LevelHeader`, cùng khung `SafeFrameFitter`; prefab nguồn là `Assets/Prefabs/UI/Gameplay/PlayModeLevelSelector.prefab`. Chỉnh trực tiếp trong Prefab Mode, không có bước tạo UI khi chơi. Menu chỉ hoạt động khi Play trong Editor: code bọc `UNITY_EDITOR`, cả cây header mang tag `EditorOnly`, không có trong player kể cả development build. Menu hỗ trợ chọn từng mảnh và mở màn ghép; các mảnh trước trong cùng sản phẩm được điền vào ô để thử. Menu `GraphNode/Scaffold/Create Play Mode Level Selector` tạo/nâng cấp asset và gắn vào HUD nếu còn thiếu, không nhân đôi header.

Màn may đã hỗ trợ khay 4 mảnh Bonsai; việc nhập level không tự chuyển các lớp decor/animation ép hoàn thiện từ Canvas web sang Unity.
