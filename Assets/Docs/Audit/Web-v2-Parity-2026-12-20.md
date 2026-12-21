# Đối chiếu Unity với web-v2: cảm giác, hình, âm thanh (2026-12-20)

Lượt này chỉ đọc mã và lập báo cáo. Không sửa code, prefab, asset hay web, không mở Unity, không vào Play Mode, không commit. Số liệu so theo **giá trị** (một session khác đang chuyển số trong view ra `[SerializeField]`/ScriptableObject, nên số dòng phía Unity có thể xê dịch).

## 0. Nguồn đối chiếu và cách xác định “lệch do web đổi sau snapshot”

| Nguồn | Mã băm (sha256, 16 ký tự đầu) | Ngày sửa | Ghi chú |
|---|---|---|---|
| `Prototype/web-v2/game.js` hiện tại | `7a64931adaf688d6` | 2026-11-13 18:49 | Bản đem so |
| `Prototype/web-v2/levels.js` hiện tại | `32f3a13bcd77f07c` | 2026-11-12 23:24 | 11 sản phẩm |
| Snapshot Unity đã bake (fixture `Assets/Tests/EditMode/Fixtures/WebV2/expected.json`, `Assets/Art/Sprites/SewingWebV2/manifest.json`) | game `7daafa42…`, levels `e9afa8…` | manifest 2026-11-12 16:08 | **Bản 7daafa không còn trên đĩa** |
| `Prototype/web-demo/web/game.js` | `6669b2f1cc2a3711` | 2026-11-12 13:44 | Bản chép web-v2 gần snapshot nhất còn giữ |
| `git HEAD:Prototype/web-v2/game.js` | (commit 1756648) | 2026-11-11 | Cũ hơn snapshot |

Vì không còn bản 7daafa nên cột “Nguồn lệch” là **suy ra**, theo ba dấu hiệu: (a) tính năng có trong `web-demo/web/game.js` (11-12 13:44) thì coi là đã có trước snapshot; (b) tính năng không có ở web-demo mà có ở web-v2 hiện tại, cộng với file ảnh `assets/*_sprite.png` đề ngày 11-13, thì coi là **web đổi sau snapshot**; (c) các số trong `WebV2BalanceConfig.asset` và bảng đồng bộ trong đặc tả (mục web-v2, dòng 862–947) được viết từ snapshot. Diff từ web-demo sang web-v2 hiện tại có 1.387 dòng thêm/bớt.

Ký hiệu:
- **Nguồn lệch.** *U* = Unity thiếu hoặc lệch so với web đã có từ trước snapshot (lỗi port). *W* = web đổi sau snapshot (suy ra). *U+W* = có cả hai.
- **Trạng thái.** Khớp / Lệch / Thiếu / Chưa kiểm được.
- **Ảnh hưởng tới cảm giác.** cao / vừa / thấp.

## 1. Tóm tắt

- Phần “cảm giác khi đang kéo” đã port gần như nguyên văn:
  - Sợi chỉ: màu COZY_YARN, độ trôi 0,09, nét 2,8 + 0,7·căng. Độ chùng, gợn, nảy 0,30 s biên độ 2,2, nhịp vẫy sau 1,8 s, viền sáng khi đạt ngưỡng, sóng tròn 0,45 s, bụi chỉ, dây nối ngón tay. Tất cả nằm trong `PlayFeel.cs` và `PuzzleView.cs`.
  - Thanh khớp: màu, mốc, chớp trắng 0,6 giảm ×3/s.
  - Lọc chạm và nhấc node (22 pt trên 14 pt).
  - Mẫu rung của mọi sự kiện lúc chơi.
- Lệch lớn nhất thuộc hai loại khác nhau:
  1. **Unity port thiếu (U).** Chuỗi thắng sau nhát cắt hụt hẳn phần “thưởng”:
     - đổ màu chỉ 0,75 s thay vì 1,15 s;
     - không có hợp âm + lấp lánh lúc đổ màu đầy;
     - không có tiếng/rung lúc nhấc, bay và chạm ô;
     - không có sóng vàng ở ô;
     - có thêm khoảng nghỉ 0,2 s sau khi cắt;
     - easeInOut bậc 2 thay vì bậc 3;
     - tua nhanh nhảy cấp thay vì tăng dần.

     Ngoài ra còn thiếu: bóng node khi nhấc, node khóa không rung lắc, tiếng “ranh giới vùng tô”, độ trễ 50 ms và cao độ leo dần của dây khớp nối chuỗi, bộ nén âm tổng (master compressor), và chất vải của miếng vừa cắt (gradient hai tâm, viền trong, vân dệt).
  2. **Web đổi sau snapshot (W).** Web hiện tại đã đi khác hẳn:
     - lực hút: chốt 0,06 / thoát 0,075 / thả 0,075, kéo theo smoothstep, có chốt sẵn sàng (ready latch), giống nhau mọi tier;
     - node xanh lam khói chuyển sang hồng khi cắm chốt, có hào quang cầu vồng;
     - dây đã khớp vẽ cầu vồng ba lớp;
     - tier khó ẩn hình mẫu;
     - **màn may đổi từ “chạm một lần” sang “nhấn giữ nạp đầy 0,95 s”**, kèm chuông dồn dập, khói, và sprite sau khi ép;
     - thêm 2 sản phẩm (fox, dogbasket).

   Unity hiện khớp snapshot ở những điểm này. **Chủ dự án cần chốt** lấy web nào làm chuẩn trước khi sửa (xem mục 3, việc P0).
- Một số điểm **chưa kiểm được** khi chỉ đọc mã: trộn alpha ở không gian Linear (vùng tô 0,20, hình mẫu 0,13, quầng sáng); nét mảnh 1,1–2 pt chỉ dựa vào MSAA 4×; âm sắc clip bake so với WebAudio thật; cảm giác ở 60 fps khóa cứng so với web chạy theo dt thật.

## 2. Bảng đối chiếu

Tham chiếu web là `Prototype/web-v2/game.js:<dòng>` (viết tắt `g:`). Tham chiếu Unity tính từ `Assets/` (viết tắt: `S/` = `Assets/Scripts/`, `C/` = `Assets/Content/`).

### 2.1 Thao tác kéo, vùng chọn, lọc chạm

| Hạng mục | Web | Unity | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| Kéo tương đối + nhấc node 22 pt trên quãng 14 pt | g:1260–1296 | `C/Configs/InputConfig.asset` (lift 22/14 pt) | Khớp | — | — | — |
| Bán kính chọn = ½ khoảng cách node gần nhất, kẹp 0,088–0,22 | g:983–1010, `PICK .088/.22` g:~100 | InputConfig pick .088/.22 | Khớp | — | — | — |
| Bắt dây: tìm trong 0,088, chỉ nhận u 0,25–0,75; u kẹp 0,14–0,86 lúc kéo | g:1040–1060, g:1298–1358 | InputConfig edgeSearch .088, mid .25–.75; PlayFeelTuning edgeSlide .14/.86 | Khớp | — | — | — |
| Lọc chạm: ưu tiên node 0,068, vùng an toàn 0,085 | g:1060–1080 | InputConfig nodePriority 25 pt / bubble 31 pt (đổi theo bề rộng vải) | Khớp (theo giá trị quy đổi) | — | — | Đo lại trên máy nhỏ nhất xem 25/31 pt có đúng 0,068/0,085 bề rộng vải không |
| Node đang kéo phóng ×1,15 (tốc độ 18) | g:1757–1790 | `S/Gameplay/View/PuzzleView.cs` dragNodeScale 1.15 (đặt thẳng, không tween) | Lệch nhẹ | thấp | U | Cho scale tiến dần với tốc độ 18 như web |
| **Bóng node khi nhấc**: elip offsetY 1,5→6,5, r 12,5/6,5→15,5/8,5, alpha .16→.26 | g:2467–2479 (đã có ở web-demo) | Không có: `Prefabs/Gameplay/NodeFree.prefab` chỉ có một object, PuzzleView không vẽ bóng | **Thiếu** | vừa | U | Thêm sprite bóng con trong prefab node, nội suy theo liftK |
| Chạm node khóa: rung lắc ngang 0,35 s (sin 60, biên độ 4 px) + rung 18 + pop 220 Hz | g:2465, g:1100–1110 | `S/Gameplay/Session/PuzzleController.cs:395–398`: có tiếng và rung, **không có lắc hình** | Thiếu một phần | thấp | U | Thêm lắc vị trí hiển thị 0,35 s |
| Cao độ tiếng bắt dây | g:~1090: pop(noteF(1)×.5), cùng cao độ với bắt node | PuzzleController:386–393 `OnGrab(1)` = grab_01 (noteF(2)) | Lệch | thấp | U | Dùng grab_00 cho dây, hoặc bake thêm clip đúng noteF(1)×0,5 |
| Thả tay tua lại 0,08 s / 6 pt / 40 pt | g:1124–1160, `RELEASE_REWIND` | InputConfig releaseRewind .08/6/40 | Khớp | — | — | — |

### 2.2 Lực hút chốt, hút uốn, snap khi thả

| Hạng mục | Web hiện tại | Unity (`WebV2BalanceConfig`) | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| Bán kính hút chốt | `PIN_MAG_R .06`, `pinMagR()` trả cùng giá trị cho mọi tier (g:52–91) | easy/medium .048, hard .034, hell 0 (`C/Configs/WebV2BalanceConfig.asset`; `S/Data/Configs/WebV2BalanceConfig.cs:41`) | Lệch | **cao** | W (web-demo vẫn là .048/.034/0) | P0: chốt theo bản nào. Nếu theo web hiện tại thì đổi asset và thêm trường exit/release cho từng tier |
| Bán kính thoát hút / snap khi thả | `PIN_MAG_EXIT_R .075`, `PIN_RELEASE_SNAP_R .075` | Không truyền → mặc định bằng bán kính hút (`S/Core/Pins/PinParams.cs`) | Lệch | **cao** (khó gỡ node khỏi chốt, thả hơi trượt vẫn ăn) | W | Như trên |
| Kiểu kéo | `PIN_SOFT_PULL true` (smoothstep) | Tuyến tính (softPull mặc định false) | Lệch | vừa | W | Như trên |
| Hút uốn / thoát / snap | `MAG_R .05`, `BEND_MAG_EXIT_R .06`, `BEND_RELEASE_SNAP_R .06`, soft | .035 / .022 (hard) / 0 (hell), không có thoát hay thả | Lệch | cao | W | Như trên |
| Lực kéo | `MAG_PULL .5`, `PIN_MAG_PULL .5` mọi tier | .5 (easy/medium), .32 (hard), 0 (hell) | Lệch ở hard và hell | vừa | W | Như trên |
| Chốt sẵn sàng (ready latch) .1/.15 s | `READY_LATCH` g:~60 | `WebV2BalanceConfig.cs:46` `ReadyLatchParams.Off` | Lệch | vừa | W | Như trên |
| Snap về thẳng .018 / hút .022 (hard .012/.015, hell .008/0) | `BEND_SNAP_0` g:~58 | Khớp theo tier | Khớp | — | — | — |
| Giới hạn uốn ±0,35 | `BEND_LIMIT .35` | BendParams limit .35 | Khớp | — | — | — |
| **Preset Legacy** | — | `C/Configs/GameplayBalanceConfig.asset:24–25` pinExit/Release **0.6**; `:32–33` bendExit/Release **0.5** (code mặc định .048/.035) | Đáng ngờ | cao nếu level nào dùng Legacy | U | Kiểm tra trong Inspector: 0,6 bề rộng vải gần như hút khắp khung. Nhiều khả năng định gõ .06/.075 |
| Chú thích ở web g:57: “Hút & snap đồng bộ từ cấu hình Unity” | — | — | Thông tin | — | W | Web đã lấy số Legacy của Unity về. Nghĩa là số **mới** đang nằm ở preset Legacy, còn preset WebV2 giữ số **cũ** |

### 2.3 Sợi chỉ, vùng tô, hình mẫu

| Hạng mục | Web | Unity | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| Màu COZY_YARN 5 sắc, nội suy cos, pha màu căng (232,196,120)×0,18 | g:2151–2181 | `S/Gameplay/View/PuzzleView.cs:85–95`, `YarnColor` :864 | Khớp | — | — | — |
| Nét 2,8 + 0,7·căng (+1,2 khi gảy), trôi 0,09, căng = ((dv−.35)/.65)² | g:2382–2391 | PuzzleView:96–101, :389–390, :789 | Khớp | — | — | — |
| Đung đưa, gợn, nảy, nhịp vẫy sau 1,8 s | g:1637–1724 | `S/Gameplay/View/PlayFeel.cs` | Khớp | — | — | — |
| **Dây đã khớp: cầu vồng HELL_PRISM 3 lớp** (hào quang baseW+5,2, thân, lõi kem), chớp 0,55 s | g:2416–2447 | Không có | Thiếu | vừa–cao (thị giác) | W (không có ở web-demo) | P0: chốt có giữ không. Nếu giữ: thêm lớp mesh cho cạnh khớp trong PuzzleView/FeedbackView |
| Vùng tô: đa giác theo sợi chỉ, alpha .20 (+.1 khi snap), màu 233,150,160 | g:2041, g:2191 | PuzzleView:71–73; đa giác khi không tự cắt, mặt nạ 200×200 khi màn gấp hoặc tự cắt (:755–768) | Khớp (mép mặt nạ mờ hơn ở màn gấp) | thấp | U | Chấp nhận được. Cần nhìn ở màn gấp |
| +0,1 alpha vùng tô khi snap | g:2041 | Không thấy tăng | Lệch nhỏ | thấp | U | Thêm nếu muốn |
| Hình mẫu: tô .13, nét đứt 7/6, 2 pt, alpha .9 | g:2136 | PuzzleView:104–113 | Khớp | — | — | — |
| Hình mẫu ẩn ở tier **hard** (hiện lại lúc snap) | g:3327 | Chỉ ẩn ở hell (`WebV2BalanceConfig.cs:48`) | Lệch | vừa | W (web-demo g:2889 chỉ ẩn hell) | P0. Nếu theo web mới: tách cờ ShowBlueprint khỏi ChainedSnaps |
| Hard/hell: chỉ hiện dẫn hướng cong khi đã cắm đủ chốt; sóng chốt lúc rảnh tắt ở hard/hell | g:758, g:2943 | Sóng chốt lúc rảnh chưa thấy tắt theo tier (`FeedbackStyle` idleForPinWaves 2.8) | Chưa kiểm được | thấp–vừa | W | Kiểm tra FeedbackView; quyết theo P0 |

### 2.4 Node, chốt, thanh khớp

| Hạng mục | Web | Unity | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| **Màu node**: chưa cắm #7FA6BE (lam khói), cắm thì chuyển dần sang hồng #E3A6A1 (pinVis), vòng cầu vồng r 14,8, chấm kem tâm | g:2484–2512 | Node chỉ đổi alpha (`PuzzleView.cs:417`); màu nằm trong sprite `node_free.png` | Lệch | **cao** (thị giác) | W (không có `7FA6BE` ở web-demo) | P0. Nếu giữ: thêm tint theo trạng thái cắm và một sprite vòng |
| Node bán kính 13,5, viền mực 2,4, quầng halo 1,5 / .7, node khóa #E9E1D6 + đầu ghim | g:2495–2520 | Sprite `node_free` / `node_locked` bake từ web | Khớp (theo snapshot) | — | — | Nhìn bằng mắt |
| Màu thanh: barFar #EEB8B0, barMid #D88A74, barNear #5DB582; chớp trắng .6, giảm ×3/s | g:9, g:1990–2001, g:1771 | `S/Gameplay/Hud/HudView.cs:65–77` | Khớp | — | — | Đặc tả (Thanh khớp) còn ghi #E2557A/#C7385F/#3DBE7A, cần sửa đặc tả |
| Mốc: chớp + softTone(pentaF(2/4,−1), .055) + rung 8 | g:1835 | PuzzleController:268–274 | Khớp | — | — | — |
| **Quầng sáng quanh thanh** khi đang kéo, đã đạt ngưỡng và cắm đủ chốt (shadowBlur 10 + 6·sin) | g:1992–1996 | Không thấy trong HudView | Thiếu | vừa | U | Thêm Image glow nhấp nháy trong prefab HUD |
| Nhãn “Chốt: x/y” màu cam/xanh | g:1987–1989 | Chưa thấy trong HUD Unity (bố cục Unity được giữ theo quyết định) | Chưa kiểm được | thấp | — | Hỏi chủ dự án có cần không |
| Ô “Bộ vải ghép”: nét đứt 4/3, 1,8, màu chỉ; mảnh vừa khít 34/46 | g:2010–2016 | PieceStyle flySlotFit 0.74 (≈34/46) | Khớp | — | — | — |

### 2.5 Phản hồi khớp (sóng chốt, quầng, gợi ý uốn, vệt vàng)

| Hạng mục | Web | Unity | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| Sóng tròn 0,45 s, r 10 + 24t, nét 5/3, alpha .24/.96 | g:2582 | PlayFeel | Khớp | — | — | Tài liệu FEELING-SPEC ghi 0,6 s / 10→28, đã cũ |
| Viền sáng khi đạt ngưỡng: halo 7,6 + 3,6E, lõi 2,8 + .8E, trôi .12, chớp 80/400 ms, 5 đốm | g:2281–2380 | PlayFeel | Khớp | — | — | — |
| Vệt chỉ vàng (seam zip) | g:391–420: dur **0,42 s**, halo 8 + (1−el)·4,5, lõi 3 + 1,6, **đổi từ vàng sang cầu vồng** | `S/Gameplay/View/FeedbackStyle.cs` zipSeconds **0,32**, zipGlowWidth 7,5 + 4 | Lệch | thấp–vừa | W (web-demo 0,32) | Theo P0 |
| Sóng chốt, quầng chốt, nút cúc len, gợi ý uốn (màu honey/butter/silk…) | g:2900–3100 | FeedbackStyle:14–204 | Khớp về số (chưa so từng hệ số vẽ) | — | — | Nhìn bằng mắt |
| Nhát snap dây: debounce 0,14 s + 5 bụi chỉ; nảy .30 / 2,2 | g:420–453 | PlayFeel BounceEdge; PuzzleView.SnapEdge | Khớp | — | — | — |

### 2.6 Kéo chạy viền (runner) và nốt

| Hạng mục | Web | Unity | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| Tốc độ .68, cây kéo #2B211D, nhịp cắt 3,2, 7 chấm vệt | g:~70, g:2526–2581 | GameplayBalanceConfig runnerSpeed .68; PuzzleView:121–143 | Khớp | — | — | — |
| Nốt mỗi node: (.045 + .045·dv)·.6 khi kéo, sóng kem | g:1725 | PlayFeelTuning runnerNote .045/.045/.6; `note_pop_00–09` | Khớp | — | — | Rủi ro: vòng hơn 10 node sẽ bị kẹp ở nốt 09 (sản phẩm mới có thể vượt) |

### 2.7 Chuỗi thắng (từ khi đạt đến màn kế)

Toàn bộ phần này **giống nhau ở web-demo và web-v2** (đã so dòng g:1871–1907), tức là đã có trước snapshot. Mọi chỗ lệch dưới đây đều là lỗi port của Unity (U).

| Bước | Web | Unity (`S/Gameplay/Presentation/WinSequence.cs`) | Trạng thái | Ảnh hưởng | Đề xuất |
|---|---|---|---|---|---|
| Bắt đầu: chord([4,7,9], .06, .06) + rung 30 | g:1554–1578 | PuzzleController:511 win_chord + VibWin | Khớp | — | — |
| Snap: max(.48, …), node mờ 1 − .65k, nhỏ về .75 | g:1554, g:3314–3340 | WinSequence:69; GameplayBalanceConfig cutNodeAlpha .35 / size .75 | Khớp | — | — |
| Cắt: 1,5 s (kẹp 1,6/2,5), pop(risingF) .07 + sóng kem, bụi chỉ + rung 4 mỗi nhát | g:1871–1883 | WinSequence:105 note_rise; PuzzleView:699 lint | Khớp một phần: **chưa thấy rung 4 mỗi nhát** | thấp | Thêm rung 4 mỗi nhát |
| **Nghỉ sau khi cắt** | Không có: hết cắt là nhấc ngay | `AfterCutSeconds` **0,2 s** (WinSequence:99; asset :55) | Lệch | vừa (nhịp bị khựng) | Đặt 0 |
| Nhấc: easeBack .45 s, **noise(.25,.04,900) + rung 14** lúc bắt đầu | g:1884, g:1893 | Có easeBack (WinSequence:119), **không tiếng, không rung** | Thiếu | vừa | Bake clip “lift_whoosh” (noise bandpass 900) + rung 14 |
| Đổ màu: easeInOut **bậc 3** trong .75 s, **giữ tới 1,15 s**, ở .75 s **chord([0,2,4,7]) + 14 lấp lánh** | g:1895–1897, g:3425 | `FillSeconds` **0,75 tổng** (asset :57), `Easing.InOut` **bậc 2** (WinSequence:135), không hợp âm, không lấp lánh | **Lệch / Thiếu** | **cao** (khoảnh khắc thưởng chính của mỗi mảnh) | Đổi InOut sang bậc 3; thêm pha giữ 0,4 s; thêm hợp âm + hạt lấp lánh |
| Bay: noise(.3,.03,1400) lúc đi; .65 s easeInOut bậc 3, cung −70·sin | g:1897, g:3430–3439 | .65 s, InOut **bậc 2** (WinSequence:152), không tiếng | Lệch / Thiếu | vừa | Như trên |
| Chạm ô: pop(noteF(7), .07) + rung 15 + **sóng vàng ở ô** | g:1898–1902 | Không có | Thiếu | vừa | HUD phát sóng ở ô + tiếng + rung |
| Nghỉ trước màn kế .6 s | g:1904 | Chưa xác định trong WinSequence | Chưa kiểm được | thấp | — |
| Tua nhanh ×1,5: **tăng dần** (làm mượt tốc độ 5) | g:1757–1765 | `_presentation.Speed = _win.FastForward` nhảy ngay (PuzzleController:209) | Lệch | thấp–vừa | Làm mượt Speed theo hệ số 5/s. Đặc tả cũng ghi “phải tăng dần, không nhảy” |

### 2.8 Âm thanh và rung lúc chơi

| Hạng mục | Web | Unity | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| **Bộ nén tổng** (−22 dB, knee 30, 4:1, 3 ms / 180 ms), gain ×2,2 (sweep ×2,8) | g:165–197 | Mỗi clip được nén riêng lúc bake (`Prototype/web-demo/tools/export-audio.html`); `S/Services/Audio/AudioService.cs` **không có AudioMixer**, không có file `.mixer` | Lệch | **vừa–cao** khi nhiều tiếng chồng nhau (chuỗi khớp, cắt) | U | Thêm AudioMixer với Compressor ở nhóm SFX. Tài liệu Kiến trúc 5.6 đang ghi là đã có, cần sửa tài liệu |
| Nguồn clip | WebAudio tổng hợp lúc chạy | 123 clip bake từ hàm âm thanh của web-demo; hàm pop/pluck/sweep/softTone/pinSnapSound **không đổi** so với web-v2 (đã diff) | Khớp về công thức | — | — | Nghe so sánh trên máy |
| Âm mới của web: `ourosDrop`, `ourosReleaseBloom` (dùng cho màn may nhấn giữ) | g:~248–297 | Không có | Thiếu | theo P0 | W | Bake nếu chọn cơ chế nhấn giữ |
| Cắm chốt: click + kalimba, quãng năm ở chốt cuối, bước = min(5, số đã cắm) | g:314–388, g:1390–1440 | pin_snap_00–05 / pin_snap_last_00–05, step = FilledCount − 1 (PuzzleController:549) | Gần khớp; chưa xác định có lệch 1 bậc không | thấp | U? | Kiểm tra bằng test EditMode: cắm chốt thứ k phát bậc nào |
| **Dây khớp nối chuỗi**: sau **50 ms**: seamZip + nảy + 4 bụi chỉ, sweep + **pluck(pentaF(step+1,0))** cao dần, rung [6,12,8] | g:1450–1480 | Hình trễ .05 s (PuzzleController:531), **tiếng và rung phát ngay**, dùng một clip `curve_snap` cố định (:537, :555) | Lệch | vừa | U | Trễ tiếng/rung 50 ms (PlayScheduled hoặc UniTask.Delay) + chọn clip pluck theo bậc |
| **Gợi ý**: chord([2,4], .05, .06) + rung 10; hết lượt: rung 20 + pop 200 | g:1533–1551 | `PlaySfx(WinChord, HintChordVolume .6)` (PuzzleController:196): sai nốt, sai âm lượng | Lệch | thấp | U | Bake clip hint_chord [2,4] |
| **softTone khi vùng tô thả ra sẽ vượt/rớt ngưỡng** (trừ hell) | g:1289 (web-demo g:1013 cũng có) | Không có (chỉ thấy Soft cho mốc, trượt dây, kim) | Thiếu | vừa (tín hiệu “thả bây giờ là thắng”) | U | Thêm vào lúc kéo node, dùng soft_00/01 |
| Tiếng ù khi kéo (tam giác + sine C3, lowpass 350 + 1300·căng, tiếng sột soạt) | g:457–489 | `DragAudio` + hum_loop / rustle_loop, cùng hệ số | Khớp (dùng loop thay oscillator) | — | — | Nghe trên máy |
| Mẫu rung | grab 6, khóa 18, hút 5, tick 2, hút dây 3, thả 5/4, chốt [8,14,10], dây [6,12,8], mốc 8, đạt [10,22,10], gợi ý 10, hết 20, thắng 30 | PuzzleController:70 trở đi: trùng hết, thêm MagnetExit 2 | Khớp | — | — | iOS: chỉ có `AndroidHaptics`, **iOS chưa có lớp rung** |
| Trễ âm 50 ms dùng PlayScheduled | — | Không dùng PlayScheduled ở đâu | Lệch so với tài liệu | thấp | U | Sửa tài liệu Kiến trúc 5.6 hoặc làm đúng |

### 2.9 Miếng vải vừa cắt (tô màu, bóng)

| Hạng mục | Web (có từ trước snapshot) | Unity | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| Gradient “Storybook”: tâm sáng (.30,.24) r0 .03 → (.52,.54) r .82; màu sáng = mix(light, #FFF8EA, .28), màu tối = mix(dark, line, .14); điểm dừng 0/.55/1 | g:2756–2762 | `S/Visuals/Shapes/PieceTone.cs:70–80`: một tâm (.32,.28), r .75, dùng thẳng light/base/dark, không trộn | Lệch | vừa (thị giác) | U | Viết đúng gradient hai tâm và hai phép trộn |
| Viền trong (paintInnerEdge): nét sáng rk·2,8 lệch .9·rk, alpha .26, gradient bóng | g:2763–2790 | Không có | Thiếu | vừa | U | Thêm vào texture PieceTone hoặc lớp mesh |
| Vân dệt (rib .45, waffle 2 lượt, đốm sương paintFlat) | g:2790–2860 | Không có | Thiếu | thấp–vừa | U | Bake texture vân theo loại vải |
| Nét viền max(1,8, 3,6·min(1, s/200)), màu fb.line | g:2676–2679 | `PieceTone.OutlineWidthPt` cố định | Khớp gần đúng ở cỡ lớn; ở ô nhỏ chưa xác định | thấp | U | — |
| Bóng khi nhấc rgba(65,42,36,.28) blur 16 dy 9; bóng nằm .18 blur 6 dy 3 | g:2656–2660 | `S/Gameplay/View/PieceStyle.cs:16` (0.29,0.23,0.21,0.18), **không mờ** (mesh đặc) | Lệch | vừa | U | Dùng sprite bóng mờ (soft_disc 9-slice hoặc mesh feather) |
| Dải trắng .55 cao 3 px ở mép đổ màu | g:2671 | rimBrighten .55, rimRows 2 (PieceStyle:20–22) | Khớp | — | — | — |
| Nhấc −12 px, ×1,04, đung đưa sin(4,5t)·.022 | g:3420–3428 | PieceStyle liftHeight 12, liftScale .04, sway .022 / 4,5 | Khớp | — | — | — |

### 2.10 Màn may (ghép, ép, lộ hình)

| Hạng mục | Web hiện tại | Unity | Trạng thái | Ảnh hưởng | Nguồn lệch | Đề xuất |
|---|---|---|---|---|---|---|
| **Cơ chế ép** | **Nhấn giữ** con dấu: hạ .16 s, nạp đầy .95 s, chuông `ourosDrop` dồn từ 200 ms xuống 48 ms, đệm nhún đàn hồi, khói rò khi nạp ≥ .35, sóng nhiệt khi ≥ .5. Đầy thì “ting” + rung [12,22,16]. Thả: nhấc .24 s + `ourosReleaseBloom` + màn khói (24 + 14 hạt) + rung [20,30,18]. Thả sớm: hủy .22 s (g:3773–3826, g:3913–4010) | **Chạm một lần**, tự chạy: hạ .20, giữ .10, nhấc .30, lộ .60 (`S/Data/Configs/SewingFinishConfig.cs:18`; `S/Meta/Sewing/SewingFinishPresentation.cs:120–160`) | Lệch | **cao** (khác hẳn cơ chế tương tác) | W (web-demo và snapshot là bản chạm 1 lần; Unity khớp snapshot) | P0: chọn giữ “chạm 1 lần” (snapshot) hay chuyển sang “nhấn giữ” |
| Sprite thay sản phẩm sau khi ép (“Hướng B”, v=20261113d) | g:26–49, g:5326, g:5572 | Không có | Thiếu | vừa | W | Bỏ qua: 7 sản phẩm sẽ được thay (quyết định phát hành 1.0) |
| Lộ hình .6 s easeInOut, trang trí mỗi .24 s pop(noteF(3+i)) + rung 8 + 6 lấp lánh, đuôi .4 | g:4012–4027 | SewingFinishConfig :18–20; Presentation:142–150 | Khớp | — | — | — |
| Pháo giấy 70 + chord([0,4,7,12,16]) | g:4026 | Cúc 47 + chỉ 23 = 70; `product_done` | Khớp (theo snapshot) | — | — | Nghe để chắc product_done đúng hợp âm |
| Bước khâu / thít (stitch, cinch) | Web đã bỏ khâu tự chạy (“không còn bước khâu tự chạy”, g:3842–3845) | Không có | Khớp (cả hai đều không có) | — | W | — |
| Thả mảnh vào khuôn: snap .2 s easeOut, pop 140 + pop(noteF(5)) + rung 14; trả về .25 s | g:3829–3836 | Chưa kiểm hết `SewingScreen.cs` | Chưa kiểm được | vừa | — | Kiểm trong lượt sau |
| Sản phẩm | 11 (thêm fox, dogbasket), 35 mảnh | 9 sản phẩm, 27 level (`C/Levels/…`, web-products.json) | Thiếu | thấp | W | Bỏ qua (thay bằng bộ products-v1) |

### 2.11 Màu, render, khung hình

| Hạng mục | Web | Unity | Trạng thái | Ảnh hưởng | Đề xuất |
|---|---|---|---|---|---|
| Không gian màu | Canvas 2D sRGB, trộn alpha trong gamma | `ProjectSettings/ProjectSettings.asset:50` `m_ActiveColorSpace: 1` (Linear) | Khác nền tảng | — | — |
| Canvas UI | — | `m_VertexColorAlwaysGammaSpace: 1` ở `Prefabs/UI/Gameplay/GameplayHud.prefab:269` và `Prefabs/UI/Sewing/SewingScreen.prefab:10763`; **3 canvas trong `Scenes/SampleScene.unity` đang là 0** | Khớp ở HUD và may; SampleScene chưa rõ dùng không | thấp | Kiểm tra SampleScene có vào build không |
| Mesh scene (chỉ, tô, hình mẫu, quầng) | — | `StrokeMesh` đổi sRGB → linear bằng bảng 8 bit (`S/Visuals/Shapes/StrokeMesh.cs:21–31`); shader URP Sprite-Unlit-Default; **trộn alpha ở Linear** | Chưa kiểm được | vừa | Đặt cạnh nhau web và Unity, nhìn vùng tô .20, hình mẫu .13, quầng sáng. Lớp mờ ở Linear thường nhạt hơn web. Nếu lệch: bù alpha hoặc vẽ các lớp này trên canvas gamma. Bảng 8 bit có thể gây vằn ở tông tối |
| Gradient | Canvas nội suy trong sRGB | PieceTone ghi màu vào texture (nội suy trên giá trị Color) | Chưa xác định texture là sRGB hay linear | thấp–vừa | Kiểm tra cờ sRGB của texture tạo lúc chạy |
| Khử răng cưa | Canvas tự khử | `Assets/Settings/UniversalRP.asset:28` MSAA 4×, HDR tắt; StrokeMesh không có feather; UI dùng featherPixels | Chưa kiểm được trên máy | vừa với nét 1,1–2 pt | Xem trên máy thật nét lõi kem 1,1 pt, nét đứt hình mẫu 2 pt |
| Shader | — | Chỉ có `Assets/Art/Shaders/SewingUI.shader` (Blend SrcAlpha OneMinusSrcAlpha); tài liệu nhắc `FabricMaterial` nhưng **không có** | Lệch tài liệu | thấp | Sửa tài liệu Kiến trúc |
| Khung hình | dt thật, kẹp .05 s; làm mượt kiểu `x += (t−x)·min(1, dt·k)` | Khóa 60 fps; cùng kiểu làm mượt (PlayFeel, HudView) | Tương đương ở 60 fps | thấp | Máy 120 Hz: web mượt hơn, Unity giữ 60 theo luật dự án. Khi tụt dưới 20 fps web kẹp .05 còn Unity theo `maximumDeltaTime` (chưa xác định giá trị) |

## 3. Danh sách việc sửa theo thứ tự ưu tiên (chỉ đề xuất)

**P0: chủ dự án quyết định trước** (đều là thay đổi web làm sau snapshot; Unity hiện khớp snapshot). Mỗi dòng chọn “giữ snapshot” hay “theo web hiện tại”:
1. Lực hút và snap: .06 / .075 / .075 smoothstep + ready latch, giống nhau mọi tier, so với số cũ theo tier.
2. Màn may nhấn giữ nạp đầy (0,95 s, chuông Ouros, khói), so với chạm một lần.
3. Node lam khói → hồng + hào quang cầu vồng; dây khớp vẽ cầu vồng 3 lớp; seam zip .42 s chuyển màu cầu vồng.
4. Hard ẩn hình mẫu và tắt sóng chốt lúc rảnh.

(Sprite sau khi ép và fox/dogbasket: đề xuất bỏ qua vì sản phẩm sẽ được thay.)

**P1: lỗi port của Unity, nên sửa dù chọn bản nào:**
1. Chuỗi thắng: bỏ nghỉ 0,2 s; đổ màu 0,75 s + giữ tới 1,15 s; hợp âm [0,2,4,7] + 14 lấp lánh ở 0,75 s; easeInOut bậc 3 cho đổ màu và bay; tiếng + rung khi nhấc (noise 900, rung 14), khi bay (noise 1400), khi chạm ô (pop noteF(7), rung 15, sóng vàng ở ô); rung 4 mỗi nhát cắt.
2. Bộ nén tổng bằng AudioMixer (và sửa tài liệu Kiến trúc 5.6).
3. Dây khớp nối chuỗi: trễ tiếng và rung 50 ms, pluck cao dần theo bậc.
4. softTone khi vùng tô thả ra sẽ vượt/rớt ngưỡng.
5. Bóng node khi nhấc; scale node tiến dần (tốc độ 18); lắc node khóa 0,35 s.
6. Quầng sáng quanh thanh khớp khi sẵn sàng thả.
7. Chất vải miếng vừa cắt: gradient hai tâm + trộn hi/lo, viền trong, bóng mờ (blur 16/6), vân dệt.
8. Tua nhanh tăng dần (tốc độ 5).

**P2: nhỏ hoặc vệ sinh:**
1. Kiểm `GameplayBalanceConfig.asset` 0,6 / 0,5 (Legacy) xem có phải gõ nhầm.
2. Tiếng bắt dây dùng noteF(1)×0,5; hợp âm gợi ý [2,4] ở .05.
3. Alpha vùng tô +0,1 khi snap.
4. Sửa đặc tả (màu thanh khớp) và FEELING-SPEC (sóng tròn 0,45 s / 10 + 24t).
5. Lớp rung iOS.
6. Kiểm bậc nốt cắm chốt (FilledCount − 1 so với min(5, đã cắm)).
7. Nốt runner bị kẹp ở 09 khi vòng > 10 node.

## 4. Việc chủ dự án cần thử

**Trong Play Mode của Editor** (so với web mở cạnh bên):
- Kéo node vào và ra khỏi chốt ở easy, hard, hell: độ “dính”, có khó gỡ không, thả lệch một chút có ăn không (mục 2.2).
- Toàn bộ chuỗi thắng một mảnh, bấm tua nhanh giữa chừng: nhịp nghỉ sau cắt, thời gian đổ màu, tiếng ở từng bước (mục 2.7).
- Chuỗi khớp nhiều dây liền: tiếng có dồn một lúc không (mục 2.8).
- Màn may: cảm giác chạm 1 lần so với nhấn giữ (mục 2.10, cần cho P0).

**Trên máy thật (Android ARM64):**
- Nét mảnh (lõi kem 1,1 pt, hình mẫu 2 pt, viền mảnh) với MSAA 4×: răng cưa hoặc nhấp nháy.
- Âm lượng tổng khi nhiều tiếng chồng nhau (cắt + nốt leo + chuỗi khớp): có rè hay vỡ không khi chưa có bộ nén.
- Rung: độ mạnh các mẫu ngắn 2–5 ms trên máy phổ biến; iOS hiện không rung.
- 60 fps khi đổ màu + hạt lấp lánh + pháo giấy.

**Chỉ đánh giá được bằng mắt hoặc tai:**
- Lớp mờ trong Linear (vùng tô .20, hình mẫu .13, quầng sáng, vệt vàng) so với web.
- Màu node và sprite node, chất vải miếng vừa cắt (gradient, viền trong, vân).
- Âm sắc clip bake so với WebAudio thật; hợp âm `product_done`.
- Bóng miếng vải khi nhấc (đặc hay mờ).

## 5. Giới hạn của báo cáo

- Không chạy Unity, không vào Play Mode, không nghe clip. Phía Unity đọc từ mã, asset YAML (chỉ đọc) và prefab.
- Chưa so từng hệ số vẽ trong `FeedbackView.cs` (sóng chốt, cúc len, gợi ý uốn); mới so tham số trong `FeedbackStyle`.
- Chưa đọc hết `SewingScreen.cs` (ghép mảnh vào khuôn).
- Việc quy cho “web đổi sau snapshot” dựa trên bản web-demo lúc 11-12 13:44. Thay đổi trong khoảng 13:44–16:08 hôm đó có thể đã nằm trong snapshot mà báo cáo vẫn ghi là W.

---

## 6. Chẩn đoán snap (2026-12-21)

Yêu cầu của chủ dự án: “Xem chỉ số snap hiện tại chưa ổn, đối chiếu bản web xem vấn đề đang ở đâu”.

Phạm vi lượt này: chỉ đọc mã và asset ở trạng thái 2026-12-21 (code và asset đã đổi sau mục 1–5; chưa commit). Có chạy một script Node tạm để mô phỏng, đã xóa sau khi chạy. Không sửa code hay asset, không vào Play Mode.

Viết tắt: `S/` = `Assets/Scripts/`, `C/` = `Assets/Content/`, `g:` = `Prototype/web-v2/game.js`. `core.js` của web không chứa logic nam châm (grep “magnet / MAG_R / snap” không ra kết quả nào).

### 6.1 Level nào dùng preset nào

- Preset được chọn theo trường `ruleset` trong JSON của level:
  - `"web-v2"` → `LevelRuleset.WebV2`; không có trường này → `Legacy` (`S/Data/Serialization/LevelJson.cs:52–56`).
  - `GameplayBalanceConfig.ToPuzzleConfig(level)` dựng cấu hình Legacy trước. Nếu level là WebV2 thì gọi `WebV2BalanceConfig.Apply`, hàm này **ghi đè** chốt, uốn, kim và chốt sẵn sàng (`S/Data/Configs/GameplayBalanceConfig.cs:21–28`; `S/Data/Configs/WebV2BalanceConfig.cs:37–54`).
- **Cả 27 level** trong `C/Levels` đều ghi `"ruleset": "web-v2"`. Chia theo tier:

  | Tier | Số level | Level | Ngưỡng thắng |
  |---|---|---|---|
  | Dễ | 2 | cone, scoop | .94 |
  | Trung bình | 3 | snail_* | .94 / .94 / .95 |
  | Khó | 19 | cloud_*, cozy_*, owl_*, stocking_*, tote_*, whale_* | .97 |
  | Siêu khó | 3 | catbox_* | .98 |

  → **Không level nào chạy preset Legacy.** Bộ số “snap dễ chịu” chốt ngày 2026-11-12 (mục “Snap khi thả tay” trong đặc tả; menu `GraphNode/Config/Apply Snap Feel Preset`, `S/Editor/Content/SnapFeelPreset.cs:15–33`) chỉ ghi vào các trường Legacy. Vì vậy hiện **không có tác dụng ở màn nào**.

### 6.2 Giá trị thực sự có hiệu lực khi chơi, so với web-v2 hiện tại

Cách truy:
- Unity: asset `C/Configs/WebV2BalanceConfig.asset` → `WebV2BalanceConfig.Apply` → constructor `PinParams` / `BendParams` (`S/Core/Pins/PinParams.cs:27–38`, `:76–91`).
- Bán kính thoát và thả bị bỏ trống thì lấy bằng bán kính hút. Đường cong lực mặc định là tuyến tính.
- Chốt sẵn sàng bị tắt cứng (`WebV2BalanceConfig.cs:46`).

| Thông số | Unity Dễ / TB (5 màn) | Unity Khó (19 màn) | Unity Siêu khó (3 màn) | Web-v2 hiện tại (mọi tier) | Web: file:dòng |
|---|---|---|---|---|---|
| Bán kính “đã cắm” (pinOn) | .046 | **.032** | .052 | .046 | g:62, g:84 |
| Hút chốt khi kéo | .048 | **.034** | **0** | **.06** | g:63, g:80 |
| Thoát hút chốt (độ trễ) | = hút (.048) | = hút (.034) | 0 | **.075** | g:63, g:81 |
| Thả trong bán kính này thì cắm hẳn | = hút (.048) | = hút (.034) | **0 (không bao giờ snap)** | **.075** | g:63, g:82, g:1192–1195 |
| Lực hút chốt | .5 | **.32** | 0 | .5 | g:63, g:83 |
| Đường cong lực chốt | tuyến tính | tuyến tính | — | **smoothstep** | g:63, g:76–79 |
| Hút độ uốn | .035 | **.022** | 0 | **.05** | g:59, g:85 |
| Thoát / thả bật về đích (uốn) | = hút | = hút | 0 | **.06 / .06** | g:60, g:86–87, g:1189–1191 |
| Lực hút uốn | .5 | .32 | 0 | .5 | g:59, g:88 |
| Đường cong lực uốn | tuyến tính | tuyến tính | — | **smoothstep** | g:60 |
| Bật về thẳng / ở đích thẳng | .018 / .022 | .012 / .015 | .008 / 0 | .018 / .022 | g:61, g:1330 |
| Hút kim | .025 / .6 | .015 / .35 | 0 | .025 / .6 | g:101, g:89–90 |
| Chốt sẵn sàng (giữ ≥ / ân hạn) | **tắt** | **tắt** | **tắt** | .1 s / .15 s | g:64, g:1254–1258 |
| Bỏ cú trượt lúc nhấc tay | .08 s / 6 pt / 40 pt | như cột trước | như cột trước | .08 s / 6 / 40 | g:65, g:1134–1149 |

Phía Unity của bảng:
- tier: `C/Configs/WebV2BalanceConfig.asset`;
- cú trượt: `C/Configs/InputConfig.asset` → `S/Gameplay/Session/PuzzleController.cs:347–360, :478`.

**Thuật toán hai bên giống nhau 1:1.** Đã so dòng với dòng:
- hút chốt, giữ chốt cũ cho tới khi ra quá bán kính thoát: `S/Core/Constraints/PinMagnet.cs:36–58` ↔ g:1168–1186, g:1274–1281;
- chọn chốt khi thả: `S/Core/Session/PuzzleState.cs:332–336` ↔ g:1192–1195;
- uốn: `S/Core/Constraints/BendMagnet.cs:44–49` ↔ g:1320–1327;
- chốt sẵn sàng: `PuzzleState.cs:274–279` ↔ g:1254–1258;
- thả node: `PuzzleState.cs:303–330` ↔ g:1470–1488.

Đơn vị khớp nhau: khung vải 362 pt ở Unity (`S/Gameplay/View/FabricLayout.cs:17`) bằng 362 px ở web. Như vậy **cảm giác khác nhau hoàn toàn do thông số**, không phải do thuật toán.

### 6.3 Mô phỏng thả tay (script Node tạm, đã xóa)

Script chép 1:1 công thức ở trên, chạy với thông số hiệu lực của từng bên. Kịch bản: một chốt; ngón tay (đã trừ độ nâng) kéo từ 15% bề rộng vải tới khoảng cách d rồi đứng yên và thả.

Ký hiệu trong bảng:
- **snap**: cắm hẳn vào chốt;
- **cắm\***: được đếm là đã cắm nhưng node nằm lệch (điểm khớp bị trừ);
- **TRƯỢT**: không cắm.

**A. Chốt, thả ở khoảng cách d:**

| d | Unity Dễ/TB | Unity Khó | Unity Siêu khó | Web |
|---|---|---|---|---|
| 3% | snap | snap | cắm\* | snap |
| 4% | snap | **TRƯỢT** | cắm\* | snap |
| 5% | **TRƯỢT** | TRƯỢT | cắm\* | snap |
| 6% | TRƯỢT | TRƯỢT | TRƯỢT | snap |
| 7% | TRƯỢT | TRƯỢT | TRƯỢT | snap |
| 8% | TRƯỢT | TRƯỢT | TRƯỢT | TRƯỢT |

**B. Đã vào sát 2% rồi kéo lùi ra d mới thả (thử độ trễ thoát):** kết quả giống hệt bảng A. Unity không có độ trễ, nên lùi ra 5% là mất chốt; web giữ chốt tới 7,5%.

**C. Lực hút nhìn thấy:** node hiển thị gần chốt hơn ngón tay bao nhiêu khi giữ ngón ở 2–4%. Hai bên chênh dưới 0,4% bề rộng vải, tức chưa tới 1,5 pt. → Cảm giác “dính” lúc đang kéo **gần như như nhau**. Khác biệt chủ yếu nằm ở **lúc thả**.

**D. Dây, thả khi độ uốn lệch đích e:**

| e | Unity Dễ/TB | Unity Khó | Unity Siêu khó | Web |
|---|---|---|---|---|
| 2% | snap | snap | TRƯỢT | snap |
| 3% | snap | **TRƯỢT** | TRƯỢT | snap |
| 4% | **TRƯỢT** | TRƯỢT | TRƯỢT | snap |
| 5% | TRƯỢT | TRƯỢT | TRƯỢT | snap |
| 6% | TRƯỢT | TRƯỢT | TRƯỢT | TRƯỢT |

Mô phỏng chưa tính:
- chốt sẵn sàng: Unity tắt, nên bất lợi thêm cho Unity;
- nhiều chốt gần nhau;
- màn gấp.

### 6.4 Nguyên nhân, xếp theo mức ảnh hưởng

1. **Đường WebV2 bỏ qua toàn bộ cơ chế snap khi thả** (loại: *Unity thiếu*; cơ chế có trong Core nhưng không được nối vào).
   - `WebV2BalanceConfig.Apply` dựng `PinParams` và `BendParams` mà không truyền bán kính thoát, bán kính thả và đường cong mềm (`WebV2BalanceConfig.cs:41, :43`), và tắt chốt sẵn sàng (`:46`).
   - Cả 27 màn đi qua đường này, nên độ trễ thoát, bán kính snap khi thả 7,5% / 6%, smoothstep và chốt sẵn sàng đều không chạy ở đâu cả.
   - Ở màn Dễ/TB, thả ở 5–7% quanh chốt bị trượt, trong khi web vẫn cắm.
2. **19 trên 27 màn là Khó, và tier Khó dùng số chặt của snapshot cũ** (loại: *web đổi sau*).
   - Số của tier Khó: hút / thả chốt .034, hút uốn .022, lực .32.
   - Web hiện tại đã bỏ số riêng theo tier (g:80–90 trả cùng một giá trị cho mọi tier).
   - Ở phần lớn game, thả lệch 4% (khoảng 14 pt, cỡ nửa đầu ngón tay) là trượt chốt; dây lệch 3% là không bật về đích.
   - Việc chia lại độ khó (19 màn Khó) làm lỗi này lộ rõ hơn hẳn.
3. **Tier Siêu khó không snap chút nào** (loại: *web đổi sau*; web mới hút .06 / .075 ở cả siêu khó).
   - Hút = 0 nên bán kính thả = 0. Node chỉ được đếm là “đã cắm” khi nằm trong 5,2% và **vẫn nằm lệch**.
   - Hình bị lệch theo, trong khi ngưỡng thắng là .98. Người chơi phải đặt gần như chính xác bằng tay.
4. **Chốt sẵn sàng bị tắt** (loại: *Unity thiếu* ở đường WebV2).
   - Viền lấp lánh “thả là thắng”, nhưng nếu lúc nhấc tay node trượt ra quá bán kính thì vẫn không thắng.
   - Phần bỏ cú trượt (`InputConfig`) vẫn chạy, nên chỉ cứu được cú trượt ngắn sau khi ngón tay đã đứng yên.
5. **Lực kéo tuyến tính thay vì smoothstep, và pinOn của Khó (.032) khác web (.046)** (loại: *web đổi sau*). Ảnh hưởng nhỏ: theo mô phỏng C, độ dính lúc kéo chỉ chênh dưới 1,5 pt.
6. **Số Legacy nghi gõ nhầm** (loại: *gõ nhầm*). Hiện **không ảnh hưởng** vì không màn nào dùng Legacy, nhưng sẽ hỏng nếu sau này có level không ghi `ruleset`.
   - `C/Configs/GameplayBalanceConfig.asset:20–37`: hút chốt .07, lực .6, thoát / thả **0.6**, hút uốn .06, lực .6, thoát / thả **0.5**.
   - Bộ số preset (`SnapFeelPreset.cs:19–28`) là .06 / .075 / .075 và .05 / .06 / .06, lực .5 (web g:59, g:63).
   - Trong code, giá trị mặc định là .048 / .035 (`GameplayBalanceConfig.cs:50–70`).

### 6.5 Đề xuất sửa (chưa làm; mọi số lấy từ web-v2 hiện tại)

1. **Nối đủ cơ chế vào đường WebV2.** Mỗi tier trong `WebV2BalanceConfig` thêm các trường `pinMagnetExitRadius`, `pinReleaseSnapRadius`, `pinSoftPull`, `bendMagnetExitRadius`, `bendReleaseSnapRadius`, `bendSoftPull`, `readyLatchMinHold`, `readyLatchGrace`. `Apply` truyền các trường này vào `PinParams` / `BendParams` / `ReadyLatchParams` thay cho `ReadyLatchParams.Off`.
2. **Đặt số cho mọi tier theo web hiện tại** (g:59–65, g:80–90, g:101, g:1330):

   | Thông số | Giá trị |
   |---|---|
   | pinOn | .046 |
   | Hút chốt / thoát / thả | .06 / .075 / .075 |
   | Lực chốt, đường cong | .5, smoothstep |
   | Hút uốn / thoát / thả | .05 / .06 / .06 |
   | Lực uốn, đường cong | .5, smoothstep |
   | Bật về thẳng | .018 / .022 |
   | Kim | .025 / .6 |
   | Chốt sẵn sàng | .1 s / .15 s |

   Độ khó khi đó đến từ việc ẩn hình mẫu, ẩn sóng chốt và ngưỡng .97 / .98 (đều đã có trong `Apply`), giống web. **Cần chủ dự án chốt:** nếu muốn Khó / Siêu khó vẫn chặt hơn ở phần snap thì web không còn số riêng để lấy theo. Phải tự thử và chọn, nhưng vẫn nên bật bán kính thoát và bán kính thả.
3. **Dọn preset Legacy.** Chạy lại menu `Apply Snap Feel Preset` để thay 0.6 / 0.5. Đặt lực về .5 cho khớp web, vì menu hiện không ghi trường lực, nên .6 sẽ còn nguyên. Có thể thêm kiểm tra trong `OnValidate` để thoát / thả không vượt quá khoảng 0,1.
4. **Test EditMode.**
   - Với từng tier WebV2, `ToPuzzleConfig` cho bán kính thoát và thả lớn hơn bán kính hút, và chốt sẵn sàng bật.
   - Dùng các ca của bảng A và D làm số đối chiếu: thả ở 7% → cắm; ở 8% → không; uốn lệch 5% → bật về; 6% → không.
5. **Cập nhật đặc tả.** Mục “Snap khi thả tay” và bảng đồng bộ web-v2 (đặc tả dòng 862–947): ghi rõ rằng số snap áp cho đường WebV2, và bảng theo tier đã thay bằng số chung.

### 6.6 Chủ dự án cần thử sau khi sửa

- **Play Mode:** ở một màn Khó (vd. whale_body), thả node cách chốt khoảng một đầu ngón tay. Kéo node vào chốt rồi lùi ra một chút xem còn dính không. Kéo dây lệch đích rồi thả.
- **Máy thật:** cú trượt lúc nhấc tay khi viền đang lấp lánh. Thử ở màn Siêu khó catbox_* xem có quá dễ không khi đã có hút.

### 6.7 Đã sửa (2026-12-21)

Chủ dự án chốt: "tôi muốn giống bản web, không hút chặt hơn".

- **Code.**
  - `WebV2BalanceConfig.Tier` có thêm bán kính thoát, bán kính thả, smoothstep cho chốt và dây, và giữ sẵn sàng.
  - `Apply` truyền hết các trường này vào `PuzzleConfig`. Mặc định của cả 4 tier là số web ở 6.5.
  - Menu `GraphNode/Config/Apply Snap Feel Preset` đặt số web cho preset Legacy (kể cả lực 0,5) và cho mọi tier WebV2.
- **Asset.** Đặt qua menu này trong Editor, không sửa tay YAML. Đã đọc lại: `WebV2BalanceConfig.asset` cả 4 tier là 0,046 / 0,06 / 0,075 / 0,075, lực 0,5, dây 0,05 / 0,06 / 0,06, smoothstep, 0,1 / 0,15 s. `GameplayBalanceConfig.asset` không còn 0,6 / 0,5.
- **Test.**
  - Thêm `WebV2SnapTests` (21 ca, gồm bảng A, B, D của 6.3).
  - Trong `WebV2ContentTests`, hai test đổi theo luật mới: Địa ngục nay snap khi thả sát chốt; `bonsai_pot` (Khó) thả ở 4% nay cắm.
- **Đặc tả.** Đã cập nhật mục "Snap khi thả tay" và bảng "Phản hồi/nam châm".
