# Bàn giao M3 cho Claude — 2026-11-12

## Đọc trước, chưa đóng M3

Người dùng yêu cầu dừng triển khai để chuyển sang Claude. Phần hoàn thiện sản phẩm đã được triển khai trong Unity, nhưng còn xác nhận độ bền asset Animator sau reload, cập nhật snapshot web mới và kiểm tra Play Mode/thiết bị. Không báo M3 đã đạt cổng production.

Đọc tiếp `CLAUDE.md`, mục Đặt mảnh và hoàn thiện sản phẩm trong `GraphNode-Puzzle-Dac-ta.md`, mục 6 và bảng mốc trong `GraphNode-Puzzle-Kien-truc.md`.

## Quyết định của người dùng

- Nguồn chuẩn là **working tree `Prototype/web-v2`**, chỉ đọc, không sửa nó. Không dùng web-demo làm trung gian; không sửa web-v3 hoặc công việc đang có của người khác.
- Unity giữ vị trí thanh Độ khớp và Bộ vải ghép. Header chọn level chỉ dành cho Editor Play Mode; prefab `EditorOnly`, code `UNITY_EDITOR`, không có trong player.
- UI/FX phải nằm sẵn trong prefab, dưới safe area. Không tạo cây UI/FX bằng `new GameObject` lúc chơi. Instantiation mảnh biến thiên từ prefab theo dữ liệu là phần đã có.
- **Đã hỏi và người dùng chốt trong chat này:** giữ đúng luồng kết quả web v2, nhãn “Hoàn thành” và “Màn tiếp”; **không thêm bảng thống kê sau mỗi mảnh**.
- Chưa bắt đầu Level Editor M4. Không mở rộng sang save/economy/customer flow trong lượt này.

## Đã triển khai

- `Assets/Prefabs/UI/Sewing/SewingScreen.prefab`: cập nhật qua Editor/MCP, giữ GUID. `Content` có `SafeFrameFitter`; thêm cây `Completion` lưu sẵn bàn ép, bóng, vết ép, flash, release wave, reveal/glow/rim, Animator và Particle System. Không sửa YAML/meta bằng tay.
- 9 nested prefab tại `Assets/Prefabs/UI/Sewing/Products`: icecream, cupcake, duck, mushroom, acorn, sunflower, bonsai, strawberry, catbox. Tổng catalog 27 mảnh.
- Chuỗi: hạ 0,20 s → dập 0,10 s → nhấc 0,30 s → reveal 0,60 s → decor cách 0,24 s; đuôi decor `count × 0,24 + 0,40 s`. Chỉ mở nút tiếp khi xong. Nhãn hiện từ đầu reveal.
- 5 Particle System native: Steam (22), Sparkles (18 khi hết reveal, 6/decor), DecorationRings, ConfettiButtons (47), ConfettiThreads (23). Inspector giữ thông số; runtime chỉ Play/Emit/Stop.
- Art được bake từ renderer v2 thành PNG và 10 frame/decor, có delta layer giữ `before`/`clipTo`/`after`; decor toàn cục như cherry không bị clip theo vòng sân khấu. Mobile texture override ASTC 6×6.
- 5 WAV bake từ WebAudio nguồn: press_down, press_hit, press_steam, press_reveal, product_done; đã rebuild AudioLibrary (61 clip). Dùng IAudioService/IHaptics; HomeScope truyền haptics vào màn may.
- Shader `GraphNode/UI/Sewing` cho circle reveal và sheen. Không dùng stencil cho hai hiệu ứng này vì preview stencil bị lỗi. Material instance được tạo một lần cho view, được giải phóng khi hủy; không tạo object UI lúc chạy.
- `SewingScreen`: thêm phase Finishing, chặn Finish/Next sai phase; dọn mảnh cũ khi Begin lại, reset FX khi disable, ring/dot nhắc chạm lưu sẵn trong prefab. Nền tĩnh dùng Image thay cho mesh circle dựng lúc Begin.
- Font nhãn dùng font ExtraBold đã có của web-v2 header; màu TMP chuyển linear cho dự án Linear. Cấu trúc header Gameplay không dựng lại trong lượt M3.

## File code chính

| File | Vai trò |
| --- | --- |
| `Assets/Scripts/Core/Sewing/FinishSequence.cs` | Đồng hồ/cue thuần C#, phát đủ mốc khi hitch và không lặp cue |
| `Assets/Scripts/Data/Configs/SewingFinishConfig.cs` | Timing/scales/reducedMotion; asset `Assets/Content/Configs/SewingFinishConfig.asset` |
| `Assets/Scripts/Meta/Sewing/SewingFinishPresentation.cs` | Điều khiển cây prefab và native FX; cú rung tính trong code (đã bỏ Animator) |
| `Assets/Scripts/Meta/Sewing/ProductRevealView.cs` | Chọn frame decor, sheen material instance |
| `Assets/Scripts/Meta/Sewing/SewingScreen.cs` | Luồng kéo/đặt → chạm hoàn thiện → Next |
| `Assets/Scripts/App/Scopes/HomeScope.cs` | Bổ sung truyền haptics |
| `Assets/Art/Shaders/SewingUI.shader` | Shader uGUI cho circle reveal/sheen |
| `Assets/Scripts/Editor/Content/SewingM3Scaffold.cs` | Author/update prefab, PS, texture, materials trong Editor; menu gỡ Animator cũ |
| `Assets/Scripts/Editor/Content/SewingM3Preview.cs` | Render prefab trong preview scene cô lập |
| `Assets/Tests/EditMode/FinishSequenceTests.cs` | 6 test timeline, 30/60/120 FPS, hitch, invalid input |
| `Assets/Tests/EditMode/SewingPresentationTests.cs` | 8 test prefab/catalog/frames, snapshot, native burst count, replay và Animator state |

`GraphNode.Editor.asmdef` thêm reference `Unity.2D.Sprite.Editor` của package đã có; không thêm package. Sprite slicing dùng SpriteDataProvider API của Unity 2022, giữ sprite ID khi cập nhật. Test asmdef thêm `GraphNode.Meta`.

## Cập nhật 2026-11-12 (sau bàn giao): đã bỏ Animator

Người dùng duyệt chuyển cú rung sang code và gom số cứng của chuỗi hoàn thiện. Mục "Animator persistence" bên dưới là lịch sử.

- `SewingFinishPresentation` tính cú rung theo thời gian của `FinishSequence` (tắt dần trong `shakeSeconds`, tần số X/Y riêng, tắt khi `reducedMotion`), đặt vào `shakeRoot` (= `Content/Completion/Shake`). Tua nhanh, đặt lại và test theo khung đều đúng; không còn state lưu ngoài code.
- `SewingFinishConfig` thêm: thời lượng sóng tỏa, độ mờ đầu bàn ép, cỡ và độ mờ bóng, độ sáng flash, thông số rung, hệ số viền sáng/quầng, 5 đường cong `AnimationCurve` (hạ, nhấc, lộ hình, sóng, nhãn nảy; mặc định lấy mẫu đúng hàm ease web-v2, có test lệch < 0,002), số hạt, nhịp rung máy. Asset cũ tự nhận giá trị mặc định.
- Kích thước và vị trí (đường kính vòng lộ, tâm bóng, bán kính sóng, lề sprite vòng, vị trí hạt, vị trí nhãn) là trường của `SewingFinishPresentation` trong prefab, nhóm "Bố cục".
- Prefab: menu `GraphNode/Scaffold/Remove Sewing Animator` gỡ component Animator và nối `shakeRoot` mà không dựng lại bố cục. `SewingM3Scaffold.Upgrade` không còn tạo controller/clip. Đã xóa `Assets/Art/Animations` (controller + Idle/Impact). Preview không còn sample clip.
- Test: `SewingPresentationTests` kiểm tra prefab không có Animator, `shakeRoot` đã nối, khung rung ngay sau dập và đứng yên sau đó; `SewingFinishConfigTests` kiểm tra đường cong mặc định và asset.
- Full EditMode sau thay đổi: **752/753**. Lỗi duy nhất `ReferenceHashes_MatchCurrentWebV2Source`: `levels.js` của web-v2 đổi so với lần xuất gần nhất; xử lý bằng quy trình resync bên dưới khi nguồn ổn định, không sửa hash.

## Điểm cần tiếp tục trước tiên: Animator persistence (lịch sử, đã bỏ Animator)

Đã gặp lỗi sau script/domain reload: controller trên đĩa có 2 state nhưng native load trả 0 clips/states, gây `Animator.GotoState: State could not be found`. Không bỏ test hoặc chỉ che warning.

- Asset: `Assets/Art/Animations/Sewing/PressImpact.controller`, `Idle.anim`, `Impact.anim`.
- Bản sửa **cuối cùng** trong `ImpactController()` của `SewingM3Scaffold.cs`: tạo `AnimatorState`/`AnimatorStateTransition` và `AssetDatabase.AddObjectToAsset` tường minh, gán `sm.states`, `sm.defaultState`, SetDirty + Save + compile/import. Không dùng `sm.AddState`/Undo làm đường tạo sub-asset nữa. Giữ GUID controller.
- Menu `GraphNode/Scaffold/Refresh Sewing Animator` compile lại controller và log số state/clip.
- **Kết quả cuối cùng:** sau bản sửa này, đã force refresh + compile request qua MCP, rồi chạy `SewingPresentationTests`: **8/8 Passed**, job `32bd2887970c4f58a51425bc2aaa1e94`. Có assert `HasState` và thực sự vào `Base Layer.Impact` sau Tick/Animator.Update.
- **Còn cần:** xác nhận sau một script/domain reload mới hoặc mở lại Editor mà không chạy menu repair trước, rồi full EditMode. Lần full gần nhất xảy ra TRƯỚC bản sửa sub-asset tường minh; chưa có full run sau sửa cuối.
- Preview không cần chạy controller: clone prefab vào preview scene, bỏ Animator trên **instance preview**, sample clip Impact vào Shake. Prefab game vẫn dùng Animator. Trước đó đã có nhánh preview gây cảnh báo/cache không ổn; vẫn nên xác nhận lại sau reload. Không coi preview là Play Mode validation.

## Điểm cần tiếp tục: nguồn web đang thay đổi song song

Nguồn `game.js` đã đổi nhiều lần trong lúc làm. Không phải Codex sửa web-v2 trong lượt này.

- Snapshot art/content hiện lưu: SHA256 game.js **`7daafa42f1c0f40c7e2003f588071a7d3a4f30e899a5025fbc80197a2eab2350`**.
- Nguồn đọc cuối lúc bàn giao: **`3ec6ba64300cc07593aa97bc7e6787685424e6fffddaeda2be6f4361614e89a0`**; cần kiểm tra lại vì có thể tiếp tục đổi.
- Art và content đã khớp cùng snapshot 7daafa; chưa bake lại các thay đổi game.js mới hơn. Không chỉ sửa hash để test xanh.
- `Tools/WebV2/export-sewing-art.js` đã sửa để chụp 4 script vào bộ nhớ lúc bắt đầu, bake đúng snapshot đó, ghi `hashes` vào manifest và cảnh báo nếu nguồn đổi trong lúc bake.
- Test `ArtAndContent_UseTheSameWebV2Snapshot` kiểm tra manifest art so với fixture; test có sẵn `ReferenceHashes_MatchCurrentWebV2Source` kiểm tra fixture so với nguồn hiện tại.

Khi nguồn ổn định, làm theo thứ tự:

1. `node Tools/WebV2/export-unity.js` (chỉ xuất JSON/fixture ra Unity).
2. `node Tools/WebV2/export-sewing-art.js` (Chrome headless cục bộ; đã có Chrome ở Program Files; sandbox có thể chặn spawn, lần trước chạy escalation được duyệt).
3. Refresh assets/compile qua Unity MCP, đọc Console.
4. Menu `GraphNode/Content/Import Web V2 Content`.
5. Menu `GraphNode/Scaffold/Upgrade Sewing M3 Presentation` (chủ động cập nhật layout/FX theo scaffold; không chạy vô thức nếu người dùng vừa chỉnh prefab).
6. Kiểm tra log thành công, source/content/art hashes, rồi test. Tool menu đôi khi báo timeout/disconnect trong lúc import nhiều PNG nhưng Editor vẫn hoàn tất; đọc log trước khi lặp mutation.

## Kết quả kiểm chứng — không nhầm mốc

- Đã từng có full EditMode **751/751 Passed** ở snapshot 7daafa trước khi tăng kiểm tra persistence Animator.
- **Full gần nhất trước sửa cuối:** **746/751 Passed**, 5 fail: 4 test Animator (clip/state mất sau reload) và 1 test hash nguồn (game.js đổi sang 3ec6). Job `3a8889dd0ba6455e92370a77e7658f91`.
- **Sau sửa cuối sub-asset Animator:** targeted **8/8 Passed** như trên. Không được báo full suite hiện tại 751/751 cho đến khi chạy lại.
- Các test Core FinishSequence từng qua đủ 6/6; các test prefab/native PS xác nhận số burst 22/47/23 và replay không tăng số object.
- Đã render ảnh thật từ prefab cho cả 9 sản phẩm và các mốc 0,10 / 0,24 / 0,40 / 0,90 / 1,50 s. Ảnh ở `Temp/SewingM3/`; `contact.png` là montage 9 sản phẩm, có thể bị stale nếu bake lại. Temp không commit.
- Chưa vào Play Mode, chưa test PlayMode, chưa build player, chưa thử máy thật/đo 60 FPS trong lượt này.
- Scene đang mở cuối: `Assets/Scenes/Gameplay.unity`, `isDirty=false`, 6 root; không đổi sang Home hoặc lưu scene trong lượt này.
- Có warning kết nối WebSocket từ MCP; phân biệt với lỗi compile/game. Không báo Console tuyệt đối sạch nếu còn warning này.

## Phạm vi giữ nguyên

Worktree đã có rất nhiều thay đổi từ trước, cả web-v2/web-v3, fonts, ProjectSettings và Gameplay. Không revert/clean/stash/reset chúng. Chưa commit. Không thêm package hoặc đổi ProjectSettings trong lượt M3. Tiếp tục bằng MCP/Editor cho asset, không sửa YAML/meta.

Sau khi xử lý hai điểm trên: kiểm tra Play Mode chuỗi đặt mảnh → Finish → Next/reopen/cancel và safe area, rồi QA Android/iOS. M4 Level Editor/CI/save/khách nhận đồ là bước tiếp, hiện chưa được triển khai trong lượt này.
