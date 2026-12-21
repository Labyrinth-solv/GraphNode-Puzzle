# Đề xuất 7 sản phẩm thay thế (products-v1, 2026-12-20)

Trạng thái: **chờ người dùng duyệt từng sản phẩm**. Chưa nhập vào web-v2 hay Unity.

- Trang xem (canvas, mỗi sản phẩm một hàng): https://claude.ai/artifact/PZw9jERLuS7d8ZNWu22RfM
- Dữ liệu hình thô: `shapes.json` (cùng thư mục).
- Công cụ dựng và kiểm tra: `node Prototype/products-v1/build.js [thư mục xem]`. Script đọc `design.js`, dùng `core.js` và `startgen.js` của web-v2 ở chế độ chỉ đọc, ghi lại `shapes.json`; nếu có tham số thư mục thì ghi thêm `preview.html` để xem cục bộ.

## Phạm vi

Thay 7 sản phẩm đang dùng hình tách từ ColorPageData (Cupcake, Vịt vàng, Nấm đỏ, Hạt dẻ, Hướng dương, Bonsai, Dâu tây sô-cô-la). Giữ nguyên Kem và Mèo trong hộp. Mọi hình trong đề xuất là thiết kế riêng: không lấy từ `Assets/Docs/ShapeData`, `ColorPageData` hay asset game khác.

Hướng art: cozy tối giản, chủ đề may vá. Mỗi sản phẩm là một món đồ may hoặc đắp vải mà khách đặt ở tiệm. Mảnh vải tô theo cách đã duyệt ở web-v2 (Cozy Storybook Ink: chuyển sắc ba tông, viền mực đồng tông); bảng màu lệch về pastel ấm hơn bộ cũ để hợp nền kem `#F6EFE3`.

## Cân bằng độ khó

| | Bộ cũ (7 sản phẩm) | Đề xuất v1 |
| --- | --- | --- |
| Số sản phẩm | 7 | 7 |
| Mảnh `medium` | 12 (Cupcake, Vịt, Nấm, Hạt dẻ: 3 mảnh mỗi sản phẩm) | 12 (4 sản phẩm × 3 mảnh) |
| Mảnh `hard` | 10 (Hướng dương 3, Bonsai 4, Dâu 3) | 10 (Tất Noel 4, Cá voi 3, Cú mèo 3) |
| Mảnh mỗi sản phẩm | 3–4 | 3–4 |
| Node kéo mỗi mảnh | medium 3–5, hard 4–7 | medium 3–5, hard 4–7 |
| Cạnh uốn mỗi mảnh | medium 0–2, hard 1–5 | medium 0–2, hard 2–3 |

Cộng Kem (2) và Mèo trong hộp (3 `hell`), tổng vẫn 27 mảnh như bộ đã chốt trong đặc tả.

Ghi chú: `levels.js` của web-v2 hiện ghi tier `easy` cho hai mảnh Kem, còn bảng trong đặc tả ghi `medium`; đề xuất này không đụng tới Kem.

## Cổng kiểm tra (đã chạy)

`build.js` áp đúng các cổng ở mục "Cổng kiểm tra bắt buộc khi làm nội dung mới" của đặc tả, với `startgen.js` của web-v2 sinh vị trí đầu theo tier. Kết quả: **22/22 mảnh đạt**, không có cảnh báo từ trình sinh.

- Mọi cặp node lời giải cách nhau ≥ 0,20; lúc đầu mọi cặp có node tự do cách nhau ≥ 0,20.
- Dây cung mỗi cạnh `bendFree` ≥ 0,28.
- Đường cong lời giải cách biên vải ≥ 0,030, đường cong lúc đầu ≥ 0,018.
- Lời giải tự chấm 100%; có cạnh uốn thì cắm đủ chốt mà chưa uốn luôn dưới ngưỡng.
- Mọi sản phẩm lọt vòng chỉ của vải nền (bán kính 150 pt). Vị trí ghép trong `shapes.json` là vị trí sau khi co đều như `fitProductPlaces` của web-v2.

Cột "Rung ±0,015" là phân vị 10% của độ khớp khi lệch mọi node kéo ±0,015 quanh lời giải (cách đo của `check.js`). Như bộ cũ, vài mảnh `hard` có số này dưới ngưỡng (`owl_branch` 92,3%); ghi nhận để thử tay, không tự hạ ngưỡng.

| Sản phẩm | Mảnh | Tier | Ngưỡng | Node | Kéo | Ghim khóa | Cạnh uốn | Điểm đầu | Cắm đủ chốt chưa uốn | Rung ±0,015 (p10) | Node gần nhất | Vải |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Gối mây ngủ ngon | `cloud_body` Đám mây | medium | 94% | 6 | 4 | 2 | 2 | 23,2% | 69,8% | 97,0% | 0,24 | felt #F4F6FB |
| Gối mây ngủ ngon | `cloud_moon` Trăng khuyết | medium | 94% | 6 | 4 | 2 | 2 | 18,4% | 72,4% | 95,1% | 0,35 | felt #F2C14E |
| Gối mây ngủ ngon | `cloud_star` Ngôi sao | medium | 95% | 10 | 5 | 5 | 0 | 31,5% | 100,0% | 95,3% | 0,25 | felt #F7D46B |
| Áo ủ ấm trà | `cozy_dome` Vỏ ủ | medium | 94% | 5 | 4 | 1 | 2 | 19,4% | 70,3% | 96,5% | 0,38 | knit #D97B6C |
| Áo ủ ấm trà | `cozy_spout` Vòi ấm | medium | 94% | 6 | 4 | 2 | 2 | 28,7% | 75,1% | 95,5% | 0,23 | felt #8FB3C4 |
| Áo ủ ấm trà | `cozy_bud` Núm hoa len | medium | 94% | 5 | 3 | 2 | 2 | 16,8% | 61,7% | 95,9% | 0,29 | felt #E9C46A |
| Túi tote quả lê | `tote_bag` Thân túi | medium | 95% | 5 | 4 | 1 | 0 | 17,8% | 100,0% | 96,8% | 0,41 | felt #E8D8B8 |
| Túi tote quả lê | `tote_handle` Quai túi | medium | 94% | 6 | 4 | 2 | 2 | 16,3% | 45,5% | 93,3% | 0,22 | rib #9DB8C9 |
| Túi tote quả lê | `tote_pear` Quả lê | medium | 94% | 7 | 5 | 2 | 2 | 19,1% | 88,8% | 96,3% | 0,32 | felt #A9C46A |
| Ốc sên len | `snail_leaf` Lá cải | medium | 94% | 6 | 4 | 2 | 2 | 16,2% | 82,0% | 96,4% | 0,31 | felt #8DBA7B |
| Ốc sên len | `snail_body` Thân ốc | medium | 94% | 6 | 4 | 2 | 1 | 18,5% | 81,3% | 94,0% | 0,26 | felt #F0C9A0 |
| Ốc sên len | `snail_shell` Vỏ ốc | medium | 95% | 5 | 3 | 2 | 0 | 21,5% | 100,0% | 97,4% | 0,48 | felt #C98B6B |
| Tất Noel | `stocking_leg` Thân tất | hard | 97% | 8 | 6 | 2 | 2 | 26,8% | 83,5% | 96,1% | 0,23 | knit #C8524A |
| Tất Noel | `stocking_cuff` Cổ tất | hard | 97% | 6 | 5 | 1 | 3 | 18,2% | 74,5% | 96,3% | 0,28 | rib #F5EEDF |
| Tất Noel | `stocking_heel` Miếng gót | hard | 97% | 5 | 4 | 1 | 2 | 15,1% | 73,5% | 95,0% | 0,36 | felt #A9C1A0 |
| Tất Noel | `stocking_toe` Miếng mũi | hard | 97% | 5 | 4 | 1 | 2 | 27,8% | 76,0% | 96,0% | 0,40 | felt #A9C1A0 |
| Cá voi bông | `whale_body` Thân cá voi | hard | 97% | 8 | 6 | 2 | 3 | 16,5% | 86,1% | 95,5% | 0,21 | felt #6F9DB5 |
| Cá voi bông | `whale_belly` Bụng sọc | hard | 97% | 6 | 5 | 1 | 2 | 20,0% | 85,4% | 95,2% | 0,30 | felt #F3EADB |
| Cá voi bông | `whale_fin` Vây | hard | 97% | 5 | 4 | 1 | 2 | 16,1% | 69,1% | 95,3% | 0,33 | felt #5C8AA3 |
| Cú mèo trên cành | `owl_branch` Cành cây | hard | 97% | 9 | 7 | 2 | 2 | 19,5% | 84,6% | 92,3% | 0,21 | felt #9A7458 |
| Cú mèo trên cành | `owl_body` Thân cú | hard | 97% | 7 | 5 | 2 | 3 | 16,1% | 83,6% | 96,8% | 0,34 | felt #C99A6B |
| Cú mèo trên cành | `owl_face` Mặt cú | hard | 97% | 8 | 6 | 2 | 2 | 19,7% | 83,1% | 95,6% | 0,26 | felt #F3E3C6 |

## Từng sản phẩm

Toạ độ node, chốt (= vị trí lời giải của node), cạnh uốn, độ uốn lời giải, vị trí đầu, màu vải và vị trí ghép của từng mảnh nằm trong `shapes.json`. Trang xem vẽ mỗi mảnh hai ô: "Lời giải" (node trắng là node kéo, node xám có chấm là ghim khóa, cạnh vàng mù tạt là cạnh uốn) và "Lúc đầu" (dây và node theo `startgen`, dấu × là chốt trên viền mẫu).

### 1. Gối mây ngủ ngon (thay Cupcake, 3 mảnh `medium`)

- **Câu chuyện:** bé Bông hay giật mình lúc nửa đêm; mẹ bé đặt một chiếc gối mây có trăng và sao để ôm ngủ.
- **Mảnh:** Đám mây (6 node, bốn gợn mây tạo bằng uốn cạnh; uốn hai cạnh: gợn trái và gợn đỉnh); Trăng khuyết (6 node, hai mũi nhọn là node thẳng; uốn hai cạnh của cung lõm bên trong); Ngôi sao (10 node, năm chân cánh là ghim khóa, năm đỉnh cánh kéo; không cạnh uốn, dạy luật thứ tự vòng).
- **Ghép:** mây nằm dưới; trăng góc phải trên; sao nhỏ góc trái trên. Nền sân khấu `#E6ECF5`.
- **Decor:** mắt ngủ khép, má hồng, miệng cười trên mây; trăng nhắm mắt; sao có mặt cười; đường chỉ chạy dọc đáy mây.

### 2. Áo ủ ấm trà (thay Vịt vàng, 3 mảnh `medium`)

- **Câu chuyện:** ông Bảy pha trà mỗi sáng mà trà nguội nhanh; ông đặt một chiếc áo ủ len cho ấm trà gốm.
- **Mảnh:** Vỏ ủ (5 node, đáy thẳng, uốn hai cạnh vòm); Vòi ấm (6 node, ống cong chữ S, uốn mép trên và mép dưới); Núm hoa len (5 node, năm cánh hoa tạo hoàn toàn bằng uốn cạnh).
- **Ghép:** vòi ló sau mép trái của vỏ ủ; núm hoa đính trên đỉnh. Nền `#F1E8DA`.
- **Decor:** ba gân len dọc trên vỏ ủ, viền bo kem có hai đường chỉ, cúc gỗ xanh xám; nhụy hồng đất cho núm hoa; vệt sáng trên vòi.

### 3. Túi tote quả lê (thay Nấm đỏ, 3 mảnh `medium`)

- **Câu chuyện:** chị Lan đi chợ phiên cuối tuần, muốn một chiếc túi vải bố có quả lê đắp nổi.
- **Mảnh:** Thân túi (5 node, mảnh nhập môn không cạnh uốn); Quai túi (6 node, dải vòm; uốn một cạnh vòm ngoài và một cạnh vòm trong); Quả lê (7 node, uốn hai cạnh eo).
- **Ghép:** quai nằm sau thân, hai chân quai lọt dưới miệng túi; quả lê đắp giữa thân. Nền `#ECEFE2`.
- **Decor:** nẹp miệng túi và đường chỉ, nhãn vải hồng ở mép phải; cuống và lá trên quả lê, vệt sáng, má hồng; chỉ kem chạy giữa quai.

### 4. Ốc sên len (thay Hạt dẻ, 3 mảnh `medium`)

- **Câu chuyện:** bé Mơ thích ngắm ốc sên sau mưa; bố bé đặt một chú ốc sên bông bò trên lá cải.
- **Mảnh:** Lá cải (6 node, hai mũi lá là node thẳng, uốn hai cạnh mép lá); Thân ốc (6 node, đuôi nhọn tới đầu ngẩng; uốn cạnh lưng); Vỏ ốc (5 node tròn, không cạnh uốn).
- **Ghép:** lá dưới cùng, thân bò trên lá, vỏ che lưng thân. Nền `#E9F0E1`.
- **Decor:** vòng xoắn trên vỏ; mắt, miệng cười, má hồng và hai râu thêu; gân lá cải.

### 5. Tất Noel (thay Bonsai, 4 mảnh `hard`)

- **Câu chuyện:** hai chị em nhà bên muốn treo một chiếc tất len đỏ cạnh cửa sổ để chờ quà Giáng sinh.
- **Mảnh:** Thân tất (8 node, miệng thẳng, mũi và gót tròn; uốn cạnh gót và đáy bàn chân); Cổ tất (6 node, mép dưới ba gợn sóng; uốn cả ba gợn); Miếng gót (5 node, đắp góc gót); Miếng mũi (5 node, đắp mũi tất).
- **Ghép:** thân dưới cùng; miếng gót, miếng mũi đắp lên hai góc; cổ tất trắng phủ miệng. Nền `#F4E4E1`.
- **Decor:** ba bông tuyết thêu trên thân, gân len và cúc đỏ trên cổ tất, quai treo đỏ; đường chỉ kem trên miếng gót và mũi.

### 6. Cá voi bông (thay Hướng dương, 3 mảnh `hard`)

- **Câu chuyện:** cậu Bin sợ đi bơi; cô giáo bơi đặt tặng cậu một chú cá voi bông phun nước làm bạn.
- **Mảnh:** Thân cá voi (8 node, đuôi hai thuỳ có khía tạo bằng uốn cạnh; uốn hai cạnh đầu và cạnh bụng); Bụng sọc (6 node, hình thấu kính); Vây (5 node).
- **Ghép:** thân dưới cùng; bụng sọc đắp dọc bụng; vây đè lên sườn và mép bụng. Nền `#E2EEF2`.
- **Decor:** mắt, má hồng, miệng cười, đốm sáng trên lưng; ba sọc bụng; vệt sáng trên vây; tia nước thêu phun trên đầu.
- Bản nháp đầu có mảnh "Vòi nước" nhưng hình đọc thành cây nấm, nên đổi thành mảnh vây và để tia nước thành decor.

### 7. Cú mèo trên cành (thay Dâu tây sô-cô-la, 3 mảnh `hard`)

- **Câu chuyện:** thầy giáo về hưu thích đọc sách đêm khuya, nhờ tiệm may một chú cú bông đậu cành để trên giá sách.
- **Mảnh:** Cành cây (9 node, có nhánh con nhọn; uốn mép trên và cạnh nhánh con); Thân cú (7 node, hai túm tai nhọn; uốn đỉnh đầu lõm giữa hai tai và cạnh đáy); Mặt cú (8 node, hình hai đĩa mắt liền nhau).
- **Ghép:** cành dưới cùng; thân cú đậu lên cành; mặt cú đắp phần trên thân. Nền `#EFE8DA`.
- **Decor:** hai mắt tròn và mỏ cam trên mặt cú, vảy lông ngực; vân gỗ và mắt gỗ trên cành, chiếc lá non ở đầu nhánh.

## Điểm cần người dùng chốt

1. Duyệt từng sản phẩm: giữ, sửa (ghi rõ chỗ), hay thay ý tưởng khác. Góp ý sẽ thành hàng mới trên trang xem, giữ bản v1 để so.
2. Màu vải: bảng màu đề xuất pastel ấm hơn bộ cũ (bộ cũ bão hòa, kiểu tranh tô màu). Giữ hướng này hay đẩy lên đậm như Kem và Mèo trong hộp?
3. Thứ tự sản phẩm trong chương (đề xuất: Gối mây → Áo ủ ấm trà → Túi tote → Ốc sên → Tất Noel → Cá voi → Cú mèo, xếp xen với Kem ở đầu và Mèo trong hộp ở cuối).
4. Sau khi duyệt, level dựng thẳng trong Unity (người dùng chốt 2026-12-20: không dùng bản web nữa, không làm bản web). Cách nhập vào Unity giao trong brief riêng; chưa làm bước này.

## Ngoài phạm vi, phát hiện khi đọc nguồn

- `Prototype/web-v2/levels.js` hiện có 11 sản phẩm (35 mảnh), không phải 9 như đặc tả: thêm Cáo nhỏ quấn khăn (`fox`) và Cún con trong giỏ (`dogbasket`). Chú thích trong source ghi `dogbasket` lấy từ "Color Page: dogBasket", tức cũng là hình tách từ game khác. Nếu hai sản phẩm này được đưa vào bản phát hành thì `dogbasket` cũng cần thay, và nguồn gốc của `fox` cần kiểm tra.
