using System;
using System.Collections.Generic;
using GraphNode.Core.Geometry;
using GraphNode.Core.Sewing;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Services;
using GraphNode.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GraphNode.Meta.Sewing
{
    /// <summary>
    /// Màn ghép thành phẩm ở tiệm may (đặc tả mục Đặt mảnh và hoàn thiện sản phẩm, prefab SewingScreen): vải nền tròn,
    /// khay mảnh phía dưới, ô viền mờ của từng mảnh trên khung. Người chơi kéo từng mảnh lên khung, đủ gần thì hút vào;
    /// đủ mảnh thì chạm để hoàn thiện, nền sân khấu đổi màu theo sản phẩm, nhãn "Hoàn thành!" và nút sang sản phẩm sau.
    /// Luật đặt mảnh nằm ở <see cref="SewingBoard"/> (Core); lớp này chỉ vẽ và nhận chạm. Toạ độ bố cục pt 390 × 844,
    /// Canvas nhân 3.
    /// </summary>
    public sealed class SewingScreen : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Lớp (con trong prefab)")]
        [SerializeField] private RectTransform content;
        [SerializeField] private CanvasGroup fade;
        [SerializeField] private UIShapeGraphic baseFabric;
        [SerializeField] private UIShapeGraphic stage;
        [SerializeField] private RectTransform placedLayer;
        [SerializeField] private RectTransform hintLayer;
        [SerializeField] private RectTransform floatingLayer;
        [SerializeField] private UIShapeGraphic tapPrompt;
        [SerializeField] private RectTransform doneGroup;
        [SerializeField] private TMP_Text doneLabel;
        [SerializeField] private Button nextButton;
        [SerializeField] private TMP_Text nextLabel;

        [Header("Prefab")]
        [SerializeField] private UIShapeGraphic shapePrefab;

        [Header("Chữ (khóa trong bảng chuỗi)")]
        [SerializeField] private string doneKey = "sew.done";
        [SerializeField] private string nextKey = "sew.next";

        [Header("Màu (theo bản web)")]
        [SerializeField] private Color baseColor = new Color32(0xEE, 0xE2, 0xCB, 0xFF);
        [SerializeField] private Color threadColor = new Color32(0xC2, 0x9C, 0x90, 0xFF);
        [SerializeField] private Color ink = new Color32(0x4A, 0x3B, 0x35, 0xFF);

        private const float Ui = 3f, LayoutW = 390f, LayoutH = 844f, BaseRadius = 165f, TapRadius = 175f;
        private static readonly Float2[][] Homes =
        {
            new[] { new Float2(195f, 704f) },
            new[] { new Float2(118f, 704f), new Float2(292f, 704f) },
            new[] { new Float2(78f, 704f), new Float2(195f, 704f), new Float2(312f, 704f) }
        };

        private enum Phase { Idle, Enter, Place, TapReady, Done }

        private SewingBoard _board;
        private ProductDefinition _product;
        private UIShapeGraphic[] _pieces, _hints;
        private Float2[] _size;
        private float[] _lineWidth;
        private int[] _drawOrder;
        private readonly List<int> _topToBottom = new List<int>();
        private IAudioService _audio;
        private Action _onNext;
        private Phase _phase;
        private float _t, _clock;
        private int _pointer = int.MinValue;

        /// <summary>Đang ở bước nào (để test và lớp nối biết).</summary>
        public string PhaseName => _phase.ToString();
        public SewingBoard Board => _board;

        private void Awake()
        {
            // Canvas Screen Space - Camera trong prefab không tham chiếu được camera của scene. Không xét renderMode:
            // khi chưa có camera Unity báo renderMode là Overlay, nên điều kiện cũ không bao giờ đúng và HUD chạy như Overlay
            // (toạ độ ô là pixel màn hình, mảnh bay ra ngoài khung hình)
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.worldCamera == null) canvas.worldCamera = Camera.main;
        }

        public void Begin(ProductDefinition product, IAudioService audio, ILocalizer localizer, Action onNext)
        {
            _product = product;
            _audio = audio;
            _onNext = onNext;
            if (doneLabel != null && localizer != null) doneLabel.text = localizer.Get(doneKey);
            if (nextLabel != null && localizer != null) nextLabel.text = localizer.Get(nextKey);
            if (nextButton != null) nextButton.onClick.AddListener(() => _onNext?.Invoke());
            doneGroup.gameObject.SetActive(false);
            tapPrompt.gameObject.SetActive(false);

            var circle = Circle(BaseRadius, 72, out var circleTris);
            Place(baseFabric.rectTransform, new Float2(195f, 395f), new Float2(BaseRadius * 2f, BaseRadius * 2f));
            baseFabric.SetShape(circle, circleTris, baseColor, threadColor);
            baseFabric.SetLineStyle(1.8f * Ui, 6f * Ui, 5f * Ui);
            Place(stage.rectTransform, new Float2(195f, 395f), new Float2(BaseRadius * 2f, BaseRadius * 2f));
            stage.SetShape(circle, circleTris, product.StageColor, new Color(1f, 1f, 1f, 0.88f));
            stage.SetLineStyle(1.8f * Ui, 6f * Ui, 5f * Ui);
            stage.gameObject.SetActive(false);
            var tapCircle = Circle(12f, 24, out var tapTris);
            tapPrompt.SetShape(tapCircle, tapTris, new Color(ink.r, ink.g, ink.b, 0.25f), new Color(ink.r, ink.g, ink.b, 0.5f));
            tapPrompt.SetLineStyle(3f * Ui, 1f, 0f);

            BuildPieces(product);
            _phase = Phase.Enter;
            _t = 0f;
        }

        private void BuildPieces(ProductDefinition product)
        {
            int n = product.Pieces.Count;
            var places = new PiecePlacement[n];
            var outlines = new IReadOnlyList<Float2>[n];
            var min = new Float2[n];
            var max = new Float2[n];
            for (int i = 0; i < n; i++)
            {
                var p = product.Pieces[i];
                places[i] = new PiecePlacement(new Float2(p.origin.x, p.origin.y), p.scale);
                var pts = new Float2[p.outline.Length];
                float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                for (int k = 0; k < pts.Length; k++)
                {
                    pts[k] = new Float2(p.outline[k].x, p.outline[k].y);
                    x0 = Mathf.Min(x0, pts[k].X); x1 = Mathf.Max(x1, pts[k].X);
                    y0 = Mathf.Min(y0, pts[k].Y); y1 = Mathf.Max(y1, pts[k].Y);
                }
                outlines[i] = pts;
                min[i] = new Float2(x0, y0);
                max[i] = new Float2(x1, y1);
            }
            var fitted = new PiecePlacement[n];
            ProductLayout.Fit(SewingParams.WebDemo, places, outlines, fitted);
            var homes = Homes[Mathf.Clamp(n, 1, Homes.Length) - 1];
            var homeList = new Float2[n];
            for (int i = 0; i < n; i++) homeList[i] = i < homes.Length ? homes[i] : homes[homes.Length - 1];
            _board = new SewingBoard(SewingParams.WebDemo, fitted, min, max, homeList);

            _pieces = new UIShapeGraphic[n];
            _hints = new UIShapeGraphic[n];
            _size = new Float2[n];
            _lineWidth = new float[n];
            var shape = new List<Vector2>(256);
            for (int i = 0; i < n; i++)
            {
                var p = product.Pieces[i];
                shape.Clear();
                foreach (var v in p.outline) shape.Add(new Vector2(v.x, -v.y)); // Canvas: y hướng lên
                _size[i] = (max[i] - min[i]) * fitted[i].Scale;
                Color fill = p.fabric != null ? p.fabric.Base : Color.white, line = p.fabric != null ? p.fabric.Line : ink;

                var hint = Instantiate(shapePrefab, hintLayer);
                hint.name = "Hint " + p.levelId;
                hint.SetShape(shape, p.triangles, new Color(1f, 1f, 1f, 0.35f), new Color(ink.r, ink.g, ink.b, 0.3f));
                hint.SetLineStyle(2f * Ui, 7f * Ui, 6f * Ui);
                Place(hint.rectTransform, _board.Target(i), _size[i]);
                _hints[i] = hint;

                var piece = Instantiate(shapePrefab, floatingLayer);
                piece.name = "Piece " + p.levelId;
                piece.SetShape(shape, p.triangles, fill, line);
                _pieces[i] = piece;
            }
            // thứ tự vẽ khi đã ghép: theo dữ liệu sản phẩm, mảnh dưới trước
            _drawOrder = new int[n];
            int w = 0;
            foreach (string id in product.BackToFront)
                for (int i = 0; i < n; i++) if (product.Pieces[i].levelId == id) _drawOrder[w++] = i;
            for (int i = 0; i < n && w < n; i++) if (Array.IndexOf(_drawOrder, i, 0, w) < 0) _drawOrder[w++] = i;
        }

        private void Update()
        {
            if (_board == null) return;
            float dt = Time.deltaTime;
            _clock += dt;
            _t += dt;
            _board.Tick(dt);
            for (int i = 0; i < _pieces.Length; i++)
            {
                float s = _board.Scale(i);
                Place(_pieces[i].rectTransform, _board.Position(i), _size[i] * s);
                // nét viền theo cỡ mảnh như bản web (mảnh trong khay mảnh hơn); chỉ dựng lại mesh khi nét đổi
                float width = Mathf.Max(1.8f, 3.6f * Mathf.Min(1f, s)) * Ui;
                if (Mathf.Abs(width - _lineWidth[i]) > 0.05f)
                {
                    _lineWidth[i] = width;
                    _pieces[i].SetLineStyle(width, 1f, 0f);
                }
            }
            switch (_phase)
            {
                case Phase.Enter:
                    fade.alpha = Mathf.Clamp01(_t / 0.6f);
                    if (_t >= 0.6f) _phase = Phase.Place;
                    break;
                case Phase.Place:
                    if (_board.AllPlaced)
                    {
                        _phase = Phase.TapReady;
                        _t = 0f;
                        tapPrompt.gameObject.SetActive(true);
                        _audio?.PlayNote("note_pop", 4, 0.06f);
                    }
                    break;
                case Phase.TapReady:
                    // vòng nhắc chạm để hoàn thiện: phình ra và mờ dần theo nhịp 1,2 s
                    float u = _clock % 1.2f / 1.2f;
                    Place(tapPrompt.rectTransform, new Float2(195f, 400f), new Float2(1f, 1f) * (24f + 80f * u));
                    tapPrompt.color = new Color(1f, 1f, 1f, 1f - u);
                    break;
                case Phase.Done:
                    float k = Mathf.Clamp01(_t / 0.35f);
                    doneGroup.localScale = Vector3.one * EaseBack(k);
                    break;
            }
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (_board == null || _pointer != int.MinValue) return;
            var p = ToLayout(e);
            if (_phase == Phase.Place)
            {
                _topToBottom.Clear();
                for (int i = floatingLayer.childCount - 1; i >= 0; i--)
                {
                    int idx = Array.IndexOf(_pieces, floatingLayer.GetChild(i).GetComponent<UIShapeGraphic>());
                    if (idx >= 0) _topToBottom.Add(idx);
                }
                int picked = _board.Pick(p, _topToBottom);
                if (picked < 0) return;
                _pointer = e.pointerId;
                _pieces[picked].rectTransform.SetAsLastSibling();
                _audio?.PlayNote("note_pop", 1, 0.06f);
            }
            else if (_phase == Phase.TapReady && Float2.Distance(p, new Float2(195f, 395f)) < TapRadius)
            {
                Finish();
            }
        }

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != _pointer) return;
            _board.Drag(ToLayout(e));
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId != _pointer) return;
            _pointer = int.MinValue;
            int i = _board.Dragging;
            var r = _board.Drop();
            if (r == DropResult.Placed)
            {
                _pieces[i].rectTransform.SetParent(placedLayer, false);
                SortPlaced();
                _hints[i].gameObject.SetActive(false);
                _audio?.PlaySfx("drop");
                _audio?.PlayNote("note_pop", 5, 0.06f);
            }
            else if (r == DropResult.Returned) _audio?.PlaySfx("drop", 0.6f);
        }

        // Mất focus giữa lúc kéo: thả như nhấc tay (mảnh về khay nếu chưa tới ô)
        private void OnApplicationFocus(bool focus)
        {
            if (!focus && _pointer != int.MinValue && _board != null)
            {
                _pointer = int.MinValue;
                _board.Drop();
            }
        }

        /// <summary>Chạm hoàn thiện (bản đầu chưa có con dấu): nền sân khấu đổi màu, nhãn và nút sang sản phẩm sau.</summary>
        public void Finish()
        {
            if (_phase != Phase.TapReady) return;
            _phase = Phase.Done;
            _t = 0f;
            tapPrompt.gameObject.SetActive(false);
            stage.gameObject.SetActive(true);
            doneGroup.gameObject.SetActive(true);
            doneGroup.localScale = Vector3.zero;
            _audio?.PlaySfx("win_chord");
        }

        private void SortPlaced()
        {
            int sibling = 0;
            foreach (int i in _drawOrder)
                if (_pieces[i].rectTransform.parent == placedLayer) _pieces[i].rectTransform.SetSiblingIndex(sibling++);
        }

        private Float2 ToLayout(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(content, e.position, e.pressEventCamera, out var local);
            return new Float2(local.x / Ui + LayoutW * 0.5f, LayoutH * 0.5f - local.y / Ui);
        }

        // đặt RectTransform theo tâm và cỡ (pt bố cục, y xuống) trong khung nội dung canh giữa
        private static void Place(RectTransform r, Float2 center, Float2 size)
        {
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2((center.X - LayoutW * 0.5f) * Ui, (LayoutH * 0.5f - center.Y) * Ui);
            r.sizeDelta = new Vector2(size.X * Ui, size.Y * Ui);
        }

        private static List<Vector2> Circle(float r, int segments, out List<int> triangles)
        {
            var pts = new List<Vector2>(segments);
            triangles = new List<int>(segments * 3);
            for (int i = 0; i < segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
            }
            for (int i = 1; i + 1 < segments; i++) { triangles.Add(0); triangles.Add(i); triangles.Add(i + 1); }
            return pts;
        }

        private static float EaseBack(float t)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }
    }
}
