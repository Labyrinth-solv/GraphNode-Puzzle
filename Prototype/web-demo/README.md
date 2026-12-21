# GraphNode web demo

Bản demo hiện có **8 sản phẩm, 24 mảnh**, gồm Kem ốc quế, Cupcake, Vịt vàng, Nấm đỏ, Hạt dẻ, Hướng dương, Bonsai và Dâu tây sô-cô-la. Đồng bộ nguyên trạng từ `Prototype/web-v2` ngày **2026-11-12**: toàn bộ file chạy, dữ liệu, màu sắc, visual, feeling và script kiểm tra; không sửa v2 hay thêm cải tiến riêng.

## Thay đổi trong lần đồng bộ này

- Thêm `strawberry_berry`, `strawberry_leaves`, `strawberry_choc`; chơi theo thứ tự quả → lá → sô-cô-la, vẽ sau–trước là lá → quả → sô-cô-la. Giữ Bonsai 4 mảnh và thứ tự lớp riêng của sản phẩm.
- Chuẩn hóa topology, `solBendOverride`, vị trí đầu, `place` và ánh xạ trang trí `DECOR_TF`. Khoảng cách node ở lời giải và lúc đầu tối thiểu 0,20 bề rộng vải; cạnh `bendFree` tối thiểu 0,28; lề đường cong lời giải ≥0,030 và dây lúc đầu ≥0,018.
- Bộ màn hiện tại: 14 mảnh `medium` (Màn 1–5), 10 mảnh `hard` (Màn 6–8). Mảnh `hard` dùng ngưỡng 97%, nam châm hẹp hơn và không nhắc nhịp dây khi để yên. `easy` và `hell` có code hỗ trợ nhưng chưa có mảnh trong bộ hiện tại.
- `hell` ẩn hình mẫu 1:1 và chốt trống trên bàn, tắt nam châm và gợi ý uốn tự động; còn một lượt Gợi ý cho sản phẩm có mảnh `hell`. Đây là khả năng mở rộng, chưa được kiểm thử qua một sản phẩm `hell` thực tế.
- Menu gọn cho 8 sản phẩm, có nhãn độ khó và tự đóng khi chọn màn; số lượt Gợi ý đặt lại theo sản phẩm. Hủy kéo dây hoặc chạm dây không di chuyển trả độ uốn về lúc bắt đầu.

Code hiện tại là mốc đối chiếu. Các số 21 mảnh/toàn bộ `hard`/ngưỡng 94% ở cuối nhật ký bàn giao v2 là lịch sử, đã khác source hiện tại.

## Chạy

Từ thư mục gốc repository:

```sh
node Prototype/web-demo/web/server.js
```

Mở địa chỉ server in ra (mặc định `http://localhost:3000/`; tự tăng cổng nếu bận). Hai trang `index.html` và `cat-vai-nam.html` dùng chung `game.js`.

## Ép hoàn thiện

- Hạ khuôn: 0,20 giây.
- Dập: 0,10 giây, nén khuôn nhẹ, tiếng thịch, rung và chớp sáng như v2.
- Nhấc: 0,30 giây, khói quanh mép và tiếng xì như v2.
- Sau khi nhấc: màu loang từ tâm ra mép trong 0,60 giây, bóng hoàn thiện xuất hiện cùng vùng màu.
- Trang trí xuất hiện lần lượt cách 0,24 giây, kèm nốt nhạc và hạt sáng; sau cùng là hợp âm, confetti và nút tiếp tục.

Giữ nguyên feeling hiện có của v2. Các đề xuất bóng xuất hiện sớm và các thử nghiệm hồi mềm không áp dụng. Bonsai gồm 4 mảnh (`bonsai_pot`, `bonsai_trunk`, `bonsai_moss`, `bonsai_canopy`), có bố cục ô và khay 4 mảnh theo đúng nguồn v2.

## Kiểm tra

```sh
node Prototype/web-demo/smoke2.js
node Prototype/web-demo/alt-solve.js
node Prototype/web-demo/bend-target.js
node Prototype/web-demo/check.js
```

Đã chạy ngày 2026-11-12: cả bốn script exit 0. Smoke test dùng nguyên bản v2, mô phỏng giải và ghép cả tám sản phẩm tới trạng thái hoàn thành; `alt-solve` đạt 16 trường hợp, `bend-target` đạt 6 trường hợp; `check` đạt đủ 24 mảnh, không có cảnh báo từ trình sinh. Smoke dùng Canvas giả lập trong Node, không thay thế kiểm tra hình ảnh, âm thanh hoặc thao tác tay trên trình duyệt/thiết bị.

Phạm vi đồng bộ: 9 file `web/{core.js,levels.js,startgen.js,game.js,mask.js,thresholds.js,index.html,cat-vai-nam.html,server.js}` và 4 script ở thư mục cha (`smoke.js` của v2 đổi tên thành `smoke2.js`). Đối chiếu SHA-256 từng file phải trùng nguồn; toàn bộ file v2 phải giữ nguyên.

Các công cụ xuất sprite, âm thanh và fixture vẫn nằm trong thư mục này. Đồng bộ web không tự cập nhật code, nội dung hoặc fixture Unity; bộ 24 mảnh của web không tự thay thế 17 level nội dung và 17 fixture `WebDemoV2` hiện có trong Unity. Chưa xuất lại content/fixture hoặc nhập asset trong lần này.

Lộ trình chuyển sang Unity và các khác biệt cần xử lý nằm trong [đặc tả](../../Assets/Docs/GraphNode-Puzzle-Dac-ta.md#đồng-bộ-web-v2-ngày-2026-11-12-và-phạm-vi-chuyển-sang-unity) và [kiến trúc](../../Assets/Docs/GraphNode-Puzzle-Kien-truc.md#bàn-giao-đồng-bộ-web-v2--web-demo-2026-11-12). Các link web đã xuất bản là snapshot riêng; lần này chỉ đồng bộ trong repository.
