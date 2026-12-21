# Quy ước chung cho agent – GraphNode Puzzle

> Bộ luật chung rút ra từ dự án Fish Draw (2026-12), áp dụng cho mọi agent làm việc trong dự án này.
> Luật riêng của GraphNode Puzzle (luật chơi, kiến trúc, assembly, nguồn level…) nằm trong `CLAUDE.md` và `Assets/Docs/`.
> **Khi hai nơi lệch nhau, `CLAUDE.md` và tài liệu của dự án được ưu tiên.**

## 1. Giao tiếp

- Trả lời chủ dự án bằng **tiếng Việt**. Định danh trong code bằng tiếng Anh; comment ngắn bằng tiếng Việt, giải thích lý do.
- Báo cáo đúng sự thật: nói rõ cái gì **đã chạy và đạt**, cái gì **chưa kiểm chứng** (Play Mode, máy thật). Không báo "xong" khi chưa compile và chưa chạy test.
- Điều chưa chắc thì hỏi hoặc nêu giả định, không đoán. Khi chủ dự án đổi ý giữa chừng, làm theo yêu cầu mới nhất và hoàn tác phần cũ cho sạch.

## 2. Phân vai agent (linh động, không khóa cứng)

| Agent | Vai mặc định |
|---|---|
| **Antigravity (Anti)** | Code và triển khai Unity, chạy compile/test, thao tác Unity MCP, sửa lỗi sau review. |
| **Claude Code** (Opus, effort high) | Phân tích thiết kế/kiến trúc, review code, phân tích nguyên nhân bug. |
| **Codex** | Tạo asset (concept, sprite, VFX, texture) trong `output/art/` hoặc thư mục art của dự án. |

- Mở thiếu agent thì agent đang mở **kiêm luôn việc của agent vắng mặt** theo yêu cầu chủ dự án; không từ chối vì khác vai.
- Nhiều agent chạy song song: **không cùng ghi một file** Unity/C# (tránh xung đột và hỏng `.meta`). Chỉ sửa đúng phần được giao, không hoàn tác thay đổi của agent khác; thấy thay đổi lạ thì báo lại.
- Anti gọi Claude review thì chạy **chỉ đọc**:
  ```powershell
  "" | claude --model opus --effort high --permission-mode plan --tools "Read,Grep,Glob" -p "<nội dung review>" --output-format text
  ```
  Review theo milestone hoặc `git diff`, tối đa 1–2 vòng sửa. Hai bên khác quan điểm thì trình bày ngắn gọn cả hai phương án để chủ dự án chốt.
- **Gặp bug / lỗi Console:** đọc đủ log + stack trace, gửi Claude (chỉ đọc) phân tích nguyên nhân gốc và đề xuất cách sửa trước khi sửa.

## 3. Luật chơi, cân bằng, dữ liệu màn

- **Không tự đổi luật chơi** khi chủ dự án chưa yêu cầu.
- **Không được tạo màn không thể thắng.** Mọi màn mới hoặc sửa phải qua kiểm tra tự động (bot/solver/validator) trước khi báo xong.
- **Số liệu chủ dự án chỉnh tay là của chủ dự án** (ngân sách lượt, ngưỡng, thông số từng màn…): không tự ghi đè. Thấy cần chỉnh thì đo, báo kết quả và đề xuất giá trị. Công cụ cân bằng hàng loạt phải có biến thể "giữ nguyên giá trị đã chỉnh tay"; chỉ chạy biến thể ghi đè khi được yêu cầu, và chỉ trên đúng nhóm màn được nói tới.
- Không bịa số cân bằng: chưa có thì hỏi, hoặc đặt giá trị tạm trong ScriptableObject/config và ghi vào mục "Cần chốt" của đặc tả.
- Đổi thông số trong ScriptableObject thì phải ghi cả vào file `.asset` (qua Editor/MCP), không chỉ đổi giá trị mặc định trong code.
- Đổi luật, cơ chế, thông số hay danh sách màn thì **cập nhật tài liệu đặc tả trong cùng thay đổi**.

## 4. Kiểm chứng và test

- Kiểm chứng mỗi mốc bằng: **compile sạch** (đọc Console), **validator** của dự án (tham chiếu bắt buộc, dữ liệu level) và **EditMode tests**.
- **Play Mode và PlayMode tests do chủ dự án tự chạy.** Agent không tự vào Play Mode, không tự chạy PlayMode tests; được sửa code test PlayMode. Thay đổi nào cần Play Mode thì ghi rõ kịch bản cần thử trong báo cáo.
- Unity đang ở Play Mode (chủ dự án đang chơi) thì **không dừng phiên chơi đó**; chờ hoặc báo lại rằng test chưa chạy được.
- Test chậm (vài phút trở lên) đánh dấu `[Explicit]` + `Category("SlowBalance")`, không chạy trong lượt EditMode thường. Chỉ chạy đích danh khi việc đang làm chạm tới nó (đổi màn khó, luật lõi, layout camera…).
- Test hỏng vì giả định cũ (chuỗi, số liệu đã đổi theo yêu cầu) thì sửa test cho đúng hành vi mới, không nới lỏng test để cho qua.

## 5. Nền tảng và phiên bản (chuẩn chung, lấy từ Fish Draw)

| Thành phần | Phiên bản / thiết lập |
|---|---|
| Unity Editor | **2022.3.62f3 (LTS)**, cài tại `D:\Unity\Hub\2022.3.62f3` (kèm Android Build Support, SDK có sẵn API 34–36) |
| Render pipeline | **URP 14.0.12** (2D Renderer hoặc Forward tuỳ game) |
| Input | **Input System** (Fish Draw dùng 1.11.2; dự án này đang ở 1.14.2) — Active Input Handling = Input System |
| Chữ | **TextMeshPro 3.0.7** (font SDF + material riêng) |
| UI | uGUI 1.0.0 |
| Test | **Test Framework 1.1.33** (EditMode; PlayMode do chủ dự án chạy) |
| JSON | `com.unity.nuget.newtonsoft-json` 3.2.1 (chỉ khi cần; tự viết converter cho dữ liệu nhiều loại) |
| Async / tween | **UniTask** và **DOTween** đặt trong `Assets/Plugins` (không sửa mã trong đó) |
| Công cụ dev | **MCP for Unity** (`com.coplaydev.unity-mcp`) — chỉ dùng trong Editor, gỡ khỏi bản phát hành |
| Android | IL2CPP, ARMv7 + ARM64, minSdk 24, target API tự động (mới nhất SDK có), AAB, ASTC, khoá màn hình dọc |

- Giữ đúng phiên bản Unity trên; **không nâng/hạ Unity, không thêm hay nâng package, không đổi `ProjectSettings`** khi chưa hỏi chủ dự án.
- Mở project bằng đúng bản Editor trong Unity Hub để tránh Unity tự nâng cấp asset.

## 6. Kiến trúc và code chuẩn production

### 6.1 Tách lớp
- **Logic lõi là C# thuần**, không phụ thuộc `UnityEngine` (struct toạ độ riêng, đổi ở biên). Chạy được trong EditMode test, tool Editor và bot/solver mà không cần scene.
- **Runtime, preview, bot và validator dùng chung một bộ luật lõi.** Không viết lại luật lần thứ hai ở chỗ khác.
- **View chỉ đọc state và nghe event.** Logic trả về event (kết quả nước đi, thắng/thua…), presenter diễn hoạt từ event. Animation không được quyết định kết quả.
- Phụ thuộc giữa assembly chỉ đi một chiều; module ngang hàng nói chuyện qua message bus / interface ở tầng nền, không gọi chéo.

### 6.2 Prefab, scene và tham chiếu
- Mọi thứ hiển thị hoặc có cấu hình là **Prefab** đặt sẵn trong scene hoặc được tham chiếu; **tham chiếu kéo thả trong Inspector**.
- Để trực tiếp trong scene: khung cố định của scene (bootstrap/composition root, camera, nhóm hệ thống, vỏ Canvas + SafeArea + EventSystem). Bắt buộc là prefab: môi trường/theme, từng cụm UI (HUD, từng overlay/popup, splash), và **mọi vật thể spawn hoặc pool**.
- Overlay/popup đặt sẵn và ẩn, bật/tắt qua một router UI; dùng prefab variant cho khung dùng chung.

| Không làm | Làm thay |
|---|---|
| `new GameObject`, `AddComponent<T>()` lúc chạy để dựng cảnh hay UI | Prefab dựng sẵn; `Instantiate(prefabRef, parent)` từ tham chiếu đã kéo |
| `GameObject.Find`, `FindObjectOfType`, `transform.Find("…")`, `GetComponent` để tìm object khác | `[SerializeField, Required] private T _ref;` kéo trong Inspector; nối dịch vụ ở **một** composition root |
| `Resources.Load`, `Shader.Find`, đường dẫn chuỗi tới asset | Tham chiếu asset trực tiếp (Material, Sprite, AudioClip, ScriptableObject); nạp động thì dùng Addressables nếu dự án đã chọn |
| Hằng số rải trong code (màu, thời gian, cỡ, ngưỡng, chuỗi hiển thị) | ScriptableObject cấu hình / bảng chuỗi, kéo vào component |
| Singleton tĩnh `Instance` gọi tự do | Tiêm phụ thuộc qua Inspector hoặc `Init(...)` từ composition root |
| Tạo/huỷ liên tục object hiệu ứng | Pool khởi tạo từ prefab (`UnityEngine.Pool.ObjectPool<T>`), số lượng tạo sẵn chỉnh ở Inspector |
| Rải `if (loại màn == …)` trong code chơi | Cơ chế mới đi qua interface/strategy có sẵn; dữ liệu màn chọn strategy |
| `Update()` rải rác, phụ thuộc Script Execution Order | Một vòng lặp chính gọi `Tick` các hệ thống theo thứ tự cố định |

- Trường tham chiếu: `[SerializeField] private`, kèm `[Tooltip]` tiếng Việt; không `public` field. Thiếu tham chiếu phải được `[Required]` + **ReferenceValidator** báo trước Play Mode và trước build.
- Composition root là nơi **duy nhất** `new` dịch vụ / controller thuần C#; presenter không tự tạo dịch vụ.
- **Ngoại lệ có chủ đích:** đám đông lớn (hàng trăm–nghìn phần tử) vẽ bằng GPU instancing, không mỗi phần tử một GameObject; mesh/material sinh sẵn thành asset bằng tool Editor rồi kéo vào.
- Review kiểm tra: không có `Find`/`FindObjectOfType`/`new GameObject`/`AddComponent`/`Resources.Load`/`Shader.Find` trong code game và UI (ngoài tool Editor). Có thể grep tự động trong CI.
- Khi không được sửa tay YAML mà cần đổi prefab: viết **menu Editor** (`…/Setup/…`, chạy lại an toàn) mở prefab bằng `PrefabUtility.LoadPrefabContents`, sửa, `SaveAsPrefabAsset`. **Không** lách bằng cách dựng UI lúc chạy.

### 6.3 Dữ liệu
- Level là dữ liệu (JSON có `schemaVersion` hoặc ScriptableObject theo kiến trúc dự án); thêm màn không sửa code. Định nghĩa có asset là ScriptableObject, level trỏ tới bằng id.
- Dữ liệu nhiều loại ghi trường `kind` và đọc bằng bộ chuyển đổi tự viết; không dùng `TypeNameHandling`.
- Có checksum / content hash cho dữ liệu bake để biết khi nào kết quả cân bằng đã cũ.
- Lưu tiến độ: JSON trong `persistentDataPath`, ghi file tạm rồi đổi tên; `PlayerPrefs` chỉ cho cờ nhỏ. Thêm trường mới vào save phải có giá trị mặc định cho save cũ.

### 6.4 Thời gian, async, input
- Một nguồn thời gian cho gameplay (game clock, tạm dừng khi mở overlay); UI chạy theo thời gian thực (`unscaled`) để vẫn hoạt động khi game dừng. Không trộn nhiều đồng hồ.
- Bất đồng bộ dùng **UniTask** kèm `CancellationToken` gắn vòng đời đối tượng/lượt chơi; không dùng coroutine.
- Tween DOTween luôn `SetLink(gameObject)` hoặc kill khi huỷ; tween UI khi game dừng dùng `SetUpdate(true)`.
- Input chỉ qua **Input System** (không `UnityEngine.Input`); mất focus thì huỷ thao tác kéo. Vùng chạm tối thiểu 44 pt.

## 7. Hiệu năng mobile

### 7.1 Mục tiêu
- Giữ **60 fps** (16,6 ms/khung) trên máy phổ biến; `Application.targetFrameRate = 60` ở Boot. Máy yếu giảm hiệu ứng/độ phân giải, không giảm fps.
- Draw call mục tiêu < 60–100; bộ nhớ < 350 MB trên máy 3 GB RAM; khởi động nhanh (scene Boot nhẹ).
- Không tối ưu sớm khi chưa đo; khi Profiler trên **máy thật** cho thấy rơi khỏi mục tiêu thì tối ưu và ghi số đo vào tài liệu.

### 7.2 CPU và GC
- **Không cấp phát mỗi khung** trong vòng lặp nóng (`Update`/`Tick`, khi đang kéo): không LINQ, không closure/lambda mới, không `new` list/mảng, không nối chuỗi; dùng mảng/buffer cấp sẵn, struct, pool.
- Chuỗi hiển thị số dùng `TMP_Text.SetText("{0}", value)` thay vì `string.Format`/nội suy; chỉ cập nhật khi giá trị đổi.
- Cache component/transform ở `Awake`/`Init`; không `GetComponent` trong vòng lặp.
- Thuật toán nặng (tìm đường, flood fill, kiểm tra va chạm) dùng queue/mảng `int[]` cấp sẵn; giữ danh sách "ứng viên" cập nhật tăng dần thay vì quét lại toàn bộ. Nếu O(n²) vượt ~2 ms thì đổi sang lưới băm không gian hoặc Burst/Jobs.
- Lõi luật hướng tới ~1 ms mỗi khung.

### 7.3 Render
- URP: bật SRP Batcher; tắt Depth Texture / Opaque Texture nếu không dùng; tắt shadow, HDR khi không cần; render scale 1 (UI nằm trong camera stack sẽ mờ nếu < 1).
- Sprite UI chung một/vài **SpriteAtlas**; nén **ASTC** cho Android; tắt mipmap cho UI; giới hạn kích thước texture vừa đủ.
- Tách Canvas động (số đếm, toast, hiệu ứng) khỏi Canvas tĩnh để tránh rebuild cả canvas. Tắt `raycastTarget` cho Graphic không cần nhận chạm.
- Mesh động (viền, vùng) cập nhật trên cùng một Mesh, không tạo mới mỗi khung.
- Đám đông lớn dùng GPU instancing (`Graphics.RenderMeshInstanced`), material bật instancing.
- Particle: giới hạn số hạt, mức chất lượng thấp giảm hạt.

### 7.4 Mức chất lượng thiết bị
- Chọn mức (Thấp/Vừa/Cao) tự động theo RAM/GPU lúc khởi động; mỗi mức chỉnh MSAA, render scale, mật độ hạt — không đổi gameplay.
- Bật Optimized Frame Pacing (Android). Cân nhắc Adaptive Performance khi máy nóng.
- Có cấu hình xem trước mức chất lượng trong Editor (Editor không đo được cấu hình điện thoại).

### 7.5 Âm thanh và bộ nhớ
- SFX ngắn: Decompress On Load, mono; nhạc nền: Streaming + Vorbis. Pool AudioSource, không tạo mới mỗi lần phát.
- Không nạp tài nguyên lớn qua `Resources`; dọn asset không dùng để giảm dung lượng bản build.

### 7.6 Đo đạc
- Máy test tham chiếu: một máy yếu (≈3 GB RAM), một tầm trung, một cao cấp. Đo bằng Profiler kết nối máy thật (Development Build), không kết luận từ Editor.

## 8. Làm việc với Unity qua MCP

- Sau khi tạo/sửa script: yêu cầu compile, đọc Console, chờ domain reload xong mới dùng kiểu mới. Unity đang ở nền có thể chưa biên dịch; khi đó kiểm tra thời gian file trong `Library/ScriptAssemblies` hoặc nhờ chủ dự án bấm vào cửa sổ Unity.
- **Không sửa tay file `.unity`, `.prefab`, `.asset` (YAML).** Thay đổi prefab/asset bằng script Editor (menu `…/Setup/...` chạy lại an toàn) hoặc tool MCP, rồi kiểm tra lại kết quả trên đĩa.
- Không xóa hay tạo lại file `.meta`. Thay nội dung một ảnh/âm thanh thì **ghi đè file, giữ nguyên `.meta`** để mọi tham chiếu (prefab, 9-slice, import setting) không đổi.
- Script Editor tạm (để đo, xuất dữ liệu) thì xóa ngay sau khi dùng.
- Công cụ dành cho dev (chọn màn, bảng thống kê, FPS, phím tắt debug) bọc sau một cờ chỉ bật trong Editor (ví dụ `DevFeatures.Enabled => Application.isEditor`), chặn cả ở hàm mở chứ không chỉ ẩn nút.
- **Không build APK/AAB trong các mốc phát triển trung gian.** Chỉ build khi chủ dự án yêu cầu trực tiếp.

## 9. Asset và bản quyền

- **Không dùng asset của game khác** (model, ảnh UI, icon, âm thanh, nhạc, font) trong bản phát hành, kể cả "chỉnh nhẹ". Cơ chế và ý tưởng chung thì dùng được; phần thể hiện cụ thể thì không.
- Asset tự tạo bằng code hoặc AI phải **giữ script/prompt tạo ra nó** (ví dụ `output/art/<nhóm>/gen_*.py`) làm bằng chứng nguồn gốc, chạy lại được. Không đưa ảnh/model của game khác vào làm mẫu để sao chép.
- Asset thay thế giữ đúng vai trò, kích thước, vùng 9-slice và độ to (âm thanh) như bản cũ để không vỡ bố cục và mức trộn.
- Âm thanh tổng hợp bằng code: dùng seed cố định để chạy lại ra đúng file; khi sửa một âm, kiểm tra các âm khác không bị đổi.
- **Không xóa hẳn** asset khi dọn: chuyển (kèm `.meta`) ra `output/removed-<mô tả>/` giữ nguyên cấu trúc thư mục. Trước khi dọn, quét tham chiếu GUID toàn project (scene, prefab, asset, material, atlas, Resources, ProjectSettings) và đường dẫn ghi trong code.
- Giữ một tài liệu rà soát asset (nguồn gốc, giấy phép, cái đã thay, cái chủ dự án chấp nhận giữ). Font dùng giấy phép rõ ràng (OFL…), gói Asset Store chỉ dùng khi mua bằng tài khoản của chủ dự án.

## 10. Giao diện, chữ, âm thanh

- Chọn ngôn ngữ chữ người chơi thấy ngay từ đầu; mọi chữ hiển thị đi qua một chỗ (bảng chuỗi/config), không rải chuỗi cứng. Công cụ dev và log có thể để tiếng Việt.
- Font hiển thị dùng TextMeshPro SDF chất lượng cao kèm material (viền, bóng đổ) đặt tên rõ; có fallback cho ký tự thiếu.
- UI production nằm trong prefab (mục 6.2). Trường hợp hiếm phải tạo object UI lúc chạy (hiệu ứng nhất thời từ pool) thì đặt cùng layer với canvas cha, vì camera UI thường chỉ vẽ layer UI.
- Ảnh trong suốt dùng làm vùng nhận chạm phải tắt `cullTransparentMesh`, nếu không sẽ không nhận chạm.
- Âm bấm nút đặt ở một hệ thống dùng chung cho mọi scene, theo cài đặt Âm thanh; nút phủ toàn màn hình cũng phải có âm.

## 11. Chuẩn bị phát hành (CH Play)

- **Chốt package name sớm** (ví dụ `com.<studio>.<game>`): CH Play không cho đổi sau khi đăng. Tên app và tên nhà phát triển không chứa tên cá nhân hay hậu tố tạm.
- **Keystore** tạo một lần, lưu **ngoài repo** (ví dụ `D:\Work\Unity-project\Keystores\<Game>\`), sao lưu ở ít nhất 2 nơi; không commit, không gửi mật khẩu cho agent. Bật Play App Signing.
- Build **AAB**, IL2CPP, ARM64 (+ARMv7), target API mới nhất CH Play yêu cầu, `Create symbols.zip = Public`, nén LZ4HC. Tăng Bundle Version Code mỗi lần tải lên.
- Tắt mọi dịch vụ không dùng (Unity Analytics, Ads, IAP, Crash Reporting) và gỡ gói chỉ dùng khi dev (MCP…) khỏi bản phát hành.
- Icon Android đủ adaptive (nền + lớp trước), round và legacy; ảnh store: icon 512×512, ảnh bìa 1024×500, ảnh chụp màn hình dọc.
- Có trang chính sách quyền riêng tư đúng thực tế, khai báo Data safety, xếp loại nội dung, đối tượng người chơi. Tài khoản cá nhân mới cần thử nghiệm kín ≥ 12 người trong 14 ngày.
- Trước khi đăng: chơi hết toàn bộ màn trên máy thật, kiểm tra nút Back, hiệu năng máy yếu, và rà lại asset bản quyền lần cuối.

## 12. Git và tệp

- Không commit khi chủ dự án chưa yêu cầu. Commit nhỏ, thông điệp rõ (`feat:`, `fix:`, `docs:`, `test:`).
- Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, keystore hay thông tin bí mật. Không dùng `--force`/`--no-verify` khi chưa được yêu cầu.
- File tạm, script đo đạc để ngoài `Assets/` (thư mục tạm hoặc `output/`).
