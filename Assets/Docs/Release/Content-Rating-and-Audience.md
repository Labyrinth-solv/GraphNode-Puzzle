# Xếp hạng nội dung (IARC) và nhóm tuổi mục tiêu

> Soạn 2026-12-20. Hai khai báo này **độc lập** trong Play Console: *xếp hạng nội dung* mô tả game chứa gì (do IARC chấm theo bảng câu hỏi); *đối tượng mục tiêu* là nhóm tuổi bạn nhắm tới (quyết định chính sách áp dụng). Game rất hiền (không bạo lực) nên xếp hạng sẽ thấp, **nhưng điều đó không làm game thành "không dành cho trẻ em"**.
> **Quyết định ở mục 3 là của người dùng**, có hệ quả về quảng cáo và SDK.

## 1. Xếp hạng nội dung IARC

**Nguồn (đã tra 2026-12-20):** [Content ratings (IARC)](https://support.google.com/googleplay/android-developer/answer/9859655?hl=en).

- Mọi app mới đều phải điền bảng câu hỏi; phải làm lại nếu nội dung đổi làm thay đổi câu trả lời. Khai sai có thể dẫn tới gỡ hoặc đình chỉ app. App không có xếp hạng có thể bị gỡ khỏi Play.
- Các bước: nhập email nhận thư IARC, chọn loại (game), trả lời, nộp. Cơ quan xếp hạng hiển thị theo vùng: ESRB (châu Mỹ), PEGI (châu Âu, Trung Đông), USK (Đức), ACB (Úc), ClassInd (Brazil), GRAC (Hàn Quốc), IARC Generic (nơi còn lại).
- **Trang trên không liệt kê từng câu hỏi** của bảng; danh sách dưới đây là **dự đoán theo cấu trúc IARC thường gặp, `[CHƯA KIỂM CHỨNG]`**, phải đối chiếu khi điền.

### Câu trả lời gợi ý (dựa trên game hiện tại)

| Chủ đề thường gặp trong bảng | Trả lời gợi ý | Căn cứ trong game |
| --- | --- | --- |
| Loại | Game (giải đố) | Kéo node, cắt vải, ghép sản phẩm |
| Bạo lực (kể cả hoạt hình, hư cấu) | Không | "Cắt" chỉ là cắt vải, không có thương tích; không có thua |
| Máu me, hình ảnh ghê rợn | Không | |
| Nội dung tình dục, khỏa thân | Không | |
| Ngôn ngữ thô tục | Không | |
| Rượu bia, thuốc lá, ma túy | Không | |
| Cờ bạc (thật hoặc mô phỏng) | Không | Không có vòng quay, hộp quà, cược |
| Đe dọa, sợ hãi | Không | Phong cách cozy |
| Người dùng tương tác/trao đổi với nhau | Không | Không có chat, mạng xã hội, bảng xếp hạng ở 1.0 |
| Chia sẻ vị trí | Không | Không có |
| Mua hàng trong app bằng tiền thật | Không | 1.0 không có IAP; quảng cáo thưởng không phải mua hàng |
| Quảng cáo | Có (khai ở mục Ads) | Quảng cáo thưởng |
| Nội dung do người dùng tạo/ chia sẻ ra ngoài | Không | |

### Kết quả kỳ vọng (không phải cam kết)

ESRB **Everyone**, PEGI **3**, USK **0**, IARC chung **3+**. Rating ra sao phụ thuộc câu trả lời thật; đừng quảng bá "phù hợp trẻ nhỏ" dựa trên con số này (xem mục 3).

## 2. Chính sách liên quan đến trẻ em (đã tra 2026-12-20)

**Nguồn:** [Families policy](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en) · [Target audience and content](https://support.google.com/googleplay/android-developer/answer/9867159?hl=en) · [Families Self-Certified Ads SDK Policy](https://support.google.com/googleplay/android-developer/answer/12918983) · [Participate in the Families Ads Program (danh sách SDK)](https://support.google.com/googleplay/android-developer/answer/9283445).

- Các nhóm tuổi chọn được: **5 trở xuống, 6–8, 9–12, 13–15, 16–17, 18+**. Nhóm 5-, 6–8 và 9–12 được coi là gồm trẻ em ở hầu hết khu vực; nhóm 13–15 và 16–17 "có thể bị coi là gồm trẻ em ở một số khu vực".
- Chọn nhiều nhóm chỉ được nếu app **thực sự phù hợp** cho cả các nhóm đó.
- App "thiết kế chủ yếu cho trẻ dưới 13" hoặc "thiết kế cho mọi người, kể cả trẻ em" phải tuân thủ chính sách Families; vi phạm có thể bị gỡ hoặc đình chỉ. App không dành cho trẻ em chỉ cần chính sách chung.
- **Hình thức cũng bị xét:** Google có thể từ chối app có quảng bá "hướng trẻ em" (nhân vật nhỏ tuổi, ngôn từ trẻ con) dù khai đối tượng khác. Phong cách cozy, pastel, đồ vật dễ thương **có thể làm người duyệt nghi ngờ**.
- Quảng cáo cho trẻ em hoặc người dùng không rõ tuổi: chỉ dùng **SDK quảng cáo đã tự chứng nhận Families**; không quảng cáo theo sở thích/remarketing; quảng cáo phải phù hợp trẻ; **không gửi mã quảng cáo (AAID)** và các mã thiết bị khác từ trẻ em; quảng cáo thưởng/có chọn phải đóng được sau 5 giây; không "ad wall"; một vị trí quảng cáo mỗi trang. App có cả trẻ em lẫn người lớn (mixed audience) phải dùng **màn hỏi tuổi trung tính** (ví dụ nhập ngày sinh tự do, không đặt sẵn tuổi) để quảng cáo cho trẻ là không cá nhân hóa.
- **Google AdMob nằm trong danh sách đã chứng nhận** (`com.google.android.gms:play-services-ads`, từ 19.0.0 trở lên). Các trang trên ghi chương trình chứng nhận đang nhận đơn. **Firebase Analytics và Crashlytics không được nhắc** trong danh sách SDK quảng cáo; trang Families chính đã đọc không nói về SDK phân tích. Vì vậy chưa biết chúng có hợp lệ cho app trẻ em hay không `[CHƯA KIỂM CHỨNG]`: phải đọc thêm trang Families trước khi dùng nếu chọn phương án C dưới đây.
- Tuân thủ COPPA và GDPR được yêu cầu; trang Families khuyên hỏi cố vấn pháp lý.
- Review nhóm đối tượng có thể mất đến 7 ngày hoặc hơn.

## 3. Phân tích chọn nhóm tuổi

### Bối cảnh

- Game cozy, pastel, may vá: **dễ hút trẻ em** dù cơ chế (kéo node, tối ưu viền ngoài) cần tư duy hình học.
- Doanh thu 1.0 đến từ **quảng cáo thưởng**, nên lựa chọn nhóm tuổi quyết định loại quảng cáo chạy được.
- Tài khoản cá nhân mới: bước duyệt ban đầu và xin Production sẽ soi kỹ.

### Ba phương án

| | **A. Chỉ 18+** | **B. 13+ (13–15, 16–17, 18+)** | **C. Gồm dưới 13 (ví dụ 9–12 trở lên, hoặc mixed audience)** |
| --- | --- | --- | --- |
| Chính sách áp dụng | Chính sách chung | Chính sách chung; vài khu vực có thể coi 13–15 là trẻ em | **Families policy đầy đủ** |
| Quảng cáo | AdMob bình thường, cá nhân hóa được | AdMob bình thường; UMP xử lý đồng ý ở EEA/UK | Chỉ SDK **chứng nhận Families** (AdMob có); **không cá nhân hóa**, không AAID từ trẻ em; quảng cáo thưởng đóng được sau 5 giây; **màn hỏi tuổi trung tính** nếu mixed |
| SDK khác (analytics, crash) | Tự do | Tự do | Phải rà từng SDK; Firebase Analytics/Crashlytics chưa rõ |
| Doanh thu quảng cáo | Cao nhất | Cao | Thấp hơn rõ (không cá nhân hóa) `[CHƯA KIỂM CHỨNG]` mức giảm |
| Rủi ro bị từ chối | **Cao**: khai 18+ cho game cozy dễ bị coi là sai thực tế, cộng nguy cơ bị soi "marketing hướng trẻ em" | **Trung bình-thấp** nếu nội dung và marketing đúng như khai | Thấp về "khai sai", nhưng nhiều ràng buộc kỹ thuật hơn, rủi ro vi phạm vô tình cao hơn |
| Nghĩa vụ khác | Hầu như không | Quyền riêng tư theo GDPR | COPPA/GDPR-K, huy hiệu Families trong Data safety, chính sách riêng tư viết lại |
| Hợp với hiện trạng dự án | Không thật | **Có** | Cần thêm màn hỏi tuổi, đổi luồng quảng cáo, rà SDK |

### Đề xuất an toàn: **phương án B (13+)**, kèm điều kiện

1. Chọn nhóm **13–15, 16–17, 18+**, **không** chọn nhóm dưới 13.
2. **Hình thức và marketing nhất quán với khai báo**: ảnh cửa hàng và icon không dùng nhân vật trẻ con, không viết "cho bé", "kids", "trẻ em", không dùng giọng điệu trẻ thơ; đừng nêu xếp hạng PEGI 3 như điểm bán cho trẻ nhỏ. (Chính sách ghi rõ Google có thể từ chối khi quảng bá hướng trẻ em.)
3. **Không thu thập dữ liệu tự nguyện** của người chơi (đã đúng: không tài khoản, không chat).
4. Quảng cáo thưởng: chỉ phát khi người chơi chủ động bấm; hộp thoại đồng ý UMP ở EEA/UK/Thụy Sĩ (xem nguồn UMP bên dưới).
5. Chính sách riêng tư ghi "không hướng tới trẻ em dưới 13" (đúng bản nháp hiện tại).
6. **Kế hoạch dự phòng (C):** nếu Google từ chối vì "hấp dẫn trẻ em", chuyển sang **mixed audience**: thêm màn hỏi tuổi trung tính, đặt thẻ xử lý trẻ em của AdMob (**Tag for age treatment**, giá trị "child"; thẻ TFCD và TFUA cũ đã deprecated; nguồn: [AdMob: tag for child-directed treatment](https://support.google.com/admob/answer/6223431), đã tra 2026-12-20), tắt analytics không được xác nhận, cập nhật Data safety và chính sách riêng tư. Việc này sửa code `IAds` ở sau giao diện nên không lan rộng.

**Vì sao không chọn A:** khai 18+ để né Families là khai không đúng thực tế, bị phát hiện qua ảnh store/nội dung, và Google nêu rõ có thể từ chối khi marketing thiên về trẻ em.
**Vì sao chưa chọn C:** C là lựa chọn đúng nếu chủ ý làm cho trẻ em. 1.0 dựa vào quảng cáo cá nhân hóa tương đối, đội nhỏ, chưa rà SDK analytics; C làm tăng việc và giảm doanh thu mà chưa cần thiết.

> Đề xuất là của người soạn; không phải tư vấn pháp lý. **Người dùng quyết định**; nếu chọn C thì báo để cập nhật lại `Privacy-Policy.md` và `Data-Safety.md`.

## 4. Đồng ý quảng cáo ở EEA/UK (liên quan nhóm tuổi 13–15)

- Từ 16/01/2024 Google yêu cầu **CMP được Google chứng nhận (tích hợp TCF)** để phát quảng cáo cá nhân hóa tại EEA, Anh, Thụy Sĩ; nếu không chỉ phát được "Limited Ads". Nguồn: [Google consent management requirements](https://support.google.com/admob/answer/13554116) (kết quả tìm kiếm, đã tra 2026-12-20; **trang đầy đủ chưa đọc**, `[CHƯA KIỂM CHỨNG]` hiện trạng sau 2024).
- Có thể dùng **Google UMP SDK** (bản kèm plugin AdMob Unity) hoặc CMP chứng nhận khác. API C# (đã tra [AdMob Unity: privacy](https://developers.google.com/admob/unity/privacy), 2026-12-20): `ConsentInformation.Update(...)` mỗi lần mở app, `ConsentForm.LoadAndShowConsentFormIfRequired(...)`, kiểm tra `ConsentInformation.CanRequestAds()` trước khi tải quảng cáo, và `ConsentForm.ShowPrivacyOptionsForm(...)` cho nút trong Cài đặt.
- Cần cấu hình thông điệp đồng ý trong tài khoản AdMob (người dùng làm); trong trạng thái `NotRequired` có thể do tài khoản AdMob chưa duyệt hoặc chưa phát hành thông điệp.

## 5. Việc tiếp theo

| Việc | Ai làm |
| --- | --- |
| Quyết định nhóm tuổi (B hay C) | Người dùng |
| Điền bảng IARC, đối tượng, xếp hạng trong Play Console | Người dùng (Claude chuẩn bị câu trả lời ở trên) |
| Thiết kế ảnh store phù hợp khai báo (xem `Store-Listing.md`) | Claude gợi ý nội dung, người dùng/hoạ sĩ làm ảnh |
| Lớp `IAds` và luồng đồng ý UMP, màn Cài đặt có link riêng tư | Claude (Unity), sau khi người dùng cài SDK |
