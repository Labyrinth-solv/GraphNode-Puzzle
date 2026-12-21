# Kế hoạch thử kín (Closed Test) trước khi xin Production

> Soạn 2026-12-20. Tài khoản Play Console của dự án là **cá nhân, tạo sau 11/2023**, nên bắt buộc thử kín trước khi xin Production. Mọi thao tác trong Play Console là của **người dùng**; Claude chỉ soạn kế hoạch, bảng hỏi và câu trả lời mẫu.

## 1. Quy định hiện hành (đã tra 2026-12-20)

Nguồn: [App testing requirements for new personal developer accounts](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en) · [Set up an open, closed, or internal test](https://support.google.com/googleplay/android-developer/answer/9845334?hl=en). Hai trang không hiện ngày cập nhật (chỉ "©2026 Google").

| Mục | Quy định | Ghi chú |
| --- | --- | --- |
| Số người | **Tối thiểu 12 tester** | **Không tìm thấy** con số 20 ở trang chính thức. Con số hiện hành vẫn là 12 theo trang đã đọc; kiểm lại ngay trước khi bắt đầu, vì chính sách có thể đổi |
| Thời gian | **14 ngày liên tục** opt-in | Tester phải còn opt-in khi bạn nộp đơn và đã opt-in **liên tục** 14 ngày trước đó. Opt-in rồi thoát sớm không được tính; thoát rồi vào lại thì 14 ngày phải liên tiếp |
| Loại thử | **Closed testing** (không phải internal, không phải open) | Internal (≤100 người, không cần xong app setup) không tính vào điều kiện. Closed cần **hoàn tất app setup** |
| Danh sách | Danh sách email tối đa 2.000 người/danh sách; Google Group không giới hạn | Tester phải có tài khoản Google |
| Gửi đơn | Bảng điều khiển > **Apply for production** | Google không tự mở Production khi đủ 14 ngày; bạn phải nộp đơn |
| Thời gian duyệt | Thường **≤ 7 ngày**, có thể lâu hơn | Email gửi chủ tài khoản |
| Nếu chưa đạt | Có thể phải tiếp tục thử kín nếu dưới 12 người opt-in hoặc tương tác chưa đủ | Một nguồn thứ cấp nói đơn bị từ chối sẽ khởi động lại thời gian thử `[CHƯA KIỂM CHỨNG]` |
| Tài khoản tổ chức | Quy định này chỉ nêu cho tài khoản cá nhân | Trang không viết "miễn trừ" rõ ràng; tổ chức cần D-U-N-S (miễn phí). Ngoài phạm vi 1.0 |

Ngoài thử kín, tài khoản cá nhân còn phải **xác minh thiết bị** (app Play Console trên máy Android thật), xem `Play-Requirements.md`.

## 2. Việc phải xong trước khi mở closed test

1. App đã được tạo trong Play Console; **app setup hoàn tất** (chính sách riêng tư, quảng cáo, đối tượng, xếp hạng nội dung, Data safety, store listing tối thiểu).
2. Một bản AAB **ký bằng upload key**, target API 36, ARM64+ARMv7, đạt 16 KB (xem `Play-Requirements.md`) và đã chơi qua trên máy thật.
3. Quảng cáo thưởng dùng **ID quảng cáo test** trong các bản thử nội bộ; bản đưa cho tester bên ngoài nên dùng quảng cáo thật hoặc test tùy quyết định, nhưng **tuyệt đối không tự bấm quảng cáo thật của mình** và nhắc tester đừng bấm quảng cáo lung tung `[Theo chính sách của AdMob về click không hợp lệ, chưa tra lại nội dung chi tiết]`.
4. Bản mở thử kín **đủ ổn để gửi cho người lạ**: không crash đầu màn, lưu tiến trình ổn.
5. Có kênh nhận phản hồi (mục 5) và danh sách tester.

## 3. Mời tester

Mục tiêu **tuyển 16–20 người** để dự phòng người bỏ cuộc (cần ≥12 còn opt-in tới hết 14 ngày và lúc nộp).

| Nguồn | Cách làm | Ghi chú |
| --- | --- | --- |
| Bạn bè, người thân, đồng nghiệp có Android | Gửi link opt-in kèm lời nhắn cá nhân | Nhóm đáng tin nhất để giữ đủ 14 ngày |
| Cộng đồng game/indie Việt (nhóm Facebook, Discord, Zalo) và cộng đồng dev quốc tế (nhóm tester chéo) | Đăng lời mời ngắn, nêu rõ: thử 14 ngày, cần giữ app, góp ý | Có thể "đổi tester" lẫn nhau với dev khác |
| Cộng đồng người thích game cozy/puzzle | Mời thẳng người chơi thật | Phản hồi chất lượng nhất |

**Không dùng dịch vụ mua tester**: chúng có thể bị Google đánh là tương tác kém hoặc giả; trang Play ghi rõ có thể phải thử tiếp nếu "tester engagement" chưa đủ, và đơn xin Production hỏi về cách bạn tìm tester và phản hồi (xem mục 7). Đây là nhận định của người soạn (`[CHƯA KIỂM CHỨNG]` việc Google phát hiện).

### Cách mời kỹ thuật
1. Trong Play Console tạo track **Closed testing**; tạo **Google Group** (đề xuất, không giới hạn số người) hoặc danh sách email.
2. Tạo release, tải AAB lên, đặt ghi chú phát hành.
3. Gửi tester **link opt-in** (trang web), họ bấm "Become a tester" rồi **cài từ Google Play** bằng link trên điện thoại. Link có thể mất vài giờ mới hoạt động sau lần phát hành đầu.
4. Yêu cầu tester **không gỡ app** và **không thoát nhóm** trong suốt 14 ngày; mở app **ít nhất vài lần trong 14 ngày**.

Mẫu lời mời (ngắn):

> Chào bạn, mình đang thử kín game giải đố cozy "GraphNode Puzzle" trước khi lên Google Play. Cần bạn dùng điện thoại Android, bấm link [ĐIỀN], chọn "Become a tester", cài game từ Google Play và **giữ app cài đặt trong 14 ngày** (đừng thoát nhóm test), mở chơi vài lần mỗi tuần và điền form góp ý ngắn [ĐIỀN]. Cảm ơn bạn rất nhiều!

## 4. Checklist QA cho tester

**Cài đặt và khởi động**
- [ ] Cài từ link thử nghiệm không lỗi; mở app lần đầu vào được màn chơi (hoặc Home đơn giản).
- [ ] Hộp thoại đồng ý quảng cáo (UMP) hiện đúng nếu ở EEA/UK (chỉ tester ở các vùng đó); bấm "Từ chối" vẫn chơi bình thường.
- [ ] Xoay máy: màn khóa dọc.

**Chơi**
- [ ] Qua được màn 1–3 mà không cần hướng dẫn thêm (ghi: hiểu cách kéo node? uốn cạnh? ghim?).
- [ ] Kéo node mượt, không giật, không kéo nhầm node/dây.
- [ ] Thanh Độ khớp tăng giảm hợp lý; đủ ngưỡng thì tự cắt và ghép.
- [ ] Mảnh vải bay vào sản phẩm; sản phẩm hiện đầy đủ khi hết mảnh; sang màn kế được.
- [ ] Gợi ý (nếu có): xem quảng cáo thưởng được nhận phần thưởng; đóng quảng cáo sớm thì không nhận (đúng).
- [ ] Nút Đặt lại hoạt động.

**Lưu và độ ổn định**
- [ ] Thoát hẳn app (vuốt đóng) rồi mở lại: tiến trình còn nguyên.
- [ ] Thoát giữa lúc kéo, nhận cuộc gọi, tắt màn hình, chuyển app rồi quay lại: không crash, không kẹt thao tác kéo.
- [ ] Không crash, không treo; nếu có: ghi lại thao tác.
- [ ] Chơi liên tục ≥ 15 phút: máy không nóng bất thường, không tụt khung hình rõ.

**Quảng cáo**
- [ ] Quảng cáo chỉ xuất hiện khi chủ động bấm nút xem; không xuất hiện giữa màn hay lúc thoát.
- [ ] Nút đóng/nhận thưởng rõ; âm thanh không bị tắt luôn sau quảng cáo.

**Cài đặt và quyền riêng tư**
- [ ] Bật/tắt âm thanh, rung, giảm chuyển động có hiệu lực.
- [ ] Có link Chính sách riêng tư mở được; có nút đổi lựa chọn quảng cáo/đồng ý.
- [ ] Không có yêu cầu quyền lạ (vị trí, danh bạ, micro...).

**Thiết bị**
- [ ] Ghi: hãng/model, Android bao nhiêu, RAM, màn hình, có khía/camera đục lỗ không; chữ có bị cắt không.

## 5. Thu phản hồi

- **Google Form** (người dùng tạo) với câu hỏi ngắn: model máy và bản Android; thời gian chơi; số màn qua; chỗ hiểu sai/kẹt; mức độ thích (1–5); có crash/lỗi (kèm mô tả, ảnh chụp); có muốn chơi tiếp không; điều muốn đổi nhất; phần quảng cáo có chấp nhận được không.
- **Kênh trò chuyện** (nhóm Zalo/Telegram/Discord) để hỏi nhanh và nhắc tester.
- **Số liệu tự động trong Play Console:** crash/ANR (Android vitals), số người cài, giữ chân. Không cần SDK analytics để có các số này.
- **Nhật ký tổng hợp:** bảng tính ghi ngày, tester, vấn đề, mức độ, trạng thái. Mỗi vấn đề gắn mã để sau này ghi vào đơn Production ("đã sửa").
- Phản hồi về **hình mẫu/độ khó** thì đối chiếu với chỉ số đề xuất trong đặc tả: hơn 90% người thử qua màn 1–10 không cần hướng dẫn, mỗi màn 30–90 giây.

## 6. Mốc thời gian

Ngày dưới đây **chỉ là ví dụ** với "N0 = ngày mở closed test"; N0 thật phụ thuộc khi bản 1.0 sẵn sàng. Thời gian duyệt của Google không kiểm soát được.

| Mốc | Ngày (tương đối) | Việc | Người |
| --- | --- | --- | --- |
| Chuẩn bị | N0 − 7 đến N0 − 1 | App setup xong, AAB ký sẵn, form phản hồi, danh sách ≥ 20 người đồng ý | Người dùng |
| Mở thử kín | **N0** | Tải AAB lên closed track, gửi link cho tester; chờ Google duyệt bản đầu (vài giờ tới vài ngày) | Người dùng |
| Mốc ≥ 12 opt-in | N0 + 1…3 | Đếm số tester đã opt-in; mời thêm nếu < 14 | Người dùng |
| Tuần 1 | N0 + 1…7 | Thu phản hồi, sửa lỗi nghiêm trọng, phát bản vá lên **cùng closed track** | Claude sửa trong Unity; người dùng tải lên |
| Tuần 2 | N0 + 8…14 | Nhắc tester còn opt-in; thêm đợt phản hồi; chuẩn bị câu trả lời đơn | Cả hai |
| **Đủ 14 ngày liên tục** | **N0 + 14 trở đi** (theo trang Google: 12 tester đều phải opt-in liên tục 14 ngày; vì vậy mốc thực tế là 14 ngày sau khi tester thứ 12 opt-in, không phải sau ngày tải AAB; đây là suy luận từ câu chữ trang, `[CHƯA KIỂM CHỨNG]` cách Console đếm) | Kiểm tra ≥12 vẫn opt-in | Người dùng |
| Nộp đơn Production | N0 + 14 trở đi | **Apply for production** (mục 7) | Người dùng |
| Chờ duyệt | thường ≤ 7 ngày | Có thể lâu hơn | Google |
| Phát hành Production | sau khi được duyệt | Tải bản 1.0 lên Production, **staged rollout** (ví dụ 20% rồi 100%) | Người dùng |

Tổng: **tối thiểu ~3–4 tuần** từ lúc mở thử kín tới Production nếu mọi thứ suôn sẻ. Lưu ý đồng hồ 14 ngày bị **đặt lại** nếu số tester tụt dưới 12 `[CHƯA KIỂM CHỨNG chi tiết cách tính; một số bài viết cộng đồng báo bị reset; theo trang chính thức thì cần 12 người liên tục 14 ngày]`.

Nên có **bản vá nhỏ giữa kỳ**: được phép đăng bản mới lên cùng closed track mà không phá điều kiện; tester tự cập nhật.

## 7. Mẫu trả lời đơn "Apply for production"

Trang hướng dẫn ([14151465](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en), đã tra 2026-12-20) mô tả đơn gồm **ba phần**, nhưng **không in nguyên văn từng câu hỏi**: câu dưới đây là câu trả lời theo nội dung từng phần. Khi điền, đối chiếu đúng câu hỏi thật và chỉnh số liệu cho khớp; **chỉ ghi sự thật**.

### Phần 1. Về closed test
- *Mức độ dễ khi tuyển tester:* chọn mức thật (ví dụ "Somewhat easy").
- *Tester có dùng hết tính năng không?* "Testers played through the core loop: dragging graph nodes to match the outline, bending edges, cutting the fabric piece, assembling it into the product, using the rewarded-ad hint, saving/restoring progress, and the Settings (sound, haptics, reduced motion, privacy options). [ĐIỀN: số màn trung bình tester qua; những tính năng ít được dùng]."
- *Cách dùng có giống dự kiến ở Production không?* "Yes. Production behavior is the same as in the closed test build: free, rewarded ads only on player's request, local progress save, no accounts. Differences: [ĐIỀN: khác biệt, ví dụ ID quảng cáo thật thay cho ID test]."
- *Tóm tắt phản hồi và cách thu thập:* "We collected feedback through a Google Form and a group chat from [ĐIỀN: N] testers across [ĐIỀN: số] device models (Android [ĐIỀN: phiên bản]). Main findings: [ĐIỀN: 3–5 ý chính, ví dụ khó hiểu ở màn 3, chạm nhầm giữa node và dây, một lỗi crash ở máy X]. We also reviewed Android vitals in Play Console (crash/ANR rates: [ĐIỀN: số])."

### Phần 2. Về app
- *Đối tượng mục tiêu:* "Casual puzzle players aged 13 and over who enjoy relaxing, cozy games. Not designed for children under 13." (khớp quyết định ở `Content-Rating-and-Audience.md`; **sửa nếu bạn chọn phương án khác**.)
- *Giá trị cốt lõi:* "A calm puzzle where the player drags graph nodes so the outline matches a pattern, cuts the fabric piece, and sews pieces into finished products, in a pastel, cozy tailor-shop style. Works with one finger in portrait mode, saves progress locally, no account needed."
- *Số lượt cài dự kiến năm đầu:* chọn khoảng thật thận trọng (ví dụ "1–1,000" hoặc theo kế hoạch); **đừng thổi phồng**.

### Phần 3. Về mức sẵn sàng Production
- *Thay đổi đã làm theo closed test:* "We fixed [ĐIỀN: lỗi 1], improved [ĐIỀN: cải tiến 2, ví dụ vùng chạm node], clarified [ĐIỀN: hướng dẫn 3], and released [ĐIỀN: số] updates to the closed track."
- *Vì sao thấy sẵn sàng:* "After 14 days with [ĐIỀN: N] testers, crash-free sessions are [ĐIỀN: %]; ANR rate [ĐIỀN: %]; the store listing, privacy policy, Data safety form, content rating and ads declaration are completed; the build targets API 36, includes ARM64, passes 16 KB page-size checks, and is signed with Play App Signing."

> Quan trọng: Google nhắc đơn không phải kênh xử lý sự cố và **tài khoản đăng nhập thử** (nếu có) phải hoạt động cho người duyệt; game này không cần đăng nhập nên khai "App access: không hạn chế".

## 8. Rủi ro và cách giảm

| Rủi ro | Giảm |
| --- | --- |
| Tester bỏ giữa chừng, tụt dưới 12 | Tuyển 20, nhắc ở ngày 3, 7, 11 |
| Tester không cài từ Play mà tải nơi khác | Hướng dẫn rõ: dùng link opt-in và cài từ Play |
| Bản đầu bị duyệt chậm | Mở closed track sớm (không chờ hoàn thiện nội dung) |
| Lỗi nặng phát hiện muộn | Bản thử là bản tương đối hoàn chỉnh; vá giữa kỳ vẫn được |
| Quy định đổi (ví dụ ngưỡng 12) | Kiểm lại trang chính thức trước N0 và trước khi nộp |
| Đơn Production bị từ chối | Đọc lý do, sửa, tiếp tục thử kín nếu được yêu cầu; không nộp lại ngay mà không đổi gì |
