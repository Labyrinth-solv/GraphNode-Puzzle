# Yêu cầu kỹ thuật Google Play cho GraphNode Puzzle 1.0

> Ngày soạn và ngày tra nguồn: **2026-12-20**. Trang Play Console Help hầu như không hiện ngày cập nhật (chân trang chỉ ghi "©2026 Google"), nên "ngày tra" dưới đây là ngày đọc trang, không phải ngày Google sửa trang.
> Tài liệu này chỉ **ghi nhận hiện trạng và việc cần làm**. Không thay đổi ProjectSettings, Packages hay cài module nào; mọi việc đó là của người dùng (xem mục 8).

**Quy ước độ chắc chắn:** `[ĐÃ TRA]` = đọc trực tiếp trang chính thức trong phiên này. `[CHƯA KIỂM CHỨNG]` = không tìm được nguồn chính thức hoặc chưa đọc; phải đối chiếu lại trước khi tin.

## 1. Bảng tóm tắt

| Mục | Yêu cầu hiện hành | Hiện trạng dự án | Cần làm |
| --- | --- | --- | --- |
| Target API (app mới) | Android 16, **API 36** trở lên | `AndroidTargetSdkVersion: 0` (tự chọn bản SDK cao nhất đang cài) | Người dùng cài SDK Platform 36 và đặt target = 36 |
| Định dạng nộp | AAB (xem 3) | Chưa xác nhận cờ Build App Bundle | Bật khi build; Claude có thể viết script build |
| 64-bit | Có `arm64-v8a` đi kèm mọi ABI 32-bit | ARMv7 + ARM64, IL2CPP | Đã đạt |
| 16 KB page size | App có mã native phải hỗ trợ 16 KB (xem 4 về ngày hiệu lực) | Unity 2022.3.62f3 nằm trong dải hỗ trợ; SDK quảng cáo chưa cài | Kiểm tra bản AAB cuối bằng `zipalign -P 16` |
| Play App Signing | Bắt buộc với app mới dùng AAB; ký upload bằng upload key | Chưa có keystore (`androidUseCustomKeystore: 0`) | Người dùng tạo upload keystore và giữ kín |
| Unity | 2022.3.62f1 trở lên hỗ trợ API 36; 2022.3.56f1 trở lên hỗ trợ 16 KB | 2022.3.62f3 | Đủ điều kiện về phiên bản (còn thiếu SDK, xem 6) |
| Tài khoản cá nhân mới | Xác minh danh tính và thiết bị, thử kín ≥12 người/14 ngày | Chưa làm | Xem `Closed-Test-Plan.md` |

## 2. Target API level

- **Yêu cầu `[ĐÃ TRA 2026-12-20]`:** từ 31/08/2026, **app mới và bản cập nhật** phải nhắm Android 16 (API 36) trở lên. App hiện có phải nhắm tối thiểu Android 15 (API 35) để còn hiển thị với người dùng mới trên máy Android đời mới. Có thể xin gia hạn đến 01/11/2026, nhưng chỉ áp dụng cho app đã có sẵn.
  - Nguồn: [Target API level requirements for Google Play apps](https://support.google.com/googleplay/android-developer/answer/11926878?hl=en) · [developer.android.com: target-sdk](https://developer.android.com/google/play/requirements/target-sdk).
- **Lưu ý ngày:** cả hai trang vẫn viết các mốc 31/08/2026 và 01/11/2026 như còn ở tương lai, trong khi hôm nay đã là 20/12/2026. Coi như **đã có hiệu lực**; đừng giả định còn thời gian gia hạn. Một nguồn tra cứu thứ cấp ghi 30/08/2026 là sai khác nhỏ, bỏ qua và lấy trang Google làm chuẩn.
- **Hậu quả nếu không đạt `[ĐÃ TRA]`:** Play từ chối nhận app mới hoặc bản cập nhật; app cũ không còn khả dụng cho người dùng mới trên máy chạy Android cao hơn target.
- **Dự án:** `AndroidTargetSdkVersion: 0` nghĩa là "Automatic (highest installed)". Nếu máy build chưa cài SDK Platform 36 thì Unity sẽ chọn bản thấp hơn và Play sẽ từ chối. → Người dùng cài Platform 36 và nên **đặt rõ 36** thay vì để tự động (build lặp lại được, không đổi theo máy).

## 3. Định dạng AAB

- **`[ĐÃ TRA 2026-12-20]`** Hướng dẫn ký ứng dụng của Android ghi: dùng Play App Signing là bắt buộc để phát hành trên Play (trừ app tạo trước tháng 8/2021) và app mới phải phát hành bằng AAB. Trang 64-bit chỉ "khuyến nghị mạnh" dùng App Bundle để hạn chế dung lượng. Nguồn: [App signing](https://developer.android.com/studio/publish/app-signing) · [64-bit requirement](https://developer.android.com/google/play/requirements/64-bit).
- **`[CHƯA KIỂM CHỨNG]`** Giới hạn dung lượng AAB/base module, giới hạn số ABI: chưa tra; kiểm tra khi có bản build thật.
- **Dự án:** cờ "Build App Bundle (Google Play)" nằm trong cài đặt build của Editor (không nằm trong `ProjectSettings.asset`). Bản phát hành nên bật qua script build (`EditorUserBuildSettings.buildAppBundle = true`) để CI và máy người dùng cho cùng kết quả. Việc này Claude làm được (viết script Editor), người dùng chỉ cần chạy.

## 4. 64-bit và 16 KB page size

### 64-bit
- **`[ĐÃ TRA 2026-12-20]`** Với mỗi kiến trúc native 32-bit có hỗ trợ, phải kèm kiến trúc 64-bit tương ứng (`armeabi-v7a` kèm `arm64-v8a`). ARMv7 **không bị cấm**, chỉ cần có ARM64. Unity: dùng IL2CPP và tick ARM64. Nguồn: [64-bit requirement](https://developer.android.com/google/play/requirements/64-bit).
- **Dự án:** `AndroidTargetArchitectures: 3` (ARMv7 + ARM64) và scripting backend Android = IL2CPP (`1`). **Đã đạt.** Quyết định giữ ARMv7 đã chốt trong đặc tả mục Build và phát hành.
- **Gợi ý:** nếu SDK quảng cáo hoặc 16 KB gây khó với ARMv7, bỏ ARMv7 là phương án hợp lệ về phía Google Play (chỉ còn ARM64); cần người dùng quyết vì nó đổi quyết định đã chốt.

### 16 KB page size
- **`[ĐÃ TRA 2026-12-20]`** Trang developer.android.com ghi: mọi app nhắm Android 15 (API 35) trở lên phải hỗ trợ trang nhớ 16 KB trên thiết bị 64-bit khi phát hành trên Google Play. App chỉ dùng Java/Kotlin thì mặc định đã hỗ trợ; app có thư viện NDK (trực tiếp hoặc qua SDK) phải build lại. Unity engine và mọi SDK có `.so` đều tính. Nguồn: [Support 16 KB page sizes](https://developer.android.com/guide/practices/page-sizes).
- **Ngày hiệu lực: không chắc.** Trang trên ghi bản cập nhật không hỗ trợ 16 KB sẽ **không phát hành được từ 01/02/2027** (kèm ảnh cảnh báo trong Play Console). Mình không tìm thấy trong trang này mốc nào khác (ví dụ 01/11/2025 hay gia hạn 01/05/2026 mà một số bài viết nhắc) và trang Play Console Help riêng về 16 KB không đọc được (URL thử trả về bài khác). → Coi 16 KB là **bắt buộc ngay từ 1.0** (app mới nhắm API 36, ra mắt đầu 2027); đừng dựa vào ngày 01/02/2027 để hoãn.
- **Cách kiểm tra bản build `[ĐÃ TRA]`:** trong Android Studio: Build > Analyze APK, cột Alignment của các `.so`. Dòng lệnh: `zipalign -v -c -P 16 4 <file>.apk` (Windows: `zipalign.exe` trong `build-tools\35.0.0` trở lên; cuối kết quả phải ghi "Verification successful"). Với AAB: `bundletool dump config --bundle=<file>.aab` rồi tìm `PAGE_ALIGNMENT_16K`. Trên máy hoặc emulator 16 KB: `adb shell getconf PAGE_SIZE` ra `16384`. Nguồn như trên.
- **Unity `[ĐÃ TRA 2026-12-20]`:** manual 2022.3 ghi "Update Unity to 2022.3.56f1 or later" để hỗ trợ 16 KB; release notes 2022.3.56f1 (15/01/2025) ghi "Added support for 16KB page sizes". Nguồn: [Unity 2022.3 Android requirements](https://docs.unity3d.com/2022.3/Documentation/Manual/android-requirements-and-compatibility.html) · [Release notes 2022.3.56](https://unity.com/releases/editor/whats-new/2022.3.56). Phần Unity lo cho engine; **thư viện native của bên thứ ba (SDK quảng cáo, Firebase…) phải tự kiểm tra**. DOTween và UniTask là C# thuần, không có `.so`.

## 5. Play App Signing và upload key

Tất cả `[ĐÃ TRA 2026-12-20]`, nguồn: [Use Play App Signing](https://support.google.com/googleplay/android-developer/answer/9842756?hl=en) · [Sign your app](https://developer.android.com/studio/publish/app-signing).

- **Hai khóa:** *upload key* là khóa bạn giữ để ký AAB tải lên (Java keystore, RSA từ 2048 bit); *app signing key* do Google giữ và dùng ký APK gửi tới máy người dùng. Google khuyên hai khóa khác nhau.
- **App mới** tự đăng ký Play App Signing với khóa do Google tạo; nên có upload key riêng.
- **Tạo upload key:** Android Studio (Build > Generate Signed Bundle) hoặc `keytool`; nên đặt hạn ít nhất 25 năm. Xuất chứng chỉ PEM: `keytool -export -rfc -keystore <upload>.jks -alias <alias> -file upload_certificate.pem`.
- **Mất upload key:** Play Console có "Request upload key reset" (tạo khóa mới, nộp PEM). Không ảnh hưởng app signing key. Đây là lý do nên sao lưu keystore ở hai nơi nhưng vẫn cứu được nếu mất.
- **Dự án:** `androidUseCustomKeystore: 0`, tên keystore và alias rỗng. **Chưa có upload key.** Quy tắc CLAUDE.md: không commit khóa ký hay mật khẩu. Keystore để ngoài repo; mật khẩu đưa vào CI qua biến bí mật. → Người dùng tự tạo và giữ; Claude không tạo, không chạm vào mật khẩu.

## 6. Unity 2022.3.62f3 có đủ không?

| Điều kiện | Phiên bản Unity tối thiểu | Nguồn (đã tra 2026-12-20) | Dự án (2022.3.62f3) |
| --- | --- | --- | --- |
| Target API 35 | 2022.3.44f1 | Unity manual 2022.3 (xuất bản 2026-07-02) | Đạt |
| **Target API 36** | **2022.3.62f1** | cùng trang; [release notes 2022.3.62](https://unity.com/releases/editor/whats-new/2022.3.62) ghi "Added Android SDK 36 support" (07/05/2025) | Đạt (f3 sau f1) |
| **16 KB page size** | **2022.3.56f1** | manual + [release notes 2022.3.56](https://unity.com/releases/editor/whats-new/2022.3.56) | Đạt |

- Link manual: <https://docs.unity3d.com/2022.3/Documentation/Manual/android-requirements-and-compatibility.html>.
- **`[CHƯA KIỂM CHỨNG]`** Release notes riêng của **2022.3.62f3** chưa đọc; kết luận dựa trên việc f3 là bản sau f1 cùng nhánh. Bản 2022.3 mới nhất tìm được: 2022.3.67f1 (25/09/2025); không thấy bản sau đó. Không bắt buộc nâng; nâng Editor là quyết định của người dùng.
- **`[CHƯA KIỂM CHỨNG]`** Phiên bản NDK, Gradle/AGP, build-tools mà 2022.3.62 yêu cầu: manual không ghi rõ. Sau khi cài module Android, mở Preferences > External Tools và Player Settings để xem Unity đòi gì; nếu Unity Hub không có SDK Platform 36 đi kèm thì cài thêm bằng SDK Manager.
- Hạn chế đã biết `[ĐÃ TRA]`: 2022.3.67f1 liệt kê lỗi VideoPlayer treo trên vài máy Android; dự án không dùng VideoPlayer ở 1.0 nên bỏ qua.

## 7. Điều kiện của tài khoản và chính sách liên quan

- **Tài khoản cá nhân:** từ 18 tuổi, phí một lần 25 USD qua thẻ (không dùng thẻ trả trước); Google có thể yêu cầu giấy tờ tùy thân và thẻ đúng tên pháp lý; **xác minh thiết bị** bằng app Play Console trên điện thoại Android thật (Android 10+, không root). Nguồn: [Account types](https://support.google.com/googleplay/android-developer/answer/13634885) · [Device verification](https://support.google.com/googleplay/android-developer/answer/14316361) · [Testing requirements](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en) (đã tra 2026-12-20). Xác minh số điện thoại và địa chỉ: `[CHƯA KIỂM CHỨNG]`.
- **Thử kín:** 12 người, opt-in liên tục 14 ngày (đã tra, xem `Closed-Test-Plan.md`).
- **Xác minh nhà phát triển Android (Android developer verification) `[ĐÃ TRA một phần 2026-12-20, kết quả tìm kiếm]`:** Google công bố từ 2026 mọi app trên thiết bị Android được chứng nhận phải thuộc nhà phát triển đã xác minh; nhà phát triển đã qua xác minh Play Console thì **Google tự đăng ký app Play đủ điều kiện**; trạng thái từng app xem trong Play Console. Mốc thi hành theo vùng (Brazil, Indonesia, Singapore, Thái Lan từ 09/2026, toàn cầu từ 2027) chưa rõ đã chạy chưa. Nguồn: [Understanding Android developer verification](https://support.google.com/android-developer-console/answer/16561738) · [Android Developers Blog](https://developer.android.com/blog/posts/android-developer-verification-rolling-out-to-all-developers-on-play-console-and-android-developer-console). → Chỉ cần kiểm tra trạng thái trong Play Console sau khi tạo app.
- **Chính sách quảng cáo, dữ liệu, gia đình:** xem `Data-Safety.md`, `Content-Rating-and-Audience.md`.
- **Xóa tài khoản:** game chưa có tài khoản người dùng nên không áp dụng yêu cầu xóa tài khoản. Nguồn khái quát: [User Data policy](https://support.google.com/googleplay/android-developer/answer/10144311) (đã tra 2026-12-20); nếu sau này thêm tài khoản thì phải có đường xóa trong app và trên web.

## 8. Chỗ dự án đang thiếu: việc **người dùng tự làm**

Đọc từ `ProjectSettings/ProjectSettings.asset` và `Packages/manifest.json` (chỉ đọc, 2026-12-20): `companyName: XGames`, `productName: GraphNode Puzzle`, bundle id Android `com.XGames.GraphNodePuzzle`, `bundleVersion: 1.0`, `AndroidBundleVersionCode: 1`, `AndroidMinSdkVersion: 22`, `AndroidTargetSdkVersion: 0`, `AndroidTargetArchitectures: 3`, IL2CPP, chưa có keystore, Unity 2022.3.62f3, manifest chưa có SDK quảng cáo hay Firebase.

| # | Việc | Vì sao | Ghi chú |
| --- | --- | --- | --- |
| 1 | Cài module Android Build Support, OpenJDK, SDK và **SDK Platform 36** (kèm build-tools, NDK theo Unity đòi) qua Unity Hub hoặc SDK Manager | Không có thì không build được target 36 | Claude chỉ liệt kê, không cài |
| 2 | Đặt **Target API Level = 36** (Player Settings > Android > Other Settings) | Hiện đang để tự động | Người dùng đổi ProjectSettings |
| 3 | Tạo **upload keystore**, sao lưu hai nơi, **không đưa vào repo** | Chưa có | Mục 5 |
| 4 | Quyết định **bundle id**: `com.XGames.GraphNodePuzzle` chứa chữ hoa và mã công ty `XGames` | Package name **không đổi được sau khi tải lên Play** | Chữ hoa vẫn hợp lệ nhưng quy ước là chữ thường. Đổi (nếu muốn) **trước** lần tải lên đầu tiên. `[Kiến thức chung, chưa tra lại phiên này]` |
| 5 | Đặt phiên bản: `bundleVersion` theo dạng major.minor.patch (ví dụ `1.0.0`), `AndroidBundleVersionCode` tăng sau mỗi lần tải lên | Play không nhận trùng version code | Quy ước trong CLAUDE.md |
| 6 | Cài SDK quảng cáo (giả định Google Mobile Ads Unity plugin) và kiểm tra `minSdk` mà SDK đòi | Min SDK hiện 22 | `[CHƯA KIỂM CHỨNG]` SDK có thể đòi minSdk cao hơn 22; đối chiếu lúc cài |
| 7 | Chọn nhà cung cấp telemetry/crash (hoặc không dùng ở 1.0) | Đặc tả còn mở | Ảnh hưởng `Data-Safety.md` |
| 8 | Tạo tài khoản Play Console, trả phí, xác minh | Cần giấy tờ và thẻ của chính chủ | Claude không làm thay |
| 9 | Kiểm tra bản AAB cuối bằng `zipalign -P 16`/`bundletool` | Phòng `.so` của SDK không căn 16 KB | Mục 4 |
| 10 | Trong Unity: **Project Settings > Services**, xác nhận không bật Analytics hay Cloud Diagnostics cũ ngoài ý muốn | `manifest.json` có module `com.unity.modules.unityanalytics` | Nếu bật, phải khai báo thêm ở Data safety |

Việc **Claude làm được** (trong Unity/repo, không đụng ProjectSettings): script build AAB, bước kiểm tra trước build loại gói MCP (theo CLAUDE.md), màn cài đặt có liên kết chính sách riêng tư và nút đồng ý, lớp `IAds` và luồng UMP, test. Chi tiết trong `Release-Checklist.md`.

## 9. Điểm không chắc chắn của tài liệu này

1. Ngày hiệu lực chính xác của bắt buộc 16 KB (mục 4): chỉ có mốc 01/02/2027 từ trang Android; chưa đối chiếu được với Play Console.
2. Các trang Play ghi mốc 31/08/2026 như tương lai; có thể Google chưa cập nhật trang.
3. Release notes riêng của 2022.3.62f3 và yêu cầu NDK/Gradle của Unity chưa đọc.
4. Tiêu chí xác minh số điện thoại/địa chỉ của tài khoản cá nhân chưa đọc.
5. Trạng thái thi hành Android developer verification theo vùng chỉ có từ kết quả tìm kiếm.
