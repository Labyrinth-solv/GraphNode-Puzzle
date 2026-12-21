# Đề xuất sản phẩm hell v1

Ngày: 2026-12-21. Chưa commit.

| Sản phẩm | Trạng thái | Dữ liệu |
|---|---|---|
| H1. Khinh khí cầu chắp vải | **Đã duyệt** 2026-12-21, chờ nhập Unity | `shapes.json` |
| H2. Bộ đồ len cho bé | **Bị từ chối** 2026-12-21 ("quá xấu", cần casual dễ thương hơn). Giữ làm lịch sử thiết kế | `shapes.json` |
| H3. Nhím con che ô lá | **Chờ duyệt**, thay H2 | `shapes-h3.json` (file riêng) |

`shapes.json` vẫn giữ đúng từng byte như lúc H1 được duyệt (md5 `144d9bd03ec13954b4602db18043a031`), vì session nhập Unity đang đọc file này. H3 được ghi riêng vào `shapes-h3.json` cho tới khi duyệt.

Trang duyệt: https://claude.ai/artifact/PZw9jERLuS7d8ZNWu22RfM. Các bảng hell nằm dưới bảng "7. Cú mèo trên cành (v1)": `Tổng quan hell v1`, `H1`, `H2` và `H3. Nhím con che ô lá (hell v1, thay H2)`. Mọi bảng cũ được giữ nguyên.

## Bối cảnh

Từ 2026-12-21 chủ dự án đổi hướng độ khó:
- mức dễ chỉ dùng cho hướng dẫn;
- mức vừa để khởi động;
- phần lớn màn ở mức khó đến địa ngục.

Hiện chỉ Mèo trong hộp là hell. Không mảnh nào của products-v1 lên được hell, vì mảnh nhiều node kéo nhất (`owl_branch`) chỉ có 7. Đề xuất này thêm **2 sản phẩm hell mới, 3 mảnh mỗi sản phẩm, tổng 6 mảnh hell**.

Hai sản phẩm theo phong cách may đắp vải ấm áp của 7 sản phẩm v1 đã duyệt. Hình tự thiết kế, không lấy từ game hay sản phẩm khác (AGENTS mục 9).

## H1. Khinh khí cầu chắp vải

**Câu chuyện:** Bé Na sắp theo bố mẹ chuyển nhà ra đảo. Cô giáo mẫu giáo đặt một bức treo tường khinh khí cầu để Na treo ở phòng mới, nhớ lớp cũ.

| Thứ tự chơi | Mảnh | Hình | Vải |
|---|---|---|---|
| 1 | Bóng khí cầu (`balloon_envelope`) | Đỉnh tròn, thắt dần về cổ. Dây lúc đầu căng ở đỉnh và hai sườn dưới. | nỉ hồng đất `#E3A6A1` |
| 2 | Giỏ mây (`balloon_basket`) | Vành độn bản rộng, thân thuôn, đáy tròn. | nỉ nâu mây `#C99A5B` |
| 3 | Dây cờ (`balloon_bunting`) | Dây võng ở trên, bốn lá cờ đuôi nhọn liền nhau. | nỉ xanh xám `#9DB8C9` |

**Ghép:** bóng nằm dưới cùng, dây cờ vắt ngang bụng bóng, giỏ treo dưới cổ bóng. Bốn sợi thừng nối bóng với giỏ là decor, không phải mảnh.

**Decor:**
- bóng chắp ba múi (hồng đất, mù tạt, kem), có đường may dọc múi và miếng vá trái tim;
- giỏ đan ô, vành độn khâu chỉ;
- dây cờ bốn màu chấm bi.

## H2. Bộ đồ len cho bé

**Câu chuyện:** Bà Tư muốn đan cho đứa cháu đầu lòng một bộ đồ len đón mùa đông đầu tiên, mà mắt bà đã kém. Bà nhờ tiệm cắt sẵn áo, mũ và găng để bà chỉ việc khâu ghép.

| Thứ tự chơi | Mảnh | Hình | Vải |
|---|---|---|---|
| 1 | Áo len (`knit_sweater`) | Tay raglan: vai dốc nối thẳng ra cổ tay, cổ khoét lõm. | len xanh lá xám `#A9C1A0` |
| 2 | Găng tay (`knit_mitten`) | Găng một ngón, ngón cái chĩa trái, cổ găng bo len. | len mù tạt `#E9C46A` |
| 3 | Mũ len (`knit_beanie`) | Mũ có quả bông, thân phồng, vành bo. | len hồng đất `#E3A6A1` |

**Ghép:** áo nằm giữa; găng đặt chéo góc trái dưới, chạm cổ tay áo; mũ đội lệch góc phải trên.

**Decor:**
- áo có bo len ở cổ, cổ tay và gấu, trái tim giữa ngực, gân chữ V;
- găng có cổ bo và bông tuyết khâu chỉ;
- mũ có quả bông màu kem.

## H3. Nhím con che ô lá (thay H2, phong cách casual)

**Câu chuyện:** Bé Su sợ tiếng mưa rơi trên mái tôn. Bố đặt tiệm may một chiếc gối nhím con che ô lá phong để Su ôm khi trời mưa và đếm giọt mưa cho tới lúc ngủ.

Đề tài tự chọn, khác các sản phẩm cũ (Cupcake, Vịt, Nấm, Hạt dẻ, Hướng dương, Bonsai, Dâu). Trước khi chọn, đã tra `Assets/Docs/ShapeData/catalog.json`: kho không có nhím hay lá phong. Hình dựng từ toạ độ cực trong `design.js` (`hedgeBack`, `leafRing`), không đồ theo ảnh nào.

| Thứ tự chơi | Mảnh | Hình | Vải |
|---|---|---|---|
| 1 | Lưng gai (`hedge_back`) | Vòm lưng có bốn gai mềm xếp đều, mông tròn, bụng phẳng. | nỉ nâu hạt dẻ `#B5733F` |
| 2 | Mặt nhím (`hedge_face`) | Đầu tròn mập, mõm nhọn chĩa phải, đáy có hai bàn chân. | nỉ kem đào `#FFD7A3` |
| 3 | Ô lá phong (`hedge_leaf`) | Lá năm thùy: ba thùy lớn ở trên, hai thùy nhỏ ở dưới. | nỉ cam lá `#FF8A3D` |

**Ghép:** ô lá nằm sau cùng ở góc phải trên, cán ô chạy xuống tay nhím; lưng gai ở bên trái; mặt nhím đè lên mép trước của lưng gai.

**Decor:**
- mắt đen to có hai đốm sáng, má hồng to, mũi nâu tròn, miệng cười nhỏ, tai tròn có lòng hồng, bàn tay ôm cán ô;
- gai có vạch nâu sẫm và vệt bóng trắng;
- lá có gân sáng màu tỏa từ cuống;
- giọt mưa xanh rơi bên trái ô.

## Bộ đặc điểm phong cách casual (học từ dữ liệu tham chiếu, dùng lại cho thiết kế sau)

Nguồn đã xem, chỉ để rút ra đặc điểm chung:
- ảnh trong `Assets/Docs/ShapeData/reference_images`;
- ảnh `*_reference.png` trong `output/removed-colorpage-products/`.

Không đồ lại, không lấy toạ độ, không làm biến thể của hình nào (AGENTS mục 9).

1. **Khối:** mập, tròn, chân ngắn, đầu to so với thân (khoảng 1:1). Đường viền ngoài ít góc nhọn; chỗ nhọn (mỏ, mõm, gai, thùy lá) cũng được bo đầu.
2. **Chia mảng:** hai đến ba mảng màu lớn mỗi hình, mảng nào cũng đọc rõ khi thu nhỏ còn khoảng 100 px. Chi tiết nhỏ chỉ đặt ở vùng mặt.
3. **Nét:** viền ngoài dày (khoảng 3–5 pt ở cỡ màn may), dùng màu sẫm cùng tông với vải thay vì một màu mực chung. Không dùng nét chỉ đứt trên viền chính.
4. **Tô màu:** màu nền bão hòa vừa, tươi hơn bộ pastel v1. Phẳng ở nửa trên, có một mảng tối cùng tông ở một phía (thường là dưới hoặc phải), và một vệt bóng trắng hình bầu dục nghiêng ở góc trên trái.
5. **Mặt:** mắt đen hình bầu dục đứng, có một đốm sáng lớn và một đốm nhỏ; má hồng tròn to, hơi trong; miệng cười nhỏ hoặc chữ "w". Mặt đặt thấp, gần mũi hoặc mõm.
6. **Phối màu:** một màu chính ấm (cam, vàng, nâu, hồng) đi cùng một màu nhấn tương phản (xanh trời, xanh lá) cho đạo cụ hoặc nền, và kem hoặc đào cho bụng và mặt.
7. **Đạo cụ kể chuyện:** mỗi sản phẩm có một đạo cụ nhỏ (ô, giỏ, nơ...) và một chi tiết bối cảnh (giọt mưa, sóng...) nằm ngoài mảnh, làm decor.
8. **Ánh xạ sang mảnh chơi:** mỗi mảng màu lớn là một mảnh; cạnh uốn đặt ở các vòm tròn (đỉnh đầu, lưng, thùy lá) để phần cong là việc người chơi phải làm.

Cách bật trong công cụ: đặt `style: 'casual'` cho sản phẩm trong `design.js`. Khi đó `render.js` vẽ màu phẳng, viền dày cùng tông, và để decor tự vẽ mảng tối và vệt bóng.

## Số đo cổng kiểm tra

Đo bằng `node Prototype/products-hell-v1/build.js`. Lệnh dùng `core.js` và `startgen.js` của web-v2 ở chế độ chỉ đọc.

Cổng hell lấy từ mục "Cổng kiểm tra bắt buộc khi làm nội dung mới" trong đặc tả:
- ≥ 2 ghim khóa, trong đó có một cặp cách nhau ≥ 0,25;
- ≥ 8 node kéo;
- ≥ 3 cạnh `bendFree`;
- ngưỡng ≥ 98%.

Cổng chung (áp cho mọi tier):
- node lời giải cách nhau ≥ 0,20, và lúc đầu cũng ≥ 0,20;
- dây cung cạnh uốn ≥ 0,28;
- lề viền lời giải ≥ 0,030 và lề dây lúc đầu ≥ 0,018;
- lời giải tự chấm ≥ 99,9%;
- cắm đủ chốt mà chưa uốn thì dưới ngưỡng;
- startgen không cảnh báo.

**Kết quả: cả 9 mảnh đạt, startgen không cảnh báo.**

| Mảnh | Node | Kéo | Ghim khóa (chỉ số) | Cặp ghim xa nhất | Cạnh uốn (dây cung) | Node gần nhất: lời giải / lúc đầu | Lề: lời giải / lúc đầu | Tự chấm | Cắm đủ chốt chưa uốn | Điểm đầu | Rung ±0,015 (p10) |
|---|---|---|---|---|---|---|---|---|---|---|---|
| balloon_envelope | 10 | 8 | 2 (2, 6) | 0,85 | 3 (0,32 / 0,29 / 0,29) | 0,22 / 0,21 | 0,045 / 0,080 | 100% | 81,3% | 15,2% | 96,7% |
| balloon_basket | 10 | 8 | 2 (2, 7) | 0,98 | 4 (0,44 / 0,44 / 0,36 / 0,36) | 0,22 / 0,21 | 0,060 / 0,060 | 100% | 77,4% | 14,9% | 96,6% |
| balloon_bunting | 10 | 8 | 2 (5, 8) | 0,46 | 4 (0,44 / 0,44 / 0,34 / 0,34) | 0,22 / 0,20 | 0,060 / 0,084 | 100% | 76,8% | 6,7% | 92,7% |
| knit_sweater | 10 | 8 | 2 (0, 5) | 0,88 | 4 (0,45 / 0,42 / 0,42 / 0,45) | 0,23 / 0,21 | 0,040 / 0,064 | 100% | 73,5% | 12,3% | 95,6% |
| knit_mitten | 11 | 9 | 2 (1, 5) | 0,89 | 3 (0,29 / 0,52 / 0,30) | 0,22 / 0,21 | 0,040 / 0,066 | 100% | 77,9% | 15,2% | 96,4% |
| knit_beanie | 10 | 8 | 2 (1, 7) | 0,95 | 4 (0,30 / 0,42 / 0,42 / 0,30) | 0,22 / 0,20 | 0,046 / 0,068 | 100% | 78,6% | 14,0% | 96,6% |
| hedge_back | 10 | 8 | 2 (0, 5) | 0,84 | 3 (0,36 / 0,29 / 0,60) | 0,21 / 0,23 | 0,032 / 0,060 | 100% | 76,0% | 12,6% | 96,1% |
| hedge_face | 10 | 8 | 2 (4, 7) | 0,72 | 4 (0,32 / 0,30 / 0,30 / 0,32) | 0,21 / 0,22 | 0,050 / 0,050 | 100% | 79,2% | 11,2% | 96,5% |
| hedge_leaf | 10 | 8 | 2 (3, 8) | 0,60 | 4 (0,31 / 0,29 / 0,29 / 0,29) | 0,21 / 0,21 | 0,093 / 0,072 | 100% | 69,3% | 13,4% | 94,3% |

Ghi chú về số đo:
- Mọi mảnh có ngưỡng 98% và tier `hell`.
- Điểm đầu nằm trong khoảng startgen của hell (2–16%).
- "Rung ±0,015 (p10)" là điểm ở phân vị 10 khi lắc mọi node kéo lệch tối đa 0,015 quanh lời giải. Đây là số tham khảo, không phải cổng. Ở ngưỡng 98%, người chơi phải đặt node rất sát, đúng tinh thần hell.
- Khoảng cách nhỏ nhất ở lúc đầu là 0,205 (`balloon_bunting`) và 0,204 (`knit_beanie`), làm tròn thành 0,20 trong bảng. Cả hai vẫn đạt ngưỡng 0,20.
- Bộ đồ len to hơn vòng chỉ nên được co đều cho lọt bán kính 150, giống `fitProductPlaces` của web-v2. `place` ghi trong `shapes.json` là giá trị sau khi co. Nhím con (bán kính thô 167,8) cũng được co. Khinh khí cầu có bán kính 135,4 nên không phải co.
- `hedge_back` có lề viền lời giải 0,032, sát mức 0,030 nhưng vẫn đạt.

## Cách hiển thị khi chơi

Theo hướng mới, ở mức khó và địa ngục hình mẫu bị ẩn khi chơi nhưng ghim khóa vẫn hiện. Ô "Lúc đầu" trên trang duyệt vẽ đúng như vậy: chỉ có dây lúc đầu, node kéo và ghim khóa, không có viền mẫu hay dấu chốt. Ô "Lời giải" vẫn vẽ đủ để người duyệt thấy hình đích.

Ở mỗi mảnh, hai ghim khóa được đặt xa nhau và lệch nhau, để người chơi dò được hướng và cỡ hình khi không còn hình mẫu.

## Tệp

- `design.js`: định nghĩa ba sản phẩm H1, H2, H3 (node, kiểu node, cạnh uốn, độ uốn lời giải, vải, vị trí ghép, decor, `status`).
- `build.js`: dựng level, chạy startgen, kiểm tra cổng chung và cổng hell, rồi ghi dữ liệu. Lệnh trả mã lỗi 1 khi có mảnh vi phạm.
  - `node build.js`: bộ chính (H1 + H2), ghi `shapes.json`.
  - `node build.js --set=h3`: ghi `shapes-h3.json`.
  - `--json=<đường dẫn>`: ghi dữ liệu ra chỗ khác, dùng để so từng byte với `shapes.json`.
  - Thêm một thư mục (`node build.js _out`) thì ghi thêm trang xem thử.
- `render.js`: vẽ SVG cho trang duyệt. Chép từ products-v1, thêm cách vẽ lúc đầu cho khó và địa ngục, và kiểu vẽ casual.
- `shapes-h3.json`: dữ liệu H3, cùng schema với `shapes.json`.
- `shapes.json`: dữ liệu để nhập. Gồm `sol`, `start`, `solBend`, `startBend`, `free`, `locked`, `bendFree`, `types`, `fabric`, `place` (sân khấu 300×300), `placeWebV2` (canvas 390×844), viền và số đo. Cùng schema `graphnode-products-proposal/1` với products-v1, thêm trường `set: "products-hell-v1"`.

Công cụ chỉ đọc `Prototype/web-v2`, không ghi gì vào đó, và không đụng tới `Prototype/products-v1`.

## Việc sau khi duyệt

Nhập vào Unity bằng một brief riêng cho session đang giữ Unity Editor, cùng cách đã làm với products-v1. H1 nhập từ `shapes.json` (chỉ lấy sản phẩm `balloon`, bỏ `knitset`). Nếu H3 được duyệt thì nhập từ `shapes-h3.json`.

Cần chốt khi nhập:
- vị trí các sản phẩm hell trong thứ tự màn, ví dụ xen giữa các sản phẩm khó hoặc đặt cuối bản 1.0;
- màu `stageBg` có giữ như đề xuất không (`#E3ECF2` cho khí cầu, `#DDEBF5` cho nhím).
