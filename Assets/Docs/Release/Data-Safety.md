# Form An toàn dữ liệu (Data safety): câu trả lời gợi ý

> Soạn 2026-12-20. **Chỉ là gợi ý**: nhà phát triển chịu trách nhiệm khai đúng, kể cả dữ liệu do SDK bên thứ ba thu thập. Khi cài SDK thật phải đối chiếu lại với trang công bố của chính SDK đó ở đúng phiên bản.
> **Cấu hình giả định (xem `Privacy-Policy.md`):** game miễn phí; quảng cáo thưởng bằng Google AdMob (giả định, chưa chọn SDK) kèm Google UMP; lưu tiến trình cục bộ; không có tài khoản; không có máy chủ của nhà phát triển; telemetry/báo lỗi **chưa chọn**; đối tượng **13+**, không nhắm trẻ em dưới 13 (xem `Content-Rating-and-Audience.md`).

## 1. Nguồn và cách form hoạt động (đã tra 2026-12-20)

Nguồn: [Provide information for Google Play's Data safety section](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en) (mục lịch sử thay đổi trên trang: mới nhất 05/12/2023).

- Mọi app đã đăng đều phải điền form, kể cả app không thu dữ liệu; **bắt buộc có link chính sách riêng tư**.
- **Thu thập (collected)** = dữ liệu rời khỏi thiết bị, kể cả do SDK gửi đi. Dữ liệu chỉ xử lý trên máy thì không phải khai. Tiến trình lưu cục bộ của game **không phải khai**.
- **Chia sẻ (shared)** = chuyển cho bên thứ ba. Nhà cung cấp chỉ xử lý thay bạn không tính là chia sẻ; dùng dữ liệu để dựng hồ sơ quảng cáo thì tính là chia sẻ.
- Mỗi loại dữ liệu phải khai: thu thập hay chia sẻ, **bắt buộc hay tùy chọn**, mục đích (chức năng app, phân tích, quảng cáo hoặc tiếp thị, chống gian lận/bảo mật, cá nhân hóa…), có xử lý tạm thời (ephemeral) không.
- Phần bảo mật: dữ liệu có được mã hóa khi truyền không (theo chuẩn TLS/HTTPS); có cung cấp cách yêu cầu xóa dữ liệu không.
- Huy hiệu tùy chọn: "Committed to follow the Play Families Policy" (chỉ khi có trẻ em trong đối tượng), đánh giá bảo mật độc lập, UPI.

## 2. Cấu hình A (đề xuất cho 1.0): chỉ AdMob, chưa có telemetry

### 2.1 Dữ liệu SDK quảng cáo thu thập

Theo [Google Mobile Ads SDK: Play data disclosure](https://developers.google.com/admob/android/privacy/play-data-disclosure) (đã tra 2026-12-20; trang mô tả bản "Legacy" 25.6.0): SDK tự động **thu thập và chia sẻ** bốn nhóm, cho "quảng cáo, phân tích, chống gian lận".

| Nhóm của form | Loại dữ liệu trong form | Thu thập | Chia sẻ | Bắt buộc/tùy chọn (đề xuất) | Mục đích cần tick |
| --- | --- | --- | --- | --- | --- |
| Vị trí | **Approximate location** (IP dùng ước lượng vị trí; trang Data safety nói IP suy ra vị trí phải khai) | Có | Có | Bắt buộc | Advertising or marketing; Analytics; Fraud prevention, security |
| Hoạt động trong app | **App interactions** (mở app, chạm, xem video) | Có | Có | Bắt buộc | Advertising or marketing; Analytics; Fraud prevention |
| Thông tin và hiệu năng app | **Diagnostics** (thời gian khởi động, treo máy, năng lượng) và **Crash logs** | Có | Có | Bắt buộc | Analytics; Fraud prevention |
| Thiết bị hoặc ID khác | **Device or other IDs** (mã quảng cáo Android, App Set ID) | Có | Có | Bắt buộc, xem ghi chú | Advertising or marketing; Analytics; Fraud prevention |

Ghi chú:
- **Bắt buộc hay tùy chọn là phán đoán của người soạn.** Người chơi không thể tắt SDK riêng lẻ trừ khi bạn chỉ khởi tạo SDK sau khi họ chủ động bấm xem quảng cáo thưởng hoặc sau khi họ chấp nhận ở UMP. Chọn "Bắt buộc" là cách khai thận trọng. Nếu chủ động thiết kế khởi tạo có điều kiện, cân nhắc "Tùy chọn" nhưng phải đảm bảo SDK thực sự không chạy trước đó. `[CHƯA KIỂM CHỨNG]` cách Play Console xét.
- Mã quảng cáo có thể loại bằng manifest, và người dùng có thể xóa/đặt lại trong Android; Limited Ads cũng tắt việc gửi mã (theo trang Google ở trên). Nhưng trừ khi dự án chủ động bỏ, vẫn khai là thu thập.
- Không khai loại không áp dụng: Name, Email, Phone, Precise location, Contacts, Photos, Financial info, Health, Messages, Web browsing... (game không thu).
- Khai báo **"Advertising ID"** (mục riêng trong Play Console, App content): bản Android 13 (API 33) trở lên phải có quyền `com.google.android.gms.permission.AD_ID` trong manifest; SDK Google Mobile Ads thường tự thêm qua manifest merge ([nguồn: AdMob Unity privacy](https://developers.google.com/admob/unity/privacy), đã tra 2026-12-20). Nếu game dùng mã quảng cáo cho quảng cáo, khai "Có". Nếu cố ý bỏ quyền (xóa khỏi manifest) thì khai "Không" và mã quảng cáo sẽ trả về chuỗi 0; nhưng làm vậy giảm doanh thu quảng cáo và nên hỏi lại người dùng trước. Câu hỏi chi tiết của mục Advertising ID: `[CHƯA KIỂM CHỨNG]`.

### 2.2 Câu trả lời các câu hỏi chung

| Câu hỏi của form | Trả lời gợi ý | Lý do |
| --- | --- | --- |
| App có thu thập hoặc chia sẻ loại dữ liệu bắt buộc nào không? | **Có** | Do SDK quảng cáo |
| Mọi dữ liệu người dùng có được mã hóa khi truyền không? | **Có** | Trang AdMob ghi dữ liệu mã hóa khi truyền bằng TLS. Chỉ trả lời "Có" khi **mọi** dữ liệu app và SDK gửi đều mã hóa (không dùng HTTP trần) |
| App có cho người dùng yêu cầu xóa dữ liệu không? | **Không** (hoặc tương đương) | Game không giữ dữ liệu trên máy chủ riêng, không có tài khoản; dữ liệu cục bộ xóa bằng gỡ app. Dữ liệu ở Google do Google quản lý. `[CHƯA KIỂM CHỨNG]` cách form xử lý trường hợp "không giữ dữ liệu phía nhà phát triển" |
| Đã tuân thủ chính sách Families? | **Không tick** huy hiệu Families | Đối tượng không phải trẻ em |
| Dữ liệu thu thập có được xử lý tạm thời (ephemeral) không? | **Không** | SDK gửi dữ liệu đi để dùng cho quảng cáo |
| Link chính sách riêng tư | URL công khai từ `Privacy-Policy.md` | Bắt buộc |

### 2.3 Phần "không khai"

Tiến trình, cài đặt, màn đã qua, sản phẩm đã ghép: **chỉ lưu cục bộ, không rời máy**, nên không phải khai (đã tra: trang Data safety loại trừ dữ liệu chỉ xử lý trên thiết bị).

## 3. Thay đổi khi thêm Firebase Crashlytics (cấu hình B)

Nguồn: [Firebase: Prepare for Play data disclosure](https://firebase.google.com/docs/android/play-data-disclosure) (đã tra 2026-12-20; mới đọc phần Crashlytics trong 39,9 nghìn ký tự đầu của trang).

Crashlytics tự thu thập: stack trace; trạng thái app liên quan; thông tin thiết bị liên quan tại thời điểm lỗi; **Crashlytics installation UUID** (đếm người dùng bị ảnh hưởng). Tùy cách dùng còn có: khóa tùy chỉnh, log, user ID tự đặt, sự kiện non-fatal. Mục đích ghi: bật báo cáo và quản lý crash. Firebase nói dữ liệu mã hóa khi truyền bằng HTTPS và có cơ chế xóa dữ liệu người dùng cuối.

| Thay đổi so với cấu hình A | Chi tiết |
| --- | --- |
| **Crash logs** | Đã khai ở AdMob; thêm mục đích **Analytics** (nếu chưa) và ghi nhận thu thập bởi Crashlytics. Không thêm loại mới |
| **Diagnostics** | Cùng loại, thêm dữ liệu thiết bị khi lỗi |
| **Device or other IDs** | **Firebase installation ID** (đã tra: trang Data safety liệt kê Firebase installation ID thuộc "Device or other IDs") |
| Chia sẻ | Firebase nói không chuyển cho bên thứ ba ngoài bên xử lý phụ và theo hướng dẫn của bạn, nên thường khai **thu thập, không chia sẻ** cho phần Crashlytics. `[CHƯA KIỂM CHỨNG]` điều này theo cách Play xét |
| Chính sách riêng tư | Bật phương án B ở mục 5 của `Privacy-Policy.md` |
| Điều khiển người dùng | Nên có công tắc tắt (đặc tả đã yêu cầu "công tắc đồng ý theo quy định") |
| 16 KB | SDK Firebase cho Unity có thư viện native: kiểm tra căn 16 KB (xem `Play-Requirements.md`) |

## 4. Thay đổi khi thêm Google Analytics / Firebase Analytics (cấu hình C)

- Trang Firebase không liệt kê loại dữ liệu của Analytics mà dẫn sang [Prepare for Google Play's data disclosure requirements (Analytics)](https://support.google.com/analytics/answer/11582702). Trang này **chưa đọc**: mọi nội dung dưới đây là kỳ vọng chung, `[CHƯA KIỂM CHỨNG]`.
- Kỳ vọng: **App interactions** (sự kiện đặt tên như `level_start`, `level_complete`), **Device or other IDs** (app instance ID; mã quảng cáo nếu bật), **Diagnostics**, có thể **Approximate location** (IP), mục đích Analytics; có thể tick "chia sẻ" nếu bật chia sẻ dữ liệu với Google cho mục đích quảng cáo/tín hiệu Google.
- Đặc tả mục Telemetry: sự kiện gồm `level_start`, `level_complete`, `pin_fill`, `edge_snap`, `touch_cancel`, `verify_fail`, `level_abandon`, **không thu dữ liệu cá nhân**; chỉ là App interactions ẩn danh.
- Gợi ý để giữ form gọn: ở 1.0 không dùng Analytics riêng, chỉ dùng Crashlytics hoặc số liệu của Play Console (Android vitals, ANR, crash) vốn không cần SDK. Quyết định của người dùng.

## 5. Bảng tóm tắt theo cấu hình

| Loại dữ liệu | A: chỉ AdMob | B: + Crashlytics | C: + Analytics |
| --- | --- | --- | --- |
| Approximate location | thu thập + chia sẻ | như A | như A (có thể thêm) |
| App interactions | thu thập + chia sẻ | như A | thêm mục đích Analytics (sự kiện riêng) |
| Crash logs | thu thập + chia sẻ | + thu thập (Crashlytics) | như B |
| Diagnostics | thu thập + chia sẻ | + dữ liệu thiết bị khi lỗi | như B |
| Device or other IDs | AAID, App Set ID | + Firebase installation ID | + app instance ID |
| Mã hóa khi truyền | Có | Có | Có |
| Chính sách riêng tư | mục 5 = phương án A | phương án B | phương án B |

## 6. Các khai báo khác trong "App content" của Play Console

Danh mục có thể thay đổi, đối chiếu giao diện Console khi điền `[CHƯA KIỂM CHỨNG]`:

- **Chính sách riêng tư**: URL (từ `Privacy-Policy.md`).
- **Quảng cáo (Ads)**: **Có**. Trang chính sách quảng cáo nói quảng cáo thưởng do người dùng chủ động chọn được loại khỏi quy tắc quảng cáo toàn màn hình bất ngờ; không được ép bấm quảng cáo, nút đóng giả, hay chèn quảng cáo vào hành động Home/thoát (đã tra: [Ads policy](https://support.google.com/googleplay/android-developer/answer/9857753?hl=en), 2026-12-20). Hạ tầng game: chỉ phát quảng cáo thưởng khi người chơi bấm nút, **không** chèn quảng cáo lúc vào màn hay thoát.
- **Quyền truy cập app (App access)**: không cần đăng nhập, mọi chức năng mở sẵn.
- **Đối tượng và nội dung**, **Xếp hạng nội dung**: xem `Content-Rating-and-Audience.md`.
- **Xóa tài khoản**: không áp dụng vì không có tài khoản.
- Các mục dành riêng cho tài chính, sức khỏe, tin tức, VPN, chính phủ…: **không áp dụng** (game giải đố).

## 7. Điểm không chắc chắn

1. Bắt buộc/tùy chọn của từng loại dữ liệu (mục 2.1) là phán đoán.
2. Cách khai "yêu cầu xóa dữ liệu" khi không có dữ liệu phía nhà phát triển.
3. Chưa đọc trang Analytics; chưa đối chiếu danh sách dữ liệu của SDK AdMob **Unity plugin** bản sẽ cài (trang đã đọc là bản Android SDK).
4. Nếu SDK quảng cáo thực tế khác AdMob, phải làm lại toàn bộ mục 2.
