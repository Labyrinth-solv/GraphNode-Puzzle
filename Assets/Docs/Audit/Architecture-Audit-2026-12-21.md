# Rà soát kiến trúc và chuẩn production (2026-12-21)

Lượt rà này **chỉ đọc**: không sửa code, prefab, scene, asset hay ProjectSettings; không vào Play Mode, không commit. Việc duy nhất chạy trong Editor là menu `GraphNode/Validate/References` (chỉ ghi log).

Đối chiếu với `CLAUDE.md`, `AGENTS.md`, `Assets/Docs/GraphNode-Puzzle-Kien-truc.md` và mục "Chuẩn production trên Unity" của đặc tả. Không báo lại các vi phạm đã sửa trong đợt dọn luật 20/12. Lượt này đã kiểm lại và các vi phạm đó không còn trong code chạy: `new GameObject`, `AddComponent`, `Find*`, `Resources.Load`, `Shader.Find`, `Update` rải rác, coroutine, `UnityEngine.Input`.

## Kết luận ngắn

- **Kiến trúc: về cơ bản là đúng.**
  - Hướng phụ thuộc giữa các assembly đúng sơ đồ. Core là C# thuần. Gameplay và Meta không tham chiếu nhau, và không gì tham chiếu App (ngoài test PlayMode).
  - Composition root nằm ở một chỗ, các dịch vụ nằm sau interface, và mỗi scope có một vòng lặp chính.
  - Scene gọn, giao diện nằm trong prefab, không thiếu tham chiếu nào.
  - Còn lại chủ yếu là tài liệu lệch so với code thật, cùng vài chỗ nhỏ: ép kiểu `IGameFlow`, cờ dev, luật gợi ý ghi trong code.
- **Chuẩn production cho Google Play: chưa đạt.**
  - Phần chơi và phần may đã ở mức production. Phần "vỏ" của một app phát hành gần như chưa có: lưu tiến trình, Home, Cài đặt (tắt tiếng, chính sách riêng tư), thoát màn và nút Back, quảng cáo thưởng kèm đồng ý (UMP), script build AAB, và cấu hình Player Android (minSdk, target, keystore).
  - Bản build hiện tại mở lên là vào thẳng màn đầu, mỗi lần mở lại cũng vậy. Lý do: `HomeScope.devAutoStartLevel = "scoop"` đặt trong scene Home, còn dịch vụ lưu là `MemorySaveService`.

## Bảng phát hiện

Mức độ có ba bậc: **Chặn** (chặn phát hành), **Trước 1.0** (nên sửa trước 1.0), **Sau** (để sau). Cột "Editor?" cho biết cách sửa có cần Unity Editor hay MCP không.

### Chặn phát hành

| # | Vị trí | Luật / chuẩn | Phát hiện (bằng chứng) | Cách sửa đề xuất | Editor? |
|---|---|---|---|---|---|
| C1 | `Scripts/App/Scopes/AppScope.cs:54`; `Scripts/Services/NullServices.cs:131-152` | Đặc tả "Dữ liệu và lưu tiến trình"; kiến trúc 5.8; AGENTS 6.3 | Dịch vụ lưu là `MemorySaveService`, mất hết khi tắt game. Code chạy không gọi `Save.Set`, `Save.TryGet` hay `FlushAsync` ở đâu cả. `LevelResult` được phát lên bus (`GameplayScope.cs:195`) nhưng không có ai nghe (grep `Subscribe<` chỉ ra định nghĩa bus). Tiến độ, số gợi ý còn lại và sản phẩm đã ghép đều không được lưu. | Viết `FileSaveService`: JSON có `schemaVersion`, lưu trong `persistentDataPath`, ghi file tạm rồi đổi tên, giữ một bản sao lưu. Thêm `Meta/Progression`: nghe `LevelResult` rồi ghi các mục `progression`, `boosters`, `settings`. Flush khi thắng màn và khi `OnApplicationPause(true)`. Viết test EditMode cho đọc, ghi và save hỏng. | Không (code); cần Editor để nối vào scene |
| C2 | `Assets/Scenes/Home.unity` (HomeScope: `devAutoStartLevel = scoop`); `Scripts/App/Scopes/HomeScope.cs:216-252` | Phạm vi 1.0 (Home đơn giản); AGENTS 8 (công cụ dev chỉ bật trong Editor) | Scene Home chỉ có `SewingScreen`, `HomeScope`, `Main Camera` và `EventSystem`; không có giao diện Home. Luồng của bản build dựa vào cờ dev: Boot → Home → tự vào `scoop`. Nghĩa là bản phát hành chạy bằng một trường "bản thử M2". | Dựng prefab Home 1.0: sản phẩm hoặc màn kế đọc từ save, nút Chơi, nút Cài đặt. Bỏ `devAutoStartLevel` hoặc chỉ cho chạy trong Editor. | Có |
| C3 | `GameplayHud/Content/LevelHeader` (tag `EditorOnly`); `Scripts/Gameplay/Hud/EditorLevelSelector.cs:97` | Phạm vi 1.0 (Cài đặt); Google Play (đường dẫn chính sách riêng tư, quyền chọn lại đồng ý quảng cáo) | Pill "Màn N" và nút bánh răng tắt tiếng chỉ có trong header Editor. Header bị loại khi build, đúng như thiết kế. Hệ quả là bản build **không hiện số màn, không có nút tắt tiếng hay rung, không có màn Cài đặt**. Dòng gán `IAudioService.Muted` duy nhất trong code là dòng 97 của file Editor-only này. `IHaptics.Enabled` không ai gán. | Tách pill số màn và nút Cài đặt thành phần HUD dùng được trong bản build (không gắn tag `EditorOnly`). Thêm popup Cài đặt (tiếng, rung, chính sách riêng tư, sau này là quyền chọn lại đồng ý UMP), giá trị lưu vào mục `settings`. Header chọn màn vẫn giữ Editor-only. | Có |
| C4 | Toàn bộ code; `Packages/manifest.json` | Quyết định 1.0 (quảng cáo thưởng); `Docs/Release/*` | Không có `IAdsService`, SDK quảng cáo hay UMP. Gợi ý chỉ có 3 lượt cố định cho mỗi sản phẩm, không có đường "xem quảng cáo để nhận gợi ý". | Chủ dự án tự cài SDK. Claude thêm `IAdsService` (Foundation), bản cài ở Services, luồng đồng ý UMP lúc khởi động, và nút gợi ý khi hết lượt thì mời xem quảng cáo. | Có (nối UI) |
| C5 | `Scripts/Editor/Build/` (chỉ có `McpReleaseGuard`, `PlayerScriptsCheck`); không có `.github/` | CLAUDE.md "Build và phát hành"; kiến trúc mục 4 (`Editor/Build: Script build`) | Không có script build AAB và không có CI. `McpReleaseGuard` chặn đúng, nhưng chỉ khi người build tự gỡ dòng MCP khỏi `manifest.json`; chưa có quy trình tự động. Gói MCP đang trỏ vào `#main`, chưa ghim phiên bản. | Thêm menu và hàm batchmode `GraphNode/Build/Android Release (AAB)`. Hàm này gỡ tạm dòng `com.coplaydev.unity-mcp`, tăng `AndroidBundleVersionCode`, build AAB với IL2CPP cho ARM64 và ARMv7, xuất `symbols.zip`, rồi trả lại manifest. Ghim MCP vào một tag hoặc commit (cần chủ dự án duyệt). | Có (chạy build) |
| C6 | `ProjectSettings/ProjectSettings.asset:175-176, 280` | AGENTS 5 (minSdk 24); `Docs/Release/Play-Requirements.md` | `AndroidMinSdkVersion: 22` (chuẩn là 24; SDK quảng cáo thường cần từ 23–24 trở lên). `AndroidTargetSdkVersion: 0` là tự động, nên máy build phải có SDK 35/36. `androidUseCustomKeystore: 0`: chưa có keystore. | Chủ dự án duyệt đổi minSdk lên 24 và tạo keystore ngoài repo (việc của chủ dự án). Claude sửa ProjectSettings sau khi được duyệt. | Có (chỉ khi được duyệt) |

### Nên sửa trước 1.0

| # | Vị trí | Luật / chuẩn | Phát hiện (bằng chứng) | Cách sửa đề xuất | Editor? |
|---|---|---|---|---|---|
| T1 | `GameplayScope.AbandonAsync` (`GameplayScope.cs:184`); không có xử lý Back | AGENTS 11 (kiểm nút Back trước khi đăng) | Grep thấy `AbandonAsync` chỉ được gọi trong `Tests/PlayMode/SceneFlowTests.cs:38`. Màn chơi và màn may không có nút thoát. Nút Back của Android (Escape trong Input System) không làm gì. Người chơi kẹt trong màn tới khi thắng. | Thêm một action Back trong Input System, có một chỗ xử lý. Ở màn chơi: mở popup tạm dừng (Tiếp tục, Về Home), khi mở thì đặt `IClock.Paused`. Ở Home: hỏi thoát app. | Có |
| T2 | `GameplayScope.cs:103-104` | CLAUDE.md (số cân bằng nằm trong SO; không rải `if` theo loại level) | Luật số gợi ý ghi trong code: `level.Difficulty == Hell ? 1 : devHints`, và `devHints = 3` là trường dev trong scene Gameplay. | Đưa số gợi ý theo mức khó vào `WebV2BalanceConfig` (hoặc một config booster). Số còn lại đọc từ save hoặc `LevelRequest`. | Có (gán asset) |
| T3 | `HomeScope.cs:217, 228, 231`; `GameplayScope.cs:33-37` | AGENTS 8 (cờ dev chỉ bật trong Editor, chặn ở hàm) | Còn các trường dev và trường cho Editor trong code chạy: `devAutoStartLevel`, `editorSewProduct`, `editorFallbackLevel`, `devHints`, `devPieceSlots`, cùng `HomeScope.SuppressDevAutoStart`, một cờ static có thể đổi được, dành cho test. | Gom lại sau `DevFeatures.Enabled => Application.isEditor`, hoặc `#if UNITY_EDITOR`. Fallback của bản build phải đọc từ save, không đọc từ trường dev. | Một phần |
| T4 | `ProjectSettings.asset:789` (`activeInputHandler: 2`) | AGENTS 5 (Active Input Handling = Input System) | Đang ở chế độ **Both**, tức Input Manager cũ vẫn bật. Code không dùng `UnityEngine.Input`, nên có thể tắt. | Đổi sang 1 (chỉ Input System) sau khi chủ dự án duyệt. | Có (ProjectSettings) |
| T5 | `ProjectSettings.asset:163-164` (`androidSupportedAspectRatio: 1`, `androidMaxAspectRatio: 2.1`) | Đặc tả "Màn hình" (máy 20:9, tai thỏ) | Tỉ lệ tối đa 2.1. Máy 20:9 (2,22) và 19,5:9 (2,17) có thể bị viền đen hai đầu. **Chưa kiểm trên máy thật**; hành vi còn tùy phiên bản Android. | Chọn Native hoặc Custom ≥ 2,4, rồi thử trên máy 20:9 (sau khi được duyệt). | Có (ProjectSettings) |
| T6 | Không có `link.xml`; không có `[Preserve]` (grep rỗng) | Kiến trúc 5.7 (IL2CPP: `link.xml` giữ DTO và converter JSON) | `LevelDto` được Newtonsoft dựng qua reflection. `managedStrippingLevel` của Android để mặc định. Rủi ro cắt nhầm code khi build IL2CPP; **chưa kiểm vì chưa có bản build trên máy**. | Thêm `Assets/link.xml` giữ `GraphNode.Data` và các kiểu DTO (hoặc gắn `[Preserve]`). Kiểm bằng một bản IL2CPP chạy trên máy. | Không |
| T7 | `Art/Fonts/Baloo2/TMP/*` và `static/*SDF.asset` (6 font asset, `m_AtlasPopulationMode: 1`) | Đặc tả "Truy cập, ngôn ngữ" (atlas tĩnh tiếng Việt trước khi phát hành); kiến trúc 5.13 | Cả 6 font asset đều động. Có hai bộ trùng: `Baloo2-Medium SDF` nằm ở cả `TMP/` lẫn `static/`, và bộ Bold do chủ dự án tạo. Trong build đang dùng 4 asset: ExtraBold, hai font WebV2Header, và `static/Baloo2-Bold SDF`. | Tạo atlas tĩnh có sẵn bộ chữ tiếng Việt cho các asset đang dùng, chọn giữ một bộ, chuyển bộ thừa ra `output/removed-*`. | Có |
| T8 | Không có `.spriteatlas` nào; 100 sprite trong `Art/Sprites` nằm trong build | AGENTS 7.3; CLAUDE.md "Hiệu năng" | Nén ASTC đã đúng: 103/113 sprite có override Android, ASTC 4×4 hoặc 6×6. 10 sprite `WebV2Header` không có override, nhưng header bị loại khi build. Chưa có SpriteAtlas cho sprite UI, nên số draw call chưa đo. | Gom sprite HUD và màn may vào 1–2 SpriteAtlas, đo draw call trên máy. | Có |
| T9 | `Texture2D/Gen_assets/UI/{booster_card, badge_count_9slice, icon_hint}.png` | CLAUDE.md (asset nằm trong `Content`, `Art`, `Audio`, `Prefabs`) | 3 sprite của prefab `Common/Booster` (nút Gợi ý) nằm ngoài `Art/`, không có override ASTC (`overridden: 0`). | Chuyển kèm `.meta` vào `Art/Sprites/...` bằng Editor để giữ GUID, rồi áp `TextureImportRules`. | Có |
| T10 | `Assets/Docs/ShapeData/` (CATALOG ghi trích từ `APK Clone\Color Page`, có `reference_images/`); `Texture2D/2Tods`, `Texture2D/Connect. Life`; `Musics/2Tods`; `Casual Game Sounds U6/`; `Art/Fonts/Font/` (Gotham, Arial, DJB Get Digital) | AGENTS 9 (không dùng asset game khác; dọn sang `output/removed-*`) | Quét GUID từ 3 scene trong build, kèm tham chiếu của ProjectSettings: **không asset nào trong các thư mục này vào build**. Các thư mục này cũng không được git theo dõi. Nhưng chúng vẫn nằm trong `Assets`, Unity vẫn nhập và vẫn kéo thả được vào prefab. Gotham là font thương mại. | Chuyển kèm `.meta` ra `output/removed-third-party/`, giữ nguyên cấu trúc thư mục. Trước khi chuyển, quét lại GUID toàn project. Ghi vào tài liệu rà asset. | Không (chuyển khi Editor đóng) hoặc có |
| T11 | Không có `.mixer`; không có `AudioMixer` trong code | Đặc tả "Âm thanh" (nhóm SFX, Music, UI); audit parity 20/12 | Âm thanh đi thẳng ra đầu ra, không có bộ nén tổng. Vì thế chưa có nhóm âm để chỉnh âm lượng riêng trong Cài đặt. | Thêm AudioMixer với các nhóm và Compressor ở master. Gán output cho `AudioRig` trong prefab `AppRoot`. | Có |
| T12 | `GameplayScope.cs:193`; `AppScope.cs:55`; `ProjectSettings.asset:412` (`enableCrashReportAPI: 0`) | Đặc tả "Telemetry", "Định nghĩa hoàn thành"; kiến trúc 5.9 | `LevelStats` luôn là `(thời gian, 0, 0, 0, 0)`: số lần kéo, đặt lại… không được đếm. `IAnalytics` là bản rỗng, không có sự kiện nào được ghi. Chưa có báo crash. | Chủ dự án chốt nhà cung cấp (hoặc quyết định không thu dữ liệu cho 1.0, khi đó khai Data safety cho khớp). Tối thiểu: đếm đúng `LevelStats` và có báo crash. | Không |
| T13 | `Art/Fonts/Baloo2/` | AGENTS 9 (giấy phép rõ ràng) | Không có file `OFL.txt` đi kèm font Baloo 2. | Thêm file giấy phép OFL của Baloo 2 vào thư mục font, ghi vào tài liệu rà asset. | Không |

### Để sau

| # | Vị trí | Luật / chuẩn | Phát hiện (bằng chứng) | Cách sửa đề xuất | Editor? |
|---|---|---|---|---|---|
| S1 | `GameplayScope.cs:65, 76` | Kiến trúc 3.2, 5.11 (nói chuyện qua interface ở Foundation) | `_app.Flow is Flow.GameFlow flow` ép kiểu về lớp cụ thể để gán `InPlaceLevelLoader`, vì interface `IGameFlow` không có hook này. | Thêm `ILevelHost` (hoặc thêm hook vào `IGameFlow`) để không ép kiểu. | Không |
| S2 | `PuzzleView.cs:291-316, 721, 888`; `HudView.cs:128-157`; `SewingScreen.cs:251-261, 429` | AGENTS 6.2 (vật thể spawn dùng pool) | Node, chốt, quầng, hạt, vệt, cây kéo, ô và mảnh được `Instantiate` mỗi màn rồi `Destroy` khi sang màn kế, không qua pool. Chỉ chạy lúc đổi màn, không chạy mỗi khung. | Chỉ làm khi profiler trên máy thấy giật lúc đổi màn: dùng `ObjectPool` tạo sẵn từ prefab. | Có |
| S3 | `WinSequence.cs:46, 99`; `GameplayScope.cs:168` | Kiến trúc 5.1 (một đồng hồ game) | `UniTask.Delay` (nghỉ sau cắt, chờ 0,3 s) chạy theo thời gian của Unity, không theo `IClock.Paused`. `WinSequence` dùng `Time.deltaTime` khi không có clock. Chỉ lộ ra khi có popup tạm dừng (T1). | Chờ bằng vòng `Tick` theo `IClock`, hoặc kiểm `Paused`. | Không |
| S4 | `Kien-truc.md` mục 3.1 và 4 | CLAUDE.md (đổi cấu trúc thì cập nhật tài liệu) | Tài liệu lệch so với code thật: Meta và Visuals có tham chiếu Core; Editor và Tests.EditMode tham chiếu rộng hơn bảng; Services không dùng Newtonsoft; Visuals không dùng DOTween. Mục 4 liệt kê `LevelPhaseMachine`, `Meta/Progression`, `Services/Save|Analytics|Assets`, `UI/Framework/ScreenNavigator`, nhưng chưa thư mục nào tồn tại. Ghi chú "cả cây `LevelHeader` mang tag `EditorOnly`" không đúng: chỉ gốc mang tag, nhưng Unity loại cả con khi build nên vẫn đúng ý. | Cập nhật bảng 3.1 theo asmdef thật; đánh dấu các thư mục dự kiến là "chưa có". | Không |
| S5 | `Assets/Scenes/SampleScene.unity` (99 KB, không có trong Build Settings); `Assets/Editor/WebV2/` (thư mục rỗng); `Scripts/Visuals/AssemblyInfo.cs` (comment "mã sẽ thêm từ M2" đã cũ) | Kiến trúc mục 4 ("SampleScene sẽ được thay") | Còn scene mẫu cũ, có `UIRoot`, `BGCanvas` và một `AudioListener` thứ hai. Còn một thư mục rỗng và một file chỉ để giữ chỗ. | Chuyển sang `output/removed-*`. | Có (hoặc khi Editor đóng) |
| S6 | `GameplayBalanceConfig.asset` (khối số Legacy); `Core/Levels` (`LevelRuleset.Legacy`) | Không có luật nào bị vi phạm; chỉ là dọn dẹp | Cả 30 level nội dung đều có `ruleset: "web-v2"` (grep 30/30). Đường Legacy giờ chỉ phục vụ fixture test cũ. Config vẫn giữ một bộ snap Legacy, mà audit parity nghi có số gõ nhầm (pinExit 0,6). Code chạy không bị rối, nhưng người chỉnh số dễ sửa nhầm khối. | Ghi rõ trong Tooltip/Header rằng khối Legacy chỉ dùng cho fixture, hoặc tách thành asset `LegacyBalanceConfig` riêng. | Có |
| S7 | `Packages/manifest.json` (`com.unity.collab-proxy`, nhiều module như terrain, vehicles, cloth, vr, xr, video, umbra); `ProjectSettings.asset:91` (`submitAnalytics: 1`) | AGENTS 11 (tắt dịch vụ không dùng) | Gói Plastic SCM và nhiều module không dùng. Cờ analytics của Unity đang bật. | Gỡ sau khi chủ dự án duyệt (đổi package và ProjectSettings). | Có |
| S8 | Gốc repo | Đặc tả "Quy ước" (`.editorconfig` và analyzer); M0 (CI) | Không có `.editorconfig`, analyzer hay CI. | Thêm `.editorconfig`. Cùng lúc làm script build (C5) thì thêm job CI chạy EditMode và `ReferenceValidator`. | Không |
| S9 | `UI/Common/SafeFrame.cs` (Editor dùng y 8–824, bản build dùng y 72–824) | Đã ghi trong kiến trúc 5.13 | Bố cục khi Play trong Editor khác bản build một chút (do header). Đây là chủ ý, nhưng ảnh chụp trong Editor không phản ánh đúng máy. | Khi QA bố cục thì dùng Device Simulator kèm profile player, hoặc thử trên máy. | — |

## Đã đạt

- **Assembly.**
  - Mỗi thư mục cấp hai trong `Scripts` (10 thư mục) và `Tests` (2 thư mục) có đúng một asmdef.
  - `GraphNode.Core` có `noEngineReferences: true`, không tham chiếu gì và không có `using UnityEngine`.
  - Gameplay và Meta không tham chiếu nhau. Chỉ `Tests.PlayMode` tham chiếu App.
  - Namespace của mọi file `.cs` khớp thư mục (trừ 4 file `AssemblyInfo.cs`, vốn không có namespace).
  - Không dùng reflection theo tên kiểu trong code chạy. Reflection chỉ có trong `Editor/Content/AppRootScaffold.cs` và `Editor/Validation/ReferenceValidator.cs`.
- **Scene.**
  - Build Settings có đúng `Boot`(0), `Home`(1), `Gameplay`(2).
  - Mỗi scene có một camera và nhiều nhất một EventSystem. `AudioListener` duy nhất nằm trong prefab `AppRoot` (camera của 3 scene không có).
  - `AppBootstrap`, `HomeScope` và `GameplayScope` gắn đúng scene. Mọi lần đổi scene đi qua `IGameFlow` và `ISceneTransition`; màn kế dựng tại chỗ.
  - Bấm Play thẳng từ Home hoặc Gameplay vẫn chạy được nhờ `AppScope.EnsureCreated(appAssets)` cùng `editorFallbackLevel` và `editorSewProduct`.
  - `LevelHeader` mang tag `EditorOnly` và script được bọc `#if UNITY_EDITOR`, nên bị loại khi build và không để lại missing script.
- **Prefab.**
  - 26 prefab, xếp theo `App`, `Gameplay`, `UI/Common`, `UI/Gameplay`, `UI/Sewing/Products`. `GameplayHud` và `SewingScreen` chứa nested prefab (`Booster`, `Slot`, `PlayModeLevelSelector`, 10 sản phẩm). Chưa có prefab variant nào, và hiện cũng chưa cần.
  - `ReferenceValidator`: "OK: không có trường [Required] nào bị trống".
  - Quét GUID toàn bộ YAML trong `Assets` (14.007 GUID đã biết) không thấy tham chiếu hỏng nào. Không có `m_Script: {fileID: 0}`.
  - `AppRoot.prefab` có `AudioRig` dựng sẵn.
- **Code.**
  - Composition root duy nhất là `AppScope`. Dịch vụ nằm sau `IAudioService`, `IHaptics`, `ISaveService`, `IAnalytics`, `ILocalizer`, `IClock`, `ISceneTransition`, `IGameFlow`. `AppScope.Current` chỉ được đọc trong App và trong test.
  - Không còn singleton tĩnh cho dữ liệu màn.
  - Mỗi scope có một `Update` gọi `Tick(IClock.DeltaTime)`. `CameraFit` và `SafeFrameFitter` là ngoại lệ, đã ghi trong tài liệu.
  - Không dùng coroutine; UniTask luôn có token theo màn hoặc theo scene. DOTween không được dùng ở đâu, nên không có tween rò rỉ.
  - Input chỉ qua Input System. Mất focus hoặc app tạm dừng thì hủy kéo (`PointerInput.cs:64-72`, `SewingScreen.cs:402`).
  - Chữ HUD và màn may đi qua `StringTable` (`Strings_vi`). Chuỗi ghi cứng chỉ còn trong `EditorLevelSelector`, là công cụ dev.
  - Số cân bằng và số trình bày nằm trong SO hoặc lớp `[Serializable]` (trừ T2).
  - Bộ đệm của mesh và đường vẽ cấp một lần, không dùng LINQ trong code chạy.
- **Asset.**
  - Level là JSON (`schemaVersion`, `ruleset`), 30/30 là web-v2. Không dùng `Resources` cho asset game: `Resources/` chỉ có `DOTweenSettings`, đúng như tài liệu.
  - Sprite trong build nén ASTC 4×4 hoặc 6×6 qua `TextureImportRules`.
- **Production.**
  - Vùng an toàn (`FrameFit`, `SafeFrame`, `SafeFrameFitter`, `CameraFit`) có test tai thỏ.
  - Khóa 60 fps ở `AppScope`. Màn hình dọc (`defaultScreenOrientation: 0`).
  - IL2CPP, ARMv7 + ARM64 (`AndroidTargetArchitectures: 3`), bundle id `com.XGames.GraphNodePuzzle`.
  - `McpReleaseGuard` và `ReferenceValidatorBuildGuard` chặn build phát hành. `Log.Info` bị loại khỏi bản phát hành.
  - Rung Android có lớp riêng.

## Phạm vi kiểm và điều chưa kiểm

- **Đã chạy:** grep/đọc code và asmdef; đọc YAML scene và prefab (chỉ đọc); quét GUID bằng script Python trong scratchpad; Unity MCP (Build Settings, hierarchy scene Gameplay đang mở, tìm tag `EditorOnly`, menu `Validate/References`, Console).
- Console lúc kiểm chỉ có một cảnh báo của chính gói MCP (`[WebSocket] … not initialised`).
- **Không chạy lại EditMode** trong lượt này. Số gần nhất theo bàn giao là 860/861, lỗi duy nhất là test hash web-v2 đã biết.
- **Chưa kiểm:** bản build IL2CPP thật (stripping, T6), tỉ lệ màn hình 20:9 (T5), draw call và 60 fps trên máy, Play Mode. Scene Boot và Home chỉ đọc qua YAML, không mở trong Editor để tránh đổi scene đang mở.
