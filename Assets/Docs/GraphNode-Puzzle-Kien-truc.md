# Kiến trúc kỹ thuật: GraphNode Puzzle

Kế hoạch hệ thống, cấu trúc thư mục và công nghệ cho bản Unity chuẩn production. Luật chơi và số liệu nằm ở đặc tả [GraphNode-Puzzle-Dac-ta.md](GraphNode-Puzzle-Dac-ta.md); tài liệu này chỉ nói **làm bằng gì, đặt ở đâu, nối với nhau thế nào**.

Bản gốc của tài liệu là file này trong repo; đặc tả cũng vậy (bản trên Claude Docs chỉ để đọc và bình luận).

**Nguồn chuẩn hiện tại (người dùng chốt 2026-11-12): `Prototype/web-v2` → Unity trực tiếp.** Không dùng web-demo làm nguồn trung gian. Đã nhập **9 sản phẩm, 27 mảnh**: 14 `medium`, 10 `hard`, 3 `hell` (Mèo trong hộp). Giữ nguyên vị trí thanh Độ khớp và Bộ vải ghép đang dùng trong Unity. Các mốc 17/24 mảnh và quy trình qua web-demo bên dưới là lịch sử.

## Nội dung bản 1.0: ba nguồn, một thứ tự chương (2026-12-21)

Kem và Mèo trong hộp lấy từ `Prototype/web-v2`; 7 sản phẩm thay ColorPageData lấy từ `Prototype/products-v1`; Khinh khí cầu chắp vải (hell, ch10) lấy từ `Prototype/products-hell-v1`, nơi H2 bị từ chối và không được xuất (không bộ nào có bản web). Các nguồn tự thiết kế, sản phẩm bị loại và nền sân khấu thay thế khai báo ở `SOURCES`/`STAGE_OVERRIDES` của `chapters.js`. Thứ tự chương và nguồn của từng sản phẩm nằm ở `Tools/ProductsV1/chapters.js`, được xuất thành `Assets/Content/Products/chapter-order.json`. Mọi tool đọc thứ tự này, nên sản phẩm đã thay không quay lại khi chạy lại tool web-v2.

```
Prototype/products-v1, Prototype/products-hell-v1 (shapes.json + design.js)
  ├─ node Tools/ProductsV1/export-unity.js ──► Content/Levels/Chapter01/*.json, Fabrics/<nguồn>-fabrics.json,
  │                                            Products/<nguồn>.json, Products/chapter-order.json
  └─ node Tools/ProductsV1/export-sewing-art.js ► Art/Sprites/SewingProductsV1, SewingProductsHellV1 (*.png + manifest.json)
Prototype/web-v2 ─ node Tools/WebV2/export-unity.js ► (chỉ sản phẩm web-v2 trong chapter-order) web-fabrics.json, web-products.json
Unity: GraphNode/Content/Import Products V1 Sewing Art  → prefab sản phẩm + ổ sản phẩm của SewingScreen
       GraphNode/Content/Import Product Content         → FabricDefinition, LevelCatalog, ProductDefinition, ProductCatalog
```

- `ProductContentOrder` (Editor) đọc `chapter-order.json`. `WebDemoContentImporter` gộp vải/sản phẩm của ba nguồn theo thứ tự chương; `SewingM3Scaffold` chỉ dựng prefab của sản phẩm còn trong thứ tự và đồng bộ ổ `Completion/Shake/Reveal/RadialMask/ProductArt` (thêm/gỡ instance, nối lại `products` và `revealImages` của `SewingFinishPresentation`) mà không dựng lại bàn ép, hạt hay bố cục.
- Vị trí đầu của mảnh products-v1, products-hell-v1 và mảnh đổi tier (`tierOverrides`) do trình sinh Unity quyết định: menu nhập sinh lại `startPos`/`startBend` khi lệch (mảnh medium, xem Cần chốt trong đặc tả), để `LevelValidator` tái tạo được từ hạt giống.
- Chi tiết công cụ: `Tools/ProductsV1/README.md`. Asset của 7 sản phẩm cũ nằm ở `output/removed-colorpage-products/` (kèm `.meta`, `guid-list.txt`).

## Bàn giao Unity dùng trực tiếp web-v2 (2026-11-12)

### Quy trình cập nhật nội dung

1. Kiểm tra source bằng `node Prototype/web-v2/check.js`.
2. Từ gốc repo chạy `node Tools/WebV2/export-unity.js`. Script chỉ đọc v2, không phụ thuộc web-demo; xuất JSON level, màu, sản phẩm và fixture từ cùng một lần chạy `startgen.js`.
3. Trong Unity chạy `GraphNode/Content/Import Web V2 Content`. Importer kiểm tra toàn bộ level trước khi sửa asset, tạo/cập nhật vải và sản phẩm, gán cấu hình tier rồi dựng catalog. `LevelCatalogBuilder` cũng loại level lỗi khỏi catalog.
4. Chạy EditMode. Hash SHA-256 trong `Fixtures/WebV2/expected.json` phải khớp `core.js`, `levels.js`, `startgen.js`, `game.js` hiện tại; nếu v2 tiếp tục đổi trong lúc làm, xuất và nhập lại trước khi nghiệm thu.

Giữ tên `web-fabrics.json`/`web-products.json` và GUID các asset đã có để không mất tham chiếu. Trường `source` của hai JSON giờ là `Prototype/web-v2`. Level schema vẫn 2, thêm tùy chọn `ruleset: "web-v2"`, `displayName`, `startGenOverride`; file cũ không có ruleset dùng profile Legacy để các fixture cũ vẫn tái hiện đúng.

### Dữ liệu và Core đã cập nhật

- `Assets/Content/Levels/Chapter01`: 27 level, `chapterId` ch01…ch09 theo thứ tự sản phẩm. `LevelCatalog`, `FabricCatalog`, `ProductCatalog` đã được nhập bằng Editor, gồm vị trí `place`, thứ tự `order`, màu vải và nền sân khấu mới. 17 file trùng id cập nhật tại chỗ, thêm 4 Bonsai + 3 Dâu + 3 Mèo trong hộp.
- `Core/Generation/StartGenParams` có profile WebV2; `StartPositionGenerator` giữ thuật toán Legacy và hỗ trợ gap 0.20, cạnh uốn 0.28, lọc lề đường cong, số lần thử theo tier, override `sunflower_petals` (lề 0.08, 4000 lần thử). Hell mới rải node tự do trong khung theo thứ tự xáo trộn, tối đa 24 thử/node, ưu tiên cấu hình nhiều giao cắt; tối đa 2000 lượt, dừng sau 24 cấu hình đạt. Không dùng thuật toán dịch node của profile cũ cho Hell.
- `Core/Levels/LevelModel` thêm Hell ở cuối enum, `LevelRuleset` và `StartGenOverride`; `LevelJson` giữ tương thích schema 2 và từ chối ruleset không biết. Validator chọn profile từ level, kiểm tra cả hình học và tái sinh từ seed, không dùng `keepStart` để lách đối chiếu.
- Fixture mới ở `Assets/Tests/EditMode/Fixtures/WebV2` (27 mảnh, tiền tố test `web-v2/`); giữ nguyên `WebDemo` 14 mảnh và `WebDemoV2` 17 mảnh như regression lịch sử. Test chung chạy cả ba bộ. `WebV2ContentTests` đối chiếu hash source, content/fixture, catalog và hình mảnh đã nhập; giải 27 mảnh qua lệnh node/dây bằng cấu hình asset thật.

### Cấu hình chơi và bố cục

- `WebV2BalanceConfig.asset` giữ số nam châm từng tier. `GameplayBalanceConfig.ToPuzzleConfig(level)` chọn bộ này cho ruleset WebV2; bộ số snap Unity cũ vẫn lưu cho Legacy. Mức khó dùng chốt 0.034/nhận chốt 0.032, dây 0.022, lực 0.32 và không vẫy nhắc dây khi để yên. Ready latch của reference WebV2 tắt như source.
- Hell: không hút node/dây/kim, nhận đủ chốt nội bộ bằng bán kính 0.052, ẩn hình mẫu 1:1 và chốt trên bàn, tắt gợi ý tự động và snap dây chuyền; hình nhỏ trên HUD vẫn hiện, gợi ý bấm tay vẫn dùng được. Khi thắng hiện lại hình mẫu để snap/cắt. Gợi ý mặc định 1 lượt/sản phẩm Hell, 3 ở các sản phẩm khác; số còn lại đi cùng request sang mảnh kế của sản phẩm.
- `HudView` không đổi RectTransform của InfoCard, MatchBar hay SlotRow. Ô lặp tự co theo bề rộng hàng và spacing hiện có để 4 mảnh Bonsai nằm trong vùng cũ; mảnh bay và hình trong ô đọc đúng kích thước ô đã co.
- `SewingScreen` có 4 vị trí khay riêng và scale riêng từng mảnh Bonsai như v2; `SewingBoard` nhận scale tùy chọn, giữ hành vi cũ khi không truyền. Thứ tự chơi và `BackToFront` tách biệt (đặc biệt Kem, Bonsai, Dâu).

### Header, bảng chọn màn và Cài đặt trong bản build (2026-12-21)

Thay menu cũ chỉ có trong Editor (`EditorLevelSelector`, prefab `PlayModeLevelSelector`, đã chuyển ra `output/removed-editor-header/`). Ba prefab dựng bằng menu `GraphNode/Scaffold/Build Header, Level Menu and Settings` (`Editor/Content/GameplayPanelsScaffold.cs`); sprite UI mới vẽ bằng `CozyUiAssets` vào `Assets/Art/Sprites/UI/Cozy`. Chỉnh bố cục trong scaffold rồi chạy lại, không chỉnh tay prefab. `GraphNode/Preview/Capture Gameplay HUD` chụp HUD, bảng màn và Cài đặt ra `Temp/HudPreview_*.png`.

- `LevelHeader` (`Gameplay/Hud/LevelHeaderView`) nằm dưới `GameplayHud/Content`: pill "Màn N" (vùng chạm 44 pt), nhãn độ khó theo màu tier của web, nút cài đặt và chấm tắt tiếng.
- `LevelMenu` (`LevelMenuView`, `LevelMenuChip`, `LevelMenuModel`): thẻ thả dưới pill như web-v2, mỗi sản phẩm một mục, chip chảy theo chữ (`UI/Common/FlowLayoutGroup`), chip cuối "Ghép thành phẩm". Màn sau mốc tiến trình bị khóa; ghép thành phẩm mở khi xong mọi mảnh của sản phẩm. Trong Editor `GameplayScope.editorUnlockAllLevels` mở hết để thử.
- `SettingsPanel` (`UI/Popups/SettingsPanelView` + `SettingsPresenter`): Nhạc, Âm thanh, Rung, Chơi lại, Về nhà. Mở thì dừng đồng hồ game (`IClock.Paused`); Chơi lại dựng lại màn tại chỗ, Về nhà bỏ màn và về scene Home (hiện Home tiếp tục màn đang dở cho tới khi có giao diện Home).
- Hai popup nằm ở gốc `GameplayHud`, sau `Content`, có khung 390 × 844 riêng với `SafeFrameFitter`; lưu ẩn (alpha 0). `PopupView` chạy hoạt ảnh mở/đóng bằng UniTask theo thời gian không scale. Chưa có `ScreenNavigator`: HUD chỉ có hai popup này.

**Header theo ảnh mẫu (2026-11-12):** bỏ nút chữ dài, thay bằng pill `Màn N` có mũi tên (hình 32 pt cao, vùng bấm 44 pt), badge độ khó riêng và bánh răng 44×44 pt. Bánh răng bật/tắt `IAudioService.Muted` như web-v2. Sprite 3x lưu trong `Assets/Art/Sprites/WebV2Header`, các nền có border 9-slice; font riêng `WebV2Header-ExtraBold SDF` và `WebV2Header-SemiBold SDF` tạo từ TTF Baloo 2 đã có. Header lưu sẵn dưới Content để xem/sửa trực tiếp và nhận phép fit của SafeFrameFitter; công cụ nâng cấp chỉ thêm nested instance nếu thiếu, giữ GUID và tọa độ các vùng HUD khác. SafeFrame trong Editor bảo vệ y 8–824 pt để header y 16 không lọt tai thỏ; player giữ y 72–824 vì header đã bị strip. Không thêm các nút web `Ngưỡng thắng`/`Màu vùng tô`. Render kiểm tra qua `GraphNode/Preview/Capture Web V2 Header` trong PreviewScene riêng, lấy chính header có sẵn trong HUD, không cần Play hoặc sửa scene đang mở. Kiểm tra cập nhật này: 11/11 EditMode (chọn màn, cấu trúc prefab, FrameFit và 3 cấu hình safe-area tai thỏ).

Đổi màn giữa chuỗi thắng hủy tác vụ bằng token riêng của level trong `PuzzleController`; `GameplayScope` còn kiểm tra phiên bản load sau thời gian chờ để tác vụ màn trước không tự chuyển tiếp đè lên màn đang thử.

### Phạm vi kiểm chứng

Đã nhập bằng Unity MCP; catalog 27 level, 0 lỗi. Đã từng đạt full EditMode 751/751 ở snapshot web 7daafa. **Khi bàn giao:** full gần nhất 746/751 (4 lỗi persistence Animator, 1 hash nguồn web đổi); sau bản sửa sub-asset Animator cuối, targeted `SewingPresentationTests` đạt 8/8 sau force refresh/compile. Sau đó (2026-11-12) đã bỏ hẳn Animator: full EditMode 752/753, lỗi duy nhất là hash `levels.js` của web-v2 đổi (cần resync nguồn web mới). Art/content hiện cùng snapshot 7daafa; nguồn game.js đọc cuối đã là 3ec6. Đã render preview 9 sản phẩm, chưa Play Mode/build/thiết bị. Đọc **`GraphNode-M3-Handoff-2026-11-12.md`** để tiếp tục, không coi M3 đã đóng.

Trạng thái (2026-11-11): xong khung M0 (chưa có CI). Đã có đủ asmdef theo mục 3.1, `Float2` trong Core, hợp đồng `LevelRequest`/`LevelResult`, message bus, interface dịch vụ và `IGameFlow`, dịch vụ rỗng, phạm vi App (`AppScope`) với `Boot`/`Home`/`Gameplay`, chốt chặn build gói MCP. Test: EditMode 9/9, PlayMode 1/1 (luồng Boot → Home → Gameplay → Home). M1 đang làm: đã có `LevelModel`, `RingTopology`, `SolutionBends`, `IEdgeShape`/`HermiteEdgeShape`, `RegionMask` (gồm hợp mặt nạ màn gấp), `MatchScorer` (giao chia hợp, phạt độ uốn); Data đọc file level JSON (`LevelJson`). Chốt: `PinBoard` (ghép cặp gần nhất, chốt của node, đích độ uốn theo chốt), `PinRelabeler` (đánh số lại khi đặt theo phép xoay hay soi gương), `INodeConstraint` với `PinMagnet`, và `BendMagnet`. Test đối chiếu 14 level web-demo cùng 7 cách đặt xoay và soi gương của alt-solve.js: Sinh vị trí đầu: `SeededRandom` (FNV-1a + mulberry32, cùng dãy số với bản web), `TierParams`/`StartGenParams`, `StartPositionGenerator` sinh lại đúng vị trí đầu, độ uốn đầu, cạnh phải tự uốn và vị trí kim đã ghi trong 14 file level. Bộ lọc chạm: `TouchArbiter` (vùng chọn theo mật độ, 3 lớp, kim màn gấp) với các tình huống của đặc tả. Điểm sáng: `IRunnerRule`/`ConstantSpeedRule`, `RunnerSimulator` (gắn cạnh và tỉ lệ, báo mọi node qua, chạy ngược), `CutTiming` (hệ số theo chu vi, khớp bảng số của đặc tả), `Pentatonic` (thang leo qua quãng tám). Kiểm tra level: `LevelValidator` trả `ValidationReport` (lỗi và cảnh báo có mã), 14 level web-demo không lỗi, hai màn gấp mức dễ có cảnh báo lệch khoảng độ khớp đã biết. EditMode 180/180, PlayMode 1/1. Đo trên Editor: dựng mặt nạ và chấm điểm 1,7 ms mỗi khung ở màn nặng nhất (ghi ở đặc tả mục Hiệu năng). M1 còn: đo trên máy Android. M2 đang làm (2026-11-11): `PuzzleState` (Core/Session) giữ vị trí node, độ uốn, kim, độ khớp và chốt, nhận lệnh kéo và thả node, dây, kim theo đúng luật thả tay của bản web (đặt hẳn vào chốt, thả dây vào đích, kim về trục, đánh số lại, xét thắng); `IWinCondition` (ngưỡng, đủ chốt), `IHintProvider` (`FarthestHintProvider`), ràng buộc khung vải và mép gấp, `BendDrag` (hệ số theo điểm bắt). Data: `GameplayBalanceConfig`, `InputConfig` (số pt quy đổi theo cỡ khung vải), `LevelCatalog`; asset mặc định tạo bằng menu GraphNode/Content/Create Missing Default Configs. Test chơi trọn màn qua `PuzzleState` (viên kem, lá xoay một bước, trái tim gấp), kéo và tính lại không cấp phát. EditMode 192/192. Hiển thị bản thử M2 theo hình bản web (người dùng chốt): sprite xuất bằng `Prototype/web-demo/tools/export-sprites.html` (khung vải, thẻ thông tin, thanh khớp, node, chốt) vào `Assets/Art/Sprites/WebDemo` (3x, `WebDemoSpriteImporter` đặt 3 px mỗi unit để 1 unit = 1 pt của bố cục 390×844); sợi chỉ, hình mẫu nét đứt và hình nhỏ trong thẻ dựng bằng `StrokeMesh` (một mesh, không cấp phát mỗi khung); vùng tô là chính mặt nạ chấm điểm 200×200 vẽ thành texture (khác bản web vẽ đa giác: mép mềm hơn nhưng luôn đúng vùng được chấm). `Gameplay`: `FabricLayout`, `CameraFit`, `PointerInput` (Input System, một ngón, hủy khi mất focus), `PuzzleView`, `PuzzleController` (kéo tương đối, nâng node khi cảm ứng). `GameplayScope` đọc level từ `LevelCatalog`; thắng thì phát `LevelResult` và chơi lại sau 1,5 s; Home tự vào viên kem (`devAutoStartLevel`, bỏ khi Home có giao diện). Đã chạy trong Editor và chụp màn hình; chưa thử kéo bằng tay trong Editor và chưa chạy trên máy. Thẻ bên phải (người dùng đổi 2026-11-11, khác bản web): hàng "Bộ vải ghép" với ô mảnh nét đứt ở trên, "Độ khớp" và thanh khớp ngay dưới; số ô tạm đặt tay trên `PuzzleView` (`pieceSlots`) cho tới khi có ProductDefinition, ô chưa vẽ mảnh đã ghép. Thêm (M3 bắt đầu): cây kéo chạy viền theo `RunnerSimulator` với tốc độ trong cấu hình, hai nửa lưỡi xuất từ web xoay quanh đinh tán mở khép, vệt 7 chấm vàng phía sau; node nảy 1,3 lần khi kéo đi qua; node thả vào chốt trượt tới chốt (0,12 s) thay vì nhảy; đánh số lại theo chốt đổi chỗ cả vị trí đang hiển thị. Chưa kiểm chứng chuyển động trong Editor: Editor không chạy khung hình khi không được focus nên ảnh chụp qua MCP chỉ thấy cây kéo ở node đầu. Chuỗi thắng (Gameplay/Presentation): `IPresentationStep` chạy tuần tự bằng UniTask có token theo scene, `SnapStep` (node và dây về lời giải cùng tốc độ, node mờ còn 35% và nhỏ còn 75%, ít nhất 0,48 s) rồi `CutStep` (kéo cỡ 20 pt chạy dọc viền mẫu theo `CutTiming`, nét cắt mực bám sau, node chạm thì sáng và nảy, lớp kem mờ phủ hình mẫu), chạm trong chuỗi thì tua nhanh 1,5 lần; thông số trong `GameplayBalanceConfig` (`WinSequenceParams`). Test PlayMode giải viên kem qua `PuzzleState` trong scene thật rồi chạy trọn chuỗi, nhận `LevelResult` thắng (PlayMode 2/2). Thêm sau cắt: `LiftStep` (mảnh nhấc 12 pt, to 1,04 lần, lắc nhẹ; lỗ màu hồng đất và viền chỉ nét đứt ở chỗ cũ), `FillStep` (màu vải loang từ đáy lên, chuyển sắc tròn ba tông của `FabricDefinition` và viền mực), `FlyStep` (bay theo cung vào ô của mảnh trong hàng Bộ vải ghép); vẽ bằng `PieceView`. Data: `FabricDefinition` và `FabricCatalog` (Content/Fabrics, vải viên kem tạo bằng menu GraphNode/Content/Create Scoop Fabric), `LevelCatalog.TryLoad` trả thêm `LevelInfo` (vải, sản phẩm, ô); vải trong `LevelRequest` đè lên vải của level. Chưa xem bằng mắt các bước nhấc, đổ màu, bay (chỉ chạy qua test PlayMode). Âm thanh: `AudioService` (Services/Audio, pool 12 giọng 2D, tra clip theo âm sắc và bậc, âm lượng tuyệt đối như WebAudio chia âm lượng tham chiếu 0,1 của clip), dựng trong `AppScope` từ `AudioLibrary` gán ở Boot, Home, Gameplay. Phát ở đúng chỗ bản web: nốt khi kéo qua node (nhỏ lại khi đang kéo), chạm vùng hút chốt, cắm chốt leo theo số chốt (chốt cuối thêm quãng 5), dây khớp viền, thả, chạm node khóa, hợp âm thắng, nốt leo khi lưỡi kéo chạm node trong cảnh cắt. Một `AudioListener` duy nhất nằm trên đối tượng phạm vi App (sống suốt phiên). Phản hồi khớp (`FeedbackView`, theo bản web): sóng tỏa và quầng ở chốt trống khi kéo node và khi để yên quá 2,8 s; gợi ý uốn cho dây đã có đích theo chốt mà lệch từ 1,2% (mảng trăng khuyết thở, hào quang tơ, sóng nét đứt trôi về cung đích, cung đích nét đứt, nút cúc len giữa dây; đậm hơn sau 1,8 s để yên); vệt chỉ vàng lóe khi dây khớp viền và khi cắm chốt làm dây kề khớp (kèm tiếng gảy, trễ 50 ms). Vẽ chung mesh dùng lại mỗi khung. Test PlayMode kiểm tra quầng chốt khi để yên và nút cúc len khi đủ chốt mà chưa uốn (PlayMode 3/3); test PlayMode dọn bằng scene trống trước khi hủy phạm vi App. Chưa có tiếng chỉ căng liên tục khi kéo (tổng hợp sống, không phải clip) và rung (`IHaptics` còn rỗng); chưa nghe thử trên máy. Chưa có: bảng kết quả; hiệu ứng khớp dây; gợi ý; hình màn gấp (kim, lớp mờ, bản soi gương, lật bung).

**Ý chính:** game chia thành một lõi C# thuần (hình học và luật chơi) và các module Unity theo tính năng. Các module nói chuyện với nhau qua hợp đồng chung (dữ liệu vào ra của một màn, thông điệp, interface dịch vụ). Meta loop sau này là một module mới cắm vào các hợp đồng đó, không phải sửa phần chơi màn.

---

## Bàn giao (2026-11-12, đọc trước khi làm tiếp)

Đoạn "Trạng thái (2026-11-11)" phía trên là lịch sử theo mốc M0–M2; mục này là ảnh chụp mới nhất để người hay AI khác làm tiếp.

Phần dưới là bàn giao **triển khai Unity 17 mảnh trước lần đồng bộ web mới**. Các việc chuyển bộ web 24 mảnh sang Unity chưa làm, được tách rõ ở mục Bàn giao đồng bộ web-v2 → web-demo tiếp theo.

**Đã chạy trọn vòng demo trong Unity:** Home tự vào màn đầu → chơi (17 màn bản web 2, chương ch01–ch06) → chuỗi thắng (snap, cắt, nhấc, đổ màu, bay vào ô Bộ vải ghép) → mảnh kế của cùng sản phẩm dựng ngay trong scene Gameplay (không nạp lại scene) → xong mảnh cuối thì về Home, màn may đặt các mảnh lên sản phẩm → sang màn đầu của sản phẩm kế.

**Commit gần nhất:** `bff266d` (sửa camera của Canvas HUD để mảnh bay vào ô hiện trên màn hình). Mọi việc sau commit này **chưa commit**, gồm:
- Safe area: `FrameFit` (Core), `SafeFrame`, `SafeFrameFitter` (UI), `CameraFit`; chỉ dải nội dung y 72–824 pt phải nằm trong vùng an toàn (mục 5.13).
- Snap khi thả tay ba lớp (đặc tả mục Snap khi thả tay): `PuzzleState.Ready` (lấp lánh là thả thắng), giữ sẵn sàng (`ReadyLatchParams`), `ReleaseRewind` (bỏ cú trượt lúc nhấc tay), vùng hút có độ trễ và snap khi thả trong `PinMagnet`, `BendMagnet`; số tạm trong asset cấu hình, đặt bằng menu `GraphNode/Config/Apply Snap Feel Preset`.
- Chuỗi thắng: vùng tô bám hình đang snap (`PuzzleState.RenderRegion`), xóa quầng sáng khi vào cảnh cắt, lớp gợi ý (`FeedbackView`) vẽ ở chế độ ẩn trong chuỗi thắng nên không đọng viền vàng.
- Ô Bộ vải ghép dùng sprite `slot_empty` của bản web (`Slot.prefab`).
- Màu mảnh vải thống nhất: `PieceTone`, `UIShapeGraphic.SetFillTexture`, Canvas HUD và màn may bật `vertexColorAlwaysGammaSpace`; viền mảnh nhỏ thu theo tỉ lệ, vẽ liền nối góc.
- Đồ họa: URP MSAA 4x, tắt HDR (`Assets/Settings/UniversalRP.asset`); vùng tô theo đa giác sợi chỉ (`FillPolygon`, lớp `FillPolygon` trong prefab PuzzleBoard), viền tự cắt hay màn gấp thì về mặt nạ.
- Chuyển màn: chờ 0,3 s sau khi mảnh đáp vào ô; màn kế dựng tại chỗ (`GameFlow.InPlaceLevelLoader`, `PuzzleView.Unbind`, `PuzzleController.Begin` gọi lại được).
- Tài liệu: hai file này.

**Không được commit (việc riêng của người dùng):** `ProjectSettings/ProjectSettings.asset`, `Assets/Art/Fonts/Font`, `Assets/Art/Fonts/Baloo2/static/Baloo2-Bold SDF.asset`, `Assets/Musics`, `Assets/Texture2D/2Tods`, `Assets/Texture2D/Connect. Life`, `Assets/Docs/ColorPageData` (tách từ game khác, chỉ dùng demo), mọi thay đổi trong `Prototype/web-v2`, `Prototype/web-v3` và các file `Prototype/web-demo` khác `tools/export-content.js`. File đặc tả có cả chỉnh sửa chưa commit của người dùng lẫn phần do Claude thêm: khi commit, chỉ đưa phần của mình (hỏi người dùng nếu không tách được). Luôn stage theo tên file.

**Kiểm thử:** EditMode 429/429 (2026-11-12). Người dùng tự thử PlayMode bằng tay để có phản hồi cảm giác; AI không chạy bộ PlayMode và không vào Play mode khi chưa được nhờ. Bộ PlayMode có vài test giả định mỗi màn nạp lại scene (trước khi có nạp màn tại chỗ), cần sửa khi chạy lại. Chưa đo trên máy thật (60 fps với MSAA 4x, vùng tô đa giác mỗi khung).

**Cách làm việc đã thống nhất:** trả lời bằng tiếng Việt; commit khi được bảo, mỗi commit một việc; không sửa tay YAML (`.unity`, `.prefab`, `.asset`), dùng MCP hoặc menu Editor (các script dựng prefab ở `Scripts/Editor/Content/*Scaffold.cs` có bước nâng cấp prefab đã có); không thêm package, không đổi ProjectSettings khi chưa hỏi; không tự bịa số cân bằng, số tạm ghi vào mục "Cần chốt" của đặc tả; giao diện production nằm trong prefab và Canvas; bản web `Prototype/web-demo` là mốc đối chiếu hình và luật cho bản demo Unity.

**Chờ người dùng quyết hoặc thử:**
- Thử tay bằng Play: snap mới, chuỗi thắng, ô slot, màu mảnh, độ sắc nét, chuyển màn tại chỗ, safe area trên Device Simulator.
- 4 màn có node bắt đầu trong tầm snap khi thả (đặc tả, mục Cần chốt): sinh lại vị trí đầu với khoảng cách 7,5% hay chấp nhận.
- Số tạm của snap (chốt 6% / 7,5%, dây 5% / 6%, giữ sẵn sàng 0,1 s / 0,15 s, lùi 0,08 s).

**Việc tiếp theo đã đề xuất (chưa làm):** bảng kết quả sau khi thắng; thanh Độ khớp có Canvas con riêng; chuyển script `SewingScreen` lên gốc prefab; đóng dấu, hơi là và trang trí ở màn may; bố cục bàn chơi lấy từ neo trong scene thay vì hằng số trong `FabricLayout` (cần khi hỗ trợ nhiều tỉ lệ màn hình).

## Bàn giao đồng bộ web-v2 → web-demo (2026-11-12)

**Lịch sử trước lần nhập Unity 27 mảnh:** mục này ghi cuộc đồng bộ web 24 mảnh trước đó và kế hoạch khi ấy. Trạng thái mới nhất là mục Bàn giao Unity dùng trực tiếp web-v2 ở đầu tài liệu; không tiếp tục dùng các lệnh xuất qua web-demo ở mục lịch sử này.

### Phạm vi đã làm và cách lấy context

- Đã đọc `CLAUDE.md`, đặc tả, tài liệu này, hai handoff của v2 và diff source thực tế. Đã đồng bộ 9 file chạy và 4 script kiểm tra, giữ nguyên source v2 và các công cụ riêng của web-demo. Không sửa code C#, scene, prefab, asset, content hoặc fixture Unity trong lần này.
- Runtime web: `Prototype/web-demo/web/{core.js,levels.js,startgen.js,game.js,mask.js,thresholds.js,index.html,cat-vai-nam.html,server.js}`. Kiểm tra: `Prototype/web-demo/{check.js,smoke2.js,alt-solve.js,bend-target.js}`. `core.js` và `mask.js` không đổi so với demo trước; thay đổi lớn nằm ở dữ liệu, generator, hành vi theo tier và trang trí.
- Mốc hành vi/thông số mới là mục **Đồng bộ web-v2 ngày 2026-11-12 và phạm vi chuyển sang Unity** trong đặc tả. Nhật ký v2 có lịch sử nhiều bộ màn đã bỏ, và chưa ghi hết tier/threshold mới nhất; luôn kiểm tra source hiện tại, không chép nguyên handoff thành yêu cầu mới.
- Web hiện có 8 sản phẩm/24 mảnh; kiểm tra trên đĩa thấy Unity còn 17 level nội dung, 17 fixture `WebDemoV2`, sản phẩm cũ trong `web-products.json`. Đồng bộ web không làm các bộ này tự tiến lên 24 mảnh. Bộ `WebDemo` 14 mảnh còn dùng để kiểm tra cơ chế gấp.

### Chênh lệch cần xử lý trước khi nhập bộ 24 mảnh

| Phần | Hiện trạng Unity đọc từ source | Đích chuyển từ web và điểm cần giữ |
| --- | --- | --- |
| Mức độ khó | `Core/Levels/LevelModel.cs` có Easy/Medium/Hard; `Data/Serialization/LevelJson.cs` từ chối chuỗi lạ | Bộ 24 mảnh chỉ dùng Medium/Hard nên đọc được enum. Hỗ trợ Hell là việc mở rộng riêng: thêm cuối enum để giữ giá trị serialized cũ, thêm parser/config và test khi đưa tier này vào |
| Sinh vị trí đầu | `Core/Generation/StartGenParams.cs`: tier cũ 3/6/9 node, `MinGap=0.12`, 200 lần thử; `StartPositionGenerator` còn thuật toán cũ | Tham số 4 tier, gap 0.20, cạnh uốn 0.28, lọc lề đường cong, số lần thử theo tier và thứ tự RNG mới. Chưa thể chỉ xuất JSON rồi coi parity generator đã đạt |
| Kiểm tra level | `Core/Levels/LevelValidator.cs` kiểm tra điểm, sinh lại, khoảng cách/chốt theo profile cũ | Bổ sung các cổng bắt buộc ở đặc tả; tách profile cũ/mới khi chạy regression. `LevelCatalogBuilder` hiện vẫn đưa level có lỗi luật vào catalog và báo lỗi, nên thao tác Rebuild không chứng minh dữ liệu hợp lệ; phải đọc report và chặn phát hành khi có lỗi |
| Nam châm và thắng | `GameplayBalanceConfig` truyền một bộ số sang `PuzzleConfig`; có preset snap Unity, hysteresis, Ready latch và rewind | Resolve cấu hình theo tier ở biên Data/App; Core nhận tham số thuần. Giữ preset snap đã thử tay, ghi rõ profile dùng cho parity web và profile dùng khi chơi Unity; không rải nhánh tier vào từng View |
| Feedback/HUD | `Gameplay/View/FeedbackView.cs`, `Gameplay/Hud/HudView.cs` đang theo bộ thường | Truyền các cờ hiển thị từ profile: nhãn tier, nhắc nhịp dây, hình mẫu/chốt/nút uốn. Hell ẩn dữ liệu gợi ý trên bàn nhưng Core vẫn kiểm tra đủ chốt; không đổi scorer để tạo độ khó |
| Gợi ý | Core có `IHintProvider`, `FarthestHintProvider`; luật booster của Unity có mô tả riêng | Web đặt 3 lượt/sản phẩm hoặc 1 nếu có Hell. Chỉ áp số prototype vào cấu hình demo khi triển khai; không tự thay kinh tế booster của bản chính thức |
| Khay/màn may | `ProductDefinition` đã có `Pieces`, `BackToFront`, `StageColor`; `SewingScreen.Homes` mới có bố cục 1–3 mảnh, mảnh thứ tư sẽ dùng trùng chỗ cuối | Bổ sung bố cục và scale cho Bonsai 4 mảnh trước khi nhập sản phẩm này; kiểm tra hàng Bộ vải ghép, mảnh bay vào ô, khay nổi, kéo/thả và safe area |
| Lớp và hình trang trí | `tools/export-content.js` xuất hình level, màu vải, vị trí ghép, thứ tự lớp và nền; `ProductDefinition` chưa có dữ liệu decor/seams | Giữ `PRODUCTS.order/place`, `DECOR_TF`, `clipTo/before/after`; exporter hiện không xuất decor hay seams. Trang trí, ép khuôn và khói cần asset/presentation Unity riêng, không tự có sau Import |

### Trình tự triển khai tiếp trên Unity (chưa thực hiện)

1. **Khóa mốc reference:** đối chiếu SHA-256 13 file đích với v2 và ghi phiên bản nguồn cùng fixture mới. Dùng `levels.js` sau khi chạy `startgen.js`, không lấy `start` ghi sẵn trước bước sinh. Không chỉnh ngưỡng/source web trong lúc chuyển.
2. **Cập nhật và kiểm tra Core:** thêm profile generator/validator mới, cấu hình tier ở Data; giữ profile cũ để test 14 + 17 mảnh vẫn có ý nghĩa. Test generator theo seed, độ uốn, điểm/mặt nạ, chốt một-một, xoay/soi gương, lề đường cong và hủy kéo dây trả lại độ uốn. Các số mới đi qua config/struct tham số, Core không phụ thuộc UnityEngine.
3. **Xuất fixture riêng:** từ gốc repo chạy `node Prototype/web-demo/export-fixtures.js Assets/Tests/EditMode/Fixtures/WebDemoV2Latest` khi bắt đầu triển khai. Luôn truyền đích, vì mặc định ghi vào bộ `WebDemo` cũ. Cập nhật loader/test để chạy bộ 24 mảnh mới và giữ hai bộ regression cũ; kiểm tra đủ 24 `.level.json` + `expected.json`. Cả exporter fixture và content hiện không xuất `gen` override: `sunflower_petals` đang có `edge: 0.08, tries: 4000`, cần mang sang `startGenOverride`/cấu hình tương đương và truyền đúng cho test tái sinh; không bỏ qua bằng cách tắt kiểm tra.
4. **Nhập nội dung sau khi Core đạt:** `node Prototype/web-demo/tools/export-content.js` ghi đè 17 file trùng id và thêm 7 file (4 Bonsai + 3 Dâu) trong `Assets/Content/Levels/Chapter01`, cùng `web-fabrics.json` và `web-products.json`. Script không có chế độ dry-run; chỉ chạy khi đã sẵn sàng cập nhật nội dung. Dữ liệu chương tự theo `PRODUCTS` thành ch01…ch08 dù chung thư mục Chapter01. Kiểm tra diff, sau đó dùng menu `GraphNode/Content/Import Web Demo Content` và kiểm tra lại catalog/asset trong Editor; không sửa YAML hay tạo lại GUID.
5. **Đồng bộ View và Meta:** làm bố cục 4 mảnh, dùng `BackToFront` tách khỏi thứ tự chơi; so Kem, Bonsai, Dâu có lớp đặc biệt. Tái dựng decor bằng asset/mesh và `IPresentationStep` thích hợp; giữ timing ép 0.20/0.10/0.30 s, loang 0.60 s, nhịp decor 0.24 s và khói v2. Chỉ dùng web làm mốc hình cho demo, production vẫn theo thiết kế đã duyệt. Không đưa code Canvas/WebAudio vào Unity.
6. **Nghiệm thu:** EditMode xanh cho cả ba bộ dữ liệu; catalog không lỗi; chơi và ghép 8 sản phẩm, không trùng khay Bonsai, không sai lớp Dâu; xác minh Ready và thả thắng theo cùng profile. PlayMode/thử tay thực hiện khi được người dùng yêu cầu theo quy ước bàn giao phía trên. Đo 60 fps trên thiết bị trước khi tuyên bố đạt production; Hell cần level/fixture riêng nếu triển khai, hiện chưa được bao phủ bằng 24 mảnh này.

Không cần đổi sơ đồ assembly: Core giữ hình học/luật, Data giữ cấu hình và định nghĩa, Gameplay giữ input/presentation, Meta giữ màn may, App chọn profile và nối luồng qua hợp đồng Foundation. Tận dụng `INodeConstraint`, `IPinRule`, `IWinCondition`, `IHintProvider` và `IPresentationStep` hiện có.

### Kiểm chứng của lần đồng bộ này

`node Prototype/web-demo/check.js`: 24/24 đạt cổng nội dung, không có cảnh báo generator. `smoke2.js`: giải/ghép 8/8 sản phẩm. `alt-solve.js`: 16 trường hợp đạt. `bend-target.js`: 6 trường hợp đạt. Cả bốn exit 0. Đối chiếu SHA-256 13 file đích và toàn bộ file nguồn để xác nhận đồng bộ đúng và không sửa v2.

Smoke dùng Canvas giả lập, không kiểm tra pixel/âm thanh/trình duyệt. Chưa chạy Unity test, Play Mode, nhập asset, đo thiết bị hoặc xuất bản lại web trong lần này. Các kết quả Unity 429/429 phía trên là lịch sử, không phải kiểm chứng bộ 24 mảnh mới.

## 1. Nguyên tắc

1. **Lõi thuần, hiển thị mỏng.** Mọi tính toán có thể sai (viền ngoài, điểm khớp, ghim, điểm sáng) nằm trong `GraphNode.Core`, không tham chiếu UnityEngine, chạy được trong test EditMode và tái hiện được theo từng bước thời gian.
2. **Dữ liệu điều khiển.** Level là file JSON gốc có `schemaVersion`; chương, sản phẩm, khách và thông số cân bằng là ScriptableObject. Thêm màn hay chỉnh số không sửa code.
3. **Phụ thuộc một chiều.** Module tính năng không tham chiếu lẫn nhau. Gameplay không biết Meta, Meta không biết bên trong Gameplay. Chỉ `GraphNode.App` biết tất cả để nối lại.
4. **Mở rộng bằng thêm, không bằng sửa.** Cơ chế mới đi qua các điểm mở rộng có sẵn (`IEdgeShape`, `INodeConstraint`, `IWinCondition`, `IPinRule`, `IRunnerRule`, `IHintProvider`, `IPresentationStep`, phần lưu theo mục). Không rải `if (levelType == ...)` trong code chơi.
5. **Bất đồng bộ có vòng đời.** Mọi tác vụ chờ (animation, nạp dữ liệu) dùng UniTask kèm `CancellationToken` gắn với đối tượng hoặc phiên chơi.
6. **Đo được.** Mỗi màn phát ra kết quả và sự kiện telemetry đủ để đo các chỉ số trong đặc tả.

---

## 2. Công nghệ

| Hạng mục | Lựa chọn | Trạng thái | Lý do |
| --- | --- | --- | --- |
| Engine | Unity 2022.3.62f3 LTS | Đã có | Bản LTS, hỗ trợ C# 9 |
| Render | URP 14.0.12, Renderer 2D | Đã có | SRP Batcher, 2D lights nếu cần |
| Input | Input System 1.14.2 | Đã có | Một hành động con trỏ cho cảm ứng và chuột |
| Bất đồng bộ | UniTask (`Assets/Plugins/UniTask`) | Đã có | Không cấp phát, có CancellationToken, thay coroutine |
| Tween | DOTween (bản dll trong `Assets/Plugins/Demigiant`) | Đã có | Trình diễn và UI. Muốn `await` tween bằng UniTask phải bật define `UNITASK_DOTWEEN_SUPPORT` (đổi ProjectSettings, **cần duyệt**) |
| Chữ | TextMeshPro 3.0.7 | Đã có | Font Baloo 2 có đủ ký tự tiếng Việt |
| Test | Test Framework 1.1.33 | Đã có | EditMode cho lõi, PlayMode cho luồng màn |
| JSON | Newtonsoft Json (`com.unity.nuget.newtonsoft-json` 3.2.2) | Đã có | Phụ thuộc trực tiếp của project, không còn dựa vào gói MCP. `JsonUtility` không làm được dictionary và kiểu đa hình mà save và level cần |
| Tiêm phụ thuộc | Nối thủ công qua hàm khởi tạo (pure DI) ở M0 tới M3; xem lại VContainer trước khi làm meta mở rộng | **Đề xuất, cần chốt** | Không thêm gói. Mọi lớp nhận phụ thuộc qua hàm khởi tạo, mỗi scene một lớp nối trong `App`. Khi phần nối dài và khó theo dõi thì chuyển sang VContainer, chỉ sửa phần nối |
| Hình học | Tự viết trong Core | Không thêm gói | Đồ thị nhỏ (tới 14 node); giữ đúng cách tính của bản thử (mặt nạ 200×200) để số liệu đối chiếu khớp. Clipper2 để dành nếu cần phép đa giác chính xác (vùng cấm, khoét lỗ) |
| Nội dung | Level: file JSON là bản gốc. Định nghĩa có asset (khách, sản phẩm, vải, cấu hình): ScriptableObject | Không thêm gói | JSON dễ xem khác biệt trong git, dễ gộp, kiểm tra được trong test thuần C#, sau này tải từ xa được. Level không cần tham chiếu asset trực tiếp, chỉ dùng id |
| Addressables | Không dùng ở bản đầu | Để sau | Thêm khi cần cập nhật level từ xa hoặc khi meta có nhiều art |
| Ngôn ngữ | `ILocalizer` và bảng chuỗi riêng | Để sau mới thay | Có thể đổi sang gói Unity Localization mà không sửa nơi gọi |
| Telemetry, crash, remote config | Interface trong Foundation | Chốt nhà cung cấp sau | Firebase hoặc Unity Gaming Services; code chơi không gọi thẳng SDK |
| CI | GitHub Actions + GameCI | **Đề xuất, cần chốt** | Cần license Unity cho máy CI |
| Gói không dùng | Visual Scripting (`com.unity.visualscripting`) | Đã gỡ | Không dùng, làm chậm biên dịch |
| Gói chỉ dùng khi phát triển | MCP for Unity | Giữ ở Editor | Gỡ khỏi bản phát hành (xem CLAUDE.md mục Build). `manifest.json` đang trỏ vào nhánh `#main`, mỗi lần nạp lại có thể ra bản khác: **đề xuất ghim vào một tag hoặc commit, cần duyệt** |
| Timeline | Đã có | Tùy chọn | Có thể dùng cho cảnh lộ diện sản phẩm |

---

## 3. Kiến trúc tổng thể

### 3.1 Các assembly

| Assembly | Chứa gì | Tham chiếu |
| --- | --- | --- |
| `GraphNode.Core` | Hình học, đồ thị, viền ngoài, điểm khớp, luật thắng, điểm sáng, ghim, kiểm tra level. C# thuần | Không gì cả (`noEngineReferences: true`) |
| `GraphNode.Foundation` | Hợp đồng dùng chung: dữ liệu vào ra của màn, thông điệp, interface dịch vụ, message bus, máy trạng thái, log | UniTask |
| `GraphNode.Data` | ScriptableObject định nghĩa level, chương, sản phẩm, cấu hình cân bằng; DTO JSON; chuyển đổi phiên bản | Core, Foundation |
| `GraphNode.Services` | Cài đặt dịch vụ: âm thanh, nốt nhạc, rung, lưu trữ, telemetry, chuỗi, nạp asset | Foundation, UniTask, Newtonsoft |
| `GraphNode.UI` | Khung giao diện: điều hướng màn hình, popup, toast, nút chung, khung vùng an toàn | Core (chỉ `FrameFit`), Foundation, UniTask, DOTween, TMP |
| `GraphNode.Visuals` | Hiển thị dùng chung cho cả màn chơi và tiệm may: `ShapePreview` (vẽ hình mẫu nét đứt), vật liệu vải (`FabricMaterial`), nhân vật nhiều lớp (`CharacterView`) | Data, Foundation, UniTask, DOTween |
| `GraphNode.Gameplay` | Phiên chơi một màn: máy pha, input kéo, hiển thị đồ thị, điểm sáng, trình diễn thắng, HUD trong màn | Core, Data, Foundation, UI, Visuals, UniTask, DOTween, Input System, TMP |
| `GraphNode.Meta` | Tiệm may bản đầu: khách ở quầy, đơn nhiều mảnh, tiến trình. Sau này: khách có câu chuyện, lookbook, vải, nâng cấp tiệm, tiền công. Tách thành nhiều assembly khi lớn (mục 6) | Data, Foundation, UI, Visuals |
| `GraphNode.App` | Điểm khởi động, composition root, luồng scene | Tất cả ở trên |
| `GraphNode.Editor` | Level Editor, trình kiểm tra level, chốt chặn build | Core, Data, Foundation (chỉ Editor) |
| `GraphNode.Tests.EditMode` | Test lõi và dữ liệu | Core, Data, Foundation |
| `GraphNode.Tests.PlayMode` | Test luồng màn từ vào tới bảng kết quả | App, Gameplay, Data |

```mermaid
flowchart TD
    App["GraphNode.App<br/>khởi động, nối module, luồng scene"]
    Gameplay["GraphNode.Gameplay<br/>phiên chơi một màn"]
    Meta["GraphNode.Meta<br/>tiệm may: khách, đơn, tiến trình"]
    UI["GraphNode.UI<br/>khung giao diện"]
    Visuals["GraphNode.Visuals<br/>hình mẫu, vải, nhân vật"]
    Services["GraphNode.Services<br/>âm thanh, lưu, telemetry"]
    Data["GraphNode.Data<br/>level, cấu hình"]
    Foundation["GraphNode.Foundation<br/>hợp đồng, message bus"]
    Core["GraphNode.Core<br/>C# thuần"]

    App --> Gameplay
    App --> Meta
    App --> Services
    Gameplay --> UI
    Gameplay --> Data
    Gameplay --> Core
    Meta --> UI
    Meta --> Data
    Gameplay --> Visuals
    Meta --> Visuals
    Visuals --> Data
    Visuals --> Foundation
    UI --> Foundation
    UI --> Core
    Gameplay --> Foundation
    Meta --> Foundation
    Services --> Foundation
    Data --> Core
    Data --> Foundation
```

**Luật phụ thuộc:** không mũi tên nào chỉ vào `App`. Không có mũi tên giữa `Gameplay` và `Meta`. `Core` không chỉ ra đâu cả. Vi phạm luật này là lỗi review.

### 3.2 Gameplay và Meta nói chuyện thế nào

- **Vào màn:** Meta gửi `LevelRequest` gồm `levelId`, `fabricId` (tùy chọn, đè lên vải mặc định của level khi người chơi tự chọn vải), số booster người chơi đang có theo từng loại (bản đầu: booster gợi ý), danh sách `modifiers` chung và `donePieces` (id các mảnh cùng sản phẩm đã xong, để hàng Bộ vải ghép vẽ lại vào đúng ô; Gameplay không giữ tiến độ). Chưa có Meta thì `App/Flow/DevLevelChain` tạo yêu cầu kế: mảnh sau theo thứ tự catalog, cùng sản phẩm thì mang theo các mảnh đã xong, sang sản phẩm mới thì trống. Gameplay chỉ hiểu booster và modifier qua interface, không biết chúng đến từ cửa hàng hay phần thưởng.
- **Ra màn:** Gameplay phát `LevelResult` lên message bus, gồm: `levelId`, `fabricId` thực dùng, kết quả (thắng hay bỏ), số booster đã dùng theo từng loại, số liệu chơi (thời gian, số lần kéo, đặt lại, đảo chiều, lần kiểm tra thất bại). Meta trừ booster và lưu; Gameplay không ghi save. Thoát giữa màn cũng phát `LevelResult` (kết quả "bỏ") nên booster đã dùng vẫn được trừ. Hình mảnh vải không cần gửi kèm: Meta lấy từ `targetShape` của `levelId`. Meta nghe để cho mảnh bay vào thẻ đơn, mở màn tiếp, đặt mảnh vào sản phẩm, tính thưởng. Telemetry nghe để gửi sự kiện.
- **Chuyển cảnh:** cả hai phía gọi `ISceneTransition` (mục 5.11), không tự nạp scene.
- **Lưu:** mỗi module có mục lưu riêng. Thêm module meta là thêm mục lưu, không đụng mục cũ.

---

## 4. Cấu trúc thư mục

Giữ các thư mục đang có (`Plugins`, `Settings`, `Docs`, `Resources`). `SampleScene` sẽ được thay bằng ba scene thật.

```text
Assets/
├── Docs/                         Đặc tả, kiến trúc, wireframe Home dọc
├── Plugins/                      Bên thứ ba (UniTask, DOTween). Không sửa
├── Settings/                     URP, Renderer 2D (đã có)
├── Resources/                    Chỉ cấu hình của plugin (DOTweenSettings). Không thêm asset game
├── Scenes/
│   ├── Boot.unity                Khởi tạo dịch vụ, nạp save và cấu hình
│   ├── Home.unity                Tiệm may: khách ở quầy, bong bóng suy nghĩ, thẻ đơn
│   └── Gameplay.unity            Một scene dùng chung cho mọi level
├── Scripts/
│   ├── Core/                     GraphNode.Core
│   │   ├── Geometry/             Float2, đoạn, đường gấp khúc, giao điểm, cong Hermite
│   │   ├── Graph/                NodeId, loại node, đồ thị, trạng thái vị trí
│   │   ├── Shapes/               IEdgeShape: cạnh uốn theo độ uốn (Hermite pha tiếp tuyến), độ uốn lời giải
│   │   ├── Constraints/          INodeConstraint: khóa, giới hạn khung vải, hút về chốt, hút độ uốn, mép gấp, khoảng kim
│   │   ├── Outline/              Mặt nạ vùng tô, viền ngoài
│   │   ├── Scoring/              Điểm khớp, độ lệch viền
│   │   ├── Rules/                IWinCondition: ngưỡng khớp, đủ chốt, vùng cấm (sau); IHintProvider
│   │   ├── Session/              PuzzleState: trạng thái màn và lệnh kéo, thả; PuzzleConfig
│   │   ├── Runner/               Mô phỏng điểm sáng: chiều dài cung, chiều chạy, hệ số tốc độ khi thắng
│   │   ├── Pins/                 Chốt trên viền mẫu: ghép node với chốt, bộ đếm, đánh số lại theo chốt
│   │   ├── Fold/                 Gấp vải: nửa vòng, gộp mặt nạ hai nửa, vòng viền nhiều lớp (có lỗ), đoạn cắt, khoảng kim
│   │   ├── Generation/           Sinh vị trí ban đầu theo mức độ khó, RNG có hạt giống (dùng bởi Level Editor)
│   │   ├── Input/                TouchArbiter: bộ lọc chạm thuần (node, dây, kim), test EditMode được; Gameplay/Input quy đổi pt và đọc Input System
│   │   └── Levels/               Mô hình level lúc chạy, trình kiểm tra level
│   ├── Foundation/               GraphNode.Foundation
│   │   ├── Contracts/            LevelRequest, LevelResult, các thông điệp
│   │   ├── Services/             IAudioService, IHaptics, ISaveService, IAnalytics, ILocalizer, IAssetProvider, IClock
│   │   ├── Messaging/            Message bus có kiểu
│   │   ├── StateMachines/        Máy trạng thái bất đồng bộ dùng chung
│   │   └── Logging/              Log có thể loại bỏ khi build phát hành
│   ├── Data/                     GraphNode.Data
│   │   ├── Definitions/          LevelDefinition (đọc từ JSON), LevelCatalog, ChapterDefinition, ProductDefinition, PinDefinition, DepthProfile
│   │   ├── Configs/              Cấu hình cân bằng, điểm sáng, input, âm thanh, trình diễn, DifficultyTierConfig
│   │   └── Serialization/        DTO JSON, chuyển đổi phiên bản
│   ├── Services/                 GraphNode.Services
│   │   ├── Audio/                Mixer, SFX, NoteService (pool giọng)
│   │   ├── Haptics/
│   │   ├── Save/                 Ghi nguyên tử, sao lưu, mục lưu
│   │   ├── Analytics/
│   │   ├── Localization/
│   │   └── Assets/
│   ├── UI/                       GraphNode.UI
│   │   ├── Framework/            Điều hướng màn hình, popup, toast
│   │   └── Common/               Nút, thanh, hộp thoại chung
│   ├── Visuals/                  GraphNode.Visuals
│   │   ├── Shapes/               ShapePreview: hình mẫu nét đứt (bong bóng, thẻ hình mẫu, lookbook)
│   │   ├── Fabric/               FabricMaterial: đổ chuyển sắc màu vải và chi tiết theo mặt nạ
│   │   └── Characters/           CharacterView: thân, biểu cảm, trang phục nhiều lớp
│   ├── Gameplay/                 GraphNode.Gameplay
│   │   ├── Session/              LevelSession, máy pha của màn
│   │   ├── Input/                Kéo tương đối, chọn node theo mật độ, bộ lọc chạm node/dây, nâng node khỏi ngón tay
│   │   ├── View/                 Vải, node, sợi chỉ, vùng tô, chốt, gợi ý uốn, điểm sáng, lớp chiều sâu
│   │   ├── Presentation/         Các bước trình diễn thắng
│   │   └── Hud/                  Thanh khớp, Gợi ý, Đặt lại, Đảo chiều, bảng kết quả màn
│   ├── Meta/                     GraphNode.Meta
│   │   ├── Progression/          Mở màn, lưu tiến trình (bản đầu)
│   │   ├── Orders/               Khách, đơn nhiều mảnh, bong bóng suy nghĩ, khách nhận đồ (bản đầu)
│   │   └── (sau này) Stories/  Lookbook/  Fabrics/  ShopUpgrades/  Currency/
│   ├── App/                      GraphNode.App
│   │   ├── Bootstrap/
│   │   ├── Scopes/               Lớp nối của App, Home, Gameplay
│   │   └── Flow/                 Máy trạng thái ứng dụng, nạp scene, lớp phủ chuyển cảnh
│   └── Editor/                   GraphNode.Editor
│       ├── Fonts/                FontAssetTool: tạo TMP Font Asset Baloo 2 (đã có)
│       ├── LevelEditor/          Dựng graph, chọn mức độ khó và node kéo được, sinh vị trí ban đầu theo seed, ghi JSON
│       ├── Validation/           Kiểm tra hàng loạt, dùng chung với CI
│       └── Build/                Script build, chốt chặn gói MCP
├── Tests/
│   ├── EditMode/                 GraphNode.Tests.EditMode
│   └── PlayMode/                 GraphNode.Tests.PlayMode
├── Content/
│   ├── Levels/Chapter01/         File JSON level (bản gốc)
│   ├── Chapters/
│   ├── Products/                 ProductDefinition: khung, vải nền, ô mảnh, điểm gắn decor, phần mặc lên người (mở rộng)
│   ├── Decors/                   DecorDefinition
│   ├── Customers/                CustomerDefinition
│   ├── Orders/                   OrderDefinition
│   ├── Fabrics/                  FabricDefinition
│   └── Configs/                  Asset cấu hình cân bằng
├── Art/
│   ├── Sprites/  Atlases/  Fonts/  Materials/  Shaders/  VFX/  Depth/
│   ├── Characters/               Chân dung khách theo lớp và biểu cảm
│   ├── Products/                 Sprite sản phẩm, bản phác thảo, mặt nạ đổ vải
│   ├── Decors/                   Sprite decor sản phẩm
│   ├── Fabrics/                  Texture hoa văn vải
├── Audio/
│   ├── Music/  Sfx/  Notes/  Mixers/
└── Prefabs/
    ├── Gameplay/
    └── UI/
        ├── Common/               Nút, chip, thanh dùng chung; SafeArea, Canvas gốc
        ├── Home/                 Bố cục Home (đặt sẵn trong scene Home)
        ├── Gameplay/             HUD (đặt sẵn trong scene Gameplay)
        └── Popups/               Màn hình, popup instantiate khi mở (mục 5.13)
```

Quy ước: namespace trùng đường dẫn dưới `Scripts` (ví dụ `GraphNode.Core.Runner`). Mỗi thư mục cấp hai trong `Scripts` có đúng một asmdef. Asset game không đặt trong `Resources`.

---

## 5. Các hệ thống

### 5.1 Luồng ứng dụng

```mermaid
stateDiagram-v2
    [*] --> Boot
    Boot --> Home: dịch vụ, save, cấu hình sẵn sàng
    Home --> Gameplay: LevelRequest
    Gameplay --> Home: LevelResult hoặc thoát
```

- `Boot` đặt `Application.targetFrameRate = 60` (khóa cứng 60 fps; mặc định Unity trên mobile là 30), dựng phạm vi App (dịch vụ sống suốt phiên) rồi chuyển sang `Home`. Phạm vi App không bị hủy khi đổi scene.
- `Home` là tiệm may: khách ở quầy, bong bóng suy nghĩ chứa hình mẫu màn kế tiếp, thẻ đơn. Các lớp meta mở rộng sau này cũng sống trong scene này.
- Mỗi màn xong đều quay về `Home` để mảnh vải bay vào thẻ đơn; khách kế tiếp hoặc mảnh kế tiếp bắt đầu từ Home.
- `Gameplay` dựng phạm vi riêng cho một màn; thoát màn là hủy toàn bộ phạm vi, mọi tác vụ bất đồng bộ bị hủy theo token.
- **Gốc phạm vi App là prefab (2026-12-20, theo AGENTS.md mục 6.2):** `AppAssets.appRoot` trỏ tới `Assets/Prefabs/App/AppRoot.prefab` (`AppScopeHost`, `AudioListener` duy nhất, `AudioRig` với 12 giọng và hai âm lặp `hum_loop`, `rustle_loop` có `AudioLowPassFilter`). `AppScope.EnsureCreated` chỉ `Instantiate` prefab này, thiếu prefab thì báo lỗi; không còn `new GameObject`/`AddComponent` lúc chạy. Dựng lại bằng menu **GraphNode → Setup → Build App Root** (prefab đã có thì giữ nguyên, chỉ gán lại vào AppAssets nếu thiếu).
- **Vòng lặp chính và đồng hồ game (2026-12-20):** mỗi scope có một `Update` duy nhất đọc `IClock.DeltaTime` rồi gọi `Tick` theo thứ tự cố định (`GameplayScope` → `PuzzleController.Tick`; `HomeScope` → `SewingScreen.Tick`). `IClock.Paused` làm `DeltaTime` bằng 0 để popup tạm dừng gameplay; chuỗi thắng đọc thời gian qua cùng đồng hồ (`PresentationContext`). Mốc "để yên" của màn chơi cộng dồn từ `Tick`. Ngoại lệ có chủ đích: `CameraFit` và `SafeFrameFitter` vẫn tự kiểm tra cỡ màn hình và vùng an toàn mỗi khung, vì chỉ là bố cục theo thời gian thật, không đọc trạng thái game, không phụ thuộc thứ tự với gameplay. Vết ngón tay dùng thời gian thật (`unscaledTime`).

### 5.2 Phiên chơi một màn

```mermaid
stateDiagram-v2
    [*] --> Intro
    Intro --> Play
    Play --> Snap: thả tay khi khớp đạt ngưỡng (và ghim đạt, nếu level có ghim)
    Snap --> Cut
    Cut --> Lift: màn thường
    Cut --> Unfold: màn gấp vải
    Unfold --> Dye
    Lift --> Dye
    Dye --> Fly
    Fly --> Result
    Result --> [*]
```

- **Máy pha** (`LevelPhaseMachine`): mỗi pha là một lớp có `Enter`, `Tick`, `Exit`. Chuyển pha chỉ qua máy. Các pha trình diễn (Snap tới Fly) là danh sách `IPresentationStep` chạy tuần tự bằng UniTask, chạm để tua nhanh, thời lượng lấy từ cấu hình.
- **Thứ tự mỗi khung hình trong pha Chơi:**
  1. Input cập nhật vị trí node đang kéo (qua ràng buộc).
  2. Nếu đồ thị đổi: Core tính lại mặt nạ, điểm khớp, trạng thái vùng cấm.
  3. Core bước điểm sáng theo `dt` (tốc độ, chiều chạy).
  4. Chỉ ở khung hình có sự kiện thả tay: Core xét luật thắng trên vị trí node cuối cùng. Đang kéo thì không xét.
  5. Hiển thị đọc trạng thái và vẽ.
- **Kết quả:** khi vào pha Kết quả, phiên phát `LevelResult` lên message bus rồi mới mở bảng thắng.

### 5.3 Lõi `GraphNode.Core`

| Thành phần | Trách nhiệm | Đối chiếu với bản thử |
| --- | --- | --- |
| `EdgeShapes` | Sinh đường gấp khúc của cạnh vòng theo độ uốn `h` (bản web 2): Hermite bậc ba, tiếp tuyến hai đầu pha giữa hướng dây và tiếp tuyến Catmull-Rom theo `h`, cộng phần lệch pháp tuyến để chỗ phồng bằng `h`. Cạnh trong vẫn theo luật tiếp tuyến cũ. Gợn sóng lúc kéo dây là việc của View, không đưa vào đây để không làm rung điểm khớp | Hàm `edgePoly` |
| `SolutionBends` | Tính một lần lúc vào màn: độ uốn lời giải từng cạnh (`0,125 × (T(a) − T(b)) · n`), cờ cạnh cong, danh sách cạnh uốn | `prepare` (`solBend`, `wasCurved`) |
| `RegionMask` | Vẽ cạnh lên lưới 200×200, tô loang từ biên, ra mặt nạ vùng tô; tham số theo bảng Tham số mặt nạ trong đặc tả | Hàm `region` |
| `MatchScorer` | Giao chia hợp giữa mặt nạ người chơi và mặt nạ dựng từ đồ thị ở vị trí lời giải, trừ phạt độ uốn (`BendPenalty`, đã chốt tính vào thanh khớp); sau này thêm độ lệch viền | Hàm `iou`, `bendPenalty` |
| `PinBoard` | Chốt tại vị trí lời giải: ghép node với chốt (cặp gần nhất trước, mỗi chốt một node, bán kính "đã cắm" chung), số chốt đã lấp, chốt đã có node | Hàm `checkPins` |
| `PinRelabeler` | Khi mọi chốt đã lấp theo một vòng xoay hay soi gương của vòng lời giải: trả về hoán vị node và bảng cạnh mới (cạnh cũ, dấu). Gameplay áp hoán vị lên mọi mảng theo node và theo cạnh. Hàm thuần, test được độc lập | Hàm `canonicalizePins` |
| `SolutionOutline` | Viền lời giải dựng một lần lúc vào màn (24 đoạn mỗi cạnh): sinh `targetShape` (đã gồm độ uốn lời giải và `solBendOverride`), vị trí chốt, đường cho cảnh cắt | Hàm `ringPolyline`, `buildGeo` |
| `RunnerSimulator` | Điểm sáng gắn với cạnh và vị trí tỉ lệ trên cạnh; tốc độ đều khi qua node; cảnh cắt khi thắng chạy theo hệ số tốc độ tính từ chu vi; hai chiều | `runnerStep` |
| `PinChecker` | (Để dành, bản đầu không làm: cơ chế chính là chốt, xem `PinBoard`.) Chỉ khi level có ghim giữa cạnh: lúc thả tay kiểm tra tức thì từng ghim bằng `IPinRule` (khoảng cách tới viền ngoài, thứ tự dọc viền). Thay cho vòng kiểm tra bằng điểm sáng đã bỏ | Ghim tròn, ghim số |
| `IPinRule` | (Để dành cùng `PinChecker`.) Luật của một loại ghim giữa cạnh: "đi qua là sáng", "theo thứ tự"; thêm loại mới (theo nhịp…) bằng một lớp mới | Ghim tròn, ghim số |
| `IRunnerRule` | Quyết định tốc độ và chiều của điểm sáng; thêm hai điểm sáng hay nhảy cổng bằng lớp mới | Tốc độ, đảo chiều |
| `IHintProvider` | Chọn node cần gợi ý (mặc định node xa lời giải nhất, hoặc theo `hintOrder`). Không giữ số booster: số đó đi vào qua `LevelRequest` | Nút Gợi ý |
| `WinConditions` | Chuỗi điều kiện xét lúc thả tay: ngưỡng khớp (đã trừ phạt độ uốn), đủ chốt (`AllPinsFilled`), vùng cấm (sau) | Luật thắng |
| `PinMagnet` | `INodeConstraint` hút node đang kéo về chốt trống gần nhất trong bán kính hút; node mép gấp chỉ hút về chốt mép gấp, node thường không hút về chốt sau kim. Thả trong vùng hút thì đặt hẳn vào chốt. Có độ trễ (bán kính thoát) và tìm chốt trống trong bán kính snap khi thả (2026-11-12, đặc tả mục Snap khi thả tay). Thay `OutlineMagnet` (giữ lớp cũ làm lựa chọn trong cấu hình) | `applyNodeDrag` |
| `BendMagnet` | Ràng buộc độ uốn khi kéo dây: hút về đích độ uốn trong bán kính, có độ trễ và đường cong lực mềm tùy cấu hình; thả trong bán kính snap thì bật về đích (2026-11-12). Đích lấy từ `PinBoard` theo chốt hai đầu dây đang nằm (độ uốn của cạnh lời giải giữa hai chốt, đổi dấu nếu ngược chiều); chưa có đích thì không hút. Gợi ý uốn dùng cùng đích; bật về 0 khi gần thẳng, kẹp ±0,18; hệ số đổi từ quãng kéo sang độ uốn theo vị trí điểm bắt trên dây | `applyEdgeDrag` |
| `OutlineMagnet` | (Lịch sử, bản web 1) `INodeConstraint` hút nhẹ node đang kéo về điểm gần nhất trên viền mẫu (node mép gấp chỉ hút dọc kim); thả tay trong vùng hút thì đặt hẳn lên viền | `nearestOnLoop`, `foldCross` |
| `FoldGeometry` | Màn gấp: mặt nạ = nửa vòng hợp bản soi gương qua trục; vòng viền mở ra (viền ngoài và lỗ), đoạn cắt bỏ qua nếp gấp; khoảng kim đi được | `buildFold`, `unionRegion`, `needleRange` |
| `StartPositionGenerator` | Khóa hạt giống mặc định là chuỗi `id:mức` như bản web (để sinh lại đúng file đã có); trường `startSeed` (số) của file level để dành cho khi người thiết kế muốn sinh lại khác. Sinh vị trí ban đầu và độ uốn ban đầu theo mức độ khó từ seed, tất định, đọc tham số từ `DifficultyTierConfig` cộng phần ghi đè của level. Chọn cạnh uốn khi level bỏ trống; so khoảng độ khớp sau khi trừ phạt độ uốn; giữ node kéo được ngoài vùng hút của chốt | `startgen.js` |
| `LevelValidator` | Kiểm tra level cho Editor, CI và test, gồm: cắm đủ chốt mà chưa uốn thì dưới ngưỡng; mọi cách đặt xoay hoặc soi gương thắng được; quy chuẩn khoảng cách (chỉ cảnh báo) | Mục "Kiểm tra hàng loạt" của đặc tả, `check.js`, `alt-solve.js` |

Yêu cầu: API không cấp phát khi đang chơi (bộ đệm dựng một lần lúc vào màn); mọi hàm nhận `dt` và trạng thái, không đọc thời gian hệ thống, để test và phát lại được.

### 5.4 Input

- Một `PointerInput` đọc Input System, chỉ nhận một ngón, hủy kéo khi mất focus.
- `NodePicker` chọn node theo vòng chọn theo mật độ (một nửa khoảng cách tới node gần nhất, kẹp 8,8% tới 22% bề rộng vải theo bản web 2).
- `ReleaseRewind` (Core/Input, 2026-11-12): vết ngón tay vài khung gần nhất. Lúc thả, nếu ngón tay đứng yên rồi trượt ngắn ngay trước khi nhấc thì trả về chỗ đứng yên, để `PuzzleController` kéo lại tới đó trước khi thả. `PuzzleState.Ready` là cờ thả lúc này là thắng (tính trước đích snap trên mặt nạ riêng, mỗi đích một lần mỗi lần kéo) và giữ trạng thái sẵn sàng qua cú trượt trong khoảng ân hạn (`ReadyLatchParams`); View và HUD chỉ lấp lánh theo cờ này.
- `TouchArbiter`: hàm thuần nhận điểm chạm, vị trí node, đường các cạnh và vị trí kim; trả về Node, Edge (kèm vị trí trên dây), Needle hay không gì. Làm đúng bộ lọc 3 lớp của đặc tả (đoạn giữa dây 25–75%, ưu tiên node trong 25 pt, vùng không bắt dây 31 pt quanh đầu dây, ghim khóa cho bắt dây). Các bán kính đo bằng pt, quy đổi bằng `FabricSpace` theo DPI và scale của canvas. Có test EditMode cho ba tình huống trong đặc tả.
- `RelativeDragController` di chuyển node đúng quãng ngón tay trượt, áp `INodeConstraint` (gồm hút về chốt). Với cảm ứng (`Touchscreen`, không áp cho `Mouse`), cộng thêm độ nâng 22 pt tăng dần theo 14 pt trượt đầu; vị trí logic là vị trí node nhìn thấy.
- `EdgeDragController` đổi độ uốn của cạnh theo quãng kéo vuông góc với dây, áp `BendMagnet`.
- Màn gấp: `NeedleController` nhận kéo trên thanh gạt dài dưới khung vải (hoặc trên cây kim), dời kim theo chiều vuông góc với kim trong khoảng đi được, có hút nhẹ về trục.
- `FabricSpace` quy đổi giữa toạ độ màn hình, toạ độ khung vải (0 tới 1) và đơn vị theo bề rộng vải (bảng Đơn vị đo trong đặc tả). Level chiều sâu kiểu camera nghiêng cũng chỉ thay `FabricSpace`.

### 5.5 Hiển thị

- **Vùng tô và viền:** mặt nạ 200×200 của Core chỉ dùng để chấm điểm. Để vẽ, tách đường viền từ mặt nạ (marching squares), làm mượt rồi dựng mesh vùng tô và nét viền đứt đổi màu, để hình nét trên màn hình độ phân giải cao (mặt nạ vẽ thẳng lên máy 3x là khoảng 5 pixel mỗi ô, dễ mờ hoặc răng cưa). Cả hai cách đều đúng khi cạnh cắt chéo vì cùng đi ra từ một mặt nạ. Ở M2 thử cả cách vẽ thẳng từ texture mặt nạ và cách vẽ từ đường viền, chọn một theo chất lượng hình và chi phí.
- **Cạnh, node, ghim, điểm sáng:** mesh và sprite, cập nhật trên cùng đối tượng.
- **Sợi chỉ (bản web 2):** một mesh dải (triangle strip) động cho cả vòng, đầu tròn, màu ombre bằng vertex color hoặc UV vào texture gradient 5 màu; vùng tô xem trước và đầu kéo đọc cùng một mảng điểm với sợi chỉ. Rung theo đầu kéo và nằm yên khi khớp viền tính trong View từ đường của Core cộng trạng thái đầu kéo, không đổi dữ liệu Core.
- **Quầng sáng, tia khớp dây, gợi ý uốn:** dải mesh mềm dùng texture cạnh mờ (alpha blend hoặc additive), không dùng bloom hậu kỳ để giữ 60 fps trên máy yếu. `CurveHintView` gồm vùng khuyết (đa giác giữa dây và viền mẫu), nút cúc (sprite), sóng vòng cung (mesh nét đứt).
- **Cảm giác lúc chơi (`PlayFeel`, đã làm 2026-11-11):** chỉ biến dạng hình vẽ, không đổi dữ liệu Core. Gồm:
  - vào màn: node nảy ra lần lượt cách nhau 70 ms, hình mẫu, vùng tô, sợi chỉ, chốt rõ dần trong 0,5 s;
  - sợi chỉ chùng 2,5 pt ở dây còn lệch viền, căng thẳng khi đạt ngưỡng;
  - gợn theo ngón tay khi kéo dây rồi lắng lại trong 0,26 s;
  - rung theo lưỡi kéo và vệt rung sau khi lưỡi kéo đi qua;
  - nảy đàn hồi khi dây khớp viền hoặc vừa trượt tới đích;
  - gảy dây khi vừa lọt vào vùng thắng;
  - dây còn lệch đích vẫy nhẹ về phía đích khi người chơi đứng yên 1,8 s mà đã đủ chốt;
  - viền sáng óng (quầng màu chỉ, lõi trắng, đốm lấp lánh) khi giữ tay trong vùng thắng, bùng lên lúc vừa lọt vào, chớp sáng khi thả tay thắng;
  - sóng tròn ở chốt vừa cắm và ở node điểm sáng đi qua;
  - bụi chỉ khi khớp dây, khi cắm chốt nối dây và mỗi nhát cắt;
  - dây nối mờ từ ngón tay tới node hoặc dây đang kéo;
  - vòng nhắc chạm đầu ở màn đầu tiên;
  - thanh khớp chớp trắng khi vượt hai mốc màu và khi vừa đạt ngưỡng.

  Hai lớp mới trong `PuzzleBoard`: `ReadyGlow` (thứ tự vẽ 7) và `Effects` (10). Số liệu lấy theo bản web, đang ghi cứng trong `PlayFeel`; chuyển sang ScriptableObject khi chỉnh cảm giác trên máy thật.
- **Không phóng khung vải khi kéo:** ống kính thở 1,04 lần của bản web 2 đã bỏ (2026-11-09, người chơi thử thấy chóng mặt). Khung vải và camera đứng yên.
- **Chốt:** sprite, có trạng thái trống, đã lấp, sóng gợi ý.
- **Cảnh cắt và miếng vải:** dùng đường viền lời giải (đã biết từ dữ liệu), tam giác hóa một lần lúc vào màn.
- **Chiều sâu:** `DepthLayersView` đọc `DepthProfile`, chỉ là lớp hiển thị, không ảnh hưởng Core.

### 5.6 Âm thanh và rung

- `NoteService` giữ pool AudioSource, giới hạn số giọng, nhận cao độ theo vị trí node và độ lệch tông theo độ khớp (tham số từ cấu hình).
- **Âm thanh bản web 2 trong Unity:** bản web tổng hợp âm bằng WebAudio (Karplus-Strong, quét lọc, nhiễu); Unity dùng clip thu sẵn. Mỗi bậc ngũ cung một clip cho từng âm sắc (chốt gỗ, kalimba, gảy dây) thay vì đổi `pitch` một clip, để giữ âm sắc. Nhịp trễ 50 ms (khớp dây sau tiếng cắm chốt) dùng `AudioSource.PlayScheduled` theo `AudioSettings.dspTime`. Tiếng vải khi kéo là clip lặp, âm lượng theo tốc độ ngón tay. Nén đầu ra bằng hiệu ứng Compressor trong AudioMixer (số của đặc tả làm điểm xuất phát).
- **Tiếng khi kéo và rung (đã làm 2026-11-11):**
  - **Clip mới** kết xuất bằng `export-audio.html?only=…` (tham số `only` tránh ghi đè các clip cũ có nhiễu ngẫu nhiên): `grab_00/01` (nắm node, nắm dây hay kim), `soft_00…04` (nốt mềm khi trượt dọc dây, vượt mốc khớp, kim vào vùng hút), `ready_pluck` (gảy đôi khi vừa đạt ngưỡng lúc giữ tay), `hum_loop` và `rustle_loop`.
  - **Vòng lặp** qua `IAudioService.SetLoop` (mỗi vòng một đối tượng con, vì `AudioLowPassFilter` lọc mọi nguồn cùng đối tượng). Từ 2026-12-20 các nguồn này dựng sẵn trong prefab AppRoot (`AudioRig`); id không có trong prefab thì bỏ qua. Thêm âm lặp mới: thêm đối tượng con và một dòng trong `AudioRig.loops`.
  - **`DragAudio`:** dây trầm Đô 3 đổi bậc bằng `pitch` theo thanh khớp, về Đô 4 khi đạt; lọc 350 tới 1650 Hz; âm lượng theo tốc độ ngón tay (700 pt/s là tối đa); sột soạt nhỏ dần khi dây căng; thả tay tắt mềm.
  - **Rung** theo các nhịp `vib()` của bản web qua `IHaptics`; `AndroidHaptics` dùng `VibrationEffect.createWaveform` (API 26 trở lên), máy cũ dùng `Handheld.Vibrate` (Unity tự thêm quyền VIBRATE). iOS chưa làm.
  - Menu **GraphNode → Build → Check Android Player Scripts** biên dịch script người chơi Android để bắt lỗi trong các nhánh `#if UNITY_ANDROID`.
  - Chưa nghe hay cảm thử trên máy thật.
- `IHaptics` có bản iOS và Android, tắt được; nhận chuỗi rung (ví dụ 8, 14, 10 ms) chứ không chỉ một xung. Android dùng mẫu rung của `Vibrator`; iOS cần lớp gọi `UIImpactFeedbackGenerator` (plugin native, hỏi trước khi thêm).

### 5.7 Dữ liệu và nội dung

- **Level là file JSON (bản gốc)**, mỗi level một file trong `Content/Levels/`. Trường theo bảng "Dữ liệu một level" trong đặc tả: hình mẫu, node, `ring`, `innerEdges`, `markers`, mức độ khó, `startSeed`, `startGenOverride`, `bendFree`, `startBend`, `keepStart`, `fold` (màn gấp, có `axis`), ngưỡng, độ lệch tối đa (tùy chọn), vải, sản phẩm, thứ tự gợi ý (tùy chọn), `depthProfile`, `forbiddenZones` (sau), tags. Lúc chạy, JSON được đọc thành `LevelDefinition` (lớp C# thường, không phải ScriptableObject).
- Level Editor đọc và ghi thẳng JSON. Không có bản ScriptableObject song song, nên không có hai nguồn lệch nhau.
- **Đưa JSON vào bản build mà không dùng `Resources`:** `LevelCatalog` (một ScriptableObject) giữ danh sách id kèm tham chiếu `TextAsset` tới từng file, do công cụ trong Editor sinh lại tự động. Lớp nối của App giữ tham chiếu tới catalog (gán trong scene Boot), nên Unity đưa các file vào build theo chuỗi tham chiếu. Các ScriptableObject cấu hình cũng đi theo cách này.
- **IL2CPP:** thêm `link.xml` giữ các kiểu DTO và bộ chuyển đổi JSON, để bước cắt code không xóa hàm khởi tạo mà Newtonsoft gọi qua reflection.
- JSON có `schemaVersion`; khi đổi cấu trúc thì viết bước chuyển đổi, không sửa tay file cũ.
- Dữ liệu nhiều loại (loại ghim, điều kiện thắng, hình dạng cạnh) ghi trường `kind` và đọc bằng bộ chuyển đổi tự viết. Không dùng chế độ tự ghi tên kiểu của Newtonsoft (`TypeNameHandling`): kém an toàn và dễ hỏng khi IL2CPP cắt code.
- Level trỏ tới vải, sản phẩm bằng id; định nghĩa có asset (khách, sản phẩm, vải, cấu hình cân bằng) vẫn là ScriptableObject.
- `LevelValidator` (trong Core) dùng chung cho Editor, CI và test.
- Dữ liệu tiệm may (trong Data, dùng bởi Meta và Visuals): `CustomerDefinition` (tên, các lớp chân dung, biểu cảm), `OrderDefinition` (khách, sản phẩm, danh sách level theo thứ tự mảnh, decor theo điểm gắn, màu hoàn thiện), `ProductDefinition` (khung, vải nền tùy chọn, ô mảnh, điểm gắn decor, bản phác thảo, phần mặc lên người cho mở rộng mặc thử), `DecorDefinition`, `FabricDefinition` (texture hoa văn, màu, điều kiện mở khóa).
- `targetShape` của level là nguồn duy nhất cho hình mẫu ở mọi nơi: bóng mờ trong màn, bong bóng suy nghĩ, thẻ đơn, lookbook. Level Editor ghi nó ra từ lời giải.

### 5.8 Lưu trữ

- `ISaveService` lưu theo mục: mỗi mục có khóa và phiên bản riêng (ví dụ `progression`, `settings`, `boosters` khi có booster gợi ý, sau này `economy`, `tailor_shop`).
- Ghi nguyên tử (file tạm rồi đổi tên), giữ một bản sao lưu, đọc lỗi thì quay về bản sao lưu.
- Gameplay không ghi save trực tiếp. Nó phát `LevelResult`, Meta quyết định lưu gì.
- Đã làm (2026-12-21): `Services/Save/FileSaveService` lưu một file JSON `persistentDataPath/save.json` (Editor dùng `save_editor.json`) dạng `{version, sections}`, ghi `.tmp` rồi `File.Replace` giữ `.bak`; file chính hỏng thì đọc `.bak`, hỏng cả hai thì bắt đầu trống và ghi lỗi. `AppScopeHost` ghi xuống đĩa khi app bị tạm dừng và khi thoát.
- Mục `settings` (`Services/Settings/PlayerSettingsService`, interface `IPlayerSettings` ở Foundation): nhạc, âm thanh, rung; áp vào `IAudioService.Muted`/`MusicMuted` và `IHaptics.Enabled` lúc khởi động.
- Mục `progression` (`Meta/Progression/ProgressionService`, interface `IProgression`): danh sách id màn đã thắng; nghe `LevelResult` thắng để lưu. Mở khóa theo thứ tự `LevelCatalog`: màn ngay sau màn đã xong xa nhất. Home tự vào `ResumeLevelId` (màn chưa xong đầu tiên đã mở) cho tới khi có giao diện Home.

### 5.9 Telemetry và log

- `IAnalytics` nhận sự kiện có kiểu (`level_start`, `level_complete`, `pin_fill`, `edge_snap`, `touch_cancel`, `verify_fail`, `level_abandon`). Một bộ chuyển tiếp nghe message bus, code chơi không gọi thẳng SDK.
- Log qua một lớp có `[Conditional]`, bản phát hành chỉ giữ cảnh báo và lỗi.

### 5.10 Cấu hình cân bằng

- Mọi số trong đặc tả (ngưỡng 92%, tốc độ điểm sáng 68% bề rộng vải mỗi giây, cảnh cắt khi thắng nhắm 1,5 s, hệ số tốc độ theo chu vi kẹp 1,6–2,5 lần; snap khi thắng 0,4 bề rộng vải mỗi giây, 0,2–0,5 s; hút nhẹ về viền bán kính 3,5%, lực 0,5, trượt vào viền 0,12 s; kim gấp: hút trục 2,5%, lực 0,6, lật bung 0,9 s, dừng 0,3 s; dung sai ghim 4,3% nếu dùng ghim; vùng chọn 7,1% tới 19%; màu và độ đậm vùng tô; thời lượng trình diễn) nằm trong asset cấu hình, theo đơn vị bề rộng vải.
- Số của bản web 2 (số tạm, cùng asset cấu hình): ngưỡng theo mức 94, 95, 96%; chốt: bán kính hút 4,8%, lực 0,5, bán kính "đã cắm" 4,6%, chờ gợi ý chốt 2,8 s; uốn cạnh: hệ số phạt 0,18, hút độ uốn 3,5%, bật về thẳng 1,8%, kẹp ±0,18, đoạn bắt dây 25–75%; chạm: vùng chọn 8,8–22%, ưu tiên node 25 pt, vùng không bắt dây 31 pt, nâng node 22 pt theo 14 pt trượt; snap tối thiểu 0,48 s, chớp sáng 80 + 400 ms, nhấc 0,45 s, đổ màu 1,15 s, ghép 0,65 s, tua tối đa 1,5 lần; khâu khoảng 15 mũi, mỗi mũi 13–21 pt, rút chỉ 0,76 s. Các số đo bằng pt nằm trong cấu hình input, các số theo bề rộng vải nằm trong cấu hình cân bằng.
- Tham số sinh vị trí ban đầu theo mức độ khó nằm trong `DifficultyTierConfig` (Data/Configs), chỉ Level Editor và trình kiểm tra dùng; game lúc chạy không cần. Bản web 2 thêm: số cạnh uốn tối đa theo mức, ngưỡng mặc định theo mức, khoảng cách tối thiểu 12% và cách chốt 6% lúc đầu màn.
- Sau này có thể ghi đè từ remote config qua interface, không đổi nơi đọc.

### 5.11 Chuyển cảnh giữa Home và màn chơi

**Hiệu ứng bay (bong bóng vào màn, mảnh vải về thẻ đơn) là tùy chọn, không bắt buộc ở bản đầu.** Thứ bắt buộc chỉ là mọi lần đổi scene đều đi qua `ISceneTransition`; bản cài đầu tiên có thể chỉ là mờ dần (fade). Nhờ vậy sau này muốn thêm hiệu ứng bay thì chỉ thay phần cài, không sửa Home hay Gameplay.


- **Vấn đề:** bong bóng suy nghĩ phóng to thành bóng mờ trên tấm vải, và mảnh vải vừa cắt bay về thẻ đơn. Home và Gameplay là hai scene, nên phải có thứ sống qua lúc đổi scene.
- **Cách làm khi có hiệu ứng bay:** `ISceneTransition` trong Foundation, cài trong `App` bằng một canvas phủ thuộc phạm vi App (không bị hủy khi đổi scene).
  - Vào màn: Home đưa cho dịch vụ vị trí màn hình và hình của bong bóng; lớp phủ vẽ hình đó bằng `ShapePreview`, nạp Gameplay, rồi phóng hình tới đúng vị trí bóng mờ trên vải mà Gameplay báo lại; xong thì tắt lớp phủ.
  - Ra màn: Gameplay đưa hình và vải của mảnh vừa cắt; lớp phủ giữ mảnh trong lúc nạp Home, rồi cho bay tới thẻ đơn mà Home báo lại.
- **Luật:** Home và Gameplay không biết nhau; chỉ biết dịch vụ chuyển cảnh và dữ liệu hình. Mọi bước có `CancellationToken`, bấm nhanh hay thoát giữa chừng không để lớp phủ treo.
- **Token của lần đổi scene (M0, có test PlayMode):** lần đổi scene chạy theo token của phạm vi App (`AppScope.LifetimeToken`), không theo token hủy của scene đang gọi, vì chính lần đổi scene hủy scene đó; dùng token của scene sẽ tự hủy tác vụ giữa chừng dù scene mới đã nạp xong. `SceneTransition` từ chối lần đổi thứ hai khi lần trước chưa xong.
- **Màn kế trong cùng scene (2026-11-12):** từ màn này sang màn kế không đổi scene: `GameplayScope` đăng ký `GameFlow.InPlaceLevelLoader`, `StartLevelAsync` gọi nó khi scene Gameplay đang mở. Về Home (may sản phẩm, thoát màn) vẫn qua `ISceneTransition`; `SceneTransition` hiện chỉ nạp scene, chưa có lớp phủ mờ dần.
- **Phạm vi App:** `AppScope.EnsureCreated()` là nơi duy nhất khởi tạo dịch vụ và đặt `targetFrameRate = 60`. Boot gọi đầu tiên; Home và Gameplay cũng gọi để bấm Play thẳng từ scene đó trong Editor vẫn chạy. Chỉ lớp nối trong App đọc `AppScope.Current`; module tính năng nhận dịch vụ qua tham số.
- **Đã làm (2026-12-21):** `SceneTransition` phủ màn bằng `UI/Common/TransitionCover` (con của AppRoot, Canvas Overlay thứ tự 1000, màu nền #F6EFE3, ba hạt cúc nảy khi nạp quá 0,35 s; dựng bằng menu `GraphNode/Setup/Build Transition Cover`), nạp scene với `Application.backgroundLoadingPriority = High` rồi giữ phủ thêm một khung cho scene mới dựng xong. Lỗi hay hủy giữa chừng thì tắt phủ ngay.
- **Ảnh sản phẩm nạp một lần:** `AppAssets.products` trỏ tới `ProductCatalog`, và mọi scene đều tham chiếu `AppAssets`, nên ảnh của 10 sản phẩm (khoảng 74 texture) nạp lúc khởi động và ở lại suốt phiên. Trước đó chỉ Home tham chiếu nên mỗi lần Gameplay → màn ghép phải nạp lại toàn bộ, và trong Editor đặt nền tảng Android còn phải giải nén ASTC bằng CPU. Khi số sản phẩm tăng nhiều thì chuyển sang nạp theo yêu cầu (Addressables, cần hỏi trước khi thêm gói).

### 5.12 Hiển thị dùng chung (`GraphNode.Visuals`)

- **`ShapePreview`:** vẽ `targetShape` thành nét đứt có tô nhạt, kích thước tùy chỗ dùng. Có kích thước tối thiểu và độ dày nét theo số node, để hình nhiều node vẫn đọc được trong bong bóng.
- **`FabricMaterial`:** (đổi 2026-11-11 theo phong cách tranh tô màu đã chốt) một shader đổ chuyển sắc tròn ba tông của `FabricDefinition` (sáng ở trên trái, màu nền, tối ở dưới phải) theo mặt nạ, không texture vân nỉ hay len đan. Chi tiết vật thật (ô bánh quế, gân len cổ áo) là một lớp texture xám lặp tùy chọn, nhân với tông màu; UV của chi tiết tính theo toạ độ khung vải (bề rộng vải) chứ không theo cỡ mảnh. Viền mực đen dày đều và sáng viền theo hình vẽ cùng mesh viền mảnh (texture khoảng cách tới mép hoặc dải mesh). Thêm vải hay đổi màu không cần vẽ texture mới. Dùng cho cảnh đổ màu trong màn, mảnh và vải nền khi hoàn thiện sản phẩm, sản phẩm trên người khách, lookbook.
- **`CharacterView`:** nhân vật gồm các lớp (thân, tóc, biểu cảm, trang phục). Trang phục lấy từ phần mặc lên người của `ProductDefinition`, đổ vải bằng `FabricMaterial`. Dùng cho khách ở quầy, cảnh khách nhận đồ; sau này cho mặc thử và lookbook.
- **Quy trình art cho mỗi sản phẩm:** bản phác thảo cho thẻ đơn; khi làm mở rộng mặc thử thì thêm một sprite trang phục, một mặt nạ vùng đổ vải, vị trí đặt hình đắp; cùng kích thước khung với chân dung khách để chồng lớp đúng.

### 5.13 Giao diện (uGUI)

Giao diện (bố cục, art, prefab) do người dùng làm; code chỉ làm View script và Presenter. Dùng uGUI (Canvas) với TextMeshPro, không dùng UI Toolkit.

**Đặt sẵn hay instantiate, chia theo vòng đời:**

| Loại | Ví dụ | Cách làm |
| --- | --- | --- |
| Bố cục chính sống suốt scene | Home: quầy, khách, bong bóng, nút bắt đầu, chip số màn. Gameplay: HUD (thanh khớp, Gợi ý, Đặt lại, Đảo chiều) | Prefab đặt sẵn trong scene |
| Màn hình, popup lúc có lúc không | Cài đặt, bảng thắng, hỏi dùng booster, hết booster | Prefab, `ScreenNavigator` instantiate lần đầu mở rồi giữ lại để ẩn hiện |
| Phần tử lặp theo dữ liệu | Ô tiến độ trên thẻ đơn, toast, decor | Prefab một phần tử, instantiate theo dữ liệu; thứ xuất hiện thường xuyên (toast) dùng pool |

Vải, node, cạnh, ghim, điểm sáng **không phải UI**: là sprite và mesh trong không gian thế giới (`Gameplay/View`, `Visuals`), không đặt trên Canvas.

**View và Presenter (MVP):**

- **View:** `MonoBehaviour` trên prefab, chỉ giữ `[SerializeField]` tới phần tử (`TMP_Text`, `Button`, `Image`), có hàm hiển thị (`Show(...)`, `SetMatch(float)`) và phát sự kiện (`StartClicked`). Không biết save, booster, level. View script và các ô tham chiếu là hợp đồng giữa prefab của người dùng và code.
- **Presenter:** lớp C# thường trong `Meta` hoặc `Gameplay`, nhận dữ liệu và dịch vụ qua hàm khởi tạo, ra lệnh cho View và nghe sự kiện của View. Test được không cần scene.
- Không `GameObject.Find`, không singleton, không `Resources.Load`. Prefab được tham chiếu `[SerializeField]` ở lớp nối của scene trong `App/Scopes`, truyền vào `ScreenNavigator` (`UI/Framework`).
- `ScreenNavigator` giữ ngăn xếp popup, mở đóng bằng UniTask kèm token; tween có `SetLink`. Giao diện sống qua lúc đổi scene (lớp phủ chuyển cảnh, toast) thuộc phạm vi App.

**Thiết lập Canvas (đã chốt):**

| Thông số | Giá trị | Lý do |
| --- | --- | --- |
| UI Scale Mode | Scale With Screen Size | Giao diện co giãn theo màn hình |
| Reference Resolution | 1170 × 2532 | Wireframe 390 × 844 pt nhân 3: 1 pt = 3 px, vùng chạm 44 pt = 132 px; art xuất @3x, Set Native Size là đúng cỡ |
| Screen Match Mode | Expand | Khung 390 × 844 luôn nằm trọn trong màn hình; màn thừa chiều nào thì có vùng trống chiều đó (máy tính bảng thừa hai bên, máy 9:21 thừa trên dưới) |
| Reference Pixels Per Unit | 100 | Mặc định; sprite UI để PPU 100 |

- **Tách Canvas theo tần suất đổi:** phần tử đổi liên tục (thanh khớp khi kéo) nằm trên Canvas con riêng, để không dựng lại mesh của cả HUD.
- **Neo theo % như wireframe:** các vùng của Home dùng anchor min/max theo trục dọc đúng tỉ lệ ở bảng vị trí trong đặc tả; phần tử cỡ cố định neo vào vùng chứa nó.
- **Safe area (đã làm 2026-11-12):** chỉ **dải nội dung** của khung 390 × 844 (y 72–824 pt: từ thẻ trên cùng ở y 80 tới đáy nút Gợi ý ở y 816, chừa 8 pt mỗi đầu; bề ngang giữ cả khung để lề 14 pt hai bên vải) phải nằm trong vùng an toàn. Dải trên 0–72 pt vốn chừa cho thanh trạng thái và dải dưới chỉ là nền, nên được lấn vào tai thỏ và thanh home. Khung lấy tỉ lệ lớn nhất để dải nội dung vừa, tâm dải trùng tâm vùng an toàn (`Core/Geometry/FrameFit`). Trên iPhone 1170 × 2532 (tai thỏ 141 px, thanh home 102 px) khung giữ nguyên cỡ 3 px/pt, vải rộng 362/390 bề ngang như bản web (từ 2026-12-21 là 380/390, xem phương án A bên dưới); chỉ máy có vùng an toàn thấp hơn 752 pt mới thu. Bản đầu thu cả khung 390 × 844 vào vùng an toàn, làm trừ hai lần phần tai thỏ nên khung nhỏ và trống trên, đã bỏ. Hai nơi dùng chung một phép tính nên vải và HUD luôn khớp nhau: `CameraFit` đặt `orthographicSize` và dời camera; `SafeFrameFitter` (`UI/Common`) trên khung `Content` cỡ cố định của từng Canvas (`GameplayHud`, `SewingScreen`) đặt tỉ lệ và vị trí. `SafeFrame.Override` cho test giả lập tai thỏ (`SafeAreaTests`).
- **Bố cục vùng chơi phương án A (2026-12-21):** dải nội dung y 72–824 không đổi nên `SafeFrame`, `CameraFit`, `SafeFrameFitter` giữ nguyên phép tính. `FabricLayout` (Gameplay/View) là nguồn duy nhất của vị trí vải: vải vuông 380 pt ở (5, 239), `CardBorder` 3 pt; thẻ vải là sprite thế giới `PuzzleBoard/Fabric` (`Art/Sprites/WebDemo/fabric_card_wide.png`, 386×386 pt, PPU 3, tâm trùng tâm vải ở (195, 429)). Nút Gợi ý trong `GameplayHud/Content/HintBooster` (instance `Common/Booster`) được override thành nút tròn 60 pt ở (20, 756), ảnh `ui_round_button` (PPU 100), ẩn nhãn `name`, giữ `CountBadge`. Trên iPhone 1170 × 2532 (player) vải rộng 1140 px trên 1170 px; máy 20:9 bề ngang là giới hạn nên vải chiếm 97,4% bề ngang; máy 16:9 bị giới hạn theo chiều cao nên có lề hai bên. Đích bay của mảnh vẫn lấy từ góc ô thật lúc chạy (`HudView.TryGetSlot`) nên tự theo bố cục. Test: `GameplayLayoutTests`.
- **Header vào bản build (2026-12-21):** `SafeFrame.ContentTop` là 8 pt ở cả Editor và player, vì header y 16 giờ có trong bản build. Đoạn dưới là ghi chép cũ khi header chỉ có trong Editor. **Bổ sung safe area cho header Editor (cũ):** mô tả y 72–824 ở trên là profile player và mốc trước khi có header. Trong Editor, `SafeFrame` dùng y 8–824 để chứa header y 16; `CameraFit` và `SafeFrameFitter` cùng dùng profile này nên bàn chơi/HUD vẫn khớp. Khi build, cây `LevelHeader` bị strip bởi tag `EditorOnly`, và mã player giữ profile y 72–824.
- **Ảnh nền vẽ tràn:** tường, sàn, trần rộng tới khoảng tỉ lệ 3:4 và cao tới khoảng 9:21, để vùng thừa do Expand là phần tiếp của căn phòng.
- **Vùng chạm** tối thiểu 44 pt (132 px), có thể lớn hơn hình vẽ.

**Hai Canvas cho màn chơi (đã dựng 2026-11-06 trong SampleScene):**

| Canvas | Chế độ | Chứa | Lý do |
| --- | --- | --- | --- |
| `BGCanvas` | Screen Space - Camera (Main Camera), Sorting Layer `Background` | `bg` (nền kem), `SafeArea/FabricCard` (thẻ trắng sau tấm vải) | Nằm **sau** vải, node, điểm sáng vẽ trong không gian thế giới |
| `UIRoot` | Screen Space - Overlay | Toàn bộ HUD, popup, toast | Nằm **trên** mọi thứ; `FabricArea` trong suốt, chỉ là khung neo để code biết vị trí tấm vải |

Cả hai dùng cùng Canvas Scaler (1170 × 2532, Expand). Tọa độ bố cục lấy từ bản web nhân 3 (1 pt = 3 đơn vị), neo vào giữa mép trên.

**Cây HUD màn chơi (hợp đồng tên với View script, đã dựng):**

```text
UIRoot/SafeArea
├── HomeLayout                 (sẽ tách sang scene Home)
├── GameplayHud
│   ├── Topbar: LevelChip (LevelLabel, Arrow), Setting
│   ├── InfoRow
│   │   ├── TargetCard: TargetTitle, TargetPreview
│   │   └── ProgressCard: MatchTitle, StatusText, MatchBar (Canvas con: Track, Fill, TickNear, TickGoal), SetTitle, SetSlots
│   ├── FabricArea             vuông 1086, cách đỉnh 768; AspectRatioFitter Width Controls Height
│   ├── FoldSlider: Track, Handle   (tắt sẵn, chỉ màn gấp bật)
│   └── BoosterRow: HintButton (Icon, name, CountBadge/Count), Booster2, Booster3
├── PopupLayer
└── ToastLayer
```

- **Chữ:** TMP Font Asset động `Assets/Art/Fonts/Baloo2/TMP/Baloo2-Medium SDF` và `Baloo2-ExtraBold SDF`, tạo bằng menu **GraphNode → Fonts** (`Scripts/Editor/Fonts/FontAssetTool.cs`). Gần phát hành đổi sang atlas tĩnh có sẵn bộ chữ tiếng Việt. Trong `static/` còn hai font asset người dùng tự tạo (`Baloo2-Medium SDF`, `Baloo2-Bold SDF`); cần chọn giữ một bộ để tránh trùng.
- **Ảnh tạm:** `Assets/Texture2D/Gen_assets` (gameplay) và `Gen_assets/UI` (giao diện, có viền 9-slice) xuất từ bản web để dựng và thử; art chính thức của người dùng sẽ thay.

**Bản demo M2–M3 dùng prefab (2026-11-11):** scene Gameplay không còn dựng view bằng `new GameObject` trong code. Khung ban đầu sinh bằng menu **GraphNode → Scaffold → Build Gameplay Prefabs** (`Scripts/Editor/Content/GameplayPrefabScaffold.cs`, bỏ qua asset đã có); sau đó prefab là bản gốc, người dùng chỉnh trong Editor.

| Prefab | Chứa | Script |
| --- | --- | --- |
| `Prefabs/Gameplay/PuzzleBoard` | Các lớp vẽ cố định của tấm vải (Fill, Ghost, Thread, CutVeil, CutLine, PinWaves, CurveHints, SeamZips, Hole) và gốc `Elements` | `PuzzleView` (tham chiếu lớp và prefab phần tử) |
| `Prefabs/Gameplay/NodeFree`, `NodeLocked`, `Pin`, `PinHalo`, `PinchBead`, `TrailDot`, `Scissors`, `Piece` | Phần tử lặp theo dữ liệu level, instantiate dưới `Elements` (tên có chỉ số, ví dụ `PinHalo3`) | `PinMarker`, `ScissorsRig`, `PieceRig` |
| `Prefabs/UI/Gameplay/GameplayHud` | Canvas Screen Space - Camera (sorting 20); thẻ Hình mẫu, Bộ vải ghép (ô từ `Common/Slot`), thanh khớp, nút Gợi ý (instance `Common/Booster`) | `HudView` |

- Thứ tự vẽ thế giới (sorting order): vải 0, Fill 1, Ghost/Hole 2, sóng 3, ghim 4, khe 5, chỉ/màn cắt 6, đường cắt/khóa kéo 7, cúc len 8, node 9, vệt 10, kéo 11–12, HUD 20; mảnh bay cộng 40 để nằm trên HUD.
- HUD theo đúng thiết lập Canvas đã chốt (1170 × 2532, Expand, PPU tham chiếu 100), cùng hệ với `Booster.prefab` và `Slot.prefab` của người dùng; vị trí là số pt của bản web nhân 3. Sprite Canvas xuất từ web (`ui_*`, `bar_*`) nhập PPU 100; sprite thế giới giữ PPU 3. Nhãn căn dọc Middle (khớp `textBaseline = 'middle'` của web).
- Chữ HUD qua `StringTable` (`Content/Strings/Strings_vi`) và `TableLocalizer`; `AppAssets` (`Content/Configs/AppAssets`) gom thư viện âm thanh và bảng chuỗi cho `AppScope`.

**Tham chiếu bắt buộc, ReferenceValidator và nơi chứa số trình bày (2026-12-20, AGENTS.md mục 6.2):**

- `[Required]` (`GraphNode.Foundation.Validation.RequiredAttribute`, runtime, không dùng UnityEditor) gắn cùng `[SerializeField]` cho tham chiếu mà code chơi không có nhánh null hợp lệ (ví dụ `[SerializeField, Required] private PuzzleView view;`). Trường tùy chọn (code đã kiểm null, ví dụ `hud` của PuzzleController, nhãn chữ của HudView) thì không gắn. Mọi `[SerializeField]` còn có `[Tooltip]` tiếng Việt nói công dụng.
- `ReferenceValidator` (`Scripts/Editor/Validation`) quét scene trong Build Settings, prefab dưới `Assets/Prefabs` và ScriptableObject dưới `Assets/Content`, kể cả trường trong lớp `[Serializable]` lồng và mảng; báo "asset | object | field" cho mọi trường `[Required]` trống. Menu **GraphNode → Validate → References**; tự chạy khi sắp vào Play Mode (chỉ scene đang mở, log lỗi, không chặn) và trước build (`ReferenceValidatorBuildGuard` làm hỏng build, cùng mẫu `McpReleaseGuard`). Test EditMode `ReferenceValidatorTests` khẳng định project không thiếu tham chiếu bắt buộc và validator thật sự bắt được trường trống.
- Thêm `[Required]` thì chạy menu trên ngay: prefab hay asset chưa nối đủ sẽ hiện ra với đường dẫn.
- Số trình bày và cảm giác không còn ghi cứng trong code, đều là lớp `[Serializable]` giá trị mặc định = số cũ đã duyệt: `FeedbackStyle` (kèm `PinWaveStyle`) và `PieceStyle` (`Gameplay/View`) nằm trên `PuzzleView`, tức prefab `PuzzleBoard`, truyền vào `FeedbackView` và `PieceView` qua hàm khởi tạo; `PlayFeelTuning` (kèm `DragAudioTuning`: âm lượng nốt, mốc đổi màu thanh khớp, bước trượt phát tiếng, tiếng ngân khi kéo) nằm trong `GameplayBalanceConfig` (`Data/Configs`), `GameplayScope` đưa vào `PuzzleController.Begin`, từ đó tới `DragAudio`, `HudView` và `PresentationContext`. Số riêng của màn ghép (khay mảnh, vòng nhắc chạm, nhịp pha, âm lượng) là trường của `SewingScreen` trên prefab `SewingScreen`; nhịp thanh khớp của `HudView` trên prefab `GameplayHud`. Thêm trường mới vào các lớp này thì reserialize prefab/asset để ghi xuống đĩa.

**Luồng làm một màn hình:** người dùng dựng prefab trong `Prefabs/UI/` → Claude viết View script với các ô `[SerializeField]` theo tên phần tử trong prefab → người dùng nối tham chiếu (hoặc Claude nối qua MCP rồi kiểm tra) → Claude viết Presenter, test và nối vào scope của scene.

---

## 6. Sẵn sàng cho meta loop

### Có từ bản đầu

- Assembly `GraphNode.Meta` với `Progression` (mở màn, lưu tiến trình) và `Orders` (khách ở quầy, đơn nhiều mảnh, bong bóng suy nghĩ, cảnh khách nhận đồ: vui vẻ rồi ra về).
- Dữ liệu `CustomerDefinition`, `OrderDefinition`. Level không biết khách: Meta chọn level kế tiếp từ đơn rồi gửi `LevelRequest`.
- Bong bóng suy nghĩ dùng `ShapePreview` (Visuals) vẽ `targetShape` của level kế tiếp, không cần art riêng cho từng màn và Meta không phải đụng Core.
- Cảnh khách nhận đồ dùng `CharacterView` (biểu cảm vui) và hiển thị sản phẩm đã hoàn thiện. Mặc thử lên người khách là mở rộng tùy chọn, dùng thêm phần mặc lên người của `ProductDefinition` và `FabricMaterial`.
- Mọi lần đổi scene đi qua `ISceneTransition` (bản đầu có thể chỉ là mờ dần; hiệu ứng bong bóng vào màn và mảnh vải về thẻ đơn là tùy chọn).
- Hợp đồng `LevelRequest`, `LevelResult`, message bus; lưu theo mục; khung điều hướng màn hình.
- Điểm móc `IRewardPolicy` (bản đầu không thưởng gì) và `modifiers` trong `LevelRequest`.

### Cách thêm một lớp meta mở rộng (ví dụ lookbook)

1. Tạo thư mục `Scripts/Meta/Lookbook/`.
2. Thêm mục lưu `lookbook`.
3. Nghe thông điệp "đơn hoàn thành" của `Orders` (không nghe trực tiếp màn chơi).
4. Thêm màn hình mở từ Home.
5. Nếu cần ảnh hưởng màn chơi (ví dụ vải đã chọn đổi màu đổ) thì truyền qua `LevelRequest` dưới dạng dữ liệu chung.

Không bước nào sửa `Core` hay `Gameplay`. Thứ tự thêm đề xuất khớp đặc tả: khách có câu chuyện, lookbook, vải, nâng cấp tiệm theo mốc cố định.

### Đặt mảnh và hoàn thiện sản phẩm (nâng cấp sau bản đầu)

- Assembly riêng `GraphNode.Meta.Sewing`, theo cách tách ở mục "Khi Meta lớn lên". Không tham chiếu `Orders` hay `Gameplay`.
- Nhận thông điệp sản phẩm đã đủ mảnh từ `Orders`, hoàn thiện xong thì phát thông điệp sản phẩm hoàn thiện; `Orders` nghe để chuyển sang cảnh khách nhận sản phẩm. Bước này chạy cho mọi sản phẩm, kể cả sản phẩm một mảnh.
- Phép kiểm tra "mảnh đủ gần ô thì hút vào" là hình học thuần, đặt trong `Core` kèm test EditMode. Khoảng cách tính theo bề rộng khung, lấy từ ScriptableObject cấu hình.
- Dùng `Visuals`: `ShapePreview` vẽ mảnh từ `targetShape`; vải nền dựng mesh theo kiểu hình (vuông, vuông bo góc, tròn); `FabricMaterial` có một tham số mức hoàn thiện dùng cho cả mảnh và vải nền: sau mỗi màn đẩy lên mức nhạt, lần chạm hoàn thiện đẩy lên tối đa. Decor là sprite trong SpriteAtlas, hiện lần lượt bằng `IPresentationStep`.
- Dữ liệu: `ProductDefinition` (khung, vải nền tùy chọn, ô mảnh gồm vị trí, tỉ lệ và góc xoay do người thiết kế đặt, điểm gắn decor, bản phác thảo, phần mặc lên người cho mở rộng mặc thử), lựa chọn decor và màu hoàn thiện trong `OrderDefinition`, `DecorDefinition`. Thêm mục lưu nếu cần nhớ trạng thái đặt mảnh dở.

**Trạng thái bàn giao (2026-11-12): đã triển khai đặt mảnh và trình diễn cho 9 sản phẩm / 27 mảnh; đã bỏ Animator; còn cập nhật snapshot nguồn mới, full test lại và QA Play Mode/thiết bị. Xem `GraphNode-M3-Handoff-2026-11-12.md`.**

- **Chỗ chạy:** màn ghép là prefab Canvas `Prefabs/UI/Sewing/SewingScreen` đặt sẵn trong scene Home (tiệm may), không phải scene riêng, nên không phải đổi Build Settings. `IGameFlow.SewProductAsync(productId)` về Home kèm `PendingProduct`. `GameplayScope` gọi khi vừa thắng mảnh cuối của sản phẩm. `HomeScope` mở màn ghép; bấm "Màn tiếp" thì vào mảnh đầu của sản phẩm sau theo thứ tự catalog (tạm, chờ Meta).
- **Code:**
  - Lõi `Core/Sewing`: `SewingBoard` (khay, nhặt, kéo, thả gần ô thì hút vào trong 46 pt, xa thì về khay, mảnh trong khay thu 0,5) và `ProductLayout.Fit` (cả sản phẩm vượt vòng 150 pt quanh tâm vải nền thì co đều). Có test EditMode.
  - View `Meta/Sewing/SewingScreen`: vẽ bằng `UIShapeGraphic`, nhận chạm qua sự kiện uGUI (một ngón), thứ tự lớp: mảnh đã ghép, viền gợi ý, mảnh trong khay hoặc đang cầm.
  - Tạm để trong assembly `GraphNode.Meta` (namespace `GraphNode.Meta.Sewing`); tách assembly riêng khi đủ lớn theo mục dưới.
- **Dữ liệu:** `ProductDefinition` và `ProductCatalog` trong `Content/Products`, nhập từ hai nguồn (web-v2 qua `node Tools/WebV2/export-unity.js`, products-v1 qua `node Tools/ProductsV1/export-unity.js`) bằng menu `GraphNode/Content/Import Product Content` theo `chapter-order.json` (mục Nội dung bản 1.0). Viền mảnh tính sẵn lúc nhập, nên Meta không cần đọc level.
- **Dùng chung:** `StrokeMesh`, `PolygonTriangulator`, `PieceOutline` chuyển sang `GraphNode.Visuals.Shapes` để Gameplay và Meta cùng dùng.
- **Vùng tô đa giác (2026-11-12):** `FillPolygon` (Visuals/Shapes) tam giác hóa đường sợi chỉ mỗi khung (thưa 1/3, giữ góc, bộ đệm dựng một lần); `PuzzleView` vẽ vào lớp `FillPolygon` của prefab PuzzleBoard (cùng thứ tự vẽ với `Fill`), viền tự cắt hay màn gấp thì bật lại `Fill` theo mặt nạ.
- **Màn kế không nạp lại scene (2026-11-12):** `GameplayScope` đăng ký `GameFlow.InPlaceLevelLoader`; `StartLevelAsync` khi scene Gameplay đang mở thì gọi hàm này dựng màn tại chỗ (`PuzzleController.Begin` gọi lại được, `PuzzleView.Unbind` hủy node, chốt, mảnh vừa cắt, mesh và texture của màn cũ). Không dựng được thì nạp scene như cũ. Về Home để may vẫn qua `ISceneTransition`.
- **Viền mảnh nhỏ (2026-11-12):** viền mảnh trong ô và ở màn may thu theo tỉ lệ mảnh (`PieceTone.OutlineWidthPt` 4,2 pt ở cỡ thật), vẽ liền nối góc trong `UIShapeGraphic` khi không có khoảng trống nét đứt. Nét đứt (hình mẫu trên HUD, gợi ý ở màn may) cũng vẽ mỗi vạch thành một dải liền nối góc và chia đều số vạch quanh vòng. Lưu ý đơn vị: `UIShapeGraphic` đo nét theo đơn vị Canvas (1 pt = 3), nên hình mẫu trên HUD đặt 6 / 15 / 12 để bằng 2 / 5 / 4 pt của bản web. Mép mềm (2026-11-12): mọi nét, đầu vạch và mép vùng tô của `UIShapeGraphic` có dải mờ khoảng một điểm ảnh màn hình (`featherPixels`, tính theo `Canvas.scaleFactor` và tỉ lệ khung), như khử răng cưa của trình duyệt; không dùng shader riêng, không phụ thuộc MSAA. Tùy chọn `roundCaps` bo tròn đầu vạch (mặc định tắt, đầu vuông như web). Test `UIShapeGraphicTests`. Thêm `DashOffset` (dời mẫu nét đứt như lineDashOffset, vạch chạy vòng) và viền sáng liền phía dưới (`SetHalo`), cùng một mesh; `SewingScreen.AnimateHints` dùng cho viền gợi ý chỗ đặt theo web-v2, số trong `SewingFinishConfig`.
- **Quy tắc nhập ảnh (2026-11-12):** `Assets/Settings/TextureImportRules.asset` (`TextureImportRules`, chỉ Editor) liệt kê quy tắc theo thư mục và tiền tố tên: PPU, mipmap và lọc trilinear, định dạng nén Android/iOS (ASTC 4×4 cho UI), viền cắt 9 phần theo tên file, và danh sách ảnh cần lề trong suốt. `TextureRulesImporter` (AssetPostprocessor) áp quy tắc khớp đầu tiên khi nhập; thay `WebDemoSpriteImporter` ghi cứng trước đây. Menu `GraphNode/Content/Create Texture Import Rules` tạo asset mặc định, `GraphNode/Content/Apply Texture Import Rules` thêm lề (bỏ qua ảnh đã có lề) và nhập lại. Hiện áp cho `Art/Sprites/WebDemo`: mọi sprite bật mipmap trilinear; khung `ui_card`, `ui_card_outlined` có lề trong suốt 4 px (khung nhãn Hoàn thành xoay 3,4° không còn mép cứng), viền cắt cộng thêm 4 px; ô `slot_empty` không thêm lề vì hiển thị giữ tỉ lệ (lề sẽ làm ô nhỏ đi). `SewingWebV2` và `WebV2Header` vẫn do script dựng của chúng đặt thiết lập, chuyển dần sang bảng quy tắc sau. Test `TextureImportRulesTests`.
- **Màu mảnh vải thống nhất (2026-11-12):** `PieceTone` (Visuals/Shapes) là chỗ duy nhất dựng chuyển sắc ba tông (sáng, gốc, tối) của mảnh; `PieceView` (đổ màu, bay), ô Bộ vải ghép (`HudView.ShowDonePiece`) và màn may cùng dùng, nên mảnh giữ một màu từ lúc đổ màu tới màn may. `UIShapeGraphic.SetFillTexture` tô bằng texture đó (nét viền lấy cột trắng của cùng texture). Canvas HUD và màn may bật `vertexColorAlwaysGammaSpace`: dự án ở Linear, không bật thì màu đỉnh UI bị hiểu là tuyến tính và mã hex hiện nhạt đi.
- **Chuỗi hoàn thiện M3:** `Core/Sewing/FinishSequence` giữ đồng hồ và cue độc lập FPS; `Data/Configs/SewingFinishConfig` giữ timing. `Meta/Sewing/SewingFinishPresentation` chỉ điều khiển các object đã lưu trong prefab: bàn ép, bóng, vết ép, flash, vòng lan, reveal và nhãn; không sinh cây UI/FX lúc chạy. Cú rung lúc dập tính trong code theo thời gian của chuỗi, không dùng Animator (bỏ 2026-11-12: controller và 2 clip vốn sinh bằng code, mất state sau khi nạp lại script). Thời gian, đường cong (`AnimationCurve`), rung, số hạt và nhịp rung máy nằm trong `SewingFinishConfig`; kích thước và vị trí là trường của `SewingFinishPresentation` trong prefab. Năm Particle System native gồm `Steam`, `Sparkles`, `DecorationRings`, `ConfettiButtons`, `ConfettiThreads`.
- **Art của sản phẩm:** 9 nested prefab trong `Prefabs/UI/Sewing/Products`, mỗi prefab có nền, sản phẩm, các lớp flipbook decor và hình silhouette cho sheen. `ProductRevealView` chọn frame, giữ thứ tự che lớp của renderer v2; decor toàn cục như cherry không bị cắt theo vòng sân khấu. Shader `GraphNode/UI/Sewing` điều khiển reveal tròn và sheen trên Image; mỗi màn giữ material instance riêng, giải phóng khi hủy, không sửa material asset khi chơi. Không dựa vào stencil cho hiệu ứng reveal/sheen. Sprite mobile có override ASTC 6×6.
- **Quy trình cập nhật art:** sản phẩm web-v2: chạy `node Tools/WebV2/export-sewing-art.js` (Chrome headless cục bộ, chỉ đọc v2), sau đó menu `GraphNode/Scaffold/Upgrade Sewing M3 Presentation` qua Editor/MCP (dựng lại cả trình diễn màn may). Sản phẩm products-v1: `node Tools/ProductsV1/export-sewing-art.js` rồi `GraphNode/Content/Import Products V1 Sewing Art` (chỉ prefab sản phẩm và ổ sản phẩm). PNG, sheet 10 frame/decor và năm cue WAV được bake sẵn; `Art/Sprites/SewingWebV2/manifest.json` ghi hash snapshot nguồn. Runtime không chạy JavaScript, không cần Chrome, không bake texture/âm thanh cho phần hoàn thiện. Prefab là nơi chỉnh object, Particle System, material, layer; công cụ scaffold chỉ dùng khi chủ động cập nhật art/cấu trúc. Toàn bộ nội dung nằm dưới `Content/SafeFrameFitter` của màn may.
- **Kết quả M3 (người dùng chốt):** giữ đúng web-v2: nhãn “Hoàn thành” hiện ở mốc reveal, nút “Màn tiếp” chỉ mở sau khi toàn bộ decor và đuôi hiệu ứng xong. Không thêm bảng thống kê sau mỗi mảnh. Mở lại màn sẽ dọn cue, particle và trạng thái hiển thị cũ; khóa chạm hoàn thiện/nút tiếp khi chưa tới pha tương ứng.
- **Kiểm tra:** `FinishSequenceTests` kiểm tra mốc thời gian, 30/60/120 FPS, hitch và cue đúng một lần; `SewingPresentationTests` kiểm tra reference prefab, catalog đủ 9 sản phẩm, không còn Animator và khung rung đúng lúc dập, sprite decor, native PS và phát lại không tạo thêm object. Menu `GraphNode/Preview/Capture Sewing M3` render prefab thật trong preview scene cô lập, ghi ảnh vào `Temp/SewingM3`, không vào Play Mode hoặc sửa scene đang mở. Chưa có kết quả chạy trọn đơn và đo 60 FPS trên Android/iOS.

### Khi Meta lớn lên

- Bản đầu `GraphNode.Meta` là một assembly (Progression, Orders).
- Khi thêm một tính năng meta có từ khoảng chục lớp trở lên, tách nó thành assembly riêng (`GraphNode.Meta.Lookbook`, `GraphNode.Meta.ShopUpgrades`…), cùng một `GraphNode.Meta.Shared` chứa thông điệp và dữ liệu chung của meta.
- Các tính năng meta không tham chiếu nhau; nói chuyện qua thông điệp (ví dụ `OrderCompleted`). Tách sớm giúp biên dịch nhanh và không dính nhau.

### Để dành, cần khi làm mở rộng

- **Chia sẻ ảnh lookbook:** cần một plugin chia sẻ gốc cho iOS và Android (bạn tự cài khi tới lúc).
- **Sự kiện theo mùa:** cần remote config, nội dung tải từ xa (Addressables) và giờ máy chủ để chống chỉnh đồng hồ máy; `IClock` đã chừa chỗ.
- **Nâng cấp tiệm nhiều art:** nạp và giải phóng art theo mốc, có thể cần Addressables.
- **Kiếm tiền (quảng cáo, mua trong game):** hiện game không dùng. Nếu sau này cần thì thêm interface (`IAdsService`, `IStoreService`) vào Foundation và cài ở Services; Gameplay chỉ thấy số booster trong `LevelRequest`. Chưa làm gì bây giờ.

### Không làm sẵn bây giờ

Tiền công, nâng cấp tiệm, lookbook, vải, câu chuyện khách, sự kiện theo mùa, backend. Chỉ giữ chỗ nối, chưa viết code cho những thứ đặc tả để ở mục mở rộng tương lai.

---

## 7. Lộ trình triển khai

| Mốc | Nội dung | Cổng qua |
| --- | --- | --- |
| M0 Khung project | Thư mục, asmdef, ba scene, Boot và luồng scene, dịch vụ rỗng, CI dựng được bản trống | Project mở không lỗi, CI xanh. **2026-11-11: xong trừ CI** (chờ chốt GitHub Actions + GameCI và license) |
| M1 Lõi | Chuyển lõi bản thử sang `GraphNode.Core` theo bản web chính `Prototype/web-demo` (uốn cạnh, phạt độ uốn, chốt và đánh số lại theo chốt, hút về chốt và hút độ uốn, gấp vải, sinh vị trí ban đầu); test EditMode với số liệu đối chiếu (100% cho đáp án, bảng độ nhạy, cắm đủ chốt mà chưa uốn thì dưới ngưỡng, các cách đặt xoay và soi gương thắng được, lỗ của màn gấp, sinh lại cùng seed, bộ lọc chạm) | Test xanh; đo thời gian tính trên Editor và một máy Android phổ biến |
| M2 Màn chơi tối thiểu | Một level đọc từ JSON, kéo tương đối có nâng node, bộ lọc chạm node/dây, kéo dây, sợi chỉ và vùng tô (thử hai cách vẽ, chọn một), chốt, thanh khớp, thắng | Chơi hết màn 1 trên thiết bị thật, giữ 60 fps khi kéo node |
| M3 Luật đầy đủ | Điểm sáng, chốt/gợi ý uốn, chuỗi thắng và hoàn thiện sản phẩm; kết quả theo web-v2 | **2026-11-12:** nguồn trực tiếp web-v2, 9 sản phẩm / 27 mảnh. Đã có chuỗi thắng → bay vào ô → đặt mảnh → ép 0,20/0,10/0,30 s → reveal 0,60 s → decor cách 0,24 s → confetti. UI/FX nằm sẵn trong prefab, native Particle System, chuyển động tính trong code, timing và đường cong trong SO. Kết quả chốt theo web-v2: nhãn và nút tiếp, không bảng thống kê. Đã có test lõi/prefab và preview render; còn Play Mode trọn luồng và QA/đo 60 FPS trên thiết bị trước khi đóng cổng M3. Xem mục 6 |
| M4 Nội dung và tiệm may | Level Editor, kiểm tra hàng loạt trong CI, khoảng 20 màn, tiến trình và save; màn Home khách ở quầy, bong bóng, thẻ đơn, chuyển cảnh cơ bản, khách nhận đồ | Kiểm tra hàng loạt xanh; lưu và tải lại đúng; chơi trọn một đơn từ Home |
| M5 Hoàn thiện | Âm thanh, nốt nhạc, rung, telemetry, giảm chuyển động, hiệu năng, QA trên máy thật | Đạt định nghĩa hoàn thành trong đặc tả |
| Sau đó | Đặt mảnh và hoàn thiện sản phẩm (vải nền, decor bất ngờ); meta mở rộng: khách có câu chuyện, lookbook, vải, nâng cấp tiệm | Theo mục tương ứng trong đặc tả |

---

## 8. Cần bạn chốt

- [x] Thêm Newtonsoft Json làm phụ thuộc chính thức (đã cài 3.2.2).
- [ ] Tiêm phụ thuộc: đề xuất nối thủ công qua hàm khởi tạo tới M3, xem lại VContainer trước meta mở rộng.
- [x] Bật define `UNITASK_DOTWEEN_SUPPORT` cho Android (đã tạo asmdef `DOTween.Modules`, assembly `UniTask.DOTween` đã biên dịch). Hiện chỉ build Android; khi bắt đầu build iOS thì thêm define này cho iOS.
- [x] Gỡ gói Visual Scripting (đã gỡ khỏi `manifest.json` và `packages-lock.json`, Console không lỗi).
- [ ] Chọn CI (đề xuất GitHub Actions với GameCI) và nhà cung cấp telemetry, crash.
- [ ] Android min SDK và vài máy phổ biến để kiểm tra 60 fps.
- [ ] Ghim gói MCP for Unity vào một tag hoặc commit thay cho `#main`.- [x] Đã chốt (2026-11-09): làm Android trước. Rung nhiều nhịp trên iOS (plugin native gọi `UIImpactFeedbackGenerator` hoặc gói có sẵn) để tới khi build iOS.
- [x] Đã làm (2026-11-11, người dùng chọn): kết xuất bằng `Prototype/web-demo/tools/export-audio.html` (OfflineAudioContext, cùng bộ nén master) ra 46 clip WAV 48 kHz 16-bit mono trong `Assets/Audio/Sfx/WebDemo`, nhập ADPCM, giải nén lúc nạp, mono (`SfxImporter`), `AudioLibrary` sinh bằng menu GraphNode/Content/Rebuild Audio Library. Ghi chú gốc: Âm thanh bản web 2 tổng hợp bằng WebAudio; bản Unity cần bộ clip thu sẵn theo từng bậc ngũ cung và từng âm sắc (chốt gỗ, kalimba, gảy dây, rút chỉ, sột soạt vải): ai làm, định dạng nào. Đề xuất (chờ chốt): Claude kết xuất bộ clip tạm từ chính các hàm tổng hợp của bản web 2 (OfflineAudioContext) ra WAV 48 kHz 16-bit mono, đặt tên theo âm sắc và bậc (`sfx_pin_s03.wav`); nhập vào Unity với clip ngắn ADPCM, Decompress On Load, clip lặp (sột soạt vải) Vorbis, Compressed In Memory. Sau này người làm âm thanh thay file cùng tên, không sửa code.
- [ ] ProjectSettings: khóa màn hình dọc đã làm (2026-11-11, người dùng đổi Default Orientation sang Portrait, chưa commit); bundle id iOS (chưa đặt). Đã xong: tên công ty `XGames`, bundle id Android `com.XGames.GraphNodePuzzle`. Android đã đúng: IL2CPP, ARMv7 + ARM64 (đã chốt giữ cả hai, ưu tiên ARM64; xem mục Build và phát hành trong đặc tả).
