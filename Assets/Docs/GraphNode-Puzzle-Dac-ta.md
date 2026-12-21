# Plan phát triển: Game cắt vải theo hình mẫu

Nov 2, 2026 · @Duc

## Tổng quan

Bản prototype đầu tiên chỉ kiểm chứng một vòng chơi: kéo điểm của graph để viền ngoài khớp hình mẫu, thanh khớp đạt ngưỡng thì màn tự hoàn thành. Câu hỏi cần trả lời: người chơi có tự muốn chơi tiếp sau 15–20 màn không.

**Mục đích tài liệu:** đây là đặc tả đầu vào để làm bản cuối trên Unity chuẩn production. Bản thử web chỉ dùng để kiểm chứng luật và cảm giác; mục "Chuẩn production trên Unity" ghi các yêu cầu kỹ thuật, hiệu năng, kiểm thử và phát hành.

**Bản gốc của tài liệu:** file `Assets/Docs/GraphNode-Puzzle-Dac-ta.md` này trong repo của project. Bản trên Claude Docs dùng để đọc và bình luận; khi hai bản khác nhau thì bản trong repo đúng.

**Mốc mới nhất (2026-12-21): đã thay 7 sản phẩm ColorPageData bằng 7 sản phẩm tự thiết kế (products-v1, người dùng duyệt 2026-12-20).** Cùng ngày phân bổ lại độ khó và thêm sản phẩm hell Khinh khí cầu chắp vải (products-hell-v1, duyệt 2026-12-21; H2 Bộ đồ len bị từ chối). Bộ 1.0 có **10 sản phẩm, 30 mảnh: 2 `easy`, 3 `medium`, 19 `hard`, 6 `hell`**. Kem và Mèo trong hộp giữ từ web-v2; 7 sản phẩm v1 và Khinh khí cầu nhập thẳng vào Unity bằng `Tools/ProductsV1`, không qua bản web. Thứ tự chương và bảng mảnh ở mục [Bộ sản phẩm 1.0](#bộ-sản-phẩm-10-products-v1-2026-12-21).

**Mốc trước (2026-11-12, người dùng chốt):** Unity lấy trực tiếp **`Prototype/web-v2`** làm chuẩn, không dùng web-demo làm nguồn trung gian. Đã nhập **9 sản phẩm, 27 mảnh** (14 `medium`, 10 `hard`, 3 `hell`), gồm Mèo trong hộp mới nhất. Giữ vị trí thanh Độ khớp và Bộ vải ghép hiện tại của Unity; menu chọn màn chỉ có trong Play Mode của Editor, không có trong bất kỳ bản build nào. Xem mục [Đồng bộ web-v2 ngày 2026-11-12 và phạm vi chuyển sang Unity](#đồng-bộ-web-v2-ngày-2026-11-12-và-phạm-vi-chuyển-sang-unity). Các mốc 14/17/24 mảnh ở phần lịch sử bên dưới không phải nội dung runtime hiện tại.

**Quy trình đang dùng:** `node Tools/WebV2/export-unity.js` → menu Unity `GraphNode/Content/Import Web V2 Content` → EditMode. Script đọc trực tiếp v2, ghi dữ liệu level/màu/sản phẩm và fixture 27 mảnh riêng ở `Fixtures/WebV2`; giữ hai bộ fixture cũ làm regression. Kiểm chứng lần cập nhật này: **734/734 EditMode**, gồm tái sinh từ seed, giải 27 mảnh qua lệnh kéo/thả bằng cấu hình tier đã nhập, đối chiếu catalog/lớp/hình mảnh và thao tác menu chọn màn. Chưa vào Play Mode hoặc build/thử thiết bị.

**Giao diện cụm chọn màn (ảnh mẫu người dùng, 2026-11-12):** pill `Màn N` và mũi tên, badge độ khó độc lập, bánh răng; Baloo 2 ExtraBold cho nhãn chính và badge, SemiBold cho danh sách. Màu/hình học lấy từ `drawTop()` của web-v2, sprite riêng trong `Assets/Art/Sprites/WebV2Header`. Giữ nguyên bố cục Độ khớp và Bộ vải ghép của Unity. Không có hai nút `Ngưỡng thắng`/`Màu vùng tô` trong Unity. Cụm chọn màn vẫn chỉ dành cho Play Mode trong Editor như yêu cầu trước.

- **Nền tảng:** Unity 2D, mobile màn hình dọc (iOS, Android), thao tác một ngón tay.
- **Trong phạm vi:** node tròn kéo vào chốt trên viền mẫu, uốn cạnh, node bị khóa, luật viền ngoài, thanh khớp, auto-snap và animation hoàn thành, mảnh vải ghép vào sản phẩm, khoảng 20 màn, lưu tiến trình trên máy, màn Home tiệm may với khách ở quầy và bong bóng suy nghĩ.
- **Ngoài phạm vi:** các lớp meta mở rộng (xem mục Meta loop: tiệm may), quảng cáo, IAP, sự kiện, các loại điểm và cạnh mới.
- **Chỉ số đề xuất khi test:** hơn 90% người thử qua màn 1–10 không cần hướng dẫn thêm; mỗi màn trung bình 30–90 giây; phần lớn người thử tự chơi quá màn 15.

## Core gameplay loop

Mỗi màn là một vòng kéo điểm và xem thanh khớp; không có nút Cắt và không có thua, chỉ có chưa xong.

1. **Vào màn:** hình mẫu hiện thành bóng mờ trên vải và thẻ nhỏ phía trên. Graph ở trạng thái xáo trộn, thanh khớp khoảng 30–60%.
2. **Kéo điểm vào chốt, uốn dây:** người chơi kéo node vào các chốt đánh dấu trên viền mẫu, rồi kéo thân dây để uốn cạnh cho khớp viền cong (bản web 2, mục Chốt trên viền mẫu và Uốn cạnh). Viền ngoài (đường cắt) cập nhật trực tiếp, thanh khớp tăng giảm theo.
3. **Đạt ngưỡng:** khi người chơi thả tay mà độ khớp đạt ngưỡng thì thao tác bị khóa và chuyển ngay sang bước 4, không có bước chờ điểm sáng chạy kiểm tra. Bảng thắng chỉ hiện sau cảnh cắt và ghép. Chưa đạt thì tiếp tục kéo, không giới hạn số lần kéo; có nút Gợi ý (dùng booster) và Đặt lại.
4. **Auto-snap:** khóa thao tác, đường cắt biến về đúng đường viền hình mẫu.
5. **Cắt:** kéo chạy dọc viền, miếng vải nhấc lên, đổ màu hoặc hoa văn.
6. **Ghép vào sản phẩm:** mảnh vải bay vào sản phẩm đang may dở. Đủ mảnh thì chạy màn lộ diện sản phẩm.
7. **Màn kế tiếp:** tự chuyển sau khoảng 0,5 giây, hoặc chạm để chuyển ngay.

## Cơ chế chi tiết

Người chơi di chuyển điểm và uốn cạnh; số điểm, số cạnh và cách nối cố định theo level. Phần giải đố nằm ở chỗ tìm bố cục để đường bao ngoài thành hình mẫu: đưa node vào đúng chốt theo đúng thứ tự vòng, rồi uốn các cạnh cong cho khớp viền.

**Thuật ngữ (từ bản web 2, 2026-11-09):**

| Từ | Nghĩa |
| --- | --- |
| Node | Điểm người chơi kéo. Chỉ còn một kiểu hiển thị: ghim tròn |
| Ghim khóa | Node bị khóa (mục Node bị khóa), vẽ thêm đầu ghim kim may |
| Chốt | Điểm đích cố định trên viền mẫu, mỗi chốt là vị trí lời giải của một node, vẽ bằng mũi thêu dấu ×. Không phải "ghim" |
| Ghim giữa cạnh | Ý tưởng cũ (mục Ghim giữa cạnh), không dùng, khác với chốt |
| Độ uốn | Tham số cong của từng cạnh vòng, người chơi đổi bằng cách kéo thân dây (mục Uốn cạnh) |
| Cạnh uốn (`bendFree`) | Cạnh bắt đầu thẳng, người chơi phải tự uốn; được tính phạt độ uốn |

### Graph

- **Điểm (node):** vị trí, loại (thẳng hoặc cong). Kéo được trong phạm vi tấm vải, không ra ngoài mép, trừ node bị khóa.
  - **Bản web 2 (đã chốt 2026-11-09):** không còn quy định cạnh thẳng, cạnh cong khi chơi: mọi node vẽ là ghim tròn và cạnh nào cũng uốn được. Trường loại (`c`, `s`) chỉ còn quyết định hình lời giải: cạnh có một đầu `s` có độ uốn lời giải bằng 0 (thẳng ở đáp án, như đỉnh nhọn), nhưng người chơi vẫn uốn được nó.
- **Vòng (ring):** mỗi level có một vòng node theo thứ tự cố định; hai node liền kề trên vòng (kể cả node cuối với node đầu) nối bằng một cạnh vòng. Mọi node đều nằm trên vòng; đồ thị không có nhánh treo hay node thừa ra ngoài vòng (đã chốt). Vòng quyết định tiếp tuyến của điểm cong, chiều của cạnh, đường chạy của điểm sáng và danh sách node phải sáng khi kiểm tra. Vòng là cấu trúc dữ liệu, không phải viền ngoài: khi người chơi kéo, viền ngoài có thể khác vòng (cạnh chéo nhau, node lọt vào trong).
- **Cạnh trong (inner edge):** cạnh nối thêm giữa hai node, không thuộc vòng. Cạnh trong có thể nằm trên viền ngoài nếu người chơi xếp như vậy.
  - **Khi nào dùng (đã chốt 2026-11-04):** chỉ thêm cạnh trong khi nó thật sự có khả năng lòi ra thành viền lúc người chơi xếp sai, tức là tạo thêm một ràng buộc giải đố. Ở lời giải, cạnh trong nằm lọt trong hình nên bị tô lấp và không hiện trên hình mẫu; trên vải nó vẽ mờ, nên nếu không có vai trò giải đố thì người chơi chỉ thấy một đường lạ không có trong hình mẫu. Mảnh nhỏ, ít node (khoảng 5–6 node kéo được) mặc định không có cạnh trong. Bản web đã bỏ cạnh trong ở thân nấm, ốc quế và thân áo khoác vì lý do này.
  - **Giới hạn hiện tại:** vì cách chấm tô đầy mọi thứ bên trong viền, cạnh trong không thể dùng để vẽ một đường chi tiết ở giữa hình. Hướng mở rộng ở mục "Ý tưởng mở rộng: nét chi tiết bên trong".
- **Cạnh (edge):** gồm cạnh vòng và cạnh trong, cố định theo level. Cạnh được phép cắt chéo nhau.
- **Hình dạng cạnh:** có ít nhất một đầu là điểm thẳng thì là đoạn thẳng. Nối hai điểm cong là đường cong Hermite bậc ba đi qua đúng hai đầu, tiếp tuyến lấy kiểu Catmull-Rom (luật ở mục dưới). Từ bản web 2, hình dạng cạnh vòng do độ uốn của cạnh quyết định (mục Uốn cạnh); luật trên chỉ dùng để tính độ uốn lời giải.
- **Số điểm lấy mẫu mỗi cạnh:** 20 đoạn khi vẽ lên mặt nạ và khi tính đường chạy của điểm sáng; 24 đoạn khi dựng viền lời giải (hình mẫu, vị trí ghim, cảnh cắt). Giữ đúng hai số này để số liệu khớp bản thử.

### Luật tiếp tuyến của điểm cong

Theo bản thử. Đã chốt giữ nguyên trong bản chính để số liệu đối chiếu khớp (lý do ở mục Cần chốt).

- Tiếp tuyến của node cong `i`: `T(i) = (vị trí node sau i trên vòng − vị trí node trước i trên vòng) × 0,5`.
- Cạnh vòng đi từ `a` sang node sau nó: tiếp tuyến đầu `a` là `T(a)`; đi ngược sang node trước thì dùng `−T(a)`. Đầu `b` tính đối xứng như vậy.
- Cạnh trong (hai đầu không liền kề trên vòng): ở mỗi đầu, chọn `T` hoặc `−T` sao cho tích vô hướng với hướng `b − a` không âm.

### Node bị khóa

Node bị khóa đứng yên suốt màn; người chơi phải sắp xếp các node còn lại quanh nó để viền ngoài thành hình mẫu.

- **Luật:** không kéo được nhưng vẫn là một phần của graph. Các cạnh nối vào nó vẫn thẳng hoặc cong theo loại của nó, và nó có thể nằm trên viền ngoài hoặc bên trong.
- **Hiển thị:** ghim tròn màu nhạt (bản web 2; trước đây giữ hình vuông hoặc tròn theo loại), thêm ghim kim may và viền xám. Chạm vào thì node lắc tại chỗ và rung nhẹ để báo không kéo được. Chạm vào ghim khóa mà trúng đoạn giữa một dây nối thì bắt sang uốn dây (mục Thao tác trên màn hình nhỏ).
- **Vai trò giải đố:** cố định một phần lời giải nên thu hẹp số cách sắp xếp, buộc người chơi suy luận các node khác phải đi đâu. Node khóa đặt ở chỗ trái trực giác, ví dụ nằm sâu trong lòng hình, tạo ra màn "aha".
- **Auto-snap:** như mọi màn, đường cắt biến về viền hình mẫu; node khóa mờ đi cùng các node khác.
- **Thiết kế level:** lời giải phải hợp lệ khi node khóa giữ nguyên chỗ. Công cụ tối ưu lời giải và xáo trộn bỏ qua node khóa.

### Chốt trên viền mẫu (đã chốt 2026-11-09, bản web 2)

Người dùng đổi cơ chế giải đố: vị trí đích của mọi node hiện sẵn trên viền mẫu dưới dạng chốt. Vòng giải đố thành hai bước: **đưa node vào đúng chốt theo đúng thứ tự vòng, rồi uốn cạnh cho khớp viền** (mục Uốn cạnh).

- **Chốt luôn hiện (đã chốt):** số chốt bằng số node, mỗi chốt ở đúng vị trí lời giải của một node; không có chốt mồi. Ở màn gấp, chốt của nửa gương vẽ mờ đối xứng qua mép gấp.
- **Node nào vào chốt nào cũng được:** chốt không gắn với node cụ thể. Đặt sai thứ tự vòng thì viền bắt chéo, độ khớp thấp, người chơi tự thấy.
- **Hút về chốt:** khi kéo, node trong bán kính 4,8% bề rộng vải quanh một chốt trống bị hút về tâm chốt, lực tăng dần khi càng gần (tối đa 0,5 khoảng còn lại); vừa lọt vào phát tiếng gõ rất nhẹ và rung ngắn. Thả tay trong vùng hút thì node trượt hẳn vào tâm chốt (0,12 s như cũ); điểm chấm theo vị trí đã vào chốt. Node mép gấp chỉ hút về chốt mép gấp; node thường không hút về chốt nằm sau cây kim. Thay cho hút nhẹ về viền (mục Hút nhẹ về viền, nay là lịch sử).
- **Một bán kính "đã cắm":** node cách tâm chốt không quá 4,6% bề rộng vải thì chốt tính là đã lấp. Bộ đếm, điều kiện thắng, gợi ý uốn, nút kéo dây, hiệu ứng khớp dây và việc coi chốt đã có node đều dùng chung số này (sửa 2026-11-09: trước đó có bốn bán kính khác nhau, nên nút kéo dây có thể sáng khi bộ đếm còn báo chưa cắm). Ghim khóa luôn tính là đã cắm vào chốt của nó.
- **Bộ đếm chốt:** trên thẻ thông tin có `Chốt: X/Y`, đủ thì đổi màu xanh xô thơm. Ghim khóa tính sẵn vào X.
- **Điều kiện thắng kép:** thả tay mà độ khớp (đã trừ phạt độ uốn) đạt ngưỡng **và** mọi chốt đã lấp.
- **Đặt theo thứ tự khác lời giải (sửa 2026-11-09):** độ uốn và phần phạt so theo số thứ tự cạnh, nên trước đây chỉ đúng một cách gán node vào chốt là thắng được (bản cũ: lá số 8 đặt xoay vòng tối đa 86,9% so với ngưỡng 96%). Luật: khi mọi chốt đã lấp và cách đặt là một vòng xoay hay soi gương của vòng lời giải (ghim khóa đứng yên, node mép gấp vẫn ở mép gấp), game đánh số lại node và cạnh theo chốt. Dây chưa uốn nhận độ uốn ban đầu của cạnh mới; dây đã uốn giữ nguyên hình (đổi dấu nếu ngược chiều). Node trông giống nhau nên người chơi không thấy gì. Kiểm tra lúc thả node vào chốt và lúc thả cây kim.
- **Gợi ý khi đứng yên:** không chạm quá 2,8 s mà còn chốt trống thì mọi chốt trống phát sóng vàng mật ong nhịp thở 1,4 s; chạm màn hình là tắt. Khi đang kéo node, các chốt trống sáng nhẹ và tỏa sóng để dẫn đường.
- **Âm thanh:** cắm chốt phát tiếng chốt gỗ hoặc cúc áo ở dải 523–880 Hz, cao độ leo theo số chốt đã lấp (đô, rê, mi, sol, la; chốt cuối thêm quãng năm); thả ra khoảng trống là tiếng rơi êm trên vải. Rung kép ngắn khi cắm.
- **Số tạm (ScriptableObject cấu hình):** bán kính hút 4,8%, lực 0,5, bán kính "đã cắm" 4,6%, thời gian chờ gợi ý 2,8 s.

### Uốn cạnh (đã chốt 2026-11-09, bản web 2)

Mỗi cạnh vòng có một **độ uốn** `h`: độ phồng của dây so với đoạn thẳng nối hai đầu, theo pháp tuyến của cạnh, đo theo bề rộng vải. Người chơi đổi độ uốn bằng cách kéo thân dây.

- **Độ uốn lời giải:** tính một lần lúc vào màn từ hình lời giải theo luật tiếp tuyến Catmull-Rom (mục Luật tiếp tuyến của điểm cong): `h = 0,125 × ((T(a) − T(b)) · n)`, `n` là pháp tuyến đơn vị của cạnh. Cạnh có đầu `s` hoặc nằm ngoài đoạn cắt của màn gấp có độ uốn lời giải 0. Level có thể đặt tay độ uốn lời giải của từng cạnh bằng `solBendOverride` (mục Dữ liệu một level), dùng khi mút hay vòm của hình chỉ do uốn cạnh tạo nên. `h` đúng bằng độ phồng ở giữa dây.
- **Hình dạng cạnh khi chơi:** Hermite bậc ba qua hai đầu, tiếp tuyến hai đầu pha giữa hướng dây thẳng và tiếp tuyến Catmull-Rom theo độ uốn hiện tại, rồi cộng thêm phần lệch theo pháp tuyến để chỗ phồng giữa dây bằng đúng `h`. Công thức chính xác lấy theo `edgePoly` của bản web 2 làm số liệu đối chiếu cho test.
- **Cạnh uốn (`bendFree`):** những cạnh người chơi phải tự uốn. Chúng bắt đầu thẳng (độ uốn 0); mọi cạnh khác bắt đầu ở đúng độ uốn lời giải. Level ghi rõ danh sách này; nếu bỏ trống thì công cụ sinh chọn theo mức độ khó (tối đa 1 cạnh ở mức dễ, 2 ở mức vừa và khó; ưu tiên cạnh cong rõ và dài, có ít nhất một đầu kéo được).
- **Mọi cạnh uốn được (đã chốt):** người chơi kéo được thân dây của bất kỳ cạnh nào, kể cả cạnh thẳng ở lời giải và cạnh giữa hai ghim khóa; uốn sai thì độ khớp giảm.
- **Đích độ uốn theo chốt (đã duyệt 2026-11-09, có trong web-demo và web-v2):** đích của một cạnh không lấy theo số thứ tự cạnh mà theo chốt hai đầu dây đang nằm (bán kính "đã cắm" chung). Nếu hai chốt đó là hai đầu của một cạnh lời giải thì đích là độ uốn lời giải của cạnh đó, đổi dấu nếu dây đi ngược chiều; nếu một đầu chưa ở chốt, hoặc hai chốt không liền nhau trên viền mẫu, thì cạnh **không có đích**. Nam châm dây, hiệu ứng khớp dây, gợi ý uốn và sóng nhắc khi đứng yên đều dùng đích này. Lý do: trước đây dây vẫn bị hút về độ uốn lời giải khi hai đầu chưa ở chốt (dây "snap" mà không khít viền), và hút về sai độ uốn khi node cắm chốt theo thứ tự khác lời giải.
- **Kéo dây:** chỉ bắt được thân dây ở đoạn giữa (25–75% chiều dài, mục Thao tác trên màn hình nhỏ); trong lúc kéo, ngón tay trượt tự do trong 14–86%. Độ uốn kẹp trong ±0,18. Khi cạnh có đích: gần đích (trong 3,5%) thì dây bị hút về đó, lực tối đa 0,5; thả tay trong vùng hút thì dây trượt hẳn về đích. Cạnh chưa có đích thì không hút, dây uốn tự do. Gần 0 (trong 1,8%) thì dây luôn bật về thẳng.
- **Phạt độ uốn trong thanh khớp (đã chốt):** điểm khớp hiện trên thanh = giao chia hợp − phạt độ uốn. Phạt = 0,18 × trung bình trên các cạnh uốn của `min(1,2; |h − h lời giải| / max(0,04; |h lời giải|))`. Nhờ vậy cắm đủ chốt mà chưa uốn thì luôn dưới ngưỡng (bản web 2: 63–88%, ngưỡng 94–96%), cách tính thắng khắt khe hơn.
- **Độ khắt khe do vùng hút quyết định (đã chốt, cố ý):** để còn thắng, độ uốn mỗi cạnh chỉ được lệch ±1,1–2,0% bề rộng vải (bản web 2), nhỏ hơn bán kính hút của dây (3,5%). Thực tế: thả dây trong vùng hút là thắng, ngoài vùng hút là không.
- **Gợi ý uốn ba tầng:** hiện cho **mọi cạnh có đích mà độ uốn còn lệch đích từ 1,2%**, không chỉ cạnh uốn (2026-11-09: trước đây chỉ cạnh `bendFree`, nên đường chéo của đôi lá bị uốn lệch không có gợi ý). Cạnh uốn hiện đậm, cạnh khác nhạt hơn (75%). Chỉ hiện khi đã buông tay (sau nhịp dừng 0,25 s, hiện dần 0,4 s); viền đích vẽ giữa chính hai đầu dây ở độ uốn đích:
  - quầng sáng vàng mật ong quanh dây cần uốn;
  - nút cúc len ở giữa dây làm chỗ để chạm;
  - sóng vòng cung nét đứt trôi từ dây sang phía viền mẫu, chỉ hướng kéo;
  - nền là vùng khuyết giữa dây và viền mẫu tô kem bơ nhạt, thở nhẹ.
- **Hiện theo từng cạnh (đã duyệt):** nút cúc và vùng khuyết của một cạnh hiện ngay khi cạnh đó có đích theo chốt và độ uốn còn lệch ít nhất 1,2%, không chờ cắm đủ cả màn.
- **Khớp dây khi thả:** thả dây đúng vào vùng hút của đích thì phát tia sáng (kể cả khi đích là đoạn thẳng, ví dụ nắn đường chéo của đôi lá về thẳng; trước 2026-11-09 chỉ cạnh cong mới có), với điều kiện dây thật sự được sửa: lúc bắt đầu kéo đã lệch đích từ 1,2%, hoặc trong lúc kéo bị kéo ra khỏi vùng hút; kéo nhẹ một dây đang đúng mà vẫn trong vùng hút thì không có hiệu ứng. Hiệu ứng gồm tia sáng chạy dọc dây (0,32 s), dây nảy đàn hồi tắt dần, bụi tơ bay ra, tiếng rút chỉ (quét 1,3 → 3,2 kHz) và một nốt kalimba, rung kép. Cạnh chưa có đích thì không có vùng hút nên không có hiệu ứng. Đang kéo thì im, chỉ rung rất nhẹ khi vào vùng hút.
- **Khớp dây theo chốt (đã duyệt):** khi một node vừa cắm vào chốt làm cạnh nối với nó (kể cả với ghim khóa) có đích và đang đúng độ uốn đích, cạnh đó phát hiệu ứng khớp dây trễ 50 ms sau tiếng cắm chốt.
- **Gợi ý (booster):** chọn giữa node xa chốt nhất và cạnh lệch đích nhiều nhất (chỉ xét cạnh có đích), cạnh thắng khi độ lệch nhân 2,2 lớn hơn khoảng cách của node.
- **Số tạm (ScriptableObject cấu hình):** hệ số phạt 0,18, mẫu số tối thiểu 0,04, trần 1,2; bán kính hút dây 3,5%, lực 0,5; bật về thẳng 1,8%; kẹp ±0,35 (trước 2026-11-12 là ±0,18); đoạn bắt dây 25–75%.
- **Kéo dây cung sâu (bản web 2, đồng bộ sang web-demo 2026-11-12):** biên độ uốn nới từ ±0,18 lên ±0,35 để các cung võng sâu (ví dụ cạnh 2 của Cụm cỏ, độ uốn lời giải −0,21) kéo được tới viền mẫu. Lúc bắt dây, ghi độ lệch theo pháp tuyến giữa điểm chạm và thân dây (`grabBias`); nếu dây gần thẳng (|độ uốn ban đầu| < 0,02) thì khi ngón tay trượt từ 8 tới 32 pt, độ lệch này được bù dần (đường cong smoothstep) để đỉnh cung bám đúng đầu ngón tay. Dây đã cong sẵn thì không bù.

### Snap khi thả tay (2026-11-12, bản Unity; số tạm)

Người chơi báo lỗi: viền đang lấp lánh "thả là thắng" nhưng thả tay lại không thắng. Đo trên lõi (17 mảnh × 400 lần kéo) thì lõi luôn đúng; nguyên nhân là ngón tay lăn đi vài mm lúc nhấc lên, kéo node hay dây ra khỏi vùng hút vốn hẹp (chốt 4,8%, dây 3,5%), cộng một lỗi phụ: kéo dưới ngưỡng 8 pt thì lúc thả bỏ qua cả snap lẫn kiểm tra thắng. Bản Unity sửa bằng ba lớp; số mặc định trong code vẫn là số bản web 2 (để test đối chiếu), số chơi thật nằm trong asset cấu hình (menu `GraphNode/Config/Apply Snap Feel Preset` đặt bộ số tạm dưới đây).

1. **Lấp lánh là lời hứa.**
   - Viền chỉ lấp lánh khi thả lúc đó là thắng: đủ ngưỡng và đủ chốt ngay bây giờ, hoặc đang kéo trong tầm snap mà snap xong sẽ thắng (lõi đặt thử vào đích, chấm điểm trên mặt nạ riêng, mỗi đích tính một lần mỗi lần kéo). Vì vậy thả trong tầm snap cũng lấp lánh trước, không thắng "bất ngờ".
   - Giữ trạng thái sẵn sàng: đã sẵn sàng liền ít nhất 0,1 s và chỉ vừa mất trong 0,15 s trước lúc thả thì thả vẫn tính ở chỗ lúc còn sẵn sàng.
   - Bỏ cú trượt lúc nhấc tay: lưu vết ngón tay mỗi khung; ngón tay đứng yên (nhích dưới 6 pt trong 0,08 s) rồi trượt dưới 40 pt trong 0,08 s cuối thì thả ở chỗ đứng yên. Cú vuốt dài hơn là cố ý, giữ nguyên.
   - Thả luôn snap và kiểm tra thắng, kể cả kéo dưới ngưỡng di chuyển; chạm rồi nhấc mà không nhích thì không làm gì.
2. **Snap rộng và dính hơn** (cả chốt lẫn dây):

   | Thông số | Bản web 2 | Bản Unity (tạm) |
   | --- | --- | --- |
   | Chốt: bán kính hút khi kéo | 4,8% | 6% |
   | Chốt: bán kính thoát (đã vào thì ra quá mức này mới tuột) | = hút | 7,5% |
   | Chốt: thả trong bán kính này thì cắm hẳn | = hút | 7,5% |
   | Dây: hút độ uốn | 3,5% | 5% |
   | Dây: thoát và thả bật về đích | = hút | 6% |

   Bộ số đầu (chốt 7% / 9%, dây 6% / 8%) người dùng thử thấy quá dư dả, giảm còn bộ trên cùng ngày.
   | Đường cong lực hút | tuyến tính | smoothstep (dính rõ ở gần đích) |

   Dải giữa bán kính hút và bán kính thoát chỉ giữ trạng thái hút, không kéo thêm. Chốt đang giữ được ưu tiên tới khi ra quá bán kính thoát, dù chốt khác vừa gần hơn.
3. **Phản hồi.** Vào vùng hút: tiếng gõ, rung ngắn (như cũ) và chốt phồng nhẹ một nhịp. Tuột khỏi vùng hút: rung rất nhẹ 2 ms. Thả được snap: node và dây trượt mượt vào đích (đã có từ trước).

Hệ quả cân bằng: với dây, thả trong 6% quanh đích là về đúng đích, nên độ khắt khe của phần uốn (mục Uốn cạnh, ±1,1–2,0%) gần như chỉ còn là "kéo về gần đúng chiều và độ sâu". Đây là chủ ý để kéo vuốt thuận tay; cần thử tay xem màn khó có còn đủ thử thách không.

**Cập nhật 2026-12-21: số đã chốt, áp cho mọi màn.** Web-v2 hiện tại đã lấy đúng bộ số trên (chốt 6% / 7,5% / 7,5%, dây 5% / 6% / 6%, lực 0,5, smoothstep, giữ sẵn sàng 0,1 / 0,15 s, bỏ trượt 0,08 s / 6 pt / 40 pt). Người dùng chốt giữ giống web và không hút chặt hơn ở tier khó, nên bộ số này không còn là số tạm. Trước ngày này, cả 27 màn (ruleset web-v2) đi qua `WebV2BalanceConfig`, vốn bỏ qua bán kính thoát và thả, đường cong mềm, và tắt giữ sẵn sàng; mọi tier lại hút hẹp hơn (Khó 3,4%, Địa ngục không hút). Nay `WebV2BalanceConfig` mang đủ các trường và mọi tier dùng bộ số này (bảng tier ở mục đồng bộ web-v2). Kết quả đối chiếu: thả node cách chốt 4–7% thì cắm hẳn, 8% thì không; dây lệch đích dưới 6% thì bật về, trên 6% thì không, ở mọi tier (test `WebV2SnapTests`).

### Viền ngoài (đường cắt)

Viền ngoài là biên của mặt ngoài cùng khi graph được phẳng hóa. Vùng bên trong nó là miếng vải nhận được.

1. Tìm giao điểm giữa các đoạn gấp khúc và tách cạnh tại đó.
2. Bắt đầu từ đỉnh thấp nhất (rồi trái nhất), luôn rẽ theo hướng ngoài cùng cho tới khi quay về điểm đầu.
3. Kết quả là một đa giác khép kín, dùng để vẽ đường cắt, tính điểm khớp và dựng miếng vải.

Với khoảng 10 điểm và 400 đoạn, kiểm tra giao điểm từng cặp vẫn nhẹ. Nếu chậm trên máy yếu, chia lưới không gian hoặc chỉ tính lại khi điểm di chuyển quá 2 px.

### Phần tô vùng cắt

Vùng bên trong viền ngoài được tô hồng nhạt khi kéo, để người chơi thấy ngay miếng vải đang nhận được. Đã chốt: giữ phần tô trong bản chính.

- Phần tô cho thấy chỗ thừa, chỗ thiếu so với bóng mờ hình mẫu, và phần nào của viền chéo nhau bị loại. Nó không chỉ ra điểm nào cần kéo hay kéo tới đâu; việc đó thuộc về nút Gợi ý.
- Cách tính: vẽ mọi cạnh lên mặt nạ 200×200, tô loang từ biên ngoài vào, phần không bị chạm tới là vùng bên trong. Cùng mặt nạ này cho ra điểm khớp.
- Trong chuỗi thắng (2026-11-12): vùng tô dựng lại theo hình đang snap mỗi khung, không giữ hình người chơi đã kéo; lớp gợi ý (cung uốn, nút cúc len, sóng chốt) và quầng sáng bị xóa khi vào chuỗi thắng.
- Cách vẽ trên bản Unity (sửa 2026-11-12, người dùng duyệt): viền không tự cắt thì tô bằng đa giác của sợi chỉ (mép sắc như bản web); khi đó đa giác và mặt nạ là cùng một vùng nên vẫn đúng phần được chấm. Viền tự cắt, hoặc màn gấp (mặt nạ gồm cả bản soi gương), thì tô bằng mặt nạ như trước. Đa giác lấy thưa một điểm mỗi ba điểm của sợi chỉ (lệch dưới 0,4 pt, nằm dưới nét chỉ) và luôn giữ điểm góc.

**Tham số mặt nạ (theo bản thử, phải giữ đúng để test khớp số liệu đối chiếu):**

| Tham số | Giá trị |
| --- | --- |
| Kích thước lưới | 200×200 ô |
| Vùng phủ | toạ độ chuẩn hóa từ −0,125 tới 1,125 theo cả hai trục (rộng hơn khung vải để không cắt mất hình sát mép) |
| Quy đổi | `ô = (toạ độ − (−0,125)) / (1,25 / 200)`; tâm ô `(x, y)` ở `(x + 0,5, y + 0,5)` |
| Vẽ cạnh | mỗi đoạn của đường gấp khúc tô mọi ô có tâm cách đoạn không quá 1,35 ô |
| Tô loang | bắt đầu từ mọi ô trên bốn mép lưới chưa bị vẽ, lan theo 4 hướng (trên, dưới, trái, phải) |
| Vùng bên trong | mọi ô không được tô loang tới, kể cả ô nằm trên nét vẽ |
| Trục toạ độ | trong dữ liệu level, gốc ở góc trên trái và trục dọc hướng xuống (như bản thử). Bản Unity đổi trục ở biên (`FabricSpace`), lõi giữ quy ước của dữ liệu |

### Thanh khớp

- **Điểm khớp:** tỷ lệ diện tích trùng nhau (giao chia hợp) giữa miếng vải và hình mẫu, tính bằng đếm ô trên hai mặt nạ 200×200 (tham số ở mục Phần tô vùng cắt). Mặt nạ người chơi dựng từ vị trí node hiện tại; mặt nạ mẫu dựng một lần lúc vào màn từ chính đồ thị đặt ở vị trí lời giải, không dựng từ đa giác `targetShape`. Clipper2 chỉ để dành cho phép đa giác chính xác về sau (vùng cấm, khoét lỗ).
- **Chấm theo vị trí (đã chốt):** so hai mặt nạ tại chỗ, không căn miếng vải cho khớp hình mẫu trước khi so. Lý do ở mục Cần chốt.
- **Điều kiện phụ (chưa làm, cần chốt):** độ lệch viền lớn nhất không quá ngưỡng, để không thắng khi còn cụt mất mũi nhọn hay cuống lá. Đơn vị và cách tính chưa có; tới khi chốt, trường `maxDeviation` để trống và lõi bỏ qua.
- **Ngưỡng thắng:** mặc định 92%, chỉnh được theo từng level. **Bản web 2 (đã chốt 2026-11-07):** ngưỡng theo mức độ khó: dễ 94%, vừa 95%, khó 96%; level vẫn ghi đè được bằng `winThreshold`.
- **Phạt độ uốn (bản web 2):** số trên thanh là giao chia hợp trừ phạt độ uốn (mục Uốn cạnh), không phải giao chia hợp thuần.
- **Hiển thị:** thanh không hiện thẳng phần trăm thô. Đoạn từ 50% đến ngưỡng được giãn ra cả thanh, nên mỗi lần kéo đều thấy thanh nhúc nhích rõ. Thanh trượt mượt về giá trị mới, đổi màu theo mốc và rung nhẹ khi qua 70%, 85%.
  - **Vị trí trên thanh:** `vị trí = (độ khớp − 50%) / (ngưỡng − 50%)`, kẹp trong 0 tới 1. Mốc màu tính theo độ khớp thật rồi quy ra vị trí bằng cùng công thức, nên level có ngưỡng khác thì vạch mốc nằm chỗ khác (ngưỡng 92%: vạch 70% ở khoảng 48% chiều dài thanh, vạch 85% ở khoảng 83%). Thanh vẽ hai vạch mốc mờ ở hai vị trí này.
  - **Màu theo đoạn (đã chốt):**

    | Độ khớp thật | Màu thanh | Mã màu |
    | --- | --- | --- |
    | Dưới 70% | Hồng | #E2557A |
    | Từ 70% tới dưới 85% | Nhấn | #C7385F |
    | Từ 85% trở lên (gần xong) | Xanh lá sáng | #3DBE7A (tạm, người dùng chốt khi làm giao diện) |

    Ba mã màu trên theo bảng màu cũ; khi chốt art sẽ đổi theo mục Bảng màu (mục Đồ họa và cảm giác), giữ nguyên ý: đoạn gần xong là màu xanh sáng.

  - **Chữ trạng thái** theo vị trí trên thanh (giá trị bản thử): dưới 20% "Còn xa"; 20% tới dưới 50% "Đang gần hơn"; 50% tới dưới 83% "Gần khớp rồi"; từ 83% "Sắp xong!". Chữ đi qua bảng chuỗi.
  - **Thông số:** các mốc 70%, 85% và mốc chữ trạng thái đặt trong ScriptableObject cấu hình, số trên là mặc định lấy từ bản thử; mã màu đặt trong cấu hình giao diện.
- **Tần suất tính:** khi đang kéo, chỉ để cập nhật thanh và vùng tô, có thể giãn ra 2–3 khung hình một lần nếu đo thấy cần (bản thử tính mỗi khung, khoảng 0,7 ms). Lúc thả tay luôn tính lại ngay trên vị trí node cuối cùng, không dùng kết quả của khung trước.
- **Khi nào thắng (đã chốt):** chỉ kiểm tra khi người chơi thả tay. Lúc đang kéo, thanh có thể chạm ngưỡng nhưng màn không khóa và chưa chạy hoạt ảnh; người chơi còn chỉnh tiếp được. Lúc thả tay, độ khớp tính theo vị trí node cuối cùng: đạt ngưỡng thì khóa thao tác, snap và chạy chuỗi hoàn thành ngay rồi hiện bảng thắng; chưa đạt thì chơi tiếp.
  - **Lý do:** thắng giữa lúc ngón tay còn đang di chuyển làm người chơi bị giật tay khỏi node, cảm giác hụt; thả tay là hành động có chủ ý nên trải nghiệm tốt hơn.
  - **Bỏ điều kiện giữ 0,1 giây:** thả tay đã là mốc rõ ràng, không còn chuyện thắng vì lướt qua ngưỡng một khung hình.
  - **Tín hiệu sẵn sàng:** khi đang kéo mà độ khớp đạt ngưỡng, nên có tín hiệu để người chơi biết thả tay là thắng. Cách thể hiện do người dùng chốt khi làm giao diện. Bản web 2: vừa chạm ngưỡng (và đủ chốt) thì cả sợi chỉ bừng sáng 0,55 s (quầng màu ombre, lõi trắng, đốm sáng chạy quanh), tiếng kalimba và rung; còn giữ tay thì quầng thở nhẹ; trượt ra ngoài ngưỡng thì tắt. Thả tay thắng thì chớp sáng 80 ms rồi tắt dần 400 ms, kéo cắt chỉ xuất hiện khi ánh sáng đã tắt. Chưa có khi đang cầm node cuối theo thứ tự khác lời giải (đánh số lại chỉ chạy lúc thả).
  - **Hủy kéo không phải thả tay:** mất focus hủy thao tác kéo và không kiểm tra thắng; lần thả tay kế tiếp mới kiểm tra.
  - **Rủi ro cần đo trên máy:** lúc nhấc ngón tay, vị trí chạm có thể trượt nhẹ làm độ khớp tụt ngay dưới ngưỡng. Nếu gặp, lấy vị trí của lần di chuyển cuối trước khi nhấc tay.

### Hút nhẹ về viền khi kéo (đã chốt 2026-11-05; đã thay bằng hút về chốt 2026-11-09)

> **Lịch sử:** từ bản web 2, node hút về chốt chứ không hút về viền (mục Chốt trên viền mẫu). Nội dung dưới đây giữ để đối chiếu.

Khi kéo, node ở gần viền hình mẫu bị hút nhẹ về viền để người chơi thấy node "ăn" vào chỗ, nhưng không tự giải hộ. Đã thử trên bản web: cảm giác kéo tốt, giữ cho bản chính.

- **Luật:** trong bán kính hút quanh viền hình mẫu, node lệch về điểm gần nhất trên viền theo tỉ lệ tăng dần khi càng gần (tối đa một nửa khoảng cách còn lại). Thả tay khi đang trong bán kính thì node đặt hẳn lên viền; ngoài bán kính thì giữ nguyên chỗ thả. Chỉ hút theo hướng vuông góc với viền: vị trí dọc theo viền vẫn hoàn toàn do người chơi, nên xếp sai thứ tự hay lệch dọc viền vẫn bị chấm thấp. Node khóa không bị ảnh hưởng.
- **Phản hồi:** lúc node vừa lọt vào bán kính hút phát một tiếng tick rất nhỏ và rung rất ngắn, mỗi lần lọt vào một lần.
- **Đặt hẳn khi thả tay:** điểm khớp chấm ngay theo vị trí đã đặt lên viền, nhưng hình vẽ trượt mượt tới đó trong 0,12 s (số tạm), không nhảy tức thời (nhảy tức thời trông như giật). Cây kim mép gấp cũng vậy. Chạm kéo tiếp giữa chừng thì hoàn tất ngay chỗ đặt.
- **Số tạm (ScriptableObject cấu hình):** bán kính hút 3,5% bề rộng vải (khoảng 13 px trên khung 368 px), lực hút tối đa 0,5. Tiếng tick và độ rung đi qua dịch vụ âm thanh và rung.
- **Cài đặt trong bản chính:** lực hút là một `INodeConstraint` áp lên vị trí kéo trước khi cập nhật node, tính bằng điểm gần nhất trên đường viền mẫu (cùng hàm với auto-snap). Không cấp phát trong lúc kéo; tra điểm gần nhất trên polyline viền mẫu đã lấy mẫu sẵn khi nạp level.
- **Ảnh hưởng tới ngưỡng thắng (đo trên bản web 2026-11-05):** hút làm sai số vuông góc với viền gần như về 0, nên độ khớp khi xếp gần đúng tăng 3–6 điểm (mảnh mảnh như cổ áo tăng tới 9 điểm). Sai số còn lại chủ yếu là lệch dọc viền. Ngưỡng thấp đang dùng (85%, 80%, 72%) vì vậy quá dễ: ví dụ mũ nấm xếp đúng viền nhưng mỗi node trượt dọc viền khoảng 12% bề rộng vải vẫn đạt khoảng 87%, qua ngưỡng 85%. Đề xuất nếu giữ hút: mảnh đặc (mũ nấm, thân nấm, viên kem, ốc quế, thân áo khoác) 92% như ngưỡng mặc định; áo lót trong 90%; cổ áo 85%. Ở các mức này, người chơi đặt node lệch tới 3% bề rộng vải vẫn qua gần như 100% lần, còn trượt dọc viền 8% trở lên thì không qua (trừ cổ áo ở 4%). Ngưỡng từng level do người dùng tự chỉnh tay theo cảm giác (qua bảng ngưỡng của bản web), bảng trên chỉ là điểm xuất phát; khi chốt số thì ghi vào dữ liệu level.

### Auto-snap và chuỗi hoàn thành

Khi thắng, mỗi node không khóa trượt tới **điểm gần nhất trên viền hình mẫu** tính từ chỗ người chơi đặt nó, không về vị trí lời giải lưu sẵn (đã chốt 2026-11-04). Node khóa đứng yên. **Tốc độ cố định (đã chốt 2026-11-05):** mọi node di chuyển cùng một tốc độ, đi thẳng một mạch không tăng giảm tốc, nên node gần tới trước, node xa tới sau; không dùng thời lượng cố định với đường cong ease (cách cũ làm node xa lao nhanh, node gần bò chậm, nhìn không đều). Bản thử: 0,4 bề rộng vải mỗi giây; phase dài theo node xa nhất, tối thiểu 0,2 s, tối đa 0,5 s (xa quá thì cả nhóm cùng nhanh lên một tốc độ chung); số tạm. Nhờ vậy bố cục người chơi tự xếp được giữ, chỉ được "hút" gọn vào viền; cách này đúng với mọi lời giải, không phụ thuộc một lời giải lưu sẵn. Cảnh cắt sau đó chạy dọc viền hình mẫu. Cạnh mờ dần; node giữ lại ở dạng mờ để sáng lên khi kéo chạy tới (mục Node sáng theo kéo).

**Bản web 2 (cập nhật 2026-11-09, theo code bản web):** node đã cắm chốt trượt về đúng chốt đó, node chưa cắm vẫn về điểm gần nhất trên viền mẫu; mọi dây trượt về đúng độ uốn lời giải. Bước snap kéo dài tối thiểu 0,48 s để trùng với chớp sáng khi thả tay thắng (80 ms bùng sáng, 400 ms tắt dần); kéo chỉ xuất hiện khi ánh sáng đã tắt.

| Bước | Thời lượng | Diễn ra |
| --- | --- | --- |
| Snap | 0,48–0,5 s | Khóa thao tác; chớp sáng thả tay chạy cùng lúc; mọi node đi cùng một tốc độ cố định về chốt (hoặc viền mẫu), dây về độ uốn lời giải, đường cắt biến theo; node mờ còn 35% và thu nhỏ còn 75% |
| Cắt | Nhắm 1,5 s, theo chu vi (bản web 2: 1,2–2,2 s) | Kéo chạy dọc viền ở 1,6–2,5 lần tốc độ thường tùy chu vi, phần đã cắt thành nét liền |
| Nhấc lên (màn thường) | 0,45 s | Miếng vải nảy lên, đổ bóng, để lại lỗ trên vải |
| Lật bung (màn gấp, thay bước nhấc lên) | 0,9 s + dừng 0,3 s | Nửa gấp lật mở, lấp lánh nhẹ khi mở hẳn rồi dừng một nhịp |
| Đổ màu | 1,15 s | Màu hoặc hoa văn chạy từ dưới lên, hiện đường chỉ khâu; hợp âm và lấp lánh ở giây 0,75 |
| Ghép | 0,65 s | Mảnh bay vào sản phẩm, thanh tiến độ sản phẩm tăng |
| Chờ sang mảnh sau | 0,6 s | Không tính vào tổng bên dưới |

Tổng khoảng 4,2 tới 5,0 giây (bản web 2: đa số mảnh 4,2 giây; thân áo khoác 4,9 s, tai thỏ 4,8 s; màn gấp 4,7–5,0 s). Bản thử trước đó (chưa có chớp sáng, bước nhấc và đổ màu ngắn hơn) là 3,4 tới 4,3 giây. Chạm màn hình để tua nhanh, **tối đa 1,5 lần** (bản web 2, giữ nhịp cozy); tốc độ tua tăng dần chứ không nhảy vọt (nhảy ngay lên 3 lần làm node và kéo giật, lỗi tìm thấy 2026-11-05). Các thời lượng là số tạm trong ScriptableObject cấu hình.

### Điểm chạy dọc viền và nốt nhạc

Một điểm sáng có đuôi chạy theo vòng node của level (trường `ring`, gồm cạnh vòng, không đi theo viền ngoài hay cạnh trong), vừa để bắt mắt, vừa tạo nhịp nhạc khi chơi. Điểm sáng chỉ để trang trí và phát nốt nhạc, không còn quyết định thắng thua (đã bỏ vòng kiểm tra). Bản web thử vẽ điểm sáng thành hình cây kéo, mỗi lần qua một node phát một tiếng "pop" trong theo thang ngũ cung.

- **Chuyển động:** tốc độ thường 250 px mỗi giây (khung vải 368 px, tức 68% bề rộng vải mỗi giây), kể cả khi người chơi đang kéo.
- **Tốc độ đều, không nảy (đã chốt 2026-11-04):** điểm sáng giữ một tốc độ khi đi qua node, không vọt lên rồi chậm dần. Đã thử nảy nhẹ khi qua node trên viền và bỏ.
- **Tăng tốc khi thắng theo chu vi (đã chốt 2026-11-04, số tạm):** trong cảnh cắt của chuỗi hoàn thành, đầu kéo chạy nhanh hơn tốc độ thường theo hệ số tính từ chu vi viền mẫu: `hệ số = kẹp(chu vi / (tốc độ thường × 1,5 s), 1,6, 2,5)`, thời gian cắt = chu vi / (tốc độ thường × hệ số). Mảnh cỡ vừa cắt hết đúng 1,5 giây; mảnh nhỏ không chậm hơn 1,6 lần nên xong sớm hơn chút; mảnh rất to không vọt quá 2,5 lần nên lâu hơn chút. Lý do: hệ số cố định làm mảnh to cắt quá lâu (thân áo 3,6 s ở 1,5 lần), còn thời gian cố định 1,2 s cũ làm kéo chạy nhanh gấp 2,4–4,5 lần lúc chơi, trông như vật khác. Đã thử nhắm 2,2 s (kẹp 1,25–1,8) và thấy chậm, rút xuống 1,5 s. Ba số 1,5 s, 1,6, 2,5 đặt trong ScriptableObject cấu hình, chốt sau khi thử trên máy (chưa kiểm chứng 2,5 lần có gắt không, giai điệu 6–7 nốt trong 1,5 s có dồn quá không).
  - **Số đối chiếu bản thử** (chu vi theo bề rộng vải): thân nấm 2,00 → 1,96 lần, 1,5 s; viên kem 2,17 → 2,13 lần; ốc quế 2,20 → 2,16 lần; mũ nấm 2,26 → 2,22 lần; áo lót trong 2,31 → 2,27 lần; cổ áo 2,47 → 2,42 lần (đều 1,5 s); thân áo khoác 3,67 → 2,5 lần (chạm trần), 2,16 s.
-Điểm gắn với một cạnh và một vị trí tỷ lệ trên cạnh đó, nên khi node bị kéo làm cạnh dài ra hay co lại, điểm đi theo cạnh liên tục. Cách đầu tiên tính theo tỷ lệ cả vòng làm điểm nhảy giật mỗi khi chu vi đổi, đã bỏ.
- **Nốt nhạc (đã chốt 2026-11-04):** **mọi node** điểm sáng đi qua đều phát một nốt thang ngũ cung (đô, rê, mi, sol, la), kể cả node khóa và node nằm lọt trong vùng tô; không node nào im lặng. Mỗi node một nốt cố định. Node nảy to 1,3 lần và có vòng sóng vàng lan ra trong 0,45 giây. Hai node sát nhau mà điểm sáng qua trong cùng một khung hình thì phát đồng thời cả hai nốt, không bỏ nốt nào. Trước đây node nằm lọt trong vùng tô im lặng (để báo node nào trên viền); đã bỏ vì người chơi thấy như bị mất tiếng.
- **Phản hồi theo độ khớp:** độ khớp thấp thì nốt nhỏ hơn và lệch tông tối đa 30 cent, độ khớp cao thì đầy và đúng tông. Âm lượng có sàn: lúc độ khớp thấp nhất vẫn bằng một nửa lúc cao nhất. Khi đang kéo, âm lượng giảm còn khoảng 60% để không lấn tiếng chạm node. Bản thử: âm lượng = (0,045 + 0,045 × thanh độ khớp) × 0,6 khi đang kéo; trước đây (0,03 + 0,06 × thanh) × 0,45 làm nốt lúc khớp thấp mà đang kéo gần như không nghe thấy. Các hệ số đặt trong ScriptableObject cấu hình (số tạm).
- **Cảnh cắt:** đầu kéo chạy dọc viền hình mẫu và phát một nốt ở mỗi node, thành một giai điệu ngắn.
  - **Node sáng theo kéo (đã chốt 2026-11-04, đã thử trên bản web):** không vẽ dấu hiệu mới cho node trong cảnh cắt. Giữ chính các node người chơi đã xếp (hình tròn, tam giác, ghim kim của node khóa), lúc snap mờ dần còn 35% độ đậm và thu nhỏ còn 75% kích thước để không che đường cắt. Kéo chạm node nào thì node đó sáng lại đủ màu, nảy to 1,3 lần rồi về cỡ thu nhỏ, có vòng sóng vàng và phát nốt cùng lúc; node đã qua giữ sáng tới khi miếng vải nhấc lên. Nhờ vậy người chơi thấy rõ âm thanh phát ra từ chính các node của mình.
  - **Thời điểm chạm:** sau snap, node nằm trên viền mẫu nhưng không trùng điểm node của đường cắt. Lúc vào cảnh cắt, tính cho mỗi node khoảng cách dọc đường cắt tới điểm gần nó nhất (node nằm ở điểm đầu đường cắt tính là chạm đầu tiên). Node sáng và phát nốt khi đầu kéo đi qua khoảng cách đó; thứ hạng chạm quyết định cao độ nên nốt luôn tăng dần; hai node chạm trong cùng một khung hình thì sáng và phát cùng lúc.
  - **Số tạm trong ScriptableObject cấu hình:** độ mờ 35%, cỡ thu nhỏ 75%.
  - **Cao độ luôn tăng dần (đã chốt 2026-11-04):** trong cảnh cắt, mỗi nốt phải cao hơn nốt trước, không bao giờ đang lên cao thì tụt trầm. Nốt thứ k (đếm từ 0 theo thứ tự đầu kéo đi qua) lấy bậc k của thang ngũ cung leo liên tục qua các quãng tám: bậc 0–4 là đô, rê, mi, sol, la; bậc 5–9 lặp lại một quãng tám cao hơn, cứ thế. Không dùng phép lấy dư để vòng về nốt đầu (bản thử cũ vòng sau 10 bậc nên thân áo 10 node bị tụt từ la cao về đô). Bản thử bắt đầu từ đô 5 (523 Hz); mảnh 10 node lên tới la 6 (1760 Hz). Hai node qua cùng khung thì phát đồng thời, vẫn theo thứ tự tăng. Nốt gốc đặt trong ScriptableObject cấu hình; nếu sau này có mảnh rất nhiều node làm nốt cuối quá chói thì hạ nốt gốc theo số node, không vòng nốt.
- **Công tắc:** bật hoặc tắt trong phần thiết lập bản thử. Cần thử với người chơi xem có gây mệt khi nghĩ lâu không.

### Nét cắt đổi màu dọc viền

Nét phấn đứt của viền ngoài đổi màu liên tục quanh hình, trôi chậm, để viền bắt mắt hơn và báo hiệu sắp thắng.

> **Bản web 2 (2026-11-07):** bỏ nét viền ngoài vẽ riêng. Chỉ còn **một sợi chỉ** nét liền đi qua các node; vùng tô xem trước và đầu kéo chạy đều đọc từ chính đường này nên khớp nhau từng điểm. Sợi chỉ chuyển màu ombre qua 5 màu chỉ thêu ấm (hồng đất #D67A72, vàng mật #DEAA5C, xanh xô thơm #76AC8A, lam khói #7296B8, tím hoa cà #AC82A8), trôi chậm; chạm ngưỡng thì ấm sáng thêm 18%. Dây chưa khớp viền mẫu chỉ rung nhẹ khi đầu kéo chạy qua rồi ngân tắt trong 1,35 s; dây đã khớp (lệch dưới 1%) nằm yên. Ở màn gấp, đoạn nằm trên mép gấp không vẽ sợi chỉ. Khi đầu kéo qua node có vòng sóng màu kem #FFF7E8. Phần dưới đây là lịch sử.

- **Màu:** vòng màu chạy hồng, cam, vàng, xanh lá, xanh lam, tím theo góc quanh tâm vùng cắt, và trôi đều theo thời gian (khoảng 33° mỗi giây). Tắt chuyển động khi người dùng đặt giảm chuyển động.
- **Theo độ khớp:** từ khoảng 35% thanh khớp trở lên, các màu hòa dần về màu vàng phần thưởng; đầy thanh thì cả viền thành một màu vàng. Người chơi nhìn màu viền cũng biết đang gần hay xa.
- **Chi phí:** rất nhỏ, chỉ đổi cách vẽ nét đứt, không đổi cách tính điểm.

### Ghim giữa cạnh (ý tưởng cũ, không dùng; khác với chốt)

> **2026-11-09:** cơ chế chính nay là chốt tại vị trí node (mục Chốt trên viền mẫu). Ghim giữa cạnh và ghim số dưới đây là ý tưởng cũ, chưa dùng, giữ lại để tham khảo; không nhầm với chốt.

**Đã bỏ vòng kiểm tra bằng điểm sáng (2026-11-04):** thả tay mà độ khớp đạt ngưỡng thì snap và chạy chuỗi hoàn thành ngay, không chờ điểm sáng chạy qua đủ các node. Lý do: khi chơi thử, bước chờ này thừa, làm chậm khoảnh khắc thắng. Bản đầu chưa dùng ghim. Ghim là các điểm cố định trên viền hình mẫu; nếu dùng lại, ghim được kiểm tra tức thì lúc thả tay bằng hình học, không cần điểm sáng chạy.

- **Hai loại ghim:** ghim tròn rỗng (đạt khi viền đi qua); ghim có số (tam giác 1, vuông 2, ngũ giác 3, lục giác 4) phải được viền đi qua theo đúng thứ tự.
- **Cách kiểm tra (đề xuất, cần chốt khi dùng ghim):** lúc thả tay, ghim đạt khi khoảng cách từ ghim tới viền ngoài hiện tại không quá dung sai 4,3% bề rộng vải; ghim số đạt khi các ghim số nằm trên viền theo đúng thứ tự dọc viền, theo chiều vòng. Đạt ngưỡng khớp mà còn ghim chưa đạt thì ghim đó nhấp đỏ, có lời nhắn ngắn, màn chơi tiếp; lần thả tay sau kiểm tra lại.
- **Vị trí ghim:** đặt giữa cạnh, không đặt đúng chỗ node, để không bị node che. Dữ liệu level thêm danh sách `markers`, mỗi ghim gồm:
  - `edge`: chỉ số trên vòng của node đứng đầu cạnh vòng chứa ghim (cạnh từ `ring[edge]` tới node kế tiếp trên vòng);
  - `t`: tỉ lệ theo chiều dài cung dọc cạnh đó, từ 0 tới 1;
  - `kind`: `pass` (ghim tròn) hoặc `order` (ghim số).
- **Ghim cố định trên viền mẫu:** vị trí ghim tính một lần lúc vào màn trên viền lời giải (đồ thị ở vị trí lời giải, 24 đoạn mỗi cạnh), không đi theo đồ thị khi người chơi kéo.
- **Số thứ tự ghim số không lưu trong dữ liệu:** xếp các ghim `order` theo khoảng cách dọc vòng lời giải tính từ `ring[0]`, theo chiều vòng; ghim gần nhất là số 1. Muốn đổi thứ tự thì đổi vị trí ghim.
- **Thử nghiệm:** cá 2 ghim tròn; nhà 3 ghim số; lá và tim mỗi màn 1 ghim tròn và 3 ghim số.

### Nút đảo chiều điểm sáng (đề xuất, chưa làm, gác lại cùng ghim)

Chỉ cần khi có ghim số; vì bản đầu đã bỏ vòng kiểm tra và chưa dùng ghim, mục này gác lại.

Vấn đề: chiều chạy của điểm sáng là chiều vòng node, người chơi không nhìn thấy. Với hình đối xứng (tim, nhà), người chơi có thể giải ra bản đối xứng gương, khớp gần 100% nhưng ghim số bị đi ngược, và phải làm lại cả bố cục.

- **Nút:** thêm nút "Đảo chiều" cạnh Gợi ý và Đặt lại. Bấm thì điểm sáng đổi chiều chạy (kim đồng hồ và ngược kim đồng hồ). Thứ tự ghim số được tính theo chiều đang chạy. Bấm được cả lúc đang chơi lẫn sau khi kiểm tra thất bại, không tính vào số lần kéo. Giữ phản hồi như bản thử: lời nhắn thất bại nói rõ đang đi chiều nào.
- **Hiển thị:** vài mũi tên mờ dọc viền chỉ chiều chạy hiện tại, đổi hướng khi bấm nút.
- **Điểm xuất phát:** bản thử cho điểm sáng xuất phát từ node đầu của vòng. Khi có nút đảo chiều, nên cho xuất phát gần ghim số 1 theo chiều đang chạy, để việc kiểm tra không phụ thuộc node nào là node đầu.
- **Hệ quả thiết kế cần biết:** với tối đa 3 ghim số, hai chiều chạy bao phủ cả hai thứ tự vòng có thể có của ba ghim, nên khi đã có nút đảo chiều miễn phí thì luật thứ tự gần như không còn gài buộc. Luật thứ tự chỉ còn ý nghĩa khi có từ 4 ghim số trở lên. Đề xuất: màn ít ghim cho đảo chiều miễn phí; màn từ 4 ghim số trở lên hoặc màn khó thì giới hạn 1 lần mỗi màn, hoặc tính như một lần Gợi ý. Cần thử với người chơi.

## Hệ thống level

Level là dữ liệu, không phải scene: một scene gameplay dùng chung tải mọi level, nên thêm màn không cần sửa code.

### Dữ liệu một level

| Trường | Kiểu | Ý nghĩa |
| --- | --- | --- |
| schemaVersion | int | Phiên bản cấu trúc file, để chuyển đổi khi đổi cấu trúc |
| id, chapterId | string | Định danh và chương chứa màn |
| targetShape | danh sách điểm (0–1) | Đường viền hình mẫu, chuẩn hóa theo khung vải. Level Editor sinh ra từ vòng lời giải (24 đoạn mỗi cạnh), không vẽ tay riêng; kiểm tra hàng loạt báo lỗi nếu lệch với lời giải |
| nodes | id, startPos, solutionPos, type, locked | Vị trí ban đầu, một lời giải mẫu, loại thẳng hoặc cong, có bị khóa không. Node khóa nằm đúng `solutionPos`. `startPos` do Level Editor sinh theo độ khó rồi ghi vào file (mục Độ khó); game chỉ đọc, không sinh lúc chạy. `solutionPos` cũng là vị trí chốt. Từ bản web 2, `type` chỉ quyết định độ uốn lời giải (mục Uốn cạnh), không đổi hình node |
| bendFree | danh sách chỉ số cạnh vòng | Cạnh người chơi phải tự uốn, bắt đầu thẳng (mục Uốn cạnh). Ghi rõ trong file; để trống thì Level Editor chọn theo mức độ khó rồi ghi lại |
| startBend | danh sách số, theo cạnh vòng | Độ uốn ban đầu của từng cạnh: 0 với cạnh uốn, độ uốn lời giải với cạnh còn lại. Level Editor sinh, game chỉ đọc |
| keepStart | bool, tùy chọn | Giữ nguyên `startPos` do người thiết kế đặt tay, không sinh lại (bản web 2 dùng cho đôi lá số 8) |
| solBendOverride | { chỉ số cạnh: độ uốn }, tùy chọn | Đặt tay độ uốn lời giải của cạnh khi hình mẫu cần chỗ phồng mà luật Catmull-Rom không cho ra (ví dụ mút lá chỉ do uốn cạnh tạo nên). Hình mẫu, đường cắt và phạt độ uốn đều dùng số này. Trong giới hạn kéo dây ±0,18 |
| difficulty | `easy`, `medium`, `hard` | Mức độ khó, quyết định số node kéo được tối đa và quy luật sinh vị trí ban đầu (mục Độ khó) |
| startSeed | int | Hạt giống của lần sinh vị trí ban đầu, để sinh lại đúng kết quả cũ |
| startGenOverride | đối tượng, tùy chọn | Ghi đè từng tham số sinh của mức độ khó cho riêng màn này (khoảng lệch, khoảng độ khớp ban đầu, độ lệch kim) |
| fold | đối tượng, tùy chọn | Màn gấp vải (mục Cơ chế gấp đôi vải): trục gấp, vị trí kim lúc đầu, các đoạn cắt `chains`. Khi có `fold`, `ring` là nửa hình khép dọc mép gấp. `axis: 'y'` là gấp theo trục ngang; bản web 2 có code nhưng chưa màn nào dùng, chưa kiểm chứng |
| ring | danh sách id node có thứ tự | Vòng node: mỗi cặp liền kề, kể cả cuối với đầu, là một cạnh vòng. Phải chứa mọi node, mỗi node đúng một lần |
| innerEdges | cặp id node | Cạnh trong, nối thêm ngoài vòng; có thể rỗng |
| markers | edge, t, kind | Ghim giữa cạnh (mục Ghim giữa cạnh, ý tưởng cũ); có thể rỗng, không dùng. Chốt không cần trường riêng vì lấy từ `solutionPos` |
| winThreshold | float | Ngưỡng khớp để thắng. Bỏ trống thì lấy theo mức độ khó (dễ 0,94, vừa 0,95, khó 0,96, bản web 2); trước đây mặc định 0,92 |
| maxDeviation | float, tùy chọn | Độ lệch viền tối đa. Chưa có luật, để trống tới khi chốt |
| fabricId | string | Họa tiết vải của màn |
| productId, slotIndex | string, int | Mảnh này thuộc sản phẩm nào, ở vị trí nào |
| hintOrder | danh sách id node, tùy chọn | Thứ tự node được gợi ý. Bản thử không dùng (xem mục Gợi ý); giữ chỗ cho người thiết kế ép thứ tự gợi ý |
| depthProfile | đối tượng, tùy chọn | Lớp chiều sâu (mục Level chiều sâu) |
| forbiddenZones | danh sách đa giác, tùy chọn | Vùng cấm (mục Ý tưởng mở rộng: vùng cấm), chưa làm |
| tags | danh sách | Cơ chế dùng trong màn, để mở rộng sau |

Ví dụ một file level (đôi lá số 8 của bản web 2; toạ độ chuẩn hóa 0–1, trục dọc hướng xuống; `startBend` theo thứ tự cạnh vòng, cạnh `k` nối `ring[k]` với `ring[k+1]`):

```json
{
  "schemaVersion": 2,
  "id": "flower_leaves",
  "chapterId": "ch1",
  "productId": "flowerpot",
  "slotIndex": 1,
  "difficulty": "hard",
  "winThreshold": 0.96,
  "startSeed": 0,
  "keepStart": true,
  "nodes": [
    { "id": 0, "type": "c", "locked": false, "solutionPos": [0.29, 0.34], "startPos": [0.39, 0.06] },
    { "id": 1, "type": "c", "locked": false, "solutionPos": [0.69, 0.66], "startPos": [0.75, 0.43] },
    { "id": 2, "type": "c", "locked": false, "solutionPos": [0.69, 0.34], "startPos": [0.62, 0.63] },
    { "id": 3, "type": "c", "locked": false, "solutionPos": [0.29, 0.66], "startPos": [0.13, 0.79] }
  ],
  "ring": [0, 1, 2, 3],
  "innerEdges": [],
  "bendFree": [1, 3],
  "startBend": [0, 0, 0, 0],
  "solBendOverride": { "1": 0.16, "3": -0.16 },
  "fabricId": "leaf_stripes",
  "tags": ["pins", "bend"]
}
```

Ví dụ lược trường `targetShape` (danh sách điểm do Level Editor sinh từ lời giải, đã gồm độ uốn) cho gọn. `chapterId`, `startSeed`, `fabricId` trong ví dụ là giá trị giữ chỗ.

### Gợi ý (booster), lượt kéo và Đặt lại

- **Lượt kéo không giới hạn (đã chốt):** người chơi kéo bao nhiêu lần cũng được. Số lần kéo chỉ để đo (telemetry, bảng kết quả), không liên quan tới thắng thua; màn không có luật thua.
- **Gợi ý là booster (đã chốt hướng):** mỗi lần dùng gợi ý tiêu một booster gợi ý. Số booster người chơi đang có do Meta giữ và lưu, không thuộc phần chơi màn.
- **Hiệu ứng một lần gợi ý (theo bản thử):** chọn node không khóa nằm xa vị trí lời giải nhất, vẽ nét đứt từ node tới vị trí lời giải và vòng vàng nhấp nháy ở đó trong 3 giây. Chỉ dùng được trong pha Chơi.
- **Đặt lại:** đưa mọi node về vị trí ban đầu, tính vào số lần đặt lại.
- **Luồng dữ liệu:** Meta đưa số booster hiện có vào màn qua `LevelRequest`; Gameplay chỉ hiển thị và cho dùng khi còn booster, rồi báo số booster đã dùng trong `LevelResult`; Meta trừ và lưu. Gameplay không ghi save. Luật "node xa nhất" là mặc định; `hintOrder` chỉ điền khi người thiết kế muốn ép thứ tự gợi ý.
- **Cần chốt:** booster gợi ý có trong bản đầu không (đặc tả đang để IAP, quảng cáo, tiền tệ ngoài phạm vi); số booster tặng lúc bắt đầu; người chơi nhận thêm từ đâu; hết booster thì nút gợi ý mờ đi hay mở chỗ nhận thêm; dùng booster có hiện xác nhận không. Các số đặt trong ScriptableObject cấu hình.

File JSON là bản gốc của level: Level Editor đọc và ghi thẳng JSON, game nạp JSON lúc chạy, test và CI kiểm tra đúng file đó. Không có bản ScriptableObject song song cho level. Thứ cần tham chiếu asset (khách, sản phẩm, vải, cấu hình) vẫn là ScriptableObject, level chỉ trỏ tới chúng bằng id.

### Tiến trình: chương, sản phẩm, màn

- Mỗi **sản phẩm** gồm 1 đến n mảnh, mỗi mảnh một màn. Prototype dự kiến 4–6 mảnh; số mảnh mỗi sản phẩm và tỉ lệ sản phẩm một mảnh trong chương do thiết kế level quyết, cần chốt.
- Mỗi **chương** gồm 3–4 sản phẩm, khoảng 20 màn, và giới thiệu một ý tưởng mới.
- Prototype: chương 1 (điểm thẳng, điểm cong) và đầu chương 2 (node bị khóa, cạnh bên trong, cạnh cắt chéo).

### Độ khó

Các nút vặn độ khó: số node của hình (3 đến 10), số node kéo được (theo mức độ khó bên dưới), tỷ lệ điểm cong, số cạnh bên trong, số node bị khóa, độ xa giữa vị trí ban đầu và lời giải, độ phức tạp của hình mẫu, và ngưỡng thắng. Đường cong độ khó dạng răng cưa: cứ 4–5 màn có một màn "aha" khó hơn và một màn nghỉ dễ hơn.

#### Mức độ khó và sinh vị trí ban đầu (2026-11-06, lịch sử Unity trước lần đồng bộ web 2026-11-12)

Bảng và thuật toán dưới đây mô tả mốc cũ, vẫn liên quan tới bộ fixture Unity cũ. Tham số source web hiện tại (4 mức, khoảng cách 0,20, cạnh uốn 0,28, số lần thử mới) nằm ở mục Đồng bộ web-v2 ngày 2026-11-12; không dùng bảng cũ để xuất lại bộ 27 mảnh.

Mỗi level chọn một mức độ khó. Mức độ khó quyết định **số node người chơi phải kéo** (các node còn lại khóa đúng vị trí lời giải) và **quy luật sinh vị trí ban đầu** cho các node kéo được. Đã thử trên bản web: mọi màn hiện có đặt ở mức dễ.

| Mức | Node kéo được tối đa | Cạnh uốn tối đa (bản web 2) | Ngưỡng thắng (bản web 2) | Độ lệch mỗi node khỏi chỗ đúng | Độ khớp ban đầu | Kim lệch khỏi trục (màn gấp) |
| --- | --- | --- | --- | --- | --- | --- |
| Dễ | 3 | 1 | 94% | 6–12% bề rộng vải | 55–85% | 5–8% |
| Vừa | 6 | 2 | 95% | 12–22% | 40–70% | 8–14% |
| Khó | 9 | 2 | 96% | 20–35% | 25–50% | 12–20% |

- **Cách sinh:** mỗi node kéo được lệch khỏi vị trí đúng một khoảng ngẫu nhiên trong khoảng của mức, theo hướng ngẫu nhiên; node trên mép gấp chỉ lệch dọc mép. Giữ trong khung vải (cách mép 6%), các node kéo được cách mọi node khác tối thiểu 12% (bản web 2, sửa 2026-11-09; trước đây 7%, khi node rộng khoảng 7,5% thì hai node gần như chạm nhau) và không nằm trong vùng hút của chốt nào (cách mọi chốt tối thiểu 6%, để không có node bắt đầu đã nằm sẵn trên chốt). Tính độ khớp ban đầu **đã trừ phạt độ uốn**, đúng số người chơi thấy trên thanh (sửa 2026-11-09); ngoài khoảng của mức thì sinh lại, tự nới hoặc thu độ lệch sau mỗi lần trượt. Không đạt sau 200 lần thử thì giữ lần gần khoảng nhất và báo cảnh báo. Cận trên của độ khớp ban đầu luôn thấp hơn ngưỡng thắng của level ít nhất 8 điểm để không thắng ngay. Cạnh uốn bắt đầu thẳng.
- **Mâu thuẫn còn mở ở màn gấp mức dễ (2026-11-09):** kim lệch tối thiểu 5% cộng phạt dây thẳng 18 điểm đã kéo độ khớp ban đầu xuống dưới 55% ngay cả khi mọi node đúng chốt (trái tim gấp 53,9%, trái tim khoét lỗ 36%). Bản web 2 giữ kim theo mức và chấp nhận cảnh báo (trái tim gấp 47,5%, trái tim khoét lỗ 28%). Xem mục Cần chốt.
- **Màn gấp:** kim lệch về phía nửa vải đang có, không lấn qua node khóa; node viền ngoài không sinh trong đoạn lỗ.
- **Tất định:** sinh từ `startSeed`, cùng seed và cùng tham số thì ra cùng vị trí. Kết quả ghi vào file level; game không sinh lúc chạy.
- **Chỉnh được trong Editor:** mọi số trong bảng (số node tối đa, số cạnh uốn tối đa, ngưỡng mặc định, khoảng lệch, khoảng độ khớp, độ lệch kim, khoảng cách tối thiểu, khoảng cách tới chốt, lề khung) nằm trong ScriptableObject `DifficultyTierConfig`, mở rộng hay thêm mức mới không cần sửa code. Từng level có thể ghi đè bằng `startGenOverride`. Số trong bảng là giá trị khởi đầu đã thử trên bản web.
- **Chọn node kéo được:** người thiết kế chọn trong Level Editor; công cụ báo lỗi nếu vượt số tối đa của mức.

Đề xuất 10 màn đầu:

| Màn | Hình mẫu | Node | Điểm cong | Mục đích |
| --- | --- | --- | --- | --- |
| 1 | Hình vuông | 4 | 0 | Học kéo điểm, xem thanh khớp |
| 2 | Tam giác | 3 | 0 | Củng cố thao tác |
| 3 | Ngôi nhà | 5 | 0 | Hình nhiều cạnh hơn |
| 4 | Hình tròn | 4 | 4 | Giới thiệu điểm cong |
| 5 | Giọt nước | 4 | 3 | Kết hợp thẳng và cong |
| 6 | Chiếc lá | 4 | 2 | Đỉnh nhọn ở hai đầu |
| 7 | Trái tim | 8 | 6 | Màn khó đầu tiên |
| 8 | Đám mây | 6 | 6 | Màn nghỉ |
| 9 | Ngôi sao | 10 | 0 | Nhiều điểm nhưng chỉ có đoạn thẳng |
| 10 | Con cá | 7 | 4 | Màn "aha" đầu tiên, có một cạnh bên trong |

### Công cụ tạo level (Level Editor trong Unity)

- **Nhập hình mẫu:** từ đường path SVG, hoặc vẽ tay rồi làm mượt.
- **Dựng graph:** đặt node, nối cạnh, chọn loại điểm, đánh dấu node khóa, kéo node vào vị trí lời giải.
- **Tối ưu lời giải:** nút tự dịch node từng chút để điểm khớp cao nhất. Thử nghiệm trước đó: trái tim 8 node đạt khoảng 97%.
- **Sinh vị trí ban đầu theo độ khó:** chọn mức độ khó và node kéo được, bấm Sinh (đổi seed để ra phương án khác), xem trước độ khớp ban đầu; chỉnh tham số ghi đè ngay trong Editor. Quy luật ở mục Mức độ khó và sinh vị trí ban đầu.
- **Quy chuẩn khoảng cách cho màn mới (khuyến nghị, bản web 2 2026-11-08):** ở lời giải, hai node cách nhau ít nhất 20% bề rộng vải (nên 25–35%); cạnh uốn dài ít nhất 28% để đoạn giữa bắt được (25–75%) đủ cỡ ngón cái; một đường cong liền dùng một cạnh uốn, không đặt node ở đỉnh vòm, chỉ đặt node ở góc gãy từ 45° trở lên; hình chiếm 45–75% bề rộng khung. Nhiều màn của bản web 2 chưa đạt (ví dụ chậu hoa 9,1%, trái tim khoét lỗ 11%, thân áo khoác 12,2%; cạnh uốn tai thỏ 16%, bông hoa 18%), nên trình kiểm tra chỉ cảnh báo, không chặn.
- **Kiểm tra hàng loạt:** mọi level có lời giải vượt ngưỡng, vị trí ban đầu chưa vượt ngưỡng; cắm đủ chốt mà chưa uốn thì dưới ngưỡng (trừ màn không có cạnh uốn); mọi cách đặt xoay hoặc soi gương hợp lệ của vòng đều thắng được sau khi đánh số lại; node kéo được không bắt đầu trong vùng hút của chốt; số node kéo được không vượt mức độ khó; độ khớp ban đầu nằm trong khoảng của mức (hoặc của phần ghi đè); node khóa đúng vị trí lời giải; sinh lại từ `startSeed` ra đúng `startPos` đã lưu. Màn gấp thêm: hình mẫu đặt giữa khung, kim lúc đầu trong khoảng đi được, node viền ngoài không nằm trong đoạn lỗ, thiếu lỗ thì không đạt ngưỡng.
- **Đề xuất ngưỡng thắng:** công cụ đo độ khó của hình rồi gợi ý `winThreshold` cho người thiết kế level. Cách đo: xê dịch ngẫu nhiên mọi node không khóa quanh lời giải một khoảng nhỏ (ví dụ 0,02 như bảng độ nhạy), lặp vài trăm lần, ghi phân bố điểm khớp; tính thêm tỉ số chu vi²/diện tích của hình mẫu để cảnh báo hình mảnh. Công cụ chỉ gợi ý; người thiết kế xem, chốt và ghi vào file level, rồi chạy kiểm tra hàng loạt. Số lần lặp, khoảng xê dịch và cách quy từ phân bố ra ngưỡng: cần chốt.
  - **Đã chốt:** ngưỡng là dữ liệu cố định của từng level. Game không tự đổi ngưỡng lúc chạy và không chỉnh theo từng người chơi.

### Level chiều sâu (cho Level Editor)

Một số level sẽ có hình ảnh "đi vào trong": tranh có chiều sâu, điểm sáng như đi vào xa. Đây là lớp hình ảnh phủ lên một màn chơi vẫn là 2D, nhằm làm level đẹp và thú vị hơn. Level Editor phải hỗ trợ loại level này ngay từ đầu, vì dữ liệu cần thêm trường riêng.

- **Nguyên tắc:** logic chơi nằm trên một mặt phẳng 2D. Đồ thị, mặt nạ vùng tô, điểm khớp, ghim, vùng cấm đều tính trên mặt phẳng gốc, không tính trên hình đã bị phối cảnh, để ngưỡng 92% và dung sai ghim giữ nguyên ý nghĩa. Chiều sâu chỉ là lớp hiển thị.
- **Hai cách thể hiện:** (1) parallax 2D: nhiều lớp sprite có tỉ lệ và tốc độ trôi khác nhau, điểm sáng thu nhỏ và mờ dần khi đi vào; rẻ, hợp mobile. (2) camera nghiêng: đặt vải và đồ thị trên một mặt phẳng trong không gian 3D; đẹp hơn nhưng phải quy đổi vị trí chạm về mặt phẳng gốc và giữ vùng chọn node không nhỏ hơn mức tối thiểu khi ở xa. Mặc định dùng (1); chỉ dùng (2) cho level đặc biệt.
- **Dữ liệu level thêm:** trường `depthProfile` gồm kiểu (`none`, `parallax`, `tilt`), danh sách lớp (sprite, độ sâu 0–1, hệ số parallax, độ mờ), điểm tụ (vanishing point, chuẩn hóa 0–1), và đường cong độ sâu của điểm sáng (vị trí dọc viền từ 0 đến 1 sang tỉ lệ và độ mờ). Đánh dấu `tags` là `depth` để lọc và đo riêng.
- **Ràng buộc công bằng:** lớp nghệ thuật không được che node hay ghim; lớp gần hơn mặt phẳng chơi phải trong suốt hoặc nằm ngoài khung vải. Viền ngoài và bóng mờ hình mẫu vẫn phải đủ tương phản trên nền có chiều sâu. Điểm sáng thu nhỏ khi đi vào vẫn phải đủ lớn để nhìn thấy ghim nó đang đi qua (kích thước tối thiểu cần chốt).
- **Công cụ trong Level Editor:** thanh trượt xem trước độ sâu, danh sách lớp kèm độ sâu và hệ số parallax, tay kéo điểm tụ, trình chỉnh đường cong độ sâu của điểm sáng, nút bật tắt xem phần logic (mặt phẳng gốc) và phần hiển thị.
- **Kiểm tra hàng loạt thêm:** không có lớp nào che node hay ghim; điểm khớp trên mặt phẳng gốc không đổi khi bật hay tắt chiều sâu; số lớp và overdraw trong ngân sách hiệu năng (đề xuất tối đa 6 lớp, cần chốt).

## Meta loop: tiệm may

Người chơi là thợ may: mỗi khách đặt một sản phẩm (quần áo, tranh vải, gối…), mỗi mảnh của sản phẩm là một màn. Bản đầu chỉ làm vòng nhận đơn tối thiểu trên màn Home; các lớp còn lại là mở rộng tương lai, chưa bắt buộc khi code.

### Màn Home: khách ở quầy (bản đầu)

- **Chuẩn bố cục:** màn hình dọc, theo wireframe dọc `Assets/Docs/GraphNode-Puzzle-Wireframe-Home.html` (khung 390×844 pt, tham khảo bố cục quầy của Good Pizza, Great Pizza). Wireframe chỉ chốt vị trí các vùng; giao diện, màu sắc và art chính thức do người dùng tự làm.
- **Không gian:** tiệm may nhìn từ sau quầy, phòng kín đủ 4 góc theo phối cảnh một điểm tụ: trần có đèn treo, hai tường bên, sàn ca rô và mặt tiền kính phía sau (kính trái, cửa ra vào giữa, kính phải). Trang trí mẫu: kệ cuộn vải trên tường trái, ma-nơ-canh trên sàn bên phải.
- **Vị trí các vùng (tỉ lệ theo chiều cao màn hình, đo trên wireframe):**

| Vùng | Vị trí |
| --- | --- |
| Chip số màn, nút cài đặt | Góc trên trái, góc trên phải, trong khoảng 0–7% |
| Trần và đèn treo | Khoảng 0–17% |
| Tường mặt tiền | Khoảng 17–59% |
| Bong bóng suy nghĩ | Giữa màn, khoảng 22–42%, phía trên đầu khách |
| Khách | Đứng giữa; đầu khoảng 47–58%, thân dưới bị quầy che |
| Quầy | Dải sát cạnh dưới, từ khoảng 83% tới đáy; máy tính tiền bên trái, hũ cúc, chỉ, kéo bên phải |
| Nút bắt đầu | Nằm trên mặt quầy, khoảng 90–98%, rộng gần hết màn |

- **Bong bóng suy nghĩ thay cho lời nhắn:** trên đầu khách là một đám khói suy nghĩ, bên trong là hình mảnh vải thật của màn kế tiếp. Cách vẽ chi tiết do người dùng chốt khi làm giao diện. Bản đầu không có chữ thoại.
- **Thẻ đơn:** tên sản phẩm, mảnh hiện tại trên tổng số mảnh, các ô tiến độ. Vị trí trên màn Home chưa có trong wireframe, chốt khi làm giao diện.
- **Bắt đầu màn:** chạm vào khách, vào bong bóng hoặc nút bắt đầu. Chuyển cảnh bong bóng phóng to thành bóng mờ hình mẫu trên tấm vải là tùy chọn, không bắt buộc ở bản đầu: có thể chỉ chuyển scene thường, kiến trúc đã chừa chỗ để thêm sau.
- **Sau màn:** quay về Home, thẻ đơn cập nhật mảnh vừa cắt (hiệu ứng mảnh bay vào thẻ là tùy chọn). Đủ mảnh thì khách nhận sản phẩm: hiệu ứng vui vẻ, hạnh phúc rồi ra về, khách kế tiếp bước vào (đã chốt; mặc thử lên người khách là mở rộng tùy chọn). Khi có tính năng đặt mảnh và hoàn thiện sản phẩm (mục dưới), đủ mảnh thì vào bước đó trước rồi khách mới nhận sản phẩm.
- **Hình mẫu và món đồ:** hình mảnh áo (thân, tay, cổ) và hình trừu tượng như cá, tim, lá, sao. Hình trừu tượng là hình đắp hoặc hình thêu trên món đồ, để mọi hình đều có lý do trong câu chuyện may.
- **Dữ liệu:** `CustomerDefinition` (tên, chân dung, vài biểu cảm) và `OrderDefinition` (khách, sản phẩm, danh sách level theo thứ tự mảnh). Level không biết khách; khách chỉ là lớp bọc bên ngoài.
- **Rủi ro cần theo dõi:** hình trong bong bóng nhỏ hơn nhiều so với khung vải, nên hình nhiều node (như sao 7 cánh) cần kích thước và nét đủ dày để đọc được trên điện thoại. Khách che một phần bong bóng hoặc ngược lại thì phải xếp lớp rõ ràng.

### Đặt mảnh và hoàn thiện sản phẩm (nâng cấp sau bản đầu, đã chốt hướng)

Sản phẩm là thứ khách đặt: quần áo, tranh vải, gối, túi… Mỗi sản phẩm gồm 1 đến n mảnh vải người chơi cắt, có thể có thêm một vải nền. Khi đã cắt đủ mảnh, người chơi đặt mảnh lên khung của sản phẩm rồi chạm một lần để hoàn thiện. Đây là phần thưởng sau phần giải đố: không có thua, thời lượng ngắn.

- **Vị trí trong vòng chơi:** các màn của sản phẩm (đủ mảnh) → đặt mảnh lên khung → chạm hoàn thiện → khách nhận sản phẩm, vui vẻ rồi ra về → khách kế tiếp.
- **Bước đặt mảnh luôn có, kể cả sản phẩm một mảnh (đã chốt):** mọi sản phẩm dùng chung một nghi thức, người chơi học một lần. Mục đích chỉ là kéo mảnh vào đúng chỗ để tạo cảm giác thỏa mãn, nên bước này giữ đơn giản:
  - Người chơi không xoay mảnh (đã chốt). Góc xoay của mảnh trên khung do người thiết kế level đặt cho từng ô; mảnh xuất hiện đã xoay sẵn đúng góc đó, người chơi chỉ kéo vào chỗ.
  - Không cho chọn màu (đã chốt): màu hoàn thiện do người thiết kế level đặt trong đơn.
  - Sản phẩm nào cũng có khung, hiện ô viền mờ cho từng mảnh. Người chơi kéo mảnh vào, đặt gần đúng thì mảnh tự hút vào ô (cách A, đã chốt).
  - **Viền gợi ý đè lên mảnh đã ghép (đã chốt 2026-11-04, đã thử trên bản web):** khi chưa ghép hết, viền ô của mỗi mảnh còn lại vẽ đè lên trên các mảnh đã ghép, để người chơi vẫn thấy chỗ đặt dù ô bị mảnh khác che (rõ nhất ở sản phẩm nhiều mảnh chồng nhau như cardigan). Mảnh nào ghép xong thì xóa viền gợi ý và ô mờ của mảnh đó ngay. Thứ tự vẽ: mảnh đã ghép, rồi viền gợi ý, trên cùng là mảnh trong khay và mảnh đang cầm (viền không đè lên mảnh trên tay). Bản thử vẽ viền bằng nét đứt màu mực trên một nét trắng lót để nổi trên cả nền lẫn mảnh, nhấp nháy nhẹ và nét đứt chạy chậm dọc viền; cách thể hiện trong bản chính do người dùng chốt khi làm giao diện. **Bản Unity (2026-11-12, theo `drawSlotHint` của web-v2):** không tô bên trong; viền sáng trắng liền 5 pt (đậm 85%) bên dưới, nét đứt màu mực 2,2 pt (đậm 65%), vạch 7 pt cách 6 pt, chạy vòng 12 pt/giây; cả hai lớp thở theo hệ số 0,75 + 0,25·sin(4t). Số nằm trong `SewingFinishConfig` (nhóm Viền gợi ý chỗ đặt); bật giảm chuyển động thì vạch đứng yên và không thở.
  - Sản phẩm nhiều mảnh: các mảnh ghép với nhau trên khung, cách ghép phụ thuộc từng sản phẩm và từng mảnh. Đủ mảnh thì chạy hoạt ảnh đường chỉ khâu dọc các mép giáp nhau. Sản phẩm một mảnh: chỉ khâu chạy quanh mép mảnh.
  - **Ép hoàn thiện (đồng bộ nguyên trạng bản web-v2 mới nhất):** hạ khuôn 0,20 s, dập 0,10 s với tiếng thịch, rung và chớp sáng; nhấc 0,30 s với 22 cụm khói quanh mép và tiếng xì. Sau khi khuôn rút, màu loang từ tâm ra mép trong 0,60 s, bóng hoàn thiện xuất hiện cùng vùng màu; decor hiện lần lượt cách 0,24 s kèm nốt nhạc và hạt sáng, sau đó confetti và hợp âm. Không thêm feeling riêng trong web-demo; các đề xuất bóng xuất hiện sớm và thử nghiệm hồi mềm trước đây không áp dụng. Không sửa web-v2.
  - **Triển khai Unity M3 (2026-11-12):** bàn ép, bóng, vết ép, vòng sáng, reveal, nhãn và các Particle System lưu trực tiếp trong `SewingScreen.prefab`, dưới `Content/SafeFrameFitter`; 9 prefab sản phẩm có sẵn nền và các lớp decor. Runtime chỉ bind sản phẩm và điều khiển trình diễn, không dựng object UI/FX. Timing chỉnh trong `Content/Configs/SewingFinishConfig.asset`; khói/hạt sáng/vòng decor/confetti dùng native Particle System. Cú rung lúc dập tính trong code theo thời gian của chuỗi, không dùng Animator (bỏ 2026-11-12: controller và 2 clip vốn sinh bằng code, mất state sau khi nạp lại script). Thời gian, đường cong (`AnimationCurve`), rung, số hạt và nhịp rung máy nằm trong `SewingFinishConfig`; kích thước và vị trí là trường của `SewingFinishPresentation` trong prefab. Art và âm thanh bake ở Editor từ snapshot web-v2, không phụ thuộc web-demo hoặc JavaScript lúc chơi.
  - **Kết quả (người dùng chốt 2026-11-12):** giữ luồng web-v2, không thêm bảng thống kê sau mỗi mảnh. Nhãn “Hoàn thành” hiện khi bắt đầu reveal; nút “Màn tiếp” chỉ hiện sau `số decor × 0,24 + 0,40 s` kể từ đầu pha decor. Bấm hoàn thiện nhiều lần không phát lại cue; mở lại màn phải dọn particle và reset trình diễn.
  - **Trạng thái bàn giao:** phần trình diễn đã triển khai, chưa đóng cổng M3. Đã bỏ Animator (2026-11-12) nên không còn rủi ro mất state sau reload. Cần xuất lại snapshot web mới, full test và QA Play Mode/thiết bị. Trạng thái/test/lệnh tiếp tục chính xác nằm trong `GraphNode-M3-Handoff-2026-11-12.md`.
  - **Khâu đắp mảnh lên vải nền (đã bỏ 2026-11-11, lịch sử; đã duyệt 2026-11-09, thử trên web-demo 2026-11-10):** bản web-demo: mũi cách mép vào trong 3% khung của mảnh, mỗi mũi khoảng 8 pt, cả lượt 2,2 s, khoảng 12 nốt leo dần cho cả lượt (mũi rất dày nên không phát nốt mỗi mũi), chiều dời vào trong xét riêng từng điểm (đúng cả lá số 8 tự bắt chéo và lỗ tim), góc lõm dời tối đa 1,6 lần; mảnh vải bỏ viền mực, còn nét mép mảnh cùng màu tối của mảnh; mũi khâu vẽ ngay sau mảnh của nó để mảnh trên che đúng mũi của mảnh dưới; nút "Mũi khâu" trên thanh công cụ thử đổi giữa viền chăn, mũi chạy, quấn mép. **Sửa 2026-11-11:** mũi khâu nổi (chỉ kem, có nét bóng) người dùng thấy xấu; nay sợi chỉ cực mảnh (0,9 pt) cùng màu tối của chính mảnh, gần như ẩn, mặc định mũi chạy; nút thử có thêm "Không khâu" (bỏ hẳn mũi và kim, sang thẳng nhịp chốt) để so. Chưa chốt giữa hai cách. **Sửa 2026-11-11 (lần 2), mặc định mới: rãnh chần chìm và mép phồng**, không còn sợi chỉ nào nhìn thấy: mọi nét lấy từ màu của chính mảnh nên chìm vào vải, chỉ còn sáng tối tạo khối (ánh sáng từ trên trái). Mép phồng: trong mảnh, dải sáng bám mép trên trái, dải tối bám mép dưới phải, rộng khoảng bằng khoảng dời 3%. Rãnh: nét tối làm đáy rãnh chạy dọc đường dời vào trong, cạnh đó một nét sáng mảnh lệch xuống dưới phải là thành rãnh bắt sáng. Hoạt ảnh: kim đi tới đâu rãnh hiện tới đó, mép phồng dần theo phần đã khâu của mảnh, kết thúc bằng nhịp rút chỉ. Nút thử: Rãnh chìm (mặc định), Mũi chạy, Không khâu. Trong Unity làm bằng shader của `FabricMaterial` với texture khoảng cách tới mép (SDF) tính sẵn mỗi mảnh. Mô tả đã duyệt: bỏ viền mực của mảnh ở màn thưởng và mọi nơi mảnh vải hiện ra, thay bằng bóng đổ mỏng (2–3 pt) và mép trong hơi tối. Khi đặt đủ mảnh, kim chạy dọc mép từng mảnh (mảnh dưới trước), khâu mũi viền chăn (blanket stitch) đắp mảnh lên vải nền; có công tắc thử mũi chạy và mũi quấn mép. Mũi cách mép vào trong đều khoảng 2,5% bề rộng vải, tính bằng phép dời đường viền vào trong (Clipper2 hoặc Level Editor tính sẵn), không thu nhỏ quanh tâm. Màu chỉ tương phản nhẹ theo từng mảnh. Cả lượt khâu 2–2,5 s, tua tối đa 1,5 lần, mỗi mũi một nốt ngũ cung cao dần, cuối lượt giữ nhịp rút chỉ. Viền gợi ý nét đứt của ô trống giữ trong lúc đặt mảnh. Màn tranh tô màu (nếu chọn phong cách đó) giữ viền đen dày nhưng cố định độ dày. Lý do: đường chỉ nét đứt hiện tại thu nhỏ đường viền 88% quanh tâm nên lệch ra ngoài hoặc cắt ngang ở hình có phần mảnh, lõm; viền mực đậm co giãn theo cỡ mảnh làm mất chất vải; ba lớp nét chồng ở cùng mép.
  - **Khâu từng mũi và rút chỉ (bản web 2, 2026-11-07; đã bỏ 2026-11-11, thay bằng ép hoàn thiện):** đường khâu chia thành khoảng 15 mũi rời, mỗi mũi dài 13–21 pt (theo tổng chiều dài đường may), khâu ít nhất 13 mũi mỗi giây. Kim nhảy từng mũi; mỗi mũi phát một nốt ngũ cung cao dần, tiếng kim xuyên vải và rung nhẹ. Sau mũi cuối là nhịp rút chỉ 0,76 s: 0,28 s đầu kim kéo chỉ căng, cả sản phẩm co nhẹ về tâm đường may (5,5% ngang, 4% dọc), dọc mũi khâu hiện nếp nhăn, có tiếng rít chỉ và tiếng gảy dây; 0,48 s sau vải duỗi phẳng, hợp âm ngũ cung và chùm hạt sáng ở hai đầu đường may. Chạm để tua tối đa 1,5 lần.
  - **Khớp tỉ lệ mảnh:** tỉ lệ giữa các mảnh đặt sẵn trong dữ liệu sản phẩm; nếu cả sản phẩm vượt vòng chỉ của vải nền thì chỉ co đồng đều cả sản phẩm, không phóng riêng một mảnh (bản web 2 từng phóng riêng mảnh áo lót và làm nó dài gấp 2,55 lần).
  - Hình mảnh là `targetShape` của level đã cắt (auto-snap đã đưa đường cắt về đúng viền mẫu), co giãn đúng tỉ lệ ô. Một ngón; vùng chạm của mảnh không nhỏ hơn 44 pt dù mảnh nhỏ.
  - Với sản phẩm một mảnh, bước này chạy sau mỗi màn, nên phải rất ngắn: vùng hút rộng, kéo một lần là vào chỗ.
- **Vải nền (tùy chọn theo thiết kế sản phẩm, đã chốt):**
  - Hình nền: vuông, vuông bo góc, tròn. Lưu dạng kiểu liệt kê; bán kính bo góc đặt trong ScriptableObject cấu hình. Cần hình khác về sau thì thêm một kiểu mới, không sửa sản phẩm cũ.
  - Hiện ngay từ bước đặt mảnh, ở mức nhạt, làm nền để đặt mảnh lên.
  - Sản phẩm không có vải nền thì khung chỉ là nét phác thảo của sản phẩm, mảnh đặt thẳng vào đó.
  - Vải nền và mảnh có thể khác chất liệu (ví dụ nỉ cho nền, lông xù cho mảnh); mỗi chất liệu là một `FabricDefinition`.
- **Đổ màu hai giai đoạn (đã chốt):**
  - Sau mỗi màn: mảnh tự đổ màu ở mức nhạt (thay cho bước "Đổ màu" đầy đủ trong chuỗi hoàn thành khi đã có tính năng này). Người chơi vẫn thấy mảnh vừa cắt là vải gì.
  - Chạm hoàn thiện: cả mảnh lẫn vải nền lên màu đầy đủ, màu chạy loang qua các đường nối, chỉ khâu sáng lên. Chỉ làm màu đậm và đẹp hơn, không đổi sang màu khác.
- **Decor bất ngờ (đã chốt):**
  - Decor (mắt, má, mũi, nút, nơ, ren, hình thêu, sao, mây…) chỉ xuất hiện lúc chạm hoàn thiện, lần lượt từng món kèm tiếng nhỏ; chạm thêm thì tua nhanh.
  - Decor gắn lên toàn bức: trên mảnh hoặc trên vải nền. Vì mảnh cuối luôn đúng `targetShape`, decor đặt theo tọa độ thiết kế luôn nằm đúng chỗ.
  - Trước đó thẻ đơn chỉ hiện bản phác thảo sản phẩm: nét vẽ, tô một màu đơn giản, không có decor.
  - Decor biến một bóng hình đơn giản thành nhân vật (đầu gấu, đầu mèo…), nên hình cắt ở level có thể giữ đơn giản; cá tính nằm ở decor.
  - Gọi là "decor sản phẩm" để không lẫn với trang trí quầy khi nâng cấp tiệm.
- **Dữ liệu:**
  - `ProductDefinition` (gộp khái niệm món đồ vào sản phẩm): khung; vải nền tùy chọn (kiểu hình, kích thước, `fabricId`); danh sách ô mảnh theo `slotIndex` (vị trí, tỉ lệ, góc xoay, tọa độ chuẩn hóa 0–1 trên khung); điểm gắn decor trên toàn bức; bản phác thảo cho thẻ đơn; phần mặc lên người (sprite trang phục, mặt nạ đổ vải), chỉ cần khi làm mở rộng mặc thử.
  - `OrderDefinition`: khách, sản phẩm, decor nào gắn vào điểm nào, màu hoàn thiện. Cùng một sản phẩm, mỗi khách có thể có một bộ decor khác.
  - `DecorDefinition`: id, sprite, âm thanh, có cho đổi màu không. Thư viện decor dùng lại cho nhiều đơn.
  - Level giữ `productId` và `slotIndex` như hiện tại.
- **Telemetry:** thời gian đặt mảnh, số lần thả sai ô, thời gian từ lúc đặt xong tới lúc chạm hoàn thiện, tỉ lệ bỏ qua (nếu cho bỏ qua).
- **Rủi ro:** bước đặt mảnh chạy sau mỗi màn khi sản phẩm chỉ có một mảnh, có thể làm chậm nhịp; tỉ lệ sản phẩm một mảnh trong chương do thiết kế level cân. Lặp lại qua nhiều đơn có thể nhàm; giảm bằng khung, vải nền và decor khác nhau, cho tua nhanh.

### Mở rộng trong tương lai (chưa làm ở bản đầu)

- **Khách quen có câu chuyện:** khoảng 8–12 nhân vật quay lại nhiều lần, mỗi lần kể tiếp chuyện của họ trong 2–3 câu (cô gái chuẩn bị cưới, cậu bé vào lớp một, ông cụ đi họp lớp). Chi phí: chân dung vài biểu cảm và lời thoại; ít nhân vật nên dùng lại art.
- **Lookbook (album):** mỗi bộ đồ đã may được lưu cùng nhân vật mặc nó; gom đủ bộ sưu tập ("Mùa cưới", "Đồ đi học") thì được thưởng; có nút chụp và chia sẻ ảnh.
- **Vải và hoa văn mở khóa dần:** kẻ caro, chấm bi, lụa, thổ cẩm… là phần thưởng chính, dùng lại cảnh đổ màu. Có thể thêm bước chọn vải trước khi may, đúng sở thích khách thì được tiền boa.
- **Nâng cấp tiệm theo mốc cố định (đã chốt kiểu):** tiệm đẹp dần qua các bước định sẵn (máy may mới, kệ vải, quầy, đèn…), mở bằng tiền công. Không cho người chơi tự bày trí. Lợi ích: art làm theo từng bước, dễ cân bằng, ít UI.
- **Tiền công, tiền boa, sao:** đơn vị dùng cho các mở rộng trên. Chỉ thưởng thêm, không bao giờ phạt vì chậm hay vì dùng gợi ý.
- **Mặc thử lên người khách:** với sản phẩm là đồ mặc, khách mặc thử ngay tại quầy trước khi ra về. Cần thêm phần mặc lên người trong `ProductDefinition` (sprite trang phục, mặt nạ đổ vải) cùng khung với chân dung khách.

### Ghi chú để thuyết trình (chưa làm)

- **Đơn theo mùa và sự kiện:** Tết may áo dài, Trung thu đồ cho bé, Halloween hóa trang, mỗi đợt có hình mẫu riêng như con lân, cái lồng đèn. Cho thấy game có đường làm live-ops sau ra mắt.

### Hình mẫu màn Home

- **Chuẩn:** wireframe dọc `Assets/Docs/GraphNode-Puzzle-Wireframe-Home.html`.
- **Tham khảo bố cục:** [Good Pizza, Great Pizza](https://store.steampowered.com/app/770810/), cảnh khách đứng trước quầy.
- **Bản vẽ cũ, không còn là chuẩn:** [các bản thử Home trước đây](https://claude.ai/artifact/R9qBftTCGP78BsTKknmPn7), chỉ để tham khảo.

## Đồ họa và cảm giác

### Hướng đồ họa (đã chốt hướng, 2026-11-04)

2D phẳng, ấm cúng, tối giản; chủ đề may vá phủ lên trên.

- **Nền ngôn ngữ đồ họa:** tham khảo I Love Hue và Two Dots: hình phẳng, nhiều khoảng thở, màu pastel dịu, nét mảnh hoặc vừa, sạch, bo tròn, nhịp điệu yên tĩnh.
- **Cảm giác:** ấm cúng, gọn gàng, có chút "làm bằng tay" như A Little to the Left.
- **Chủ đề:** may vá: vải có thớ, chỉ, mũi khâu nét đứt, cúc áo, nhãn vải, thước dây, băng keo, giấy cắt. Dùng vừa phải làm điểm nhấn, không phủ kín giao diện.
- **Giới hạn:** chỉ lấy tinh thần của các game trên, không chép asset, icon, nhân vật hay bố cục của họ. Art chính thức do người dùng làm.
- **Thay cho hướng cũ:** hướng "viền đậm, màu tươi" theo bản minh họa quảng cáo không còn là chuẩn.
- **Mẫu thử:** bảng "Thử phong cách icon" trên canvas thiết kế phôi (4 phương án icon cài đặt và chip số màn). Phương án cụ thể chưa chốt.

### Bảng màu (tạm, chốt khi làm art)

Bảng dưới là hướng màu cho phong cách mới; mã màu là giá trị tạm, người dùng chốt khi làm art. Code đọc màu theo **vai trò** (cột Tên) từ cấu hình giao diện, nên đổi mã không sửa code.

| Tên (vai trò) | Mã màu tạm | Dùng cho |
| --- | --- | --- |
| Nền | #F6EFE3 (kem) | Nền màn hình |
| Giấy | #FBF7EF | Thẻ, bảng, nền nút |
| Mực | #4A3B35 (nâu đậm) | Viền, chữ, đường cắt |
| Hồng phấn | #E3A6A1 | Điểm cong, điểm nhấn |
| Xanh xô thơm | #A9C1A0 | Điểm nhấn phụ |
| Mù tạt | #E9C46A | Phần thưởng, hiệu ứng hoàn thành |
| Xanh xám | #9DB8C9 | Điểm nhấn lạnh |
| Vải | chốt theo `FabricDefinition` | Tấm vải mặc định |
| Vùng tô (hình sau khi cắt) | #E996A0 (hồng phấn), độ đậm 20% khi kéo, 30% lúc snap (đã chốt 2026-11-05, người dùng chọn bằng bảng màu trên bản web) | Phần vải sẽ còn lại sau khi cắt. Tương phản rõ với màu vải nhưng đủ trong để không lấp viền hình mẫu; viền hình mẫu (nét đứt) vẽ lại phía trên vùng tô. Lịch sử 2026-11-05: kem trắng mờ quá gần nền vải; kem bơ đậm rõ nhưng không hợp không khí cozy. Nếu vải có màu gần vùng tô thì đổi theo `FabricDefinition`. Bảng chọn màu và độ đậm trên bản web chỉ là công cụ thiết kế để thử, không phải tính năng trong game |
| Thanh khớp: còn xa / gần khớp / gần xong | chốt khi làm art | Ba đoạn màu của thanh khớp (mục Thanh khớp). Giữ đoạn gần xong là màu xanh sáng, dễ nhận ra; ba màu phải khác nhau cả độ sáng, không chỉ khác sắc |

Bảng màu cũ của bản minh họa (#FFF1E8, #3A2340, #C7385F, #E2557A, #F9D3CF, #B8576E, #FFC94D, #3DBE7A) không còn là chuẩn; các mã màu cụ thể ghi ở mục khác (như bảng màu của thanh khớp) là giá trị tạm theo bảng cũ, sẽ đổi theo bảng này khi chốt art.

Font: Baloo 2, hỗ trợ đầy đủ tiếng Việt.

### Mảnh vải: màu thật và vân len (đã chốt 2026-11-09)

Người dùng chọn hướng D trên [Bảng Vải Cozy](https://claude.ai/artifact/7nasb5KU1QQtN8Cp3ugUYz): mảnh vải in ra không cầu kỳ, màu sát vật thật, có vân thể hiện chất len. Nền khung vải giữ như hiện tại (hồng đất, sọc chéo, viền chỉ nét đứt). Viền mực và đường chỉ khâu nét đứt của mảnh giữ như hiện tại.

- **Màu theo vật thật:** mỗi mảnh một màu chính lấy từ chính vật đó, cộng một tông sáng và một tông tối của cùng màu để làm vân và bóng. Không có màu nhấn trang trí. Lấy màu theo ảnh mẫu của từng sản phẩm.
- **Không hoa văn trang trí:** bỏ chấm bi, cốm rắc, caro, sọc, chữ V to. Chỉ giữ chi tiết là một phần của vật (ô bánh quế của ốc quế, gân len cổ áo và bo tay), vẽ cùng tông, độ tương phản thấp.
- **Vân theo chất liệu**, cùng tông với nền nên nhìn xa vẫn phẳng, lại gần mới thấy sợi:
  - **Len đan:** hàng mũi chữ V nhỏ, mỗi mũi khoảng 1,7% bề rộng khung vải, hàng cao 1,4%.
  - **Nỉ:** sợi lông ngắn (0,4–1,2% bề rộng vải) rải ngẫu nhiên, tông sáng và tông tối xen nhau.
  - **Len gân:** gân dọc rộng 2,2%, sáng ở giữa gân, tối ở rãnh.
- **Kích thước vân cố định theo bề rộng khung vải**, không co giãn theo cỡ mảnh: mảnh nhỏ (ở màn thưởng, ô bộ vải ghép) vẫn có mũi đan cùng cỡ với mảnh to, như vải thật. Bản web hiện co giãn hoa văn theo cỡ mảnh.
- **Ánh sáng chung:** sáng nhẹ phía trên, tối dần về mép dưới, mép trong viền hơi tối, để mảnh có khối mà vẫn phẳng. **Sáng viền theo hình (2026-11-11):** bỏ cung sáng trắng đặt cố định theo khung bao (lệch ở hình không tròn); thay bằng dải sáng mảnh chạy dọc bên trong mép, chỉ ở các đoạn mép quay về phía nguồn sáng (trên trái), mép càng quay về phía sáng thì dải càng rõ. Quầng sáng tròn rộng giữa mảnh giảm bớt. **Màu trong hơn (2026-11-11):** các lớp tối chồng nhau làm màu sạm, nên giảm khoảng một nửa: nét vân len, nỉ và gân dùng tông tối ở độ đậm 16–24% (trước 32–45%), lớp tối dưới phải tối đa 24% (trước 50%), mép trong 16% (trước 30%), lớp đậm thêm lúc lên màu đầy 6% (trước 12%). **Màu trong, sáng như tranh tô màu (2026-11-11, thay mức giảm ở trên):** người dùng vẫn thấy màu sạm nên bỏ hẳn lớp tối tròn dưới phải và lớp đậm thêm lúc lên màu đầy; mép trong chỉ còn nét 3 pt ở 8%; giữ quầng sáng trên trái và sáng viền theo hình (người dùng duyệt giữ nguyên). Bảng màu đổi sang nền bão hòa hơn, tông sáng gần trắng (bảng dưới). Unity: shader `FabricMaterial` dùng texture khoảng cách tới mép tính sẵn mỗi mảnh.
- **Màu và chất liệu từng mảnh (giá trị thử, chỉnh khi làm art; 2026-11-11 thay bằng bảng màu tươi đã duyệt ở web-v2 mục 20):**

| Mảnh | Chất liệu | Nền | Tông sáng | Tông tối |
| --- | --- | --- | --- | --- |
| Viên kem (hồng dâu, tạm: chưa có ảnh mẫu) | nỉ | #FF7B9B | #FFAEC0 | #E05878 |
| Ốc quế (giữ ô quế) | nỉ | #E2A855 | #F5C880 | #C48A35 |
| Thân áo khoác | len đan | #48C774 | #7FE8A2 | #2DA856 |
| Áo lót trong | len đan | #FFF8EB | #FFFFFF | #EEDDC0 |
| Cổ áo | len gân | #3CB867 | #6DD990 | #24954B |
| Trái tim gấp đôi | nỉ | #FF5E7E | #FFA3B8 | #D9385C |
| Trái tim khoét lỗ | nỉ | #FFB8C6 | #FFDCE4 | #E898A8 |
| Đôi tai thỏ, mặt thỏ | nỉ | #FFFDFC | #FFFFFF | #E8DFD5 |
| Chiếc nơ | nỉ | #FF5A72 | #FF8E9F | #D9324C |
| Bông hoa gấp đôi | nỉ | #FF6E82 | #FFA0B0 | #D84B60 |
| Đôi lá đối xứng | nỉ | #58C774 | #88E59E | #38A854 |
| Chậu hoa | nỉ | #E87D48 | #FFA272 | #C25D28 |

- **Dữ liệu:** `FabricDefinition` giữ chất liệu (`knit`, `felt`, `rib`), ba tông màu và chi tiết vật thật nếu có (ví dụ `waffle`); level trỏ tới vải bằng `fabricId`. Thay cho trường `pattern` (kiểu hoa văn và ba màu) của bản web.
- **Đang thử phong cách khác (2026-11-09, có trong web-demo và web-v2, chưa chốt):** màn 6 "Dâu tây" (một mảnh, mức dễ) vẽ theo phong cách tranh tô màu: viền đen dày đều, mảng màu phẳng tươi chuyển sắc nhẹ, vệt bóng trắng, không vân vải, không chỉ khâu; trang trí màn thưởng (đài lá, hạt dâu, mặt cười) cũng viền đen dày. Hình tự thiết kế, không lấy art của game khác. Dùng để so với hướng vải len, nỉ ở các màn khác rồi chọn một phong cách.
- **Đang so màu đậm và viền (2026-11-11, có trong web-demo, chưa chốt):** người dùng muốn tông đậm hơn và có viền như tranh tô màu. Nút thử "Màu" ở đáy màn hình chuyển ba chế độ: (0) bảng màu tươi hiện tại, viền mảnh 1,2 pt; (1) bảng đậm + viền dày đều 3,6 pt bằng màu thẫm của chính mảnh; (2) bảng đậm + viền mực nâu đen chung #2A2326. Bảng đậm (trường `fabric.deep` trong levels.js, số tự đặt): nền tông trung bình bão hòa, tông sáng không gần trắng, tông tối đậm hẳn và lệch sắc, chuyển sắc tối dần về mép dưới phải tới 60%; vân vải và sáng viền giữ nguyên. Người dùng chọn xong thì thay bảng màu ở trên và bỏ hai chế độ còn lại.
- **Bỏ viền, màu sạch (2026-11-11, thay cho ba chế độ trên):** người dùng thấy viền làm màu bẩn nên mảnh vải không còn nét viền nào (cả nét mép 1,2 pt và nét tối mép trong), chỉ giữ bóng đổ mỏng tách mảnh khỏi nền. Vân vải bỏ mọi nét tông tối: mũi đan chỉ bằng tông sáng, gân len chỉ sáng ở sống gân, nỉ chỉ còn sợi sáng 25–50%; ô bánh quế giảm nét tối còn 35%. Nút thử "Màu" còn hai chế độ để so tông: tươi và đậm (lớp tối dưới phải của bảng đậm giảm còn 45%). Quầng sáng trên trái và sáng viền theo hình giữ nguyên. Tranh tô màu (màn dâu tây) giữ viền đen dày.
- **Chốt phong cách tranh tô màu cho mọi mảnh (2026-11-11, thay hai mục trên và phần vân theo chất liệu):** người dùng thấy vân sần của nỉ (ví dụ viên kem hồng) xấu, muốn màu sạch, trong và đậm theo phong cách tranh tô màu, và giữ viền đen. Mọi mảnh dùng bảng đậm (`fabric.deep`): nền là chuyển sắc tròn từ tông sáng (trên trái) qua màu nền sang tông tối (dưới phải), không vân nỉ, không mũi len đan. Chỉ giữ chi tiết là một phần của vật: ô bánh quế của ốc quế, gân len của cổ áo (độ rõ 55%). Viền mực đen dày đều #2A2326, 4,2 pt ở cỡ mảnh 200 pt trở lên, như màn dâu tây. Giữ bóng đổ mỏng và sáng viền theo hình. Bỏ nút thử "Màu". Unity: `FabricMaterial` thành shader chuyển sắc ba tông cộng chi tiết tùy chọn, không cần texture vân.
- **Cách tô hiện tại theo bản web 2 đã duyệt (2026-11-12, Hướng A "Cozy Storybook Ink"):** nền mảnh là chuyển sắc tròn từ tông sáng pha kem (trên trái) qua màu nền sang tông tối (dưới phải) của bảng `fabric.deep`; viền sáng mảnh bên trong mép và lớp tối nhẹ góc dưới phải; viền mực đồng tông (màu `line` của mảnh pha 28% `#2A2326`), dày 3,6 pt ở cỡ mảnh 200 pt trở lên; đổ bóng mỏng tách mảnh khỏi nền và lớp dưới. Mảnh `flat` có thêm vệt bóng sương; ốc quế có ô bánh quế hai lớp sáng tối; mảnh `rib` có gân len. Hình trang trí ở màn hoàn thiện có mảng tô bóng (cel-shading), vệt sáng và bóng đổ lên mảnh bên dưới; nền sân khấu chuyển sắc theo từng sản phẩm, có bóng tiếp đất dưới sản phẩm.
- **Màu trơn láng (đã thử 2026-11-12 rồi bỏ, lịch sử):** người dùng giữ cách tô của bản web 2 nên phương án này không dùng. Mô tả cũ: mỗi mảnh tô một màu nền phẳng (`fabric.deep.base`), viền mực đồng tông giữ nguyên. Bỏ: đổ bóng tách lớp quanh mảnh, chuyển sắc sáng trên trái tối dưới phải, viền sáng bên trong, vệt bóng sương, vân gân và ô bánh quế hai tông, mảng tô bóng (cel-shading) và vệt sáng trong các hình trang trí, bóng tiếp đất dưới sản phẩm. Giữ chi tiết là một phần của vật: đốm nấm (trắng trơn), mắt và mỏ vịt, gân lá, lưới hạt hướng dương, lưới bánh quế, kem chảy, cốm, cherry. Bóng của mảnh đang nhấc lên trong chuỗi thắng vẫn giữ vì là phản hồi chuyển động.
- **Cần chốt:** độ dày viền mực trên máy thật; màu viên kem theo ảnh mẫu; độ rõ của mũi đan khi xem trên máy thật (kích thước mũi và độ tương phản vân là số tạm trong ScriptableObject).

### Thành phần trên màn chơi

- **Tấm vải:** texture họa tiết lặp lại, viền chỉ khâu nét đứt (giữ như bản web hiện tại).
- **Mảnh vải:** màu thật và vân len theo chất liệu (mục Mảnh vải: màu thật và vân len).
- **Hình mẫu:** bóng mờ nét đứt trên vải, kèm thẻ nhỏ phía trên.
- **Đường cắt (viền ngoài):** nét đứt đậm như phấn may, nét chạy chậm để trông sống. Bản web 2 thay bằng một sợi chỉ nét liền màu ombre (mục Nét cắt đổi màu dọc viền).
- **Chốt:** đệm nỉ tròn kem bơ #FFF2CF viền vàng mật #DFB15B, dấu × thêu nâu hổ phách #C88E3E và hạt nút ở tâm; chốt đã lấp đổi viền xanh xô thơm #82A57C, dấu × thu nhỏ dưới node (bản web 2, số tạm).
- **Cạnh bên trong:** nét mảnh, độ mờ khoảng 35%, cho thấy chúng không bị cắt.
- **Node:** điểm thẳng là tam giác màu kem, điểm cong là chấm tròn màu hồng (đã chốt khi làm bản web); node bị khóa có thêm ghim kim may và viền xám. **Bản web 2 (đã chốt 2026-11-09):** mọi node là ghim tròn hồng bán kính 13,5 pt (to hơn 10,5 pt cũ); node khóa màu nhạt có đầu ghim. Khi nhấc lên, node nở 15% và bóng đổ tách xuống 6,5 pt, mờ rộng ra, để thấy rõ node đang cầm.
  - **Viền sáng quanh node (đã chốt 2026-11-06):** mọi node có một vòng trắng kem mỏng 1,5 px, hơi trong (độ đậm khoảng 70%), bên ngoài nét mực (số tạm). Viền chỉ vừa đủ để nhận thấy, không cần nổi rõ (bản 3 px đã thử và thấy quá rõ); mục đích là để node tách khỏi mọi nền: vải, vùng tô hồng, lớp mờ của nửa gấp. Các hướng khác để node dễ nhìn (node to hơn, màu tương phản hơn, bóng đổ, node khóa nhạt hơn, nhún nhẹ lúc mở màn, cạnh nhạt hơn) người dùng đang cân nhắc, chưa làm.
- **Khung vải:** bản web để tấm vải rộng khoảng 93% chiều ngang màn hình dọc cho node và viền dễ nhìn, dễ chạm; bố cục bản chính theo mẫu giao diện của người dùng.
- **Bố cục vùng chơi Unity, phương án A (người dùng duyệt 2026-12-21):** người dùng muốn vùng chơi to nhất có thể; giữ pill level, nút cài đặt và hàng thẻ Hình mẫu / Bộ vải ghép / Độ khớp (y 80–228 pt của khung 390×844). Tấm vải vẫn vuông (đổi sang chữ nhật phải sửa hình học mọi level) và phóng hết bề ngang: **380 pt ở (5, 239)**, viền trắng 3 pt (thẻ 386 pt ở (2, 236), ảnh `fabric_card_wide`), cách hàng thẻ 8 pt; trước đó 362 pt ở (14, 256), viền 8–12 pt. Tấm vải chiếm 97,4% bề ngang khung (trước 92,8%), diện tích tăng khoảng 10%. Nút Gợi ý thu thành nút tròn 60 pt ở góc dưới trái (20, 756), vẫn có badge số lượt, không còn chữ "Gợi ý" (trước là thẻ 106×92 pt ở (20, 724)). Dải trống y 622–756 (134 pt) dưới tấm vải chừa chỗ cho ngón tay khi kéo node ở đáy vải (node nâng 22 pt). Luật tính theo bề rộng vải nên không đổi; số đo bằng pt (nâng node, vùng chạm, bong bóng đầu dây) vẫn giữ đúng pt vì quy đổi theo cỡ vải 380 pt; số theo bề rộng vải (bán kính hút chốt, vùng chọn node) to thêm khoảng 5% theo pt. Riêng `PinParams` (Core) còn ghi cứng bù điểm bắt 8–32 pt theo khung 362 pt, nay tương ứng 8,4–33,6 pt (cần chốt nếu muốn giữ đúng pt).
- **Thanh khớp:** nằm phía trên vải, cạnh thẻ hình mẫu.

### Dựng hình

- Đường vẽ (đường cắt, cạnh, bóng mờ) dùng mesh tự sinh thay cho LineRenderer, để có nét đứt, nét chạy và góc bo đẹp.
- Vùng miếng vải là mesh tam giác hóa từ đa giác viền ngoài, UV theo texture vải. Miếng vải sau khi cắt là một object riêng để nhấc lên và bay đi.
- Hiệu ứng đổ màu từ dưới lên làm bằng shader có ngưỡng cắt theo trục dọc.
- Vùng tô và viền khi kéo: mặt nạ dùng để chấm điểm; để vẽ, tách đường viền từ mặt nạ, làm mượt rồi dựng mesh nét đứt, để không bị mờ hay răng cưa trên màn hình nét cao. Thử cả hai cách (vẽ thẳng từ mặt nạ và vẽ từ đường viền) ở mốc M2 rồi chọn một.

### Chuyển động, âm thanh, rung

| Khoảnh khắc | Chuyển động | Âm thanh | Rung |
| --- | --- | --- | --- |
| Chạm node | Phóng to 1,15 lần | Tiếng "póc" nhẹ | Nhẹ |
| Thả node | Nảy về cỡ cũ | Tiếng đặt xuống | Không |
| Thanh qua 70%, 85% | Thanh sáng lên | Tiếng "tách" cao dần | Nhẹ |
| Đạt ngưỡng (khóa thao tác) | Thanh nhấp nháy | Chuông ngắn | Trung bình |
| Cắt | Kéo chạy dọc viền | Kéo cắt vải kiểu ASMR | Nhịp nhẹ theo kéo |
| Hoàn thành sản phẩm | Máy may chạy, sản phẩm lấp lánh | Máy may, nhạc chiến thắng | Mạnh |

**Âm thanh bản web 2 (2026-11-07, tổng hợp bằng WebAudio, chỉ làm mẫu cảm giác):**

- **Thang:** mọi âm khóa vào ngũ cung đô trưởng (đô 5 = 523,25 Hz, các bậc 0, 2, 4, 7, 9 bán âm) để chồng lên nhau không lệch tông.
- **Chạm và thả:** cặp tiếng "póc" ấm khi chạm và khi thả node, thanh kim hay dây.
- **Kéo:** tiếng vải sột soạt và một dây trầm bước theo nốt ngũ cung theo độ khớp, chỉ kêu khi tay đang di chuyển; qua mép vùng hình mẫu hay vào vùng hút phát nốt trầm dịu (thay tiếng tick 1900 Hz cũ).
- **Chạm ngưỡng khi đang kéo:** gảy dây kiểu Karplus-Strong quãng năm.
- **Chốt và khớp dây:** mục Chốt trên viền mẫu và mục Uốn cạnh.
- **Loa điện thoại:** bản web có bộ nén ở đầu ra (ngưỡng −22 dB, tỉ lệ 4:1, attack 3 ms, release 180 ms) và nâng âm lượng hiệu ứng 2–3 lần để nghe rõ ở mức âm lượng máy 40–50%. Bản Unity làm tương tự bằng hiệu ứng nén trong AudioMixer.

### Thao tác trên màn hình nhỏ

- Vùng chạm mỗi node tối thiểu 44 pt, lớn hơn hình vẽ của node.
- Khi kéo, hiện kính lúp phóng to vùng dưới ngón tay, hoặc đẩy node lệch lên trên ngón tay một đoạn để không bị che.
- Hai node chồng nhau thì chạm sẽ chọn node gần nhất với ngón tay.
- Vùng chọn node bán kính 70 đơn vị trên khung 400×560 (bản kéo lệch ban đầu dùng 26). Node bị khóa lắc tại chỗ và rung khi chạm.
- Cách kéo ban đầu: node nằm lệch lên trên ngón tay 34 đơn vị để không bị che. Đã thay bằng kéo tương đối (xem bên dưới).
- Kéo tương đối (đã chốt, cảm giác tốt khi thử): chạm trong vòng 70 đơn vị quanh node thì chọn node gần nhất, rồi trượt ngón tay ở bất kỳ chỗ nào. Node di chuyển đúng quãng ngón tay trượt, không nhảy lên khi chạm, nên ngón tay không phải đè lên node.
- Ngón tay có vòng mờ nhỏ và nét chấm nối tới node đang kéo, để người chơi biết mình đang kéo node nào.
- Node bị kẹp trong vùng 0,04 đến 0,96 của tấm vải. Nếu node gần nhất là node bị khóa thì node lắc và không kéo được. Cách kéo này dùng chung cho chuột và cảm ứng.
- Rủi ro: vòng chọn rộng có thể chọn nhầm node bên cạnh khi mật độ node cao (chiếc lá, trái tim). Đã chốt cách phòng ngừa, cần làm ngay khi chuyển sang Unity (các mục ngay dưới đây).
- **Vòng chọn theo mật độ:** bán kính chọn của mỗi node = một nửa khoảng cách tới node gần nhất khác, kẹp trong khoảng 26 đến 70 đơn vị. Hai vòng chọn liền kề không chồng nhau, nên node dày thì vòng nhỏ, node thưa thì vòng rộng. Tính lại mỗi khi node di chuyển.
- **Chạm đúng node gần nhất:** khi chạm vào vùng có hai vòng chồng nhau (do node bị kẹp ở mức tối thiểu 26), chọn node có khoảng cách tới ngón tay nhỏ hơn. Chạm ngoài mọi vòng chọn thì không chọn node nào.
- **Cho biết node đã chọn:** ngay khi chạm, node được chọn phóng to 1,15 lần và nét chấm nối tới ngón tay. Nếu chọn sai, người chơi nhấc tay ra chạm lại, không tốn lượt nào và không tính vào số lần kéo nếu chưa trượt quá 6 đơn vị.
- **Ngưỡng chấp nhận khi thử:** tỷ lệ lần chọn nhầm (kéo node khác ý định rồi phải nhấc tay chạm lại) dưới 5% ở màn chiếc lá. Nếu vượt, thêm cách chọn theo hướng trượt đầu tiên (chọn sau khi ngón tay trượt được 6 đơn vị).

**Bản web 2 (đã duyệt 2026-11-07 và 2026-11-08, người dùng thử trên điện thoại).** Số đo bằng pt là số của khung vải 362 pt trên màn hình rộng 390 pt; số theo bề rộng vải ghi trong ngoặc.

- **Vùng chọn node:** một nửa khoảng cách tới node gần nhất, kẹp 8,8% tới 22% bề rộng vải (thay cho 7,1–19%); vẫn chọn node gần ngón tay nhất. Kéo vẫn là kéo tương đối: node giữ khoảng lệch với ngón tay lúc chạm.
- **Nâng node khỏi ngón tay (chỉ cảm ứng):** khi ngón tay trượt, node nâng dần lên trên điểm chạm tới 22 pt, đủ sau 14 pt trượt; lúc mới chạm không nhảy. Vị trí chấm điểm và hút chốt là vị trí node nhìn thấy. Có nét đứt nối ngón tay với node. Chuột không nâng.
- **Bộ lọc chạm 3 lớp (node hay dây):**
  1. Chỉ bắt thân dây ở đoạn giữa 25–75% chiều dài; tìm dây trong 8,8%, bắt khi cách dây dưới 8,5%.
  2. Chạm cách tâm một node kéo được dưới 25 pt (6,8%) thì luôn chọn node. Xa hơn thì chỉ chọn dây khi điểm chạm gần dây hơn gần node.
  3. Chạm vào khoảng trống mà cách một đầu dây (node kéo được) dưới 31 pt (8,5%) thì không bắt dây, để bấm lệch rìa node không thành uốn dây. Ghim khóa không có vùng này: chạm ghim khóa mà trúng đoạn giữa dây thì uốn dây.
- **Ống kính thở 1,04 lần (đã bỏ 2026-11-09):** người chơi thử thấy chóng mặt nên bỏ hẳn; khung vải giữ nguyên cỡ khi kéo. Mô tả cũ: khi bắt đầu kéo node hoặc dây, riêng khung vải phóng nhẹ 1,04 lần quanh tâm khung (nở khoảng 7 pt mỗi cạnh), chuyển mượt (hệ số 3,5 mỗi giây); thả tay thì về 1 lần. Không dời camera theo ngón tay (đã thử phóng 1,25 lần có dời camera, người dùng thấy chóng mặt). HUD đứng yên.
- **Thứ tự ưu tiên khi chạm:** thanh gạt kim, rồi node hoặc dây theo bộ lọc trên, rồi nếp gấp.

## Kiến trúc hệ thống

Toán hình học (graph, đường cong, viền ngoài, điểm khớp) nằm trong một lõi C# thuần không phụ thuộc Unity, nên viết unit test được và thêm cơ chế mới không đụng tới phần hiển thị.

*[Sơ đồ trong tài liệu gốc: kiến trúc · 4 tầng, 15 module]*

Mỗi khi node di chuyển, phần điều khiển đưa vị trí mới vào lõi, nhận lại đường cắt và điểm khớp, rồi báo phần hiển thị vẽ lại.

**Chỗ dành sẵn cho cơ chế mới:**

- `INodeConstraint`: giới hạn cách node di chuyển (khóa, trượt trên ray, liên kết đối xứng).
- `IEdgeShape`: cách một cạnh sinh ra đường gấp khúc (thẳng, cong, răng cưa, cạnh cứng).
- `IWinCondition`: điều kiện thắng (khớp một hình, nhiều mảnh, khoét lỗ).
- `IPinRule`: luật của từng loại ghim (đi qua lúc nào cũng được, theo thứ tự, sau này theo nhịp). Bản đầu không dùng ghim giữa cạnh; chốt trên viền mẫu là luật lõi (`PinBoard`, `AllPinsFilled`), không đi qua interface này.
- `IRunnerRule`: cách điểm sáng chạy (tốc độ, chiều, tăng tốc, sau này nhảy cổng hay hai điểm sáng).
- `IHintProvider`: cách chọn và hiển thị gợi ý. Số booster gợi ý do Meta cấp qua `LevelRequest`, nên đổi cách nhận booster không sửa code chơi.

**Kế hoạch kiến trúc chi tiết:** hệ thống, assembly, cấu trúc thư mục, công nghệ và cách cắm meta loop nằm ở [GraphNode-Puzzle-Kien-truc.md](GraphNode-Puzzle-Kien-truc.md). Mọi câu hỏi về assembly và thư mục lấy theo tài liệu đó.

## Lộ trình triển khai

Làm từ lõi ra ngoài: toán hình học trước, màn chơi tối thiểu sau, cảm giác và nội dung cuối cùng. Mốc nào chưa qua cổng thì chưa sang mốc sau.

*[Sơ đồ trong tài liệu gốc: lộ trình · 5 mốc, 5 cổng]*

Thời gian cho từng mốc sẽ điền khi bạn chốt số người làm và quỹ thời gian.

## Chuẩn production trên Unity

Mục này là yêu cầu kỹ thuật để đưa game từ bản thử web sang bản cuối trên Unity. Các con số dưới đây là đề xuất khởi đầu, cần chốt khi bắt đầu dựng project; chỗ nào dựa trên project hiện có thì ghi rõ phiên bản.

### Nền tảng kỹ thuật

- **Project hiện có:** Unity 2022.3.62f3 (LTS), URP 14.0.12 với Renderer 2D, Input System 1.14.2, TextMeshPro 3.0.7, Test Framework 1.1.33. Thư mục Plugins đã có UniTask và DOTween. Khung M0 đã dựng (2026-11-11): asmdef, ba scene Boot/Home/Gameplay trong Build Settings, khóa 60 fps ở Boot, dịch vụ rỗng; xem tài liệu kiến trúc.
- **Hình ảnh bản chơi thử M2 (người dùng chốt 2026-11-11):** màn chơi đầu tiên trong Unity theo đúng hình của bản web chính (khung vải và vân, viền mẫu nét đứt, vùng tô, chốt, sợi chỉ, node, kéo chạy viền, thanh khớp), lấy màu, cỡ và cách vẽ từ `Prototype/web-demo`. Đây là ngoại lệ có chủ ý cho riêng bản thử M2 (bình thường bản thử không phải gốc hình ảnh); phần hiển thị đặt trong prefab và lớp View thay được, để giao diện chính thức của người dùng thay vào sau. Level nội dung đầu tiên: viên kem (`Assets/Content/Levels/Chapter01/scoop.json`), `LevelCatalog` sinh lại bằng menu GraphNode/Content/Rebuild Level Catalog (đọc và kiểm tra từng file).
- **Cần chốt trước khi làm tiếp:** đặt bundle id iOS (màn hình dọc đã khóa 2026-11-11) (tên công ty `XGames` và bundle id Android `com.XGames.GraphNodePuzzle` đã đặt), nâng Android min SDK theo máy mục tiêu (hiện 22). Android đã đúng: IL2CPP, ARMv7 + ARM64 (xem mục Build và phát hành).
- **Gói chỉ dùng khi phát triển:** gói MCP for Unity chỉ dùng trong Editor, phải gỡ khỏi bản build phát hành.
- **Addressables:** chưa dùng. Level là dữ liệu nhỏ nên bản đầu tham chiếu trực tiếp: `LevelCatalog` (ScriptableObject) giữ tham chiếu tới file JSON của từng level dưới dạng `TextAsset`, lớp khởi động giữ tham chiếu tới catalog. Không dùng `Resources`. Chỉ thêm Addressables nếu cần cập nhật level từ xa.

### Kiến trúc và quy ước code

- **Assembly:** danh sách đầy đủ và luật phụ thuộc ở mục 3.1 tài liệu kiến trúc. Điểm bắt buộc: `GraphNode.Core` là lõi không tham chiếu UnityEngine, dùng struct toạ độ riêng và chuyển đổi ở biên; namespace trùng cấu trúc thư mục.
- **Máy trạng thái màn chơi:** một máy trạng thái rõ ràng với các pha như bản thử: Chơi, Kiểm tra, Snap, Cắt, Nhấc lên, Đổ màu, Ghép, Kết quả. Chuyển pha chỉ qua một chỗ. Animation bất đồng bộ dùng UniTask kèm CancellationToken gắn vòng đời màn, để thoát màn hay đặt lại không để lại animation chạy dở.
- **Dịch vụ:** âm thanh, rung, lưu trữ, telemetry nằm sau interface (`IAudioService`, `IHaptics`, `ISaveService`, `IAnalytics`), khởi tạo ở một điểm duy nhất. Không dùng singleton tĩnh cho dữ liệu màn chơi.
- **Dữ liệu:** mọi thông số cân bằng (ngưỡng, tốc độ điểm sáng, bán kính chọn, dung sai ghim, thang âm) đặt trong ScriptableObject, không ghi cứng trong code.
- **Quy ước:** `.editorconfig` và analyzer, đặt tên theo chuẩn C#, review trước khi gộp.

### Hiệu năng và bộ nhớ

- **Khung hình:** khóa cứng 60 fps theo chuẩn game casual. Khi khởi động đặt Application.targetFrameRate = 60 (mặc định của Unity trên mobile là 30). Màn chơi và Home phải giữ 60 fps ổn định trên các máy phổ biến, tức mỗi khung hình có 16,6 ms cho toàn bộ công việc. Chưa đặt mục tiêu riêng cho máy yếu.
- **Ngân sách lõi:** hướng tới khoảng 1 ms mỗi khung hình cho việc tính viền ngoài và điểm khớp (bản thử web đo khoảng 0,7 ms). Con số 1 ms là hướng dẫn cho riêng lõi; cổng bắt buộc là cả khung hình giữ 60 fps. Tối ưu khi đo thấy rơi khỏi 60 fps trên máy phổ biến.
- **Đo lõi Unity lần đầu (2026-11-11, Editor, Mono, chưa đo trên máy):** dựng mặt nạ và chấm điểm một khung hình mất 1,7 ms với bông hoa gấp đôi (nhiều node nhất, màn gấp nên dựng hai mặt nạ), trung bình 200 khung (test `MaskAndScore_FitsTheFrameBudgetInEditor`). Cao hơn mức hướng tới 1 ms; bản IL2CPP phát hành thường nhanh hơn Editor nhiều. Chưa tối ưu, chờ đo trên máy Android phổ biến; nếu cần thì việc rẻ nhất là chỉ dựng lại mặt nạ khi node hay dây thật sự đổi, và giới hạn tô loang trong khung bao của hình.
- **Không cấp phát GC trong vòng Update khi đang kéo:** tái dùng mảng đệm cho mặt nạ, đường gấp khúc và danh sách giao điểm.
- **Mesh:** mesh viền và vùng vải cập nhật lại trên cùng một đối tượng, không tạo mới mỗi khung. Dùng SRP Batcher với Renderer 2D.
- **Khử răng cưa và HDR (2026-11-12):** URP bật MSAA 4x (trước là 1x, nét chỉ, viền mẫu và mảnh vải dựng bằng mesh bị răng cưa so với bản web vì trình duyệt luôn làm mượt nét vẽ); tắt HDR vì game không dùng bloom hay tonemapping, đỡ băng thông trên điện thoại. MSAA 4x thường rẻ trên GPU dạng tile của điện thoại nhưng chưa đo trên máy: nếu rơi khỏi 60 fps thì về 2x.
- **Chuyển màn (2026-11-12):** sau khi mảnh đáp vào ô chỉ chờ 0,3 s rồi sang màn kế (trước là 1,5 s, phần còn sót từ bản thử M2 tự chơi lại). Màn kế dựng ngay trong scene Gameplay đang mở, không nạp lại scene (bỏ thời gian nạp và dựng lại camera, HUD, bàn chơi); mảnh cuối của sản phẩm vẫn về Home để may.
- **Kích thước build:** đề xuất dưới 100 MB cho bản đầu, cần chốt.

### Input và giao diện

- **Input System:** một hành động con trỏ dùng chung cho cảm ứng và chuột. Chỉ nhận một ngón; ngón thứ hai bị bỏ qua; mất focus ứng dụng thì hủy thao tác đang kéo.
- **Đơn vị:** mọi con số "đơn vị" trong bản thử (vùng chọn 26–70, dung sai ghim 16, vòng mờ 14) đang tính trên khung 400×560 của bản thử. Bản Unity dùng đơn vị theo bề rộng khung vải, quy đổi theo bảng Đơn vị đo bên dưới; vùng chạm vẫn không nhỏ hơn 44 pt.
- **Màn hình:** hỗ trợ safe area và tai thỏ; khung vải giữ tỉ lệ, máy tính bảng có thêm viền.

### Đơn vị đo

Mọi khoảng cách và tốc độ trong bản chính thức tính theo bề rộng khung vải (khung vải vuông nên dùng chung cho hai chiều). Vị trí trong dữ liệu level đã chuẩn hóa 0–1 nên không đổi. Các số còn ghi theo đơn vị bản thử ở chỗ khác trong tài liệu đều quy đổi theo bảng này (khung vải bản thử rộng 368 đơn vị).

| Thông số | Bản thử (đơn vị khung 400×560) | Bản chính thức (theo bề rộng vải) |
| --- | --- | --- |
| Vùng chọn node tối thiểu | 26 | 7,1% |
| Vùng chọn node tối đa | 70 | 19% |
| Dung sai ghim | 16 | 4,3% |
| Tốc độ điểm sáng | 250 mỗi giây | 68% mỗi giây |
| Vòng mờ quanh ngón tay (bán kính) | 14 | 3,8% |
| Quãng trượt tính là một lần kéo | 6 | 1,6% |

**Số gắn với cỡ ngón tay đo bằng pt (đã chốt 2026-11-09):** các số sinh ra để tránh ngón tay che hay chạm nhầm thì đo theo pt trên màn hình, không theo bề rộng vải, vì ngón tay không to lên khi khung vải to ra. Bản web 2 vẽ khung vải 362 pt trên màn hình rộng 390 pt.

| Thông số (bản web 2) | Theo pt | Quy ra bề rộng vải trên bản web |
| --- | --- | --- |
| Nâng node khỏi ngón tay | 22 pt, đủ sau 14 pt trượt | 6,1% |
| Chạm gần node thì luôn chọn node | 25 pt | 6,8% |
| Vùng không bắt dây quanh đầu dây | 31 pt | 8,5% |
| Bán kính node vẽ | 13,5 pt | 3,7% |
| Bán kính hút chốt, "đã cắm" chốt, hút dây | theo bề rộng vải | 4,8%, 4,6%, 3,5% |

Bản Unity từ 2026-12-21 vẽ khung vải 380 pt (phương án A, mục Khung vải): các số theo pt ở bảng trên giữ nguyên pt, phần quy ra bề rộng vải tự tính lại lúc chạy (`InputConfig.ToTouchParams(FabricLayout.FabricSize)`).

### Dữ liệu và lưu tiến trình

- **Lưu cục bộ** bằng JSON có `schemaVersion`, ghi nguyên tử (ghi file tạm rồi đổi tên) và có bản sao lưu khi file hỏng.
- **Nội dung lưu:** màn đã qua, thời gian tốt nhất, sản phẩm đã ghép, cài đặt (âm thanh, rung, giảm chuyển động).
- **Đã làm (2026-12-21):** lưu màn đã qua và cài đặt Nhạc / Âm thanh / Rung (mặc định bật). Màn mở theo thứ tự danh sách: màn ngay sau màn đã qua xa nhất; "Ghép thành phẩm" mở khi qua mọi mảnh của sản phẩm. Bảng chọn màn (bấm pill "Màn N") có trong bản phát hành, màn chưa mở hiện ổ khóa. Panel Cài đặt (nút bánh răng) có Nhạc, Âm thanh, Rung, Chơi lại, Về nhà; mở panel thì màn tạm dừng. Chưa lưu: thời gian tốt nhất, sản phẩm đã ghép, giảm chuyển động. Game chưa có nhạc nền nên công tắc Nhạc chỉ lưu lựa chọn.
- **Level:** file JSON là bản gốc, có `schemaVersion`; trình kiểm tra hợp lệ chạy trên chính file đó trong Editor và CI. Dữ liệu nhiều loại (loại ghim, điều kiện thắng, hình dạng cạnh) ghi một trường `kind` và dùng bộ chuyển đổi tự viết; không dùng chế độ tự ghi tên kiểu của Newtonsoft (kém an toàn, dễ hỏng khi IL2CPP cắt code).

### Âm thanh, rung, hiệu ứng

- **Âm thanh:** AudioMixer với các nhóm SFX, Music, UI. Một lớp phát nốt nhạc dùng pool AudioSource và giới hạn số giọng cùng lúc (đề xuất 8) để nốt không chồng nhau. Thang âm, độ lệch tông và âm lượng là dữ liệu.
- **Rung:** lớp trừu tượng cho iOS và Android, tắt được, theo cài đặt người dùng.
- **Hiệu ứng:** viền đổi màu tính theo góc quanh tâm vùng cắt; hạt dùng ParticleSystem có pool.

### Truy cập, ngôn ngữ

- **Giảm chuyển động:** tắt viền trôi, rút ngắn animation (bản thử đã có).
- **Không chỉ dựa vào màu:** ghim tròn và ghim số khác hình dạng; vùng cấm có gạch chéo.
- **Chữ:** Baloo 2 dùng TextMeshPro SDF, đủ bộ ký tự tiếng Việt (hiện dùng font asset động Medium và ExtraBold; trước khi phát hành đổi sang atlas tĩnh có sẵn bộ chữ tiếng Việt, cách làm ở tài liệu kiến trúc mục 5.13). Mọi chuỗi đi qua bảng chuỗi, dù ban đầu chỉ có tiếng Việt, để thêm ngôn ngữ sau.

### Telemetry

Để đo các chỉ số ở mục Tổng quan, cần ghi các sự kiện: `level_start`, `level_complete` (thời gian, số lần kéo, số lần uốn dây, gợi ý, đặt lại, đảo chiều), `pin_fill` (chốt thứ mấy, đúng hay sai thứ tự vòng), `edge_snap` (cạnh, có đúng vùng hút không), `touch_cancel` (chạm rồi nhấc ngay không trượt, để đo chạm nhầm giữa node và dây), `verify_fail` (chỉ khi dùng ghim: thả tay đạt ngưỡng nhưng thiếu ghim hay sai thứ tự), `level_abandon`. Không thu dữ liệu cá nhân; có công tắc đồng ý theo quy định. Ghi qua `IAnalytics`, chọn nhà cung cấp sau.

### Kiểm thử

- **Dữ liệu đối chiếu (đổi 2026-11-11 sang bản web chính):** 14 mảnh của `Prototype/web-demo` (sau khi chạy `startgen.js`) xuất bằng `Prototype/web-demo/export-fixtures.js` thành file JSON đúng định dạng level (mục Dữ liệu một level) cùng `expected.json` (độ uốn lời giải, 25 điểm mỗi cạnh vòng ở lời giải và lúc đầu, diện tích mặt nạ, phạt độ uốn, độ khớp ban đầu và khi cắm đủ chốt); đặt ở `Assets/Tests/EditMode/Fixtures/WebDemo`, không đặt trong `Content/Levels`. Đổi luật lõi ở web-demo thì chạy lại script. Đo lần đầu: 27/28 mặt nạ trùng từng ô với lõi web, một mặt nạ lệch 1 ô do C# lưu toạ độ bằng float. 4 level của bản thử đời đầu (mục Dữ liệu 4 level của bản thử) giữ cho test cạnh trong và viền bắt chéo.
- **Dữ liệu đối chiếu sau khi đồng bộ bản web 2 (2026-11-12, đã làm):** test EditMode chạy trên hai bộ: bộ cũ 14 mảnh (`Fixtures/WebDemo`, giữ vì có các màn gấp vải để test cơ chế gấp) và bộ bản web 2 đã duyệt 17 mảnh (`Fixtures/WebDemoV2`, id tiền tố `v2/`, xuất bằng `node export-fixtures.js ../../Assets/Tests/EditMode/Fixtures/WebDemoV2`). Lõi Unity khớp bản web 2 ở cả 17 mảnh: mặt nạ, độ uốn lời giải, điểm khớp, phạt độ uốn, vị trí ban đầu theo hạt giống, chốt và mọi cách đặt xoay/soi gương. Nội dung game (17 file level trong `Content/Levels/Chapter01`, mỗi sản phẩm một chương `ch01`…`ch06`, và màu vải) xuất bằng `node Prototype/web-demo/tools/export-content.js` rồi nhập bằng menu GraphNode → Content → Import Web Demo Content.
- **EditMode (lõi hình học):** dùng số liệu từ bản thử làm đối chiếu. Đáp án mỗi level cho điểm khớp 100%; lệch 0,02 cho kết quả trong khoảng ghi ở bảng độ nhạy; viền ngoài khi có cạnh chéo nhau; thứ tự ghim, gồm bản đối xứng gương thất bại và thành công khi đảo chiều.
- **EditMode (bản web 2):** độ uốn lời giải và hình cạnh khớp `edgePoly`; phạt độ uốn; cắm đủ chốt mà chưa uốn thì dưới ngưỡng; đánh số lại theo chốt: mọi cách đặt xoay và soi gương hợp lệ thắng được (đối chiếu `alt-solve.js` của bản web: lá số 8, áo lót, chiếc nơ, ốc quế), cách đặt bắt chéo thì không đánh số lại; bộ lọc chạm 3 lớp với ba tình huống: chạm lệch tâm node 18 pt về phía dây thì chọn node, chạm giữa dây thì chọn dây, chạm dây ở 12% chiều dài thì không chọn dây.
- **Kiểm tra hàng loạt level** (Editor và CI): lời giải vượt ngưỡng, vị trí đầu chưa vượt, ghim nằm trên viền trong dung sai, không chồng vùng cấm.
- **PlayMode:** mỗi level chạy từ vào màn tới bảng kết quả không lỗi.
- **Thiết bị thật:** đề xuất tối thiểu 3 máy iOS và 3 máy Android trước mỗi bản phát hành, với checklist QA riêng.

### Build và phát hành

- IL2CPP. Lưu ý cấu hình stripping để UniTask và DOTween không bị cắt nhầm.
- **Android: build cả ARM64 và ARMv7 (đã chốt), ưu tiên ARM64.** ARM64 là kiến trúc của gần như mọi máy Android đang bán và Google Play bắt buộc có bản 64-bit; ARMv7 giữ để máy 32-bit cũ vẫn cài được. AAB tách theo kiến trúc nên mỗi máy chỉ tải phần của nó.
  - Ưu tiên ARM64 nghĩa là: đo hiệu năng, kiểm tra 60 fps và QA chính chạy trên máy ARM64. Máy ARMv7 chỉ cần cài và chơi được; chưa đặt mục tiêu 60 fps riêng cho nhóm này (theo mục Hiệu năng và bộ nhớ). Lỗi chỉ xảy ra trên ARMv7 xử lý sau lỗi trên ARM64.
  - Cái giá: IL2CPP biên dịch hai lần nên build lâu hơn, file AAB lớn hơn (người tải không bị ảnh hưởng).
- Đánh phiên bản major.minor.patch cộng số build. CI tự động dựng Android (AAB) và iOS (dự án Xcode). Ký bản phát hành theo quy trình của cửa hàng.
- Báo lỗi crash bằng dịch vụ chuẩn (cần chốt nhà cung cấp).

### Định nghĩa hoàn thành

Mỗi tính năng chỉ xong khi: chạy đúng và giữ 60 fps trên máy thử thật, có unit test cho phần lõi, có ghi telemetry nếu là sự kiện đo chỉ số, không còn cảnh báo trong Console, đã qua review, và đã cập nhật tài liệu này. Mục "Định nghĩa hoàn thành" trong CLAUDE.md là bản rút gọn của danh sách này.

### Rủi ro production

- Chuyển lõi từ JavaScript sang C# có thể lệch số liệu. Giữ bộ số liệu đối chiếu từ bản thử trong test.
- Dung sai ghim 16 đơn vị và vòng chọn theo mật độ chưa kiểm chứng trên màn hình thật.
- Hiệu năng mesh sinh động và mặt nạ trên máy yếu chưa đo.

## Bản thử web và kết quả đo

Bản thử chạy trên trình duyệt, chỉ là demo luật lõi để kiểm chứng vòng chơi trước khi làm trong Unity. Bản chính thức không lấy bản thử làm gốc cho hình ảnh, giao diện hay meta; chỉ dùng luật lõi và số liệu đo được làm đối chiếu. Lõi hình học (cạnh cong, viền ngoài, điểm khớp) viết tách khỏi phần hiển thị như đặc tả đề ra, nên có thể chuyển sang C# nguyên cấu trúc.

### Level đã dựng

| Màn | Hình | Node | Điểm cong | Node khóa | Cạnh trong | Khớp ban đầu |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Con cá | 7 | 3 | 1 | 1 | khoảng 40% |
| 2 | Ngôi nhà | 5 | 0 | 1 | 1 | khoảng 35% |
| 3 | Chiếc lá | 6 | 4 | 1 | 1 | khoảng 44% |
| 4 | Trái tim | 6 | 4 | 1 | 0 | khoảng 45% |

Mỗi level đều có ít nhất một chỗ viền tự cắt chéo nhau lúc bắt đầu. Hình mẫu được sinh từ chính vị trí lời giải, nên màn nào cũng có lời giải khớp 100%.

### Dữ liệu 4 level của bản thử

Số liệu đối chiếu cho test lõi, chép từ bản thử. Toạ độ chuẩn hóa 0–1 theo khung vải, trục dọc hướng xuống. Node đánh số từ 0; ở cả 4 level, vòng là các node theo thứ tự 0, 1, 2… Loại node: `c` cong, `s` thẳng, theo thứ tự node. Ghim ghi dạng `(edge, t, kind)`.

| Level | Loại node | Cạnh trong | Node khóa | Ghim |
| --- | --- | --- | --- | --- |
| Con cá | `ccssssc` | 2–5 | 2 | (3; 0,5; pass), (6; 0,5; pass) |
| Ngôi nhà | `sssss` | 1–3 | 2 | (0; 0,5; order), (2; 0,5; order), (3; 0,5; order) |
| Chiếc lá | `sccscc` | 0–3 | 0 | (3; 0,5; pass), (0; 0,5; order), (1; 0,5; order), (4; 0,5; order) |
| Trái tim | `sccscc` | không có | 3 | (0; 0,5; pass), (1; 0,5; order), (2; 0,5; order), (4; 0,5; order) |

Vị trí lời giải và vị trí ban đầu, theo thứ tự node:

```text
Con cá    lời giải  (.10,.52) (.40,.18) (.66,.40) (.92,.14) (.92,.88) (.66,.64) (.40,.86)
          ban đầu   (.16,.43) (.22,.16) (.66,.40) (.90,.28) (.61,.22) (.47,.57) (.21,.84)
Ngôi nhà  lời giải  (.14,.90) (.14,.50) (.50,.10) (.86,.50) (.86,.90)
          ban đầu   (.81,.52) (.18,.59) (.50,.10) (.87,.36) (.82,.11)
Chiếc lá  lời giải  (.22,.92) (.10,.56) (.24,.24) (.80,.08) (.92,.46) (.72,.76)
          ban đầu   (.22,.92) (.44,.51) (.45,.69) (.11,.73) (.73,.11) (.73,.49)
Trái tim  lời giải  (.50,.30) (.76,.12) (.94,.40) (.50,.92) (.06,.40) (.24,.12)
          ban đầu   (.87,.31) (.55,.30) (.12,.68) (.50,.92) (.83,.62) (.22,.24)
```

Bảng "Khớp ban đầu" ở trên và bảng độ nhạy dưới đây là số làm tròn. Khi viết test lõi, đo lại giá trị chính xác từ dữ liệu này rồi ghi vào test kèm dung sai.

### Độ nhạy của ngưỡng thắng

Kết quả đo khi mọi điểm không khóa lệch khỏi lời giải một đoạn 0,02 (khoảng 7 px trên khung 368 px):

| Màn | Điểm khớp khi lệch 0,02 | Nhận xét |
| --- | --- | --- |
| Con cá | khoảng 90% | Khó ở ngưỡng 92%: hình nhỏ và mảnh |
| Ngôi nhà | khoảng 93% | Dễ chịu |
| Chiếc lá | khoảng 94% | Dễ chịu |
| Trái tim | khoảng 93% | Dễ chịu |

Vì vậy ngưỡng 92% chỉ dễ chịu với hình đủ to. Với hình nhỏ hoặc nhiều node, cần ngưỡng riêng cho từng level (trường `winThreshold`).

### Khác với đặc tả ban đầu

- **Ngưỡng thắng:** mặc định 92%; bản thử chỉ còn hai lựa chọn 92% và 95%. Bản thử thắng ngay khi điểm trên ngưỡng liên tục 0,1 giây, kể cả lúc đang kéo; bản chính thức đổi thành chỉ kiểm tra khi thả tay (xem mục Thanh khớp).
- **Snap:** đang đưa node về vị trí lời giải lưu sẵn, chưa biến đường cắt về viền mẫu như đề xuất.
- **Tính điểm:** mặt nạ 200×200 thay cho Clipper2, tính mỗi khung hình (khoảng 0,7 ms) thay vì 2–3 khung một lần. Chưa có điều kiện độ lệch viền tối đa, nên một mũi nhọn nhỏ bị cụt vẫn có thể thắng.
- **Tiếp tuyến điểm cong:** lấy từ hai láng giềng trên vòng (Catmull-Rom). Cạnh trong chọn chiều tiếp tuyến theo hướng cạnh. Luật đầy đủ ở mục Luật tiếp tuyến của điểm cong; đã chốt giữ nguyên.
- **Sản phẩm:** mỗi màn lấp một ô trong bộ vải ghép 4 ô.
- **Trên màn hình:** thêm bảng kết quả sau mỗi màn (thời gian, lần kéo, gợi ý, đặt lại) so với mục tiêu 30–90 giây, và ô bật để hiện % khớp thật.

### Đồng bộ web-v2 ngày 2026-11-12 và phạm vi chuyển sang Unity

**Nguồn hiện tại:** `Prototype/web-v2` → `Tools/WebV2/export-unity.js` → Unity, không qua web-demo. Giữ nguyên source v2. Hiện có **9 sản phẩm, 27 mảnh**; Unity đã có đủ 27 level trong `Content/Levels/Chapter01`, 27 màu vải, 9 sản phẩm và fixture riêng trong `Fixtures/WebV2`. 17 fixture `WebDemoV2` và 14 fixture `WebDemo` giữ nguyên làm regression. JSON mới có `ruleset: "web-v2"`, `displayName` và `startGenOverride` khi cần; không có ruleset nghĩa là Legacy để tái hiện dữ liệu cũ.

**Thứ tự ưu tiên khi lấy context:** source hiện tại (`levels.js` sau `startgen.js`, `game.js`, `check.js`) và số đo chạy thực tế → mục này → nhật ký `CHANGELOG-HANDOFF.md`/`FEELING-SPEC-HANDOFF.md` của v2. Bộ mới gồm 14 mảnh `medium`, 10 mảnh `hard` ngưỡng 97%, 3 mảnh `hell` ngưỡng 98%; không lấy thông số lịch sử ghi đè source. `Fixtures/WebV2/expected.json` lưu hash nguồn để phát hiện v2 tiếp tục thay đổi.

#### Dữ liệu và luật mới của web

- **Sản phẩm (snapshot web-v2 2026-11-12, lịch sử):** Màn 1 Kem (2 mảnh), Màn 2 Cupcake (3), Màn 3 Vịt (3), Màn 4 Nấm (3), Màn 5 Hạt dẻ (3), Màn 6 Hướng dương (3), Màn 7 Bonsai (4), Màn 8 Dâu tây sô-cô-la (3), Màn 9 Mèo trong hộp (3: `catbox_box`, `catbox_body`, `catbox_head`, đều Hell). Từ 2026-12-21 chỉ Kem và Mèo trong hộp còn lấy từ web-v2; 7 sản phẩm giữa đã thay (mục Bộ sản phẩm 1.0). Tất cả nối tiếp, không có sản phẩm `standalone`, không có màn gấp vải; cơ chế gấp trong Core vẫn giữ để dùng lại.
- **Hình học:** nhiều mảnh giảm node phụ, thay bằng `solBendOverride`; `free`, `locked`, `bendFree`, `start`, `place` và `DECOR_TF` đổi theo hình mới. Dùng dữ liệu mới cho cả hình giải đố lẫn hình trong khay/màn may, tránh trộn hình cũ với vị trí ghép mới.
- **Thứ tự lớp khác thứ tự chơi:** Kem chơi `scoop → cone`, vẽ `cone → scoop`; Bonsai chơi `pot → trunk → moss → canopy`, vẽ `trunk → moss → pot → canopy`; Dâu chơi `berry → leaves → choc`, vẽ `leaves → berry → choc`. Các sản phẩm khác vẽ theo thứ tự chơi. `seams` vẫn là dữ liệu riêng, không suy ra từ thứ tự lớp.
- **Hình ảnh reference:** Cozy Storybook Ink, bóng/chuyển sắc, trang trí cartoon, `clipTo`/`before`/`after`, ép hoàn thiện và khói nhấc khuôn như v2. Dâu có nền `#FAF0E2`; Mèo trong hộp có nền `#E4F2F6`. Thông số ép không đổi: hạ 0,20 s → dập 0,10 s → nhấc 0,30 s → loang màu 0,60 s → trang trí cách 0,24 s. Hình học/màu/lớp/vị trí sản phẩm và luật tier nhập từ JSON; phần trình diễn ép/decor đã triển khai riêng bằng prefab, Particle System, chuyển động tính trong code và asset bake từ v2, không tự sinh cây object từ level JSON. Xem mục Đặt mảnh và hoàn thiện sản phẩm.
- **Thao tác:** hủy kéo dây hoặc chạm dây không di chuyển khôi phục độ uốn lúc bắt đầu (`ed.h0`). Giữ luật chốt duy nhất và đánh số lại theo phép xoay/soi gương; thắng cần đủ chốt và đạt ngưỡng.
- **Menu Unity:** danh sách cuộn trong Game view để chọn 27 mảnh hoặc màn ghép của 9 sản phẩm, tự đóng khi chọn; chức năng chỉ hoạt động trong Play Mode của Editor. UI được lưu sẵn trong prefab tại `GameplayHud/Content/LevelHeader`, dưới SafeFrameFitter, có thể xem/sửa trong Prefab Mode. Không tạo header lúc chạy. Toàn bộ mã selector bọc `UNITY_EDITOR`, cây header có tag `EditorOnly` nên release build và development build đều không chứa menu hay component thiếu script. Vùng safe-area bảo vệ trong Editor mở lên y 8 để ôm header y 16; player giữ y 72 do không có header. Giữ nguyên tọa độ cục bộ MatchBar/SlotRow/InfoCard của Unity; 4 ô Bonsai tự thu kích thước trong khung hàng cũ. Lượt Gợi ý đặt lại theo sản phẩm: 3 bình thường, 1 cho Hell, phần còn lại đi sang mảnh kế cùng sản phẩm; đây là số của demo, không phải thiết kế kinh tế booster production.

#### Tham số độ khó hiện tại (đã áp dụng cho ruleset WebV2 trong Unity)

| Tier | Node tự do tối đa | Cạnh uốn tối đa khi tự chọn | Ngưỡng dự phòng | Độ lệch node | Điểm đầu mục tiêu | Độ lệch kim | Số lần sinh mặc định |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `easy` | 6 | 2 | 95% | 0,12–0,22 | 40–70% | 0,08–0,14 | 400 |
| `medium` | 9 | 2 | 96% | 0,20–0,35 | 25–50% | 0,12–0,20 | 400 |
| `hard` | 12 | 5 | 97% | 0,26–0,44 | 10–30% | 0,18–0,28 | 900 |
| `hell` | 14 | 8 | 98% | 0,38–0,64 | 2–16% | 0,22–0,34 | 2000 |

Ngưỡng trong từng level ưu tiên hơn giá trị dự phòng của `thresholds.js` (Màn 1–5 vẫn 92–95%). `gen` có thể ghi đè tham số sinh: hiện `sunflower_petals` có `gen: { edge: 0.08, tries: 4000 }`, xuất sang `startGenOverride` của Unity. `bendFree` chỉ tự chọn khi chưa được tác giả khai báo. Trình sinh dùng FNV-1a + mulberry32 với khóa `id + ':' + tier`; các trường `seed` trong source không được `startgen.js` đọc. Hell không gấp vải rải node trên khung theo thứ tự free đã xáo trộn, tối đa 24 thử mỗi node, ưu tiên cấu hình nhiều giao cắt trong các ứng viên đạt khoảng điểm; dừng sau 24 ứng viên đạt hoặc hết 2000 lượt. Lõi C# đã tái hiện vị trí của cả 27 mảnh trong dung sai test.

| Phản hồi/nam châm | `easy` / `medium` | `hard` | `hell` |
| --- | --- | --- | --- |
| Chốt: hút / thoát / thả là cắm / nhận đã cắm | 0,06 / 0,075 / 0,075 / 0,046 | Như `easy` | Như `easy` |
| Dây: hút / thoát / thả bật về đích | 0,05 / 0,06 / 0,06 | Như `easy` | Như `easy` |
| Lực hút node và dây, đường cong | 0,50, smoothstep | Như `easy` | Như `easy` |
| Giữ trạng thái sẵn sàng (đã sẵn sàng ≥ / ân hạn) | 0,1 s / 0,15 s | Như `easy` | Như `easy` |
| Hút kim / lực hút kim | 0,025 / 0,60 | Như `easy` | Như `easy` |
| Bật dây gần thẳng về 0 (ngoài vùng hút / đích thẳng) | 0,018 / 0,022 | Như `easy` | Như `easy` |
| Nhắc nhịp dây khi để yên | Có | Tắt | Tắt |
| Bóng mẫu và viền mẫu 1:1 trên bàn | Có | Ẩn lúc chơi, hiện lại khi snap thắng | Ẩn lúc chơi, hiện lại khi snap thắng |
| Chốt trống | Có | Có | Có |
| Sóng nhắc ở chốt trống khi để yên 2,8 s (sóng lúc đang kéo node vẫn có) | Có | Tắt | Tắt |
| Trăng khuyết, nút kéo dây (gợi ý uốn) | Có | Chỉ khi đã cắm đủ chốt theo đúng vòng nối (không chéo dây) | Như `hard` |

**Đổi 2026-12-21 (người dùng chốt theo web-v2 hiện tại):** `hard` cũng giấu hình mẫu như `hell`; `hell` hiện lại chốt trống (trước ẩn); ở cả `hard` và `hell`, sóng nhắc chốt khi để yên tắt và gợi ý uốn chỉ bật khi `PuzzleState.CurveGuideReady` (đủ chốt, mọi cạnh cắt đều có đích). Cờ trong `PuzzleConfig`: `ShowBlueprint`, `IdlePinWaves`, `CurveGuideNeedsPins`; `WebV2BalanceConfig.Apply` đặt theo tier. Unity không có bộ đếm "Chốt: x/y" nên không có dạng `?/?`. Test: `TierDisplayRulesTests`.

**Đổi 2026-12-21, snap (người dùng chốt: "tôi muốn giống bản web, không hút chặt hơn"):** mọi tier dùng chung bộ số nam châm và snap khi thả của web-v2 hiện tại (`Prototype/web-v2/game.js`: `PIN_*`, `MAG_R`, `BEND_*`, `READY_LATCH_*`, `NEEDLE_*`; hàm `pinMagR()`… trả cùng giá trị cho mọi tier). Bảng theo tier cũ (hút chốt 0,048 / 0,034 / 0; hút dây 0,035 / 0,022 / 0; lực 0,5 / 0,32 / 0; nhận đã cắm 0,046 / 0,032 / 0,052; kim 0,025 / 0,015 / 0; bật về thẳng 0,018 / 0,012 / 0,008) là số của snapshot 7daafa, đã bỏ. Độ khó của `hard` và `hell` nay đến từ luật hiển thị ở trên và ngưỡng thắng, không đến từ nam châm hẹp. Chẩn đoán và mô phỏng thả tay: `Assets/Docs/Audit/Web-v2-Parity-2026-12-20.md` mục 6. Test: `WebV2SnapTests`.

`hell` còn tắt snap dây chuyền và tiếng báo node đi vào/ra vùng mẫu; vẫn kiểm tra chốt nội bộ và đánh số lại khi thả tự do. Ba level `catbox` hiện bao phủ Hell trong test; chưa có level Easy trong bộ nội dung mới.

**Cấu hình Unity:** level có ruleset WebV2 đọc `WebV2BalanceConfig.asset` qua `GameplayBalanceConfig.ToPuzzleConfig(level)`. Mỗi tier mang đủ bán kính hút, bán kính thoát, bán kính thả, đường cong smoothstep và Ready latch; `Apply` truyền hết vào `PinParams`, `BendParams`, `ReadyLatchParams`. Trước 2026-12-21 đường này bỏ qua bán kính thoát/thả, smoothstep và tắt Ready latch, nên preset snap ba lớp ở mục Snap khi thả tay không chạy ở màn nào. Menu `GraphNode/Config/Apply Snap Feel Preset` đặt bộ số web cho cả preset Legacy lẫn mọi tier WebV2. Bộ lọc input chống trượt lúc nhấc tay của Unity vẫn giữ. View và điều kiện thắng đọc cùng PuzzleState, tránh báo sẵn sàng theo bán kính khác với Core.

#### Cổng kiểm tra bắt buộc khi làm nội dung mới

- Mọi cặp node lời giải cách nhau ≥0,20 bề rộng vải; lúc đầu mọi cặp có ít nhất một node tự do cách nhau ≥0,20. Không đổi sang pixel cứng (0,20 tương đương 72,4 pt ở khung web rộng 362 pt).
- Dây cung của mỗi cạnh `bendFree` ở lời giải dài ≥0,28; khi tự chọn bỏ qua cạnh ngắn hơn. Cả đường cong lời giải phải cách biên vải ≥0,030, đường cong lúc đầu ≥0,018; `check.js` lấy 32 khoảng mẫu/cạnh và tính cả bản soi gương nếu có gấp. Trình sinh lọc đường cong lúc đầu với lề 0,019 và 16 khoảng mẫu/cạnh.
- Lời giải tự chấm ≥99,9%; có `bendFree` thì cắm đủ chốt nhưng giữ dây lúc đầu phải dưới ngưỡng thắng; không có cảnh báo từ trình sinh. Trình sinh còn giữ node tự do cách mọi chốt ≥0,06 và điểm đầu dưới ngưỡng ít nhất 8 điểm.
- Với `hell`: ≥2 node khóa, tồn tại cặp khóa cách nhau ≥0,25; ≥8 node tự do; ≥3 cạnh `bendFree`; ngưỡng ≥98%. Cả ba mảnh Mèo trong hộp đã qua cổng này.

#### Các mảnh hiện tại và kết quả đo

**Lịch sử (snapshot 2026-11-12).** Bảng dưới đo bằng `node Prototype/web-v2/check.js` ngày 2026-11-12, sau khi chạy `startgen.js`. Cột cắm đủ chốt giữ `startBend`; toàn bộ đáp án tự chấm 100%. Các dòng Cupcake → Dâu đã gỡ khỏi game ngày 2026-12-21 (asset chuyển ra `output/removed-colorpage-products/`); bảng hiện hành ở mục Bộ sản phẩm 1.0.

| Sản phẩm | Mảnh (`id`) | Tier | Ngưỡng | Node kéo | Cạnh uốn | Điểm đầu | Cắm đủ chốt |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Kem | `scoop` | medium | 94% | 3 | 2 | 45,1% | 81,5% |
| Kem | `cone` | medium | 94% | 2 | 0 | 40,2% | 100% |
| Cupcake | `cupcake_base` | medium | 94% | 4 | 0 | 47,8% | 100% |
| Cupcake | `cupcake_frosting` | medium | 94% | 4 | 2 | 28,3% | 66,4% |
| Cupcake | `cupcake_heart` | medium | 94% | 4 | 2 | 47,6% | 75,5% |
| Vịt | `duck_body` | medium | 94% | 5 | 2 | 33,3% | 90,2% |
| Vịt | `duck_head` | medium | 94% | 4 | 2 | 35,9% | 67,3% |
| Vịt | `duck_waves` | medium | 92% | 4 | 2 | 26,2% | 72,8% |
| Nấm | `mushroom_stem` | medium | 95% | 4 | 1 | 43,1% | 68,4% |
| Nấm | `mushroom_cap` | medium | 95% | 3 | 1 | 27,8% | 65,6% |
| Nấm | `mushroom_grass` | medium | 94% | 3 | 1 | 26,7% | 11,6% |
| Hạt dẻ | `oak_leaf` | medium | 94% | 5 | 2 | 47,0% | 81,8% |
| Hạt dẻ | `acorn_nut` | medium | 95% | 4 | 2 | 43,7% | 75,2% |
| Hạt dẻ | `acorn_cap` | medium | 94% | 5 | 2 | 47,5% | 87,7% |
| Hướng dương | `sunflower_leaves` | hard | 97% | 7 | 2 | 21,4% | 66,4% |
| Hướng dương | `sunflower_petals` | hard | 97% | 7 | 2 | 29,9% | 70,6% |
| Hướng dương | `sunflower_center` | hard | 97% | 5 | 5 | 10,9% | 65,1% |
| Bonsai | `bonsai_pot` | hard | 97% | 4 | 2 | 20,3% | 71,9% |
| Bonsai | `bonsai_trunk` | hard | 97% | 7 | 2 | 18,9% | 73,7% |
| Bonsai | `bonsai_moss` | hard | 97% | 4 | 4 | 23,4% | 48,9% |
| Bonsai | `bonsai_canopy` | hard | 97% | 5 | 1 | 22,1% | 76,0% |
| Dâu | `strawberry_berry` | hard | 97% | 5 | 4 | 26,2% | 72,6% |
| Dâu | `strawberry_leaves` | hard | 97% | 5 | 3 | 14,4% | 73,9% |
| Dâu | `strawberry_choc` | hard | 97% | 7 | 1 | 24,7% | 84,9% |
| Mèo trong hộp | `catbox_box` | hell | 98% | 8 | 6 | 15,5% | 77,8% |
| Mèo trong hộp | `catbox_body` | hell | 98% | 8 | 6 | 11,8% | 80,5% |
| Mèo trong hộp | `catbox_head` | hell | 98% | 8 | 6 | 15,9% | 80,3% |

**Kiểm chứng lần cập nhật Unity:** `node Prototype/web-v2/check.js` đạt 27/27, không cảnh báo sinh; Unity báo catalog 27 level, 0 lỗi; EditMode đạt **734/734**. Jitter p10 của một số mảnh thấp hơn ngưỡng (ví dụ `bonsai_pot` 92,8%, `strawberry_leaves` 92,5%, `catbox_box` 96,3%); ghi nhận để thử tay, không tự hạ ngưỡng nguồn. Chưa kiểm tra hình/âm thanh/chuyển động bằng Play Mode hoặc trên thiết bị.

**Đã chuyển sang Unity:** generator/validator và cấu hình tier mới, fixture riêng 27 mảnh, JSON content và asset/catalog đã nhập qua Editor. Chi tiết file, menu Editor-only, quy trình cập nhật lại và các giới hạn trình diễn nằm ở mục Bàn giao Unity dùng trực tiếp web-v2 trong tài liệu kiến trúc.

**Nguồn hình:** ngoài 5 sản phẩm ColorPageData đã ghi trước đó, Bonsai và Dâu cũng lấy từ bộ này theo nhật ký/source v2. Tổng 7 sản phẩm tham chiếu ColorPageData chỉ dùng demo ý tưởng; **đã thay ngày 2026-12-21** (mục dưới). `Assets/Docs/ShapeData` không nằm trong Resources/StreamingAssets và không asset nào trỏ tới nên không vào build.

### Bộ sản phẩm 1.0 (products-v1, 2026-12-21)

Người dùng duyệt cả 7 sản phẩm ở trang duyệt ngày 2026-12-20 (đề xuất: `Prototype/products-v1/proposal.md`, dữ liệu `shapes.json`). Nhập thẳng vào Unity, không dựng bản web:

1. `node Tools/ProductsV1/export-unity.js`: 22 level JSON (`Content/Levels/Chapter01`), `Content/Fabrics/products-v1-fabrics.json`, `Content/Products/products-v1.json` và `Content/Products/chapter-order.json` (thứ tự chương, nguồn từng sản phẩm, danh sách sản phẩm đã thay, bảng ghi đè tier). Thứ tự chương đặt trong `Tools/ProductsV1/chapters.js`; `Tools/WebV2/export-unity.js` và `export-sewing-art.js` chỉ xuất sản phẩm web-v2 có trong thứ tự này.
2. `node Tools/ProductsV1/export-sewing-art.js`: art màn may (hình hoàn thiện, mặt nạ bóng loáng, nền sân khấu, lớp decor 10 khung) vào `Art/Sprites/SewingProductsV1`, dựng từ `shapes.json` + `design.js` theo cách tô của trang duyệt (`render.js`); Chrome headless chỉ rasterize SVG. Chạy lại ra cùng từng byte.
3. Unity: **GraphNode → Content → Import Products V1 Sewing Art** (nhập art, dựng prefab sản phẩm cùng cấu trúc prefab web-v2, chỉ đồng bộ ổ sản phẩm của SewingScreen), rồi **GraphNode → Content → Import Product Content** (áp bảng ghi đè tier, sinh lại vị trí đầu, rồi vải, LevelCatalog, ProductDefinition, ProductCatalog theo thứ tự chương; menu cũ Import Web V2 Content làm cùng việc).

**Hướng độ khó (người dùng chốt 2026-12-21):** `easy` chỉ dùng cho màn hướng dẫn (tutorial); `medium` là màn dễ để làm quen; **đa số màn chơi là `hard` tới `hell`**. Đã áp dụng cùng ngày: Kem → `easy`; Ốc sên giữ `medium`; Túi tote, Gối mây, Áo ủ ấm trà → `hard` (ngưỡng 97% và tham số sinh của hard); Cá voi, Tất Noel, Cú mèo giữ `hard`; Mèo trong hộp giữ `hell`. Kết quả **2 easy, 3 medium, 19 hard, 3 hell**.

**Cách ghi đè tier:** bảng `TIER_OVERRIDES` trong `Tools/ProductsV1/chapters.js` (mảnh, tier, ngưỡng, lý do), xuất vào trường `tierOverrides` của `chapter-order.json`. Không sửa `shapes.json` (giữ đúng bản đã duyệt cùng số đo và hash) và không sửa `Prototype/web-v2`. Exporter products-v1 ghi tier/ngưỡng mới vào level JSON; menu **Import Product Content** áp bảng này cho mọi nguồn (Kem lấy từ web-v2), cho trình sinh Unity sinh lại vị trí đầu, và với mảnh đổi tier coi mọi cảnh báo validator (kể cả khoảng điểm đầu của tier) là lỗi. Kem `easy` giữ ngưỡng 94% đã chốt của nó (ngưỡng trong level ưu tiên hơn số dự phòng 95% của tier).

**Thứ tự chương** (giữ nguyên; từ dễ tới khó: hướng dẫn, làm quen, rồi hard tăng dần, hell cuối):

| Chương | Sản phẩm | Mảnh | Lý do |
| --- | --- | --- | --- |
| ch01 | Kem (web-v2) | 2 easy | Màn hướng dẫn: ít node, bóng mẫu và nhắc khi để yên |
| ch02 | Ốc sên len | 3 medium | Màn làm quen duy nhất: ít cạnh uốn nhất (2 + 1 + 0), độ khớp khi rung ±0,015 cao (94–97%) |
| ch03 | Túi tote quả lê | 3 hard | Hard đầu tiên, mở đầu bằng Túi không uốn (4 node); Quai túi nhạy (rung p10 93,3%, cắm đủ chốt chưa uốn 45,5%) |
| ch04 | Gối mây ngủ ngon | 3 hard | Ngôi sao 10 node dạy luật thứ tự vòng |
| ch05 | Áo ủ ấm trà | 3 hard | Mảnh nào cũng 2 cạnh uốn; Núm hoa tạo hoàn toàn bằng uốn cạnh |
| ch06 | Cá voi bông | 3 hard | Hard thiết kế sẵn đầu tiên, nhiều node hơn (4–6), rung p10 đều quanh 95% |
| ch07 | Tất Noel | 4 hard | Khay 4 mảnh như Bonsai cũ |
| ch08 | Cú mèo trên cành | 3 hard | Có mảnh hard khó nhất (Cành cây 9 node, rung p10 92,3%) |
| ch09 | Mèo trong hộp (web-v2) | 3 hell | Hell đầu tiên: mỗi mảnh 6 cạnh uốn nhưng dễ đặt hơn (rung p10 96,4–97,2%, điểm đầu 11,8–15,9%) |
| ch10 | Khinh khí cầu chắp vải (products-hell-v1) | 3 hell | Khó nhất bộ, đặt cuối: điểm đầu trung bình 12,3% (mèo 14,4%); Dây cờ là mảnh nhạy nhất game (rung p10 92,7%, điểm đầu 6,7%) dù chỉ 3–4 cạnh uốn |

**Vị trí đầu:** mảnh hard đã duyệt giữ đúng vị trí đầu lúc duyệt (trình sinh Unity tái tạo được). 9 mảnh nâng lên hard sinh lại theo luật `hard` (điểm đầu 10–30%; `startgen.js` web-v2 và trình sinh Unity ra cùng vị trí). Kem sinh lại theo luật `easy` (40–70%). Mảnh medium (Ốc sên) do trình sinh Unity sinh lại theo luật `medium` đã chốt ở bảng Tham số độ khó (điểm đầu 25–50%), vì lúc thiết kế `build.js` dùng `startgen.js` hiện tại của web-v2, nơi medium đã đổi sang 15–32% (`scramble`, `crossHits` 22, 1200 lần thử) mà chưa chốt cho Unity. Menu nhập tự ghi đè `startPos`/`startBend` khi lệch (mục Cần chốt).

| Sản phẩm | Mảnh (`id`) | Tier | Ngưỡng | Node kéo | Cạnh uốn | Điểm đầu | Cắm đủ chốt |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Kem | `scoop` | easy | 94% | 3 | 2 | 56,0% | 81,5% |
| Kem | `cone` | easy | 94% | 2 | 0 | 46,1% | 100% |
| Ốc sên len | `snail_leaf` | medium | 94% | 4 | 2 | 42,1% | 82,0% |
| Ốc sên len | `snail_body` | medium | 94% | 4 | 1 | 29,6% | 81,3% |
| Ốc sên len | `snail_shell` | medium | 95% | 3 | 0 | 46,3% | 100,0% |
| Túi tote quả lê | `tote_bag` | hard | 97% | 4 | 0 | 21,5% | 100,0% |
| Túi tote quả lê | `tote_handle` | hard | 97% | 4 | 2 | 10,1% | 45,5% |
| Túi tote quả lê | `tote_pear` | hard | 97% | 5 | 2 | 24,9% | 88,8% |
| Gối mây ngủ ngon | `cloud_body` | hard | 97% | 4 | 2 | 17,4% | 69,8% |
| Gối mây ngủ ngon | `cloud_moon` | hard | 97% | 4 | 2 | 16,5% | 72,4% |
| Gối mây ngủ ngon | `cloud_star` | hard | 97% | 5 | 0 | 24,9% | 100,0% |
| Áo ủ ấm trà | `cozy_dome` | hard | 97% | 4 | 2 | 23,3% | 70,3% |
| Áo ủ ấm trà | `cozy_spout` | hard | 97% | 4 | 2 | 28,4% | 75,1% |
| Áo ủ ấm trà | `cozy_bud` | hard | 97% | 3 | 2 | 29,6% | 61,7% |
| Cá voi bông | `whale_body` | hard | 97% | 6 | 3 | 16,5% | 86,1% |
| Cá voi bông | `whale_belly` | hard | 97% | 5 | 2 | 20,0% | 85,4% |
| Cá voi bông | `whale_fin` | hard | 97% | 4 | 2 | 16,1% | 69,1% |
| Tất Noel | `stocking_leg` | hard | 97% | 6 | 2 | 26,8% | 83,5% |
| Tất Noel | `stocking_cuff` | hard | 97% | 5 | 3 | 18,2% | 74,5% |
| Tất Noel | `stocking_heel` | hard | 97% | 4 | 2 | 15,1% | 73,5% |
| Tất Noel | `stocking_toe` | hard | 97% | 4 | 2 | 27,8% | 76,0% |
| Cú mèo trên cành | `owl_branch` | hard | 97% | 7 | 2 | 19,5% | 84,6% |
| Cú mèo trên cành | `owl_body` | hard | 97% | 5 | 3 | 16,1% | 83,6% |
| Cú mèo trên cành | `owl_face` | hard | 97% | 6 | 2 | 19,7% | 83,1% |
| Mèo trong hộp | `catbox_box` | hell | 98% | 8 | 6 | 15,5% | 77,8% |
| Mèo trong hộp | `catbox_body` | hell | 98% | 8 | 6 | 11,8% | 80,5% |
| Mèo trong hộp | `catbox_head` | hell | 98% | 8 | 6 | 15,9% | 80,3% |
| Khinh khí cầu chắp vải | `balloon_envelope` | hell | 98% | 8 | 3 | 15,2% | 81,3% |
| Khinh khí cầu chắp vải | `balloon_basket` | hell | 98% | 8 | 4 | 14,9% | 77,4% |
| Khinh khí cầu chắp vải | `balloon_bunting` | hell | 98% | 8 | 4 | 6,7% | 76,8% |

Mọi số trong bảng đo ngày 2026-12-21 bằng lõi Unity (`MatchScorer`, cùng cách validator chấm) trên level JSON đã nhập; cả 30 mảnh không còn lỗi hay cảnh báo validator (đo lại sau khi `web-parity-audit` đổi số snap trong `WebV2BalanceConfig`). Test EditMode `ProductsV1ContentTests` kiểm điểm đầu của mảnh hard đã duyệt lệch `shapes.json` không quá 2 điểm, cắm đủ chốt chưa uốn không thắng, và mảnh đổi tier mang đúng tier/ngưỡng mới, không còn cảnh báo nào. `tote_bag`, `cloud_star` (và `cone`, `snail_shell`) không có cạnh uốn nên cắm đủ chốt là thắng; ở hard, độ khó nằm ở chỗ bóng mẫu bị ẩn và nam châm hẹp. Rung p10 thấp nhất: `owl_branch` 92,3%, `balloon_bunting` 92,7%, `tote_handle` 93,3%; ghi nhận để thử tay, không tự hạ ngưỡng.

#### Khinh khí cầu chắp vải (products-hell-v1, 2026-12-21)

Người dùng duyệt H1 và từ chối H2 Bộ đồ len cho bé ngày 2026-12-21 (đề xuất `Prototype/products-hell-v1/proposal.md`). Nhập cùng đường với products-v1: `Tools/ProductsV1` đọc nguồn thứ ba theo `SOURCES` trong `chapters.js`, bỏ qua H2 (`rejected`), ghi `Content/Products/products-hell-v1.json`, `Content/Fabrics/products-hell-v1-fabrics.json`, 3 level JSON và art `Art/Sprites/SewingProductsHellV1` (chạy lại ra cùng từng byte; art 7 sản phẩm v1 không đổi). Menu **Import Products V1 Sewing Art** nay nhập art của cả hai nguồn tự thiết kế và đồng bộ ổ sản phẩm SewingScreen (10 sản phẩm), không đụng bàn ép.

- **Mảnh:** Bóng khí cầu, Giỏ mây, Dây cờ; mỗi mảnh 10 node (8 kéo, 2 ghim khóa đặt xa và lệch nhau để dò hướng khi hình mẫu ẩn), 3–4 cạnh uốn, ngưỡng 98%. Cả ba qua cổng hell và mọi cổng chung; vị trí đầu do `startgen.js` web-v2 sinh lúc duyệt và trình sinh Unity tái tạo đúng (không phải sinh lại). Rung ±0,015 p10: 96,7% / 96,6% / 92,7%.
- **Chương ch10, sau Mèo trong hộp:** so số đo hai sản phẩm hell: điểm đầu trung bình 12,3% so với 14,4%, mảnh nhạy nhất rung p10 92,7% so với 96,4% (Mèo 96,4–97,2%). Mèo có nhiều cạnh uốn hơn (6 mỗi mảnh) nhưng dễ đặt node hơn, nên làm hell đầu tiên; Khinh khí cầu là màn cuối bộ 1.0.
- **Nền sân khấu `#E6ECF5`:** khinh khí cầu là cảnh trời, nên lấy xanh trời của Gối mây trong bảng màu 7 sản phẩm v1 thay `#E3ECF2` đề xuất (gần như nhau, nhưng giữ một bảng màu chung). Gối mây ở ch04, cách xa nên không có hai cảnh trời kề nhau. Ghi đè ở `STAGE_OVERRIDES` (`chapters.js`); `shapes.json` giữ đúng bản đã duyệt.

**Kiểm chứng 2026-12-21:** sau khi thêm Khinh khí cầu: catalog **30 level, 0 lỗi, 0 cảnh báo validator** với số snap mới; EditMode **860/861** (chỉ `ReferenceHashes_MatchCurrentWebV2Source`); `GraphNode/Validate/References` OK; preview màn may của Khinh khí cầu render qua prefab thật. Trước đó: catalog 27 level, 0 lỗi validator; `GraphNode/Validate/References` OK; EditMode **816/817** (lỗi duy nhất `ReferenceHashes_MatchCurrentWebV2Source` có từ trước, do web-v2 đổi sau snapshot); sau phân bổ độ khó **825/826** (cùng lỗi đó), menu nhập chạy lần hai không sinh lại gì; ảnh preview màn may của 9 sản phẩm render được qua prefab thật (`GraphNode/Preview/Capture Sewing M3`). Chưa thử Play Mode và thiết bị.

### Các mảnh của bản web 2 (2026-11-09, lịch sử, đã thay bằng bảng trên)

Bản web 2 (`Prototype/web-v2`, đồng bộ sang `Prototype/web-demo`) bỏ sản phẩm cây nấm, thêm bé thỏ và chậu hoa: 5 sản phẩm, 13 mảnh. Ngưỡng theo mức độ khó. Số đo bằng `node Prototype/web-demo/check.js`; "khi cắm đủ chốt" là mọi node đúng chốt mà dây uốn chưa đụng tới.

| Sản phẩm | Mảnh (`id`) | Mức | Ngưỡng | Node kéo được | Cạnh uốn | Khớp ban đầu | Khi cắm đủ chốt |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Kem ốc quế | Viên kem (`scoop`) | dễ | 94% | 3 | 1 | 71,1% | 83,5% |
| Kem ốc quế | Ốc quế (`cone`) | dễ | 94% | 2 | 0 | 68,6% | 100% |
| Áo khoác | Thân áo khoác (`cardigan`) | vừa | 95% | 6 | 1 | 60,6% | 77,7% |
| Áo khoác | Áo lót trong (`shirt`, 5 node, gấu chữ U) | vừa | 95% | 4 | 1 | 48,8% | 73,5% |
| Áo khoác | Cổ áo (`collar`) | vừa | 95% | 4 | 0 | 48,3% | 100% |
| Trái tim | Trái tim gấp đôi (`heart`) | dễ | 94% | 3 | 1 | 47,5% | 74,7% |
| Trái tim | Trái tim khoét lỗ (`heartHole`, lỗ 0,55 lần) | dễ | 94% | 3 | 1 | 28,0% | 72,2% |
| Bé thỏ | Đôi tai thỏ (`bunny_ears`) | vừa | 95% | 6 | 2 | 60,5% | 81,6% |
| Bé thỏ | Mặt thỏ (`bunny_head`) | vừa | 95% | 6 | 2 | 65,3% | 87,4% |
| Bé thỏ | Chiếc nơ (`bunny_bow`) | vừa | 95% | 4 | 2 | 40,3% | 70,7% |
| Chậu hoa | Bông hoa gấp đôi (`flower_bloom`) | khó | 96% | 7 | 2 | 25,2% | 87,8% |
| Chậu hoa | Đôi lá số 8 (`flower_leaves`, 4 node, vị trí đầu đặt tay) | khó | 96% | 4 | 2 | 15,6% | 32,8% |
| Chậu hoa | Chậu hoa (`flower_pot`) | khó | 96% | 6 | 1 | 26,1% | 77,4% |

- **Đôi lá số 8 (sửa 2026-11-09):** bỏ 2 node mút lá trái phải, còn 4 node tròn ở bầu trên và bầu dưới của hai lá, không khóa node nào. Lúc đầu là một vòng đơn; người chơi kéo hai nhánh vắt chéo qua tâm thành hình số 8, rồi **phải uốn hai cạnh dọc ra ngoài** để tạo mút lá mới thắng (cắm đủ chốt mà chưa uốn chỉ 32,8%). Luật Catmull-Rom chỉ cho hai cạnh này phồng khoảng 0,05, nên level đặt tay độ uốn lời giải ±0,16 (`solBendOverride`), mút lá ở x 0,13 và 0,85, trong giới hạn kéo dây ±0,18; còn thắng khi lệch tới ±0,018. Độ khớp ban đầu 15,6% thấp hơn khoảng 25–50% của mức khó vì vị trí đầu đặt tay (`keepStart`).
- **Trái tim khoét lỗ:** lỗ phóng từ 0,42 lên 0,55 lần, cạnh uốn chuyển ra vòm vai ngoài (dài 35,5% bề rộng vải) thay cho cạnh trong lỗ quá ngắn; ở màn thưởng trái tim thường đặt ở tỉ lệ 0,55 để vừa khít lỗ.

### Ngưỡng các mảnh của bản web (đã chốt 2026-11-06; lịch sử, đã thay bằng ngưỡng theo mức độ khó ở bảng trên)

Người dùng chỉnh tay bằng bảng ngưỡng trên bản web rồi chốt (các mảnh 90% sau đó nâng lên 92%); số đã ghi thẳng vào dữ liệu level của bản web để ai mở link cũng dùng cùng số. Dùng làm giá trị đối chiếu khi dựng các màn tương tự trong bản chính, không thay ngưỡng mặc định 92% của các màn khác. Tất cả đang ở mức độ khó dễ.

| Mảnh | Ngưỡng | Node kéo được |
| --- | --- | --- |
| Mũ nấm | 92% | 3 |
| Thân nấm | 95% | 3 |
| Viên kem | 92% | 3 |
| Ốc quế (tam giác 3 node) | 92% | 2 |
| Thân áo khoác | 95% | 3 |
| Áo lót trong | 92% | 3 |
| Cổ áo | 92% | 3 |
| Trái tim gấp đôi | 92% | 3 (cùng cây kim) |
| Trái tim khoét lỗ | 92% | 3 (cùng cây kim) |

### Link bản thử

- [Bản thử hiện tại (bản web 2 đã duyệt): 6 sản phẩm, 17 mảnh](https://claude.ai/artifact/ToGtfCwXudjyDeW74z4thY) (đăng lại 2026-11-12 từ `Prototype/web-demo/web`, phiên bản 65; link xem được với mọi người có link, có 5 sản phẩm chỉ dùng cho demo ý tưởng)
- Nguồn chuẩn chạy tại chỗ: `node Prototype/web-v2/server.js` rồi mở địa chỉ server in ra. Hiện có 9 sản phẩm, 27 mảnh; artifact và web-demo là snapshot cũ, không dùng để nhập lại Unity. Lần này chưa cập nhật bản xuất bản web.
- [Bản thử đời đầu: kéo tương đối, 4 màn, tô đầy, điểm chạy, ghim](https://claude.ai/artifact/B9DyTodTCCdETv1esSkSFf) (lịch sử)

## Cần chốt và mở rộng sau

Các điểm dưới đây cần chốt trước khi viết code, vì chúng ảnh hưởng tới cấu trúc dữ liệu và thuật toán.

- [x] Đã làm (2026-12-21): thay 7 sản phẩm tách từ `ColorPageData` (Cupcake, Vịt vàng, Nấm đỏ, Hạt dẻ, Hướng dương, Bonsai, Dâu tây sô-cô-la) bằng 7 sản phẩm products-v1 người dùng duyệt 2026-12-20. Asset cũ (level, vải, ProductDefinition, prefab, art) chuyển ra `output/removed-colorpage-products/` kèm `.meta`; `ShapeData` không vào build.
- [x] Đã làm 2026-12-21: phân bổ độ khó theo hướng tutorial = easy, làm quen = medium, đa số hard–hell. Kem → `easy` (ghi đè trong công cụ products-v1, không sửa web-v2); Ốc sên giữ `medium`; Túi tote, Gối mây, Áo ủ ấm trà → `hard`; Cá voi, Tất Noel, Cú mèo giữ `hard`; Mèo trong hộp `hell` (2 easy, 3 medium, 19 hard, 3 hell). Mảnh đổi tier đã sinh lại vị trí đầu bằng trình sinh Unity và qua validator cùng cổng của tier mới, không hạ ngưỡng, không sửa hình (bảng ở mục Bộ sản phẩm 1.0; ghi đè ở `TIER_OVERRIDES`, `Tools/ProductsV1/chapters.js`). Sản phẩm `hell` mới: người dùng duyệt H1 Khinh khí cầu chắp vải và từ chối H2 Bộ đồ len cho bé (2026-12-21); H1 đã nhập làm ch10 (mục [Khinh khí cầu](#khinh-khí-cầu-chắp-vải-products-hell-v1-2026-12-21)), H2 bị loại trong `SOURCES` của `chapters.js`. Thiết kế thay H2 là H3 Nhím con che ô lá (`Prototype/products-hell-v1/shapes-h3.json`) cũng bị từ chối; người dùng chốt 2026-12-21 tạm dừng làm thêm level/sản phẩm, bộ 1.0 giữ 10 sản phẩm, 30 mảnh (2 easy, 3 medium, 19 hard, 6 hell). File thiết kế H2/H3 giữ lại làm lịch sử.
- [ ] Luật sinh vị trí đầu `medium`: Unity theo bảng Tham số độ khó (25–50%, 400 lần thử); `startgen.js` hiện tại của web-v2 đã đổi medium sang 15–32% với `scramble`/`crossHits` (khó hơn) nhưng chưa chốt cho Unity. Sau phân bổ độ khó chỉ còn 3 mảnh medium (Ốc sên) dùng luật này, dễ hơn số ở trang duyệt (ví dụ `snail_leaf` 16,2% → 42,1%); Kem nay là `easy`. Chọn: giữ luật hiện tại, hay chốt luật medium mới và chuyển sang lõi Unity.
- [ ] Art màn may products-v1 (số tạm, `Tools/ProductsV1/export-sewing-art.js`): mỗi mảnh có decor là một lớp bung (gộp decor trong mảnh và phần vẽ đè ngoài mảnh), điểm bung là tâm khung bao lớp; bóng tiếp đất rộng 30% bề ngang sản phẩm (40–80 pt), cao 9,5 pt; nền sân khấu chuyển sắc từ màu nền pha 37% trắng ở tâm. Bóng đổ của mảnh trước che decor mảnh sau chỉ xấp xỉ (giảm 14% độ đậm decor). Chỉnh sau khi người dùng xem trong Play Mode.

- [x] Đã chốt (sửa 2026-11-04): thả tay mà độ khớp đạt ngưỡng thì khóa thao tác, snap và chạy chuỗi hoàn thành ngay; đã bỏ vòng kiểm tra bằng điểm sáng vì thừa. Ghim gác lại; nếu dùng thì kiểm tra tức thì lúc thả tay (mục Ghim).
- [x] Đã chốt (2026-11-04): giữ ngưỡng thắng mặc định 92%; level nào khó đạt thì tự hạ bằng `winThreshold` riêng. Số đo làm căn cứ: Đo trên 2 mảnh nấm của bản web thử (400 lần mỗi mức, mỗi node không khóa lệch đúng khoảng r khỏi lời giải): lệch 6 pt (0,02 bề rộng vải) thì chỉ 56% (mũ) và 94% (thân) số lần đạt 92%; lệch 10 pt (0,03, cỡ sai số của ngón tay) thì 2% và 25% đạt 92%, nhưng 95% và 100% đạt 85%. Tức là ở 92%, người chơi phải đặt mọi node trong khoảng 2 mm quanh lời giải. Bản web thử đặt `winThreshold` 0,85 riêng cho 2 mảnh nấm. Công cụ "Đề xuất ngưỡng thắng" trong Level Editor nên dùng cách đo này để gợi ý ngưỡng cho từng level.
- [x] Đã chốt (2026-11-04): snap đưa mỗi node không khóa tới điểm gần nhất trên viền hình mẫu, không về vị trí lời giải lưu sẵn (mục Auto-snap và chuỗi hoàn thành). Bản web thử cây nấm và cây kem đã làm theo cách này.
- [x] Đã chốt: game không có nhánh treo, kể cả về sau. Đồ thị luôn là một vòng kín qua mọi node, không có node thừa ra để đánh lạc hướng; cạnh trong (nối hai node đã có trên vòng) vẫn dùng như cũ. Lý do: điểm sáng và vòng kiểm tra chạy theo `ring`; nhánh treo nhô ra ngoài còn làm điểm khớp nhiễu vì ô nằm dưới nét vẽ được tính là bên trong. Trình kiểm tra level báo lỗi nếu `ring` thiếu node hoặc lặp node, hoặc cạnh trong trỏ tới node không có trên vòng.
- [x] Đã chốt: giữ đúng luật tiếp tuyến của bản thử (mục Luật tiếp tuyến của điểm cong). Lý do: test lõi khớp số liệu đối chiếu, cảm giác kéo đã được thử, luật nằm sau `IEdgeShape` nên đổi sau chỉ cần thêm một lớp. Theo dõi khi thử chơi: cạnh trong giữa hai node cong cũng cong; nếu gây khó hiểu thì cân nhắc cạnh trong luôn thẳng, sau M1.
- [x] Đã chốt: gợi ý là booster, mỗi lần dùng tiêu một booster; số booster do Meta giữ và lưu, đưa vào màn qua `LevelRequest`, số đã dùng báo về qua `LevelResult`. Lượt kéo không giới hạn và không liên quan tới thắng thua. Mặc định chỉ node xa vị trí lời giải nhất; `hintOrder` là trường tùy chọn, chỉ điền cho màn muốn dạy thứ tự kéo.
- [ ] Booster gợi ý: có trong bản đầu không, số tặng lúc bắt đầu, nguồn nhận thêm, hành vi khi hết booster, có xác nhận trước khi dùng không (chi tiết ở mục Gợi ý (booster), lượt kéo và Đặt lại).
- [x] Đã chốt: ngưỡng thắng mặc định 92%, có thêm 95% để thử. Hình nhỏ hoặc nhiều node cần ngưỡng riêng theo level.
- [x] Đã chốt: chấm theo vị trí trên vải, như bản thử (so hai mặt nạ tại chỗ, không căn hình trước). Lý do: node khóa chỉ có tác dụng làm mốc khi chấm theo vị trí; bóng mờ và ghim cố định trên vải nên người chơi hiểu mục tiêu là trùng bóng mờ; chấm hình dạng phải chọn cách căn (trọng tâm, co giãn, xoay), mỗi cách cho một điểm khác và phải đo lại số liệu đối chiếu. Cái giá: đúng hình nhưng lệch chỗ thì điểm thấp; giảm bằng bóng mờ đủ rõ và node khóa làm mốc ở màn đầu.
- [x] Đã chốt: Unity 2022.3 LTS, URP với Renderer 2D.
- [x] Đã chốt (2026-11-09): giữ điểm chạy dọc viền và nốt nhạc (gắn với sợi chỉ rung theo đầu kéo). Vẫn theo dõi khi thử với người chơi xem có gây mệt ở màn nhiều node không.
- [x] Đã chốt: dùng kéo tương đối, chưa thêm node tay nắm bên ngoài. Xem lại nếu người thử vẫn nói bị che hoặc chọn nhầm node ở màn nhiều node.
- [ ] Thêm điều kiện độ lệch viền tối đa vào cách tính thắng để không thắng khi cụt mũi nhọn.
- [ ] (Chỉ khi dùng lại ghim giữa cạnh) Nút đảo chiều điểm sáng: miễn phí, giới hạn 1 lần mỗi màn, hay tính như một lần Gợi ý? Luật thứ tự ghim chỉ còn gài buộc khi có từ 4 ghim số.
- [ ] Vùng cấm: chỉ nằm ngoài hình mẫu, hay làm cơ chế khoét lỗ để có vùng cấm nằm bên trong?
- [ ] Level chiều sâu: bao nhiêu level dùng, chọn parallax 2D hay camera nghiêng cho từng level, và kích thước tối thiểu của điểm sáng khi đi vào xa?
- [x] Đã chốt: bước đặt mảnh không cho chọn màu (màu do người thiết kế level đặt); người chơi không xoay mảnh, góc xoay của từng ô do người thiết kế level đặt và mảnh xuất hiện đã xoay sẵn. Khách chỉ nhận sản phẩm, vui vẻ rồi ra về; mặc thử lên người khách là mở rộng tùy chọn.
- [x] Đã chốt (2026-11-09, bản web 2): chốt trên viền mẫu luôn hiện, node nào vào chốt nào cũng được, thắng khi đạt ngưỡng và đủ chốt; mọi cạnh uốn được, chỉ còn node tròn; phạt độ uốn tính vào thanh khớp; độ khắt khe của phần uốn do vùng hút quyết định; ngưỡng theo mức độ khó 94, 95, 96%. Thay cho hút về viền, snap về điểm gần nhất trên viền và ngưỡng mặc định 92% ở các mục cũ.
- [x] Đã chốt (2026-11-09): chưa sửa hình hai màn trái tim gấp; generator giữ kim theo mức và chỉ cảnh báo khi độ khớp ban đầu lệch khoảng. Ghi chú cũ: kim lệch 5–8% và độ khớp ban đầu 55–85% không cùng đạt được khi có phạt dây thẳng (mục Mức độ khó). Chọn một: nới khoảng độ khớp cho màn gấp, giảm độ lệch kim, hay ghi đè `startGenOverride` riêng từng màn.
- [x] Đã chốt (2026-11-09): số của bản web 2 là giá trị khởi đầu trong ScriptableObject cấu hình, chỉnh lại sau khi thử trên máy thật: khoảng cách tối thiểu lúc đầu 12%, cách chốt 6%; hệ số phạt độ uốn 0,18; bán kính hút chốt 4,8%, "đã cắm" 4,6%; bộ lọc chạm 25 pt và 31 pt; nâng node 22 pt; độ uốn mút lá ±0,16.
- [x] Đã chốt (2026-11-09): bản Unity đánh số lại theo chốt ngay lúc đang kéo (khi node đang cầm đã nằm trong vùng hút của chốt cuối), để quầng "thả tay là thắng" hiện như mọi cách đặt khác. Bản web 2 chỉ đánh số lại lúc thả.
- [x] Đã chốt (2026-11-09): quy chuẩn khoảng cách (node 20%, cạnh uốn 28%) là khuyến nghị; trình kiểm tra chỉ cảnh báo, không sửa các màn bản web 2 đang vi phạm.
- [x] Vùng tô xem trước: bản web 2 tô theo đa giác của sợi chỉ (luật tô nonzero của canvas), không theo mặt nạ chấm điểm như mục Phần tô vùng cắt. Khi viền bắt chéo, phần tô có thể khác phần được chấm (vùng có số vòng quấn bằng 0 nằm trong viền ngoài không được tô nhưng vẫn tính điểm). Đã chốt (2026-11-09): bản Unity tô theo mặt nạ, để người chơi thấy đúng phần được tính điểm; sợi chỉ vẫn vẽ riêng phía trên. Sửa 2026-11-12 (người dùng duyệt): mặt nạ 200×200 cho mép mềm, kém sắc hơn bản web, nên viền không tự cắt tô bằng đa giác (cùng vùng với mặt nạ), chỉ viền tự cắt và màn gấp mới tô bằng mặt nạ (mục Phần tô vùng cắt).
- [ ] Snap khi thả tay (mục cùng tên, số tạm 2026-11-12): chốt hút 6%, thoát và snap khi thả 7,5%; dây hút 5%, thoát và snap 6%; giữ sẵn sàng 0,1 s / 0,15 s; bỏ cú trượt 0,08 s, đứng yên 6 pt, trượt tối đa 40 pt. Chỉnh sau khi thử trên máy thật.
- [ ] Vị trí đầu và tầm snap mới: quy tắc sinh vị trí đầu giữ node cách chốt tối thiểu 6%, bằng vùng hút mới và nhỏ hơn tầm snap khi thả 7,5%. Không node nào bắt đầu trong vùng hút; 4 màn có node bắt đầu trong tầm snap khi thả: duck_body (6,4%), mushroom_stem (6,5%), sunflower_petals (7%), oak_leaf (7,3%), nhích nhẹ rồi thả là cắm (cả 4 đã gỡ cùng bộ ColorPageData ngày 2026-12-21; chưa đo lại cho 22 mảnh mới). Chọn: nâng khoảng cách tối thiểu lúc sinh lên 7,5% và sinh lại các màn này, hay chấp nhận.
- [ ] Đặt mảnh và hoàn thiện sản phẩm: có cho bỏ qua không? Khoảng cách tự hút, bán kính bo góc vải nền và thời lượng chuỗi hoàn thiện đặt trong ScriptableObject, số cụ thể cần chốt.

**Mở rộng sau prototype:** điểm liên kết, điểm trên ray, cạnh cứng, cạnh co giãn, gấp vải đối xứng, vải họa tiết, khoét lỗ, nhiều mảnh trên một tấm vải, meta tiệm may và khách hàng. Trường `tags` trong dữ liệu level và các giao diện ở phần kiến trúc đã chừa sẵn chỗ cho những cơ chế này.

### Ý tưởng mở rộng: vùng cấm

Đây mới là ý tưởng, chưa làm trong bản thử. Vùng cấm là những vùng đỏ trong suốt trên tấm vải mà vùng tô màu (miếng vải nhận được) không được phủ lên. Người chơi vẫn kéo node và đặt cạnh đi qua vùng cấm được; chỉ có phần tô là không được chạm.

- **Tác dụng:** ép viền ôm quanh chướng ngại vật, thêm một lớp giải đố cùng với node khóa và ghim: không chỉ khớp hình mà còn phải né đúng chỗ.
- **Cách tính:** giữ mặt nạ vùng cấm trên cùng lưới 200×200 với mặt nạ vùng tô. Diện tích chồng = số ô vùng tô nằm trong vùng cấm. Điều kiện thắng thêm: diện tích chồng không quá khoảng 0,5% diện tích hình mẫu (để chịu sai số vẽ). Tính cùng lượt với điểm khớp, chi phí rất nhỏ.
- **Thứ tự kiểm tra:** lúc thả tay: đạt ngưỡng khớp, rồi kiểm vùng cấm, rồi kiểm ghim (nếu có). Còn chồng vùng cấm thì chưa thắng.
- **Phản hồi:** phần vùng tô chồng lên vùng cấm nhấp nháy đỏ, vùng cấm rung nhẹ và máy rung khi bị phủ lần đầu. Khi đạt ngưỡng khớp mà còn chồng, thanh khớp hiện "Chạm vùng cấm". Ngoài màu đỏ, vẽ thêm họa tiết gạch chéo để người khó phân biệt màu vẫn nhìn ra.
- **Ràng buộc để ý:** vì mọi thứ nằm trong viền ngoài đều bị tô, vùng cấm nằm lọt hẳn trong viền sẽ luôn vi phạm. Vùng cấm vì vậy phải nằm bên ngoài hình mẫu. Muốn vùng cấm là một lỗ bên trong thì cần cơ chế khoét lỗ (đã có trong danh sách mở rộng ở trên).
- **Dữ liệu và công cụ level:** thêm trường `forbiddenZones`, danh sách đa giác chuẩn hóa 0–1. Level Editor có công cụ vẽ đa giác; kiểm tra hàng loạt báo lỗi nếu lời giải mẫu chồng vùng cấm. Giao diện `IWinCondition` đã chừa sẵn chỗ cho điều kiện này.

### Ý tưởng mở rộng: nét chi tiết bên trong

Dùng cạnh trong làm đường nét ở giữa hình mẫu (đường may giữa thân áo, gân lá, đường chia múi kem), để người chơi phải xếp cả viền ngoài lẫn nét bên trong. Chưa làm; cần chốt trước khi đưa vào level.

- **Vì sao chưa làm được với luật hiện tại:** điểm khớp so hai vùng tô đầy, mọi thứ bên trong viền đều bị tô, nên một đường ở giữa hình không ảnh hưởng điểm. Cạnh trong ở đâu bên trong cũng cho cùng một điểm.
- **Cách đề xuất:** thêm một lớp chấm riêng cho nét. Hình mẫu lưu thêm danh sách nét trong, mỗi nét gắn với một cạnh trong. Lúc thả tay, ngoài độ khớp vùng còn đo độ khớp nét: dựng mặt nạ nét (chỉ vẽ nét, cùng bán kính bút 1,35 ô như mặt nạ vùng) cho cạnh trong hiện tại và cho nét mẫu, rồi tính IoU giữa hai mặt nạ nét. Thắng khi cả hai đạt ngưỡng. Làm thành một `IWinCondition` mới, level bật bằng trường `kind`, không sửa luật cũ.
- **Hiển thị:** nét mẫu vẽ trên hình mẫu bằng nét đứt; cạnh trong của level loại này vẽ rõ như cạnh vòng chứ không mờ; thanh độ khớp có thể chia hai phần hoặc lấy giá trị thấp hơn.
- **Cần chốt:** ngưỡng khớp nét (đo độ nhạy như với vùng); cạnh trong là thẳng hay theo loại node; có phát nốt khi điểm sáng chạy qua nét trong không; số nét tối đa mỗi mảnh.

### Ý tưởng mở rộng: âm thanh theo chất liệu vải (chờ assets)

Mỗi loại vải (nỉ, bò, lụa…) có tiếng kéo cắt, tiếng nhấc vải và màu nốt riêng, để đổi cảm giác giữa các màn mà không thêm luật. Chưa đưa vào bản web vì chưa có assets.

- **Dữ liệu:** định nghĩa vải (ScriptableObject) thêm bộ âm: tiếng cắt lặp, tiếng nhấc, âm sắc nốt (ví dụ lụa trong và ngân, nỉ ấm và ngắn, bò khô và đanh). Level trỏ tới vải bằng id như hiện có, không sửa code khi thêm vải.
- **Giữ nguyên luật âm nhạc:** thang ngũ cung, mọi node phát nốt, cảnh cắt nốt tăng dần; chất liệu chỉ đổi âm sắc và độ vang, không đổi cao độ.
- **Cần chốt:** danh sách chất liệu bản đầu; âm sắc từng loại; âm lượng chuẩn hóa giữa các bộ để không loại nào lấn loại nào.

### Ý tưởng mở rộng: phản ứng của khách theo độ khớp

Nhân vật khách đặt đơn đứng cạnh khung vải, nhìn mảnh vải đang khớp dần và đổi nét mặt theo thanh độ khớp, để phản hồi bằng cảm xúc thay vì con số. Chưa làm trên bản web.

- **Trạng thái gợi ý:** tò mò (độ khớp thấp), mong chờ (vượt mốc giữa), hào hứng (gần ngưỡng), vui mừng khi thắng; dùng cùng mốc màu của thanh độ khớp để không có hai hệ mốc khác nhau.
- **Nhịp đổi:** chỉ đổi trạng thái khi vượt mốc và giữ trạng thái tối thiểu một khoảng ngắn, để kéo qua lại quanh mốc không làm mặt khách nhấp nháy. Không có trạng thái buồn hay giận, đúng tinh thần không có thua.
- **Phối hợp:** nhân vật nằm trong `GraphNode.Visuals` (dùng chung với tiệm may), nghe sự kiện độ khớp qua message bus, không đọc thẳng dữ liệu màn chơi. Vị trí trên màn hình do người dùng chốt khi làm giao diện.
- **Cần chốt:** số trạng thái, thời gian giữ tối thiểu, có tiếng hay chỉ hình.

### Cơ chế gấp đôi vải (đã chốt 2026-11-05; thử trên bản web, màn 4)

**Trạng thái:** ý tưởng và luật chơi đã chốt sau khi người dùng thử trên bản web. Hiệu ứng (VFX, âm thanh) và các số tạm (thời lượng, bán kính hút, độ đậm…) sẽ chỉnh khi làm bản hoàn thiện, không cần giữ đúng số của bản thử.

Tấm vải gấp đôi qua một cây kim làm mép gấp; người chơi chỉ xếp nửa đồ thị, nửa kia là bản soi gương qua cây kim. Thắng thì một nhát kéo cắt cả hai lớp, rồi lật bung ra thấy cả hình. Bản web có màn 4 riêng (chọn trong danh sách màn), không nằm trong chuỗi Màn tiếp; gồm hai mảnh: trái tim thường và trái tim khoét lỗ trái tim ở giữa. Lỗ là bản thu nhỏ đúng hình trái tim thường, nên ở màn thưởng trái tim thường xếp vừa khít vào lỗ.

- **Dữ liệu level:** vòng (`ring`) là **nửa hình**, khép lại dọc mép gấp. Trường `fold` gồm vị trí kim lúc đầu, vị trí trục của lời giải, và danh sách đoạn cắt (`chains`): mỗi đoạn là một khúc vòng mà đầu và cuối nằm trên mép gấp. Hình mở ra = vùng tô của nửa vòng hợp với vùng tô bản soi gương của nó (cùng luật mặt nạ, chỉ tính hai lần rồi gộp). Điểm khớp so như mọi màn.
- **Vùng tô là hình sẽ có sau khi cắt (đã chốt 2026-11-05):** cũng như mọi màn, vùng tô hiện phần vải còn lại sau khi cắt và mở ra; lỗ là chỗ trống không tô. Kiểu mặt nạ hiện phần bị cắt bỏ để ở mục ý tưởng riêng, cho một cơ chế khác.
- **Khoét lỗ, không có luật mới (đã chốt 2026-11-05):** lỗ hình thành chỉ nhờ điều chỉnh node. Nửa vòng đi viền ngoài, chạm mép gấp, rồi vòng vào một vết lõm và chạm mép gấp lần nữa. Khi người chơi kéo các node vết lõm lùi ra chạm mép gấp, mở vải ra thì vết lõm và bản gương ghép thành lỗ kín ở giữa. Vì gộp hai nửa thay vì tô một vòng kín, lỗ không bị tô lấp. Hình mẫu có lỗ thì không khoét lỗ không thể đạt ngưỡng (bản thử: thiếu lỗ chỉ khoảng 86%, dưới ngưỡng 92%).
- **Cây kim mép gấp (đã chốt hướng 2026-11-05):**
  - **Hình thức mép gấp (đã chốt 2026-11-06):** trên tấm vải, mép gấp chỉ thể hiện bằng nếp gấp có bóng (bóng tối nhẹ phía nửa vải đang có, viền sáng mảnh phía nửa gấp) cùng lớp mờ của nửa gấp; **không vẽ thân kim hay sợi chỉ** (đã thử, người dùng thấy kiểu nếp gấp đẹp hơn). "Cây kim" vẫn là tên của mép gấp điều khiển được: người chơi dời nó bằng thanh gạt dài, hoặc kéo ngay tại nếp gấp.
  - Kim chỉ đi theo chiều vuông góc với chính nó; hướng mũi kim quyết định chiều đi (kim dọc thì đi trái phải, kim ngang thì đi lên xuống, kim chéo thì đi theo đường chéo vuông góc). Bản đầu chỉ có kim dọc, không xoay.
  - Kéo kim thì phần gương xem trước đổi ngay theo. Node trên mép gấp chạy theo kim. Kim không lấn qua các node phía trước (xem khoảng kim đi được).
  - **Hình gấp đặt giữa khung (đã chốt 2026-11-05):** trục đối xứng của hình mẫu luôn trùng giữa khung vải theo chiều kim đi. Lý do: kim không vuốt quá nửa tấm vải (gấp đôi đúng giữa), nên chỉ khi hình ở giữa khung thì chỗ xa nhất kim đi được mới trùng trục của hình; hình lệch thì kim vượt qua giữa hình, nhìn như lỗi (đã thử với trục 47%). Kim bắt đầu lệch, người chơi kéo về giữa, lực hút báo khi khớp. Thử thách chính của màn gấp là xếp node và khoét lỗ; bước tìm trục để dành cho cơ chế kim xoay (mục Tiềm năng phát triển sau).
  - **Thanh gạt dài (đã chốt hướng 2026-11-05):** ngoài khung vải, song song với chiều kim đi, có một thanh gạt dài; núm gạt luôn thẳng hàng với cây kim và nối lên mép vải bằng nét đứt. Người chơi vuốt thanh này để dời kim cho rõ, không phải chạm trúng cây kim mảnh trên vải. Chạm thẳng vào cây kim vẫn kéo được; chạm vào node được ưu tiên hơn chạm vào kim.
  - **Hút nhẹ về đúng trục (đã chốt 2026-11-05):** khi kim tới gần trục lời giải thì bị hút nhẹ, có tiếng tick và rung ngắn lúc vừa lọt vào, núm gạt sáng chấm vàng ở chỗ trục; thả tay trong vùng hút thì kim đặt hẳn vào trục. Cái giá chấp nhận được: lộ vị trí trục khi quét kim qua, đổi lại không phải canh tay từng điểm phần trăm và cảm giác giống lực hút của node. Giữ công tắc trong cấu hình để màn khó có thể tắt.
  - **Khoảng kim đi được (đã chốt 2026-11-05):** kim không vuốt quá **nửa bề rộng tấm vải** theo chiều kim đi: gấp đúng giữa là nếp gấp cho phần gấp lớn nhất, gấp quá giữa thì không gấp được. Phía còn lại, kim dừng trước node xa nhất phía trước kim (cách 2% bề rộng vải), không đẩy node theo. Node thường cũng không kéo xa tới mức bản gương ra ngoài vải. Vì vậy hình gấp luôn đặt giữa khung (xem trên).
  - **Thanh gạt chỉ hiện đoạn đi được:** rãnh thanh gạt chỉ vẽ đúng đoạn kim đi được lúc đó (đổi theo vị trí node), không vẽ phần không tới được; chạm cũng chỉ nhận trên đoạn này.
  - **Bóng nếp gấp:** dọc cây kim có bóng tối nhẹ phía nửa vải đang có và một viền sáng mảnh phía nửa gấp, để nhìn rõ nếp gấp.
  - Bản thử: vùng chạm kim rộng 6,5% bề rộng vải mỗi bên (đủ 44 pt); thanh gạt cao 52 pt vùng chạm; kim đi trong khoảng 25–85% bề rộng vải, mỗi 2,5% phát tiếng tick nhỏ; hút trục bán kính 2,5% bề rộng vải, lực tối đa 0,6 (số tạm).
- **Luật kéo node:** node chỉ nằm ở nửa vải phía trước kim. Node trên mép gấp khóa vào mép, chỉ trượt dọc mép (đã chốt 2026-11-05). Node khóa (ghim) nằm trên mép gấp thì đứng yên theo chiều dọc mép nhưng vẫn chạy theo kim, vì nó thuộc nếp gấp. Lực hút nhẹ áp cho mọi node kéo được, kể cả node trên mép gấp (đã chốt 2026-11-05): node mép gấp chỉ trượt dọc kim nên chỉ hút theo chiều dọc kim, về chỗ viền mẫu cắt ngang đường kim gần nhất; cùng bán kính, lực, tiếng tick và cách đặt hẳn khi thả tay như node thường. Node trên mép gấp nằm trong phạm vi cây kim (từ lỗ kim tới mũi kim), trùng với đường chỉ viền của tấm vải.
  - **Node mép gấp kéo tự do dọc kim (2026-11-05):** đã thử giới hạn node mép gấp theo thứ tự dọc kim (không kéo xuyên qua đoạn lỗ) và bỏ; node mép gấp đi tự do trong phạm vi cây kim như node thường.
  - **Vị trí đầu:** node mép gấp của viền ngoài không được spawn trong đoạn lỗ của lời giải. Trình kiểm tra hàng loạt báo lỗi nếu vi phạm.
- **Hiển thị khi chơi:** nửa vải sau kim phủ lớp mờ (nửa đang gấp). Cạnh, node và vùng tô bản gương vẽ dưới lớp mờ để người chơi thấy nửa mình xếp sẽ thành gì. Điểm sáng chạy theo nửa vòng, không có bản gương.
- **Chuỗi hoàn thành (đã chốt 2026-11-05):**
  - **Snap:** node thường hút về viền mẫu phía trước trục; kim trượt về đúng trục lời giải; node trên mép gấp chạy theo kim và về đúng chỗ viền mẫu cắt ngang mép gấp gần nhất (đã chốt 2026-11-05), để đường cắt không bị lệch ở nếp gấp; node mép gấp đã khóa giữ nguyên chỗ dọc mép. Kim và node đi cùng tốc độ cố định như mọi màn.
  - **Cắt hai lớp cùng lúc:** kéo chạy lần lượt các đoạn cắt (nhảy qua phần nằm trên mép gấp, vì đó là nếp gấp không cần cắt); dưới lớp mờ có đường cắt gương và **cây kéo gương** chạy đối xứng, nhạt hơn kéo chính. Kéo chạm node nào thì node đó và node gương sáng cùng lúc; node gương phát thêm nốt cao hơn một quãng tám, nhỏ hơn; node trên mép gấp chỉ một nốt. Nốt vẫn tăng dần. Hết đoạn cắt cuối, mọi node đã sáng, kết bằng một hợp âm chốt nhẹ.
  - **Lật bung:** nửa gấp xoay quanh kim từ úp ra mở hẳn, mặt trái vải tối hơn khi còn úp, kèm tiếng sột soạt. **Không vẽ node** trong lúc lật (đã chốt 2026-11-05): cắt xong thì node biến mất, chỉ còn miếng vải, đồng nhất với chuỗi thắng của màn thường. Trong lúc lật, mảnh nhấc dần lên đúng tư thế đầu bước đổ màu (cao hơn và to hơn một chút như bước nhấc của màn thường).
  - **Nối sang đổ màu (đã chốt 2026-11-05):** mở hẳn thì lấp lánh nhẹ (ít hạt hơn bước đổ màu, một nốt cao nhỏ, rung rất ngắn) và dừng một nhịp ngắn để người chơi kịp thấy cả hình vừa mở, rồi sang bước đổ màu và bay vào ô như màn thường. Bước nhấc lên riêng được gộp vào nhịp lật. Bản thử: lật 0,9 s, dừng 0,3 s (số tạm). Đã thử bỏ hẳn nhịp dừng và lấp lánh: chuyển quá nhanh, người chơi không kịp hiểu vừa có chuyện gì.
- **Màn thưởng:** ghép **mảnh đã mở** (đã chốt 2026-11-05); chỉ khâu chạy theo cả viền ngoài và viền lỗ.
- **Số liệu bản thử:** trái tim thường 4 node (2 node tròn, 2 node tam giác trên mép gấp), kim đầu ở 42%, trục 50%, khớp ban đầu 35%; trái tim khoét lỗ 8 node (4 trên mép gấp; khóa 2 node tròn viền ngoài làm mốc và 2 node tam giác đầu, cuối vòng ghim trên mép gấp; 4 node kéo được), lỗ thu nhỏ 0,42 lần hình trái tim thường, kim đầu ở 40%, trục giữa khung 50%, khớp ban đầu 41%, thiếu lỗ chỉ khoảng 86%; cả hai ngưỡng 92%. Mỗi nửa trái tim chỉ cần 2 node tròn (đỉnh thùy, sườn) là đủ ra hình, node tròn thứ ba đã bỏ vì thừa.
- **Bản web 2 (2026-11-09):** node hút về chốt thay cho viền (kể cả node mép gấp, chỉ hút về chốt mép gấp); trái tim khoét lỗ dùng lỗ 0,55 lần, khóa 5 node, kéo được 3 node (2, 3, 5), cạnh uốn là vòm vai ngoài; bông hoa 6 cánh là màn gấp mức khó. Ngưỡng hai mảnh trái tim nay 94% theo mức dễ. Số chi tiết ở mục Các mảnh của bản web 2.
- **Cần chốt:** gấp vải xuất hiện từ màn nào và cách dạy lần đầu (quyết khi dựng chuỗi màn thật). Ngưỡng hai mảnh trái tim đã chốt 92% (mục Ngưỡng các mảnh của bản web), nay theo mức dễ 94%.

### Ý tưởng chưa hoàn thiện: mặt nạ phần bị cắt bỏ

Một cơ chế khác, chưa thiết kế xong: thay vì tô phần vải còn lại, mặt nạ hiện phần vải bị cắt bỏ (miếng vụn rơi ra). Người chơi xếp node để phần bị cắt bỏ khớp một hình mẫu âm, ví dụ cắt bỏ đúng hình ngôi sao để lại khung vải có lỗ sao. Có thể dùng cho đồ ren, khung tranh, hoa văn đục lỗ. Cần chốt: cách chấm (so phần bị bỏ hay phần còn lại), cách hiển thị để người chơi không nhầm với màn thường, có kết hợp với gấp vải không.

### Tiềm năng phát triển sau

Các hướng có thể phát triển, chưa làm trong bản đầu.

- **Người chơi tự chọn màu vùng tô:** một mục trong Cài đặt cho chọn màu vùng tô trong bảng màu cozy và chỉnh độ đậm, lưu theo người chơi. Bản web có bảng chọn màu tương tự nhưng chỉ là công cụ thiết kế để thử; bản đầu dùng màu mặc định đã chốt ở bảng màu. Cần chốt: có mở cho người chơi không, bảng màu nào, ảnh hưởng tới tương phản trên từng loại vải.

Hai cơ chế gấp vải khó, chưa làm trong màn 4, để dành cho các màn về sau:

- **Xoay mũi kim:** người chơi xoay được cây kim, nên phải tìm cả góc lẫn vị trí của trục đối xứng. Hướng đi của kim vẫn theo luật chung: luôn vuông góc với hướng mũi kim. Hình mẫu đối xứng qua trục chéo hoặc trục khó nhận ra; đây là nơi giữ bước "tìm trục" đã bỏ khỏi màn gấp thường. Giới hạn kim khi xoay phải tính lại (nửa tấm vải theo hướng kim đi) để không lộ đáp án. Cần chốt: xoay tự do hay theo bậc góc; cách điều khiển xoay bằng một ngón (ví dụ kéo đầu lỗ kim).
- **Gấp hai lần:** vải gấp tư, người chơi chỉ xếp một phần tư; mở ra thành hình đối xứng bốn phía (bông tuyết, hoa bốn cánh). Kết hợp với khoét lỗ ở mép gấp để ra hoa văn ren. Hình mở ra = gộp bốn bản soi gương.
- **Gấp chéo:** kim nằm chéo; người chơi phải xoay hình trong đầu. Cùng nền với xoay mũi kim.
