# Trang cửa hàng Google Play (Store Listing)

> Soạn 2026-12-20. Nội dung quảng bá **không dùng tên** các sản phẩm đang bị thay (Cupcake, Vịt, Nấm, Hạt dẻ, Hướng dương, Bonsai, Dâu). Khi bộ sản phẩm mới được duyệt, người dùng có thể bổ sung tên sản phẩm mới vào mô tả.
> **Độ dài tính bằng script** (cuối file ghi kết quả đếm). Mọi chữ phải sạch emoji, từ cổ động kiểu "tải ngay", cấp so sánh nhất ("hay nhất", "#1") và lặp dấu câu.

## 1. Giới hạn và quy tắc (đã tra 2026-12-20)

| Trường | Giới hạn | Nguồn |
| --- | --- | --- |
| Tên app | ≤ **30** ký tự | [Best practice for your store listing](https://support.google.com/googleplay/android-developer/answer/13393723?hl=en) |
| Mô tả ngắn | ≤ **80** ký tự | cùng trang; [Graphic assets](https://support.google.com/googleplay/android-developer/answer/9866151) |
| Mô tả đầy đủ | ≤ **4000** ký tự | cùng trang |
| Icon | PNG 32-bit có alpha, **512×512**, ≤ 1024 KB | [Graphic assets](https://support.google.com/googleplay/android-developer/answer/9866151) |
| Feature graphic | JPEG hoặc PNG 24-bit **không alpha**, **1024×500**, bắt buộc | cùng trang |
| Ảnh chụp điện thoại | **2 đến 8** ảnh; JPEG/PNG 24-bit không alpha; mỗi cạnh 320–3840 px; cạnh dài ≤ 2,3 lần cạnh ngắn; ≤ 8 MB/ảnh; dọc 9:16 hoặc ngang 16:9 | cùng trang |
| Video giới thiệu | Tùy chọn; link YouTube công khai/không liệt kê, tắt quảng cáo, không giới hạn tuổi | cùng trang |

- **Quy tắc metadata (Metadata policy)**: nội dung trung thực, liên quan, phù hợp mọi lứa tuổi; không emoji/emoticon/ký tự đặc biệt lặp trong **tên, icon, tên nhà phát triển**; không tuyên bố hiệu suất store ("#1", "Popular"); không lời chứng nặc danh; lặp từ khóa và độ dài thừa có thể bị coi vi phạm; không lặp nguyên mô tả ngắn trong mô tả dài. Nguồn: [Best practice](https://support.google.com/googleplay/android-developer/answer/13393723?hl=en), [Metadata policy](https://support.google.com/googleplay/android-developer/answer/9898842?hl=en) (qua tìm kiếm, đã tra 2026-12-20; trang Metadata policy đầy đủ chưa đọc).
- Để đủ điều kiện hiển thị ở các khu giới thiệu (khuyến nghị, không bắt buộc): ≥ 4 ảnh, cạnh ngắn ≥ 1080 px, tỉ lệ 9:16 tối thiểu 1080×1920. **Làm 6–8 ảnh dọc 1080×1920.**

## 2. Tên app

**Tên làm việc hiện tại: "GraphNode Puzzle"** (16 ký tự; cũng là `productName` trong ProjectSettings).

| Ngôn ngữ | Đề xuất | Số ký tự |
| --- | --- | --- |
| Mặc định / EN | `GraphNode Puzzle: Cozy Tailor` | 29 |
| VI | `GraphNode Puzzle: Tiệm May` | 26 |

`[CHƯA KIỂM CHỨNG]` Tên "GraphNode" có bị trùng với app/nhãn hiệu khác không: **người dùng cần tìm trên Play Store và tra cứu nhãn hiệu** trước khi chốt. Cách đặt tên có "Cozy Tailor" mô tả thể loại nhưng nếu người dùng muốn tên thương hiệu ngắn thì chỉ dùng "GraphNode Puzzle". Tên không được kèm tuyên bố như "free", "best".

## 3. Mô tả ngắn

- **VI:** `Kéo node cho khớp hình mẫu, cắt vải rồi may thành sản phẩm xinh xắn.`
- **EN:** `Drag nodes to match the outline, cut cozy fabric and sew it into new products.`

## 4. Mô tả đầy đủ

### Tiếng Việt

```
GraphNode Puzzle là trò chơi giải đố nhẹ nhàng trong một tiệm may nhỏ ấm áp. Bạn kéo các điểm của một đồ thị cho đường viền ngoài khớp với hình mẫu, cắt miếng vải đúng đường rồi ghép nó vào sản phẩm đang may dở.

CÁCH CHƠI
• Kéo các node trên tấm vải để viền ngoài ăn khớp với hình mẫu mờ.
• Uốn cạnh để bắt theo các đường cong, ghim node vào các chốt trên viền.
• Thanh Độ khớp tăng dần khi bạn làm đúng. Đủ ngưỡng, kéo cắt sẽ chạy dọc viền và miếng vải được nhấc ra.
• Ghép từng mảnh vào sản phẩm, đủ mảnh thì sản phẩm hiện ra hoàn chỉnh.
• Không có thua, không đếm giờ ép buộc: bạn chơi theo nhịp của mình.

NHỮNG ĐIỀU BẠN SẼ THÍCH
• Một ngón tay là đủ, chơi dọc điện thoại, mỗi màn chỉ vài chục giây đến vài phút.
• Màu pastel dịu mắt, vải len mềm, chỉ khâu và nút áo vẽ tay.
• Âm thanh gỗ, kalimba và tiếng chỉ rút làm nền dễ chịu; nhịp rung nhẹ khi ghim vào đúng chốt.
• Độ khó tăng dần, từ những hình đơn giản đến hình cong khó hơn với node bị khóa.
• Lưu tiến trình tự động trên máy; không cần tạo tài khoản.
• Có chế độ giảm chuyển động và tắt rung, tắt âm thanh trong Cài đặt.

QUẢNG CÁO
Trò chơi miễn phí. Bạn có thể chọn xem quảng cáo thưởng để nhận gợi ý khi bị kẹt; không có quảng cáo bất ngờ chen giữa màn.

QUYỀN RIÊNG TƯ
Không cần tài khoản. Tiến trình lưu trên thiết bị của bạn. Đối tác quảng cáo có thể xử lý một số dữ liệu kỹ thuật của thiết bị; chi tiết trong chính sách quyền riêng tư của chúng tôi.

Hãy pha một tách trà, chọn tấm vải và bắt đầu may.
```

### English

```
GraphNode Puzzle is a gentle puzzle game set in a small, warm tailor's shop. Drag the points of a graph until its outer outline matches the pattern, cut the fabric along the line, and sew the piece into the product you are making.

HOW IT WORKS
• Drag nodes across the fabric so the outline fits the faint pattern.
• Bend the edges to follow the curves and snap nodes onto the pins along the outline.
• The Match bar fills as you get closer. Once it is full enough, the cut runs along the outline and the piece lifts away.
• Sew each piece onto the product. Collect them all and the finished product is revealed.
• There is no losing and no forced timer: play at your own pace.

WHAT YOU WILL LIKE
• One finger is enough. Portrait play, with levels lasting from under a minute to a few minutes.
• Soft pastel colors, knitted fabric, hand-drawn stitches and buttons.
• Relaxing wooden, kalimba and thread-pull sounds, with a light haptic tick when a node lands on a pin.
• A gentle difficulty curve, from simple shapes to curvier outlines with locked nodes.
• Progress is saved automatically on your device. No account needed.
• Reduced motion, haptics and sound options in Settings.

ADS
The game is free. You can choose to watch a rewarded ad to get a hint when you are stuck. There are no surprise ads between levels.

PRIVACY
No account required. Your progress is stored on your device. Our advertising partner may process some technical device data; see our privacy policy for details.

Make a cup of tea, pick a piece of fabric and start stitching.
```

**Phải kiểm tra trước khi đăng (chính xác với bản build):**
- "Không có quảng cáo bất ngờ chen giữa màn": đúng với quyết định 1.0 (chỉ quảng cáo thưởng). Nếu sau này thêm quảng cáo xen kẽ phải sửa.
- "Gợi ý" là phần thưởng quảng cáo theo quyết định 2026-12-20 (ví dụ), xác nhận khi cơ chế thật xong.
- "Node bị khóa", "âm thanh gỗ/kalimba", "giảm chuyển động" lấy từ đặc tả; chỉ giữ dòng nào build 1.0 có thật.
- Không có tên sản phẩm cụ thể ở trên để tránh vướng bộ cũ đang bị thay.

## 5. Danh sách asset cần có

| Asset | Kích thước và định dạng | Bắt buộc | Ghi chú |
| --- | --- | --- | --- |
| **Icon** | 512×512, PNG 32-bit, ≤ 1024 KB | Có | Không chữ xếp hạng/giá/danh mục. Gợi ý: cuộn chỉ/kim hoặc node nối bằng sợi chỉ trên nền pastel; đơn giản, dễ nhận ở 48 px |
| **Feature graphic** | 1024×500, JPEG/PNG 24-bit không alpha | Có | Chừa vùng an toàn giữa (khoảng 70% chiều rộng) vì bị cắt ở vài chỗ hiển thị; chỉ chữ ngắn |
| **Ảnh chụp điện thoại** | 1080×1920 (9:16), 6–8 ảnh, JPEG/PNG 24-bit không alpha | Có (tối thiểu 2) | Chụp từ build thật |
| Ảnh máy tính bảng 7"/10" | 1080–7680 px mỗi cạnh | Không (khuyến nghị nếu bật tablet) | Có thể bỏ ở 1.0 |
| Video giới thiệu | YouTube, 30–60 giây | Không | Quay màn hình 1 màn trọn vẹn |
| Icon thích ứng (adaptive icon) trong Unity | 432×432 foreground + background, vùng an toàn 66% | Cần cho app | Cấu hình trong Player Settings > Icon (người dùng đổi ProjectSettings) |

### Gợi ý nội dung từng ảnh chụp (dọc, thứ tự kể chuyện)

1. **Màn chơi đang kéo node:** hình mẫu mờ, viền ngoài chưa khớp, thanh Độ khớp ở giữa. Chú thích: "Kéo node cho khớp hình mẫu" / "Drag nodes to match".
2. **Ghim node vào chốt và uốn cạnh:** cận cảnh chốt và cạnh cong. "Uốn cạnh, ghim đúng chốt" / "Bend edges, snap to pins".
3. **Thanh Độ khớp gần đầy:** nhấn khoảnh khắc sắp thắng. "Gần khớp rồi" / "Almost there".
4. **Cắt vải:** cảnh kéo cắt chạy dọc viền, miếng vải nhấc lên. "Cắt đúng đường" / "Cut along the line".
5. **Màn may:** miếng vải bay vào ô trên sản phẩm. "Ghép từng mảnh" / "Piece by piece".
6. **Sản phẩm hoàn thiện lộ diện:** sản phẩm mới đủ màu, confetti nhẹ. "Hoàn thành sản phẩm" / "Reveal your product".
7. **Đa dạng vải/màu:** ghép 2–3 màn khác màu. "Vải len mềm, màu pastel" / "Soft knit, pastel colors".
8. **Cài đặt:** âm thanh, rung, giảm chuyển động. "Chơi theo cách bạn thích" / "Play your way".

Nguyên tắc: chụp **sau khi** bộ sản phẩm mới được duyệt và nhập (ảnh có sản phẩm cũ sẽ vi phạm bản quyền và bị thay); không chèn khung điện thoại, không chữ "Free/Best/#1"; chú thích ngắn, cùng phông Baloo 2 với game; không đưa nhân vật trẻ con (xem `Content-Rating-and-Audience.md`); ảnh không phải render giả vờ khác với gameplay (metadata trung thực).

## 6. Danh mục, thẻ, liên hệ

- **Loại:** Game. **Danh mục:** Puzzle (đề xuất). Thẻ: giải đố, thư giãn (`[CHƯA KIỂM CHỨNG]` danh sách thẻ hiện có trong Console).
- **Email liên hệ (bắt buộc), website, điện thoại (tùy chọn):** `[ĐIỀN]`. Tài khoản cá nhân: Play có thể hiển thị tên pháp lý/địa chỉ; dùng email riêng cho game.
- **Link chính sách riêng tư:** `[ĐIỀN: URL từ Privacy-Policy.md]`.
- **Ngôn ngữ:** mặc định tiếng Anh (Mỹ), thêm tiếng Việt. Dịch hết các ảnh chụp nếu có chữ.

## 7. Kiểm đếm độ dài

Đã đếm bằng script Python ngày 2026-12-20 (đếm theo ký tự Unicode, ký tự có dấu tính 1):

| Trường | Số ký tự | Giới hạn |
| --- | --- | --- |
| Tên EN `GraphNode Puzzle: Cozy Tailor` | 29 | 30 |
| Tên VI `GraphNode Puzzle: Tiệm May` | 26 | 30 |
| Mô tả ngắn VI | 68 | 80 |
| Mô tả ngắn EN | 78 | 80 |
| Mô tả đầy đủ VI | 1473 | 4000 |
| Mô tả đầy đủ EN | 1553 | 4000 |

Nếu sửa chữ, đếm lại trước khi dán vào Console. `[CHƯA KIỂM CHỨNG]` Play Console đếm ký tự có dấu theo cách nào chính xác: chưa thử trực tiếp.
