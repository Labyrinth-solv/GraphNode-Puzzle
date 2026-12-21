# Checklist phát hành Google Play 1.0

> Soạn 2026-12-20. Từ tạo app trên Play Console đến Production.
> **Ký hiệu người làm:**
> - 👤 **USER**: người dùng tự làm (cài SDK, đổi ProjectSettings, tạo tài khoản và khóa, thao tác trong Play Console, đăng tải).
> - 🤖 **CLAUDE-UNITY**: Claude làm được trong Unity/repo (mã, prefab, script Editor, test), **không** đổi ProjectSettings/Packages, **không** sửa tay `.unity/.prefab/.asset` (theo CLAUDE.md, dùng Unity/MCP).
> - 📝 **CLAUDE-DOC**: Claude soạn tài liệu/văn bản.
> - 🤝 **CẢ HAI**: Claude chuẩn bị, người dùng quyết định/đưa lên.
>
> Nguồn chính sách từng mục nằm trong các file cùng thư mục (`Play-Requirements.md`, `Privacy-Policy.md`, `Data-Safety.md`, `Content-Rating-and-Audience.md`, `Store-Listing.md`, `Closed-Test-Plan.md`).
> Phạm vi 1.0 (quyết định 2026-12-20): màn chơi + màn may + lưu tiến trình + Home đơn giản; quảng cáo thưởng; chưa có khách ở quầy; 7 sản phẩm cũ được thay bằng thiết kế mới.

## Giai đoạn 0. Quyết định cần chốt trước

- [ ] 👤 **Nhóm tuổi mục tiêu**: B (13+, đề xuất) hay C (gồm dưới 13). → `Content-Rating-and-Audience.md` mục 3.
- [ ] 👤 **SDK quảng cáo**: Google AdMob (giả định) hay SDK khác; đồng ý bằng UMP hay CMP khác.
- [ ] 👤 **Telemetry/crash ở 1.0**: không dùng / Crashlytics / Analytics. → `Data-Safety.md`.
- [ ] 👤 **Bundle id** `com.XGames.GraphNodePuzzle` giữ hay đổi sang chữ thường/tên khác **trước lần tải lên đầu tiên** (không đổi được sau đó).
- [ ] 👤 **Tên hiển thị trên store** và kiểm tra trùng tên/nhãn hiệu.
- [ ] 👤 **Giữ ARMv7 hay chỉ ARM64.**
- [ ] 👤 Nơi đăng trang chính sách riêng tư (ví dụ GitHub Pages / website).

## Giai đoạn 1. Tài khoản và Play Console

- [ ] 👤 Tạo tài khoản nhà phát triển cá nhân, trả phí 25 USD, qua xác minh danh tính. (Tài khoản cá nhân từ 18 tuổi.)
- [ ] 👤 **Xác minh thiết bị** bằng app Play Console trên điện thoại Android thật (Android 10+, không root).
- [ ] 👤 Kiểm tra trạng thái **Android developer verification** của tài khoản và app trong Play Console.
- [ ] 👤 Tạo app mới: tên, ngôn ngữ mặc định, loại Game, **Free**, khai các tuyên bố chính sách.
- [ ] 👤 Bật **Play App Signing** (mặc định khi dùng AAB).
- [ ] 👤 Tạo tài khoản **AdMob** (nếu dùng), tạo app và **ad unit thưởng** (ID test và ID thật), cấu hình thông điệp đồng ý (UMP). Cần cả `app-ads.txt` hay không: `[CHƯA KIỂM CHỨNG]`.

## Giai đoạn 2. Môi trường build và khóa ký

- [ ] 👤 Cài **Android Build Support** (OpenJDK, SDK, NDK) cho Unity 2022.3.62f3 và **SDK Platform 36 + build-tools**; ghi lại phiên bản. (`Play-Requirements.md` mục 8, việc 1.)
- [ ] 👤 Đặt **Target API Level = 36**; xác nhận Min API Level (hiện 22; đối chiếu yêu cầu của SDK quảng cáo).
- [ ] 👤 Đặt `bundleVersion` theo major.minor.patch (ví dụ `1.0.0`) và `AndroidBundleVersionCode` mỗi bản tải lên.
- [ ] 👤 Cấu hình **icon thích ứng** (adaptive icon) 432×432 và **tên app** trong Player Settings.
- [ ] 👤 Tạo **upload keystore**; sao lưu ở ít nhất hai nơi; **không commit**; ghi chú mật khẩu ở nơi an toàn.
- [ ] 🤖 CLAUDE-UNITY: viết **script build Android** (menu Editor/CI) bật `buildAppBundle`, IL2CPP, ARM64(+ARMv7), nhận đường dẫn và mật khẩu keystore qua biến môi trường (không đọc từ repo).
- [ ] 🤖 CLAUDE-UNITY: **bước kiểm tra trước build**: loại gói `com.coplaydev.unity-mcp` khỏi `manifest.json` của bản phát hành và làm hỏng build nếu assembly `MCPForUnity` xuất hiện (CLAUDE.md, mục Build và phát hành).
- [ ] 🤖 CLAUDE-UNITY: kiểm tra cấu hình **stripping** để UniTask và DOTween không bị cắt nhầm (đặc tả, mục Build); cấu hình `link.xml` nếu cần.

## Giai đoạn 3. Tính năng và nội dung cho 1.0 (trong Unity)

- [ ] 🤝 **7 sản phẩm thay thế**: Claude thiết kế theo hướng cozy (đã chốt trong art direction của dự án), người dùng duyệt từng sản phẩm rồi nhập qua pipeline (`Tools/WebV2`). Gỡ hết sprite/tên/dữ liệu của bộ cũ khỏi Assets, store listing và ảnh chụp.
  - 2026-12-21: đã duyệt (2026-12-20) và nhập vào Unity bằng `Tools/ProductsV1` (không qua `Tools/WebV2`); sprite/dữ liệu bộ cũ đã chuyển khỏi Assets ra `output/removed-colorpage-products/`. Còn: người dùng thử Play Mode; store listing và ảnh chụp dùng bộ mới.
- [ ] 🤖 CLAUDE-UNITY: **lớp `IAds`** sau interface, triển khai AdMob khi người dùng đã cài SDK; chỉ phát khi người chơi bấm; kiểm tra `CanRequestAds()`; thưởng gợi ý; xử lý lỗi/không có quảng cáo.
- [ ] 🤖 CLAUDE-UNITY: **luồng đồng ý UMP** khi mở app, nút "Quyền riêng tư và quảng cáo" trong Cài đặt (`ShowPrivacyOptionsForm`).
- [ ] 🤖 CLAUDE-UNITY: màn **Cài đặt** có: âm thanh, rung, giảm chuyển động, **link Chính sách riêng tư (bắt buộc có trong app)**, công tắc telemetry nếu có.
- [ ] 🤖 CLAUDE-UNITY: **lưu tiến trình** theo `ISaveService` (JSON, ghi nguyên tử, sao lưu); test EditMode.
- [ ] 🤖 CLAUDE-UNITY: Home đơn giản (sản phẩm đang làm / màn kế / cài đặt), không có khách ở quầy.
- [ ] 🤖 CLAUDE-UNITY: **chuỗi hiển thị qua bảng chuỗi**; thêm tiếng Anh nếu muốn bản listing EN.
- [ ] 🤖 CLAUDE-UNITY: **đổi font động sang atlas tĩnh có đủ tiếng Việt** (đặc tả mục Truy cập, ngôn ngữ).
- [ ] 🤖 CLAUDE-UNITY: telemetry qua `IAnalytics` nếu chọn (cần SDK do người dùng cài).
- [ ] 🤖 CLAUDE-UNITY: **Ghi log**: bản phát hành chỉ giữ cảnh báo/lỗi (`[Conditional]`).
- [ ] 🤖 CLAUDE-UNITY: chạy toàn bộ **test EditMode** và kiểm tra hàng loạt level; đọc kết quả trước khi báo xong (CLAUDE.md).
- [ ] 👤 **PlayMode và cảm giác chơi**: người dùng tự chơi thử (đã chốt: Claude chỉ chạy EditMode).
- [ ] 👤 **SDK quảng cáo**: cài Google Mobile Ads Unity plugin (+ UMP) qua cách người dùng chọn; kiểm tra manifest có `AD_ID`, minSdk, và các `.so` đạt 16 KB.

## Giai đoạn 4. QA trên thiết bị

- [ ] 👤 Build AAB bằng script ở giai đoạn 2; cài thử qua `bundletool`/internal testing.
- [ ] 👤 ≥ **3 máy Android** (đặc tả đề xuất 3 iOS + 3 Android; 1.0 chỉ Android), gồm ít nhất một máy ARM64 phổ thông và một máy cũ/ARMv7 nếu có.
- [ ] 👤 **60 fps** khi kéo trên máy ARM64 chủ lực (đặc tả mục Hiệu năng). Ghi kết quả đo vào đặc tả nếu có thay đổi.
- [ ] 👤 Kiểm tra **16 KB**: `zipalign -v -c -P 16 4` hoặc `bundletool dump config` (xem `Play-Requirements.md` mục 4); nếu có máy hoặc emulator 16 KB thì chạy thật.
- [ ] 👤 Kiểm tra quảng cáo: ad ID test, vùng EEA giả lập bằng `ConsentDebugSettings`, chặn mạng, từ chối đồng ý.
- [ ] 👤 Không còn cảnh báo trong Console; không gói MCP trong bản phát hành.

## Giai đoạn 5. Hồ sơ cửa hàng và App content

- [ ] 🤝 **Đăng chính sách riêng tư**: người dùng điền `[ĐIỀN]` trong `Privacy-Policy.md`, đưa lên URL công khai (không PDF).
- [ ] 👤 Điền **Data safety** theo `Data-Safety.md` (đúng cấu hình đã chốt).
- [ ] 👤 Khai **Ads: Có**; khai **Advertising ID**.
- [ ] 👤 Khai **App access** (không cần đăng nhập).
- [ ] 👤 Điền **Target audience** và **Content rating (IARC)** theo `Content-Rating-and-Audience.md`.
- [ ] 👤 Các mục App content khác theo giao diện Console (tài chính, sức khỏe, tin tức…): chọn "không áp dụng" nếu đúng `[CHƯA KIỂM CHỨNG]` danh mục hiện hành.
- [ ] 📝 CLAUDE-DOC: văn bản listing VI/EN (`Store-Listing.md`).
- [ ] 🤝 **Ảnh store** (icon, feature graphic, 6–8 ảnh dọc): người dùng chụp từ build có sản phẩm mới; Claude có thể viết script chụp màn hình Game view 1080×1920 qua Unity nếu được yêu cầu.
- [ ] 👤 Nhập **email liên hệ**, website, link chính sách.
- [ ] 👤 Chọn **danh mục** (Puzzle) và quốc gia phân phối.

## Giai đoạn 6. Thử kín (14 ngày)

Chi tiết trong `Closed-Test-Plan.md`.

- [ ] 👤 Tạo track **Closed testing**, Google Group/danh sách email, tải AAB đã ký.
- [ ] 👤 Mời **16–20 tester**; ≥12 opt-in; tester giữ opt-in **14 ngày liên tục**.
- [ ] 👤 Dựng Google Form phản hồi.
- [ ] 🤖 CLAUDE-UNITY: sửa lỗi nghiêm trọng từ phản hồi; phát bản vá (người dùng tải lên cùng closed track).
- [ ] 📝 CLAUDE-DOC: tóm tắt phản hồi để điền đơn xin Production.
- [ ] 👤 Theo dõi **Android vitals**: crash/ANR.

## Giai đoạn 7. Xin Production và phát hành

- [ ] 👤 Kiểm lại số tester còn opt-in (≥12) và đủ 14 ngày liên tục.
- [ ] 👤 Nộp **Apply for production** (3 phần; mẫu ở `Closed-Test-Plan.md` mục 7).
- [ ] 👤 Chờ duyệt (thường ≤ 7 ngày, có thể lâu hơn).
- [ ] 👤 Sau khi được duyệt: tạo release Production, tải AAB 1.0 (version code cao hơn bản thử), **staged rollout** (ví dụ 20%).
- [ ] 👤 Review nội dung/chính sách trong Play Console (Policy status) và chờ duyệt ứng dụng (có thể vài ngày).
- [ ] 👤 Theo dõi crash/ANR, đánh giá, doanh thu quảng cáo; tăng lên 100% nếu ổn.

## Giai đoạn 8. Sau phát hành

- [ ] 📝 CLAUDE-DOC: cập nhật đặc tả (mục Build và phát hành, Telemetry, "Cần chốt") theo quyết định thật.
- [ ] 🤖 CLAUDE-UNITY: sửa lỗi người chơi báo; chuẩn bị 1.0.1.
- [ ] 👤 Cập nhật Data safety và chính sách riêng tư mỗi khi đổi SDK hoặc dữ liệu thu.
- [ ] 👤 Nhớ **upload key** và `app-ads.txt` (nếu dùng); kiểm tra lại yêu cầu target API hằng năm (Google nâng target mỗi năm quanh 31/08).

## Việc chặn đường (thứ tự phụ thuộc)

1. Chốt nhóm tuổi + SDK quảng cáo → quyết định form Data safety và mã quảng cáo.
2. Cài SDK Android 36 + keystore → mới build được AAB.
3. 7 sản phẩm mới + Home đơn giản + quảng cáo thưởng + Cài đặt → mới có bản 1.0 để thử kín.
4. App setup Console hoàn tất → mới mở closed test.
5. Closed test 14 ngày → mới xin Production.
