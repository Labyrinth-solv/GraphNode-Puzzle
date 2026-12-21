using GraphNode.Core.Sewing;
using GraphNode.Data.Configs;
using GraphNode.Foundation.Services;
using UnityEngine;
using UnityEngine.UI;
using GraphNode.Foundation.Validation;

namespace GraphNode.Meta.Sewing
{
    /// <summary>
    /// Chuỗi hoàn thiện sản phẩm ở màn may: bàn ép hạ, dập (khung rung), nhấc, vòng lộ hình, trang trí lần lượt, nhãn
    /// Hoàn thành và nút Màn tiếp. Mọi object và Particle System nằm sẵn trong prefab; lớp này chỉ đặt tỉ lệ, độ mờ, vị
    /// trí theo thời gian của <see cref="FinishSequence"/> (Core). Thời gian và đường cong ở <see cref="SewingFinishConfig"/>,
    /// bố cục ở các trường của prefab. Mọi chuyển động tính từ thời gian của chuỗi, không dùng Animator, nên tua nhanh,
    /// đặt lại và test theo khung hình đều đúng.
    /// </summary>
    public sealed class SewingFinishPresentation : MonoBehaviour
    {
        [Tooltip("Cấu hình thời gian, kiểu và số hạt của chuỗi hoàn thiện")]
        [SerializeField, Required] private SewingFinishConfig config;
        [Tooltip("Bàn ép")]
        [SerializeField, Required] private RectTransform plate;
        [Tooltip("Nhóm alpha của bàn ép")]
        [SerializeField, Required] private CanvasGroup plateAlpha;
        [Tooltip("Bóng của bàn ép")]
        [SerializeField, Required] private RectTransform shadow;
        [Tooltip("Nhóm alpha của bóng bàn ép, vòng sáng và chớp sáng lúc dập")]
        [SerializeField, Required] private CanvasGroup shadowAlpha, ring, flash;
        [Tooltip("Nhóm alpha của sóng tỏa lúc nhấc bàn ép, viền sáng và quầng sáng lúc lộ hình")]
        [SerializeField, Required] private CanvasGroup releaseWave, revealRim, revealGlow;
        [Tooltip("Mặt nạ tròn lộ hình sản phẩm")]
        [SerializeField, Required] private RectTransform revealMask;
        [Tooltip("Gốc chứa hình sản phẩm lộ ra, bật khi bắt đầu lộ")]
        [SerializeField, Required] private GameObject revealRoot;
        [Tooltip("Lớp trình diễn của từng sản phẩm; chỉ lớp trùng id sản phẩm được bật")]
        [SerializeField, Required] private ProductRevealView[] products;
        [Tooltip("Material mẫu của vòng lộ hình (nhận bản sao)")]
        [SerializeField, Required] private Material revealTemplate;
        [Tooltip("Các ảnh dùng chung material lộ hình")]
        [SerializeField, Required] private Image[] revealImages;
        [Tooltip("Hạt hơi nước lúc dập")]
        [SerializeField, Required] private ParticleSystem steam, sparkles, decorationRings, confettiButtons, confettiThreads;
        [Tooltip("Khung rung lúc dập (chứa bàn ép, bóng, vòng lộ hình)")]
        [SerializeField] private RectTransform shakeRoot;
        [Tooltip("Nhãn Hoàn thành, đặt theo đỉnh sản phẩm")]
        [SerializeField, Required] private RectTransform resultLabel;
        [Tooltip("Nút sang sản phẩm sau, bật khi trình diễn xong")]
        [SerializeField, Required] private GameObject nextButton;

        [Header("Bố cục (pt của khung 390 × 844, 1 pt = 3 đơn vị Canvas)")]
        [Tooltip("Đường kính vòng lộ hình khi mở hết")]
        [SerializeField] private float revealDiameterPt = 332f;
        [Tooltip("Tâm bóng bàn ép theo trục dọc của khung (y tính từ mép trên)")]
        [SerializeField] private float shadowCenterYPt = 395f;
        [Tooltip("Bán kính sóng tỏa lúc bắt đầu và phần nở thêm")]
        [SerializeField] private float waveRadiusPt = 150f, waveGrowPt = 34f;
        [Tooltip("Hình tròn chiếm phần này của sprite sóng và viền sáng (sprite có lề mềm)")]
        [SerializeField, Range(0.1f, 1f)] private float ringSpriteFill = 0.85f;
        [Tooltip("Hạt lấp lánh lúc lộ hình bắn từ điểm cao hơn tâm khung ngần này")]
        [SerializeField] private float revealSparkleOffsetPt = 27f;
        [Tooltip("Nhãn Hoàn thành nằm trên đỉnh sản phẩm ngần này, kẹp trong khoảng y")]
        [SerializeField] private float labelGapPt = 66f, labelMinYPt = 118f, labelMaxYPt = 168f;

        // khung bố cục chuẩn của dự án: 390 × 844 pt, Canvas 1170 × 2532
        private const float CanvasPerPt = 3f, FrameCenterX = 195f, FrameCenterY = 422f;

        private ProductRevealView _product;
        private FinishSequence _sequence;
        private IAudioService _audio;
        private IHaptics _haptics;
        private int _decorShown;
        private bool _revealSparkled;
        private Material _revealMaterial;
        private Vector2 _shakeRest;
        private bool _hasShakeRest;
        public bool Running => _sequence != null && !Complete;
        public bool Complete => _sequence != null && _sequence.Phase == FinishPhase.Done;
        public bool RevealComplete => _sequence != null && (_sequence.Phase == FinishPhase.Decor || Complete);
        public FinishPhase Phase => _sequence != null ? _sequence.Phase : FinishPhase.Press;
        public float Elapsed => _sequence?.Elapsed ?? 0;
        /// <summary>Độ lệch hiện tại của khung rung so với chỗ đứng yên (đơn vị Canvas).</summary>
        public Vector2 ShakeOffset => shakeRoot != null && _hasShakeRest ? shakeRoot.anchoredPosition - _shakeRest : Vector2.zero;
        public event System.Action Revealed;
        public event System.Action Completed;

        // chỗ đứng yên của khung rung lấy từ prefab ở lần dùng đầu (không dùng Awake: test Editor không gọi Awake)
        private void EnsureShakeRest()
        {
            if (_hasShakeRest || shakeRoot == null) return;
            _shakeRest = shakeRoot.anchoredPosition;
            _hasShakeRest = true;
        }

        public void Bind(string productId, IAudioService audio, IHaptics haptics)
        {
            EnsureShakeRest();
            ResetPresentation();
            if (_revealMaterial == null)
            {
                _revealMaterial = new Material(revealTemplate);
                foreach (var image in revealImages) image.material = _revealMaterial;
            }
            _audio = audio; _haptics = haptics; _product = null;
            foreach (var p in products)
            {
                bool selected = p.ProductId == productId;
                p.gameObject.SetActive(selected);
                if (selected) { _product = p; p.ResetView(); }
            }
            if (_product == null) throw new System.InvalidOperationException($"Missing sewing presentation prefab for {productId}");
            float labelY = Mathf.Clamp(_product.ProductTop - labelGapPt, labelMinYPt, labelMaxYPt);
            resultLabel.anchoredPosition = new Vector2(0, (FrameCenterY - labelY) * CanvasPerPt);
        }

        public void StartFinish()
        {
            if (_product == null || _sequence != null) return;
            _sequence = new FinishSequence(config.Timing, _product.DecorationCount);
            _decorShown = 0; _revealSparkled = false;
            plate.gameObject.SetActive(true); shadow.gameObject.SetActive(true);
            _audio?.PlaySfx("press_down", 0.1f);
            Render();
        }

        public void Tick(float delta)
        {
            if (_sequence == null || Complete) return;
            var cues = _sequence.Advance(delta);
            if ((cues & FinishCue.Impact) != 0) { _audio?.PlaySfx("press_hit", 0.1f); _haptics?.Play(config.HitVibration); }
            if ((cues & FinishCue.Steam) != 0) { steam.Play(true); _audio?.PlaySfx("press_steam", 0.1f); }
            if ((cues & FinishCue.Reveal) != 0)
            {
                revealRoot.SetActive(true);
                _audio?.PlaySfx("press_reveal", 0.1f); _haptics?.Play(config.RevealVibration);
                Revealed?.Invoke();
            }
            if (RevealComplete && !_revealSparkled)
            {
                sparkles.transform.localPosition = new Vector3(0, revealSparkleOffsetPt * CanvasPerPt, 0);
                sparkles.Emit(config.RevealSparkles); _revealSparkled = true;
            }
            while (_decorShown < _sequence.VisibleDecorations)
            {
                var point = _product.DecorationPoint(_decorShown);
                sparkles.transform.localPosition = new Vector3((point.x - FrameCenterX) * CanvasPerPt, (FrameCenterY - point.y) * CanvasPerPt, 0);
                sparkles.Emit(config.DecorSparkles);
                decorationRings.transform.localPosition = sparkles.transform.localPosition;
                decorationRings.Emit(config.DecorRings);
                _audio?.PlayNote("note_pop", 3 + _decorShown, 0.07f); _haptics?.Play(config.DecorVibration);
                _decorShown++;
            }
            Render();
            if ((cues & FinishCue.Done) != 0)
            {
                confettiButtons.Play(true); confettiThreads.Play(true);
                _audio?.PlaySfx("product_done", 0.1f);
                nextButton.SetActive(true);
                Completed?.Invoke();
            }
        }

        private void Render()
        {
            var time = _sequence.Timing; float t = _sequence.Elapsed;
            bool pressing = t < time.RevealAt;
            plate.gameObject.SetActive(pressing); shadow.gameObject.SetActive(pressing);

            // bàn ép: hạ (to → vừa), dập (nén theo nửa sóng sin), nhấc (vừa → to, mờ dần)
            float s, alpha, proximity;
            if (t < time.Down)
            {
                float u = t / time.Down;
                s = Mathf.Lerp(config.DownScale, 1f, config.PressDownCurve.Evaluate(u));
                alpha = Mathf.Lerp(config.PlateStartAlpha, 1f, u);
                proximity = u;
            }
            else if (t < time.ReleaseAt)
            {
                s = 1f - config.Compression * Mathf.Sin(Mathf.PI * (t - time.Down) / time.Hold);
                alpha = 1f;
                proximity = 1f;
            }
            else
            {
                float u = Mathf.Clamp01((t - time.ReleaseAt) / time.Lift);
                s = Mathf.Lerp(1f, config.LiftScale, config.LiftCurve.Evaluate(u));
                alpha = 1f - u;
                proximity = 1f - u;
            }
            plate.localScale = Vector3.one * (config.ReducedMotion ? 1f : s);
            plateAlpha.alpha = alpha;
            shadow.localScale = Vector3.one * Mathf.Lerp(config.ShadowScaleFar, config.ShadowScaleNear, proximity);
            shadowAlpha.alpha = config.ShadowMaxAlpha * proximity;
            shadow.anchoredPosition = new Vector2(shadow.anchoredPosition.x,
                -(shadowCenterYPt + config.ShadowDropPt * (1f - proximity)) * CanvasPerPt);
            ring.alpha = Mathf.Clamp01((t - time.ReleaseAt) / config.RingAppear);

            float hitAge = t - time.Down;
            flash.alpha = hitAge >= 0 && hitAge < config.FlashSeconds ? config.FlashPeak * (1f - hitAge / config.FlashSeconds) : 0f;
            if (shakeRoot != null && _hasShakeRest) shakeRoot.anchoredPosition = _shakeRest + Shake(hitAge);

            // vòng lộ hình mở từ tâm; viền sáng và quầng mờ dần theo cùng tiến độ
            float uReveal = Mathf.Clamp01((t - time.RevealAt) / time.Reveal);
            float ease = config.RevealCurve.Evaluate(uReveal);
            float revealCanvas = revealDiameterPt * CanvasPerPt;
            revealMask.sizeDelta = Vector2.one * Mathf.Max(0.01f, revealCanvas * ease);
            var center = revealMask.position;
            float layoutScale = revealMask.lossyScale.x * CanvasPerPt;
            _revealMaterial.SetVector(RevealCenter, center);
            _revealMaterial.SetFloat(RevealRadius, revealDiameterPt * 0.5f * layoutScale * ease);

            float waveAge = t - time.ReleaseAt;
            float waveProgress = config.WaveCurve.Evaluate(Mathf.Clamp01(waveAge / config.WaveSeconds));
            releaseWave.alpha = waveAge >= 0 ? Mathf.Clamp01((config.WaveSeconds - waveAge) / config.WaveFadeSeconds) : 0f;
            ((RectTransform)releaseWave.transform).sizeDelta =
                Vector2.one * ((waveRadiusPt + waveGrowPt * waveProgress) * 2f * CanvasPerPt / ringSpriteFill);
            revealRim.alpha = uReveal > 0 ? Mathf.Clamp01((1f - ease) * config.RimFadeGain) : 0f;
            revealGlow.alpha = uReveal > 0 ? config.GlowPeak * (1f - ease) * (1f - ease) : 0f;
            ((RectTransform)revealGlow.transform).sizeDelta = Vector2.one * Mathf.Max(0.01f, revealCanvas * ease);
            ((RectTransform)revealRim.transform).sizeDelta = ((RectTransform)revealGlow.transform).sizeDelta / ringSpriteFill;

            float label = Mathf.Clamp01((t - time.RevealAt) / config.LabelPop);
            resultLabel.localScale = Vector3.one * (config.ReducedMotion ? (label > 0 ? 1 : 0) : config.LabelCurve.Evaluate(label));
            _product.Render(t - time.DecorAt, time.DecorInterval, config.DecorPop, (t - time.RevealAt) / config.SheenSeconds, config.ReducedMotion, center, layoutScale);
        }

        // rung tắt dần theo tuổi từ lúc dập; ngoài thời gian rung (hoặc giảm chuyển động) thì đứng yên
        private Vector2 Shake(float age)
        {
            if (config.ReducedMotion || age < 0f || age >= config.ShakeSeconds) return Vector2.zero;
            float a = config.ShakeAmplitudePt * (1f - age / config.ShakeSeconds) * CanvasPerPt;
            return new Vector2(Mathf.Sin(age * config.ShakeFrequencyX) * a, -Mathf.Cos(age * config.ShakeFrequencyY) * a);
        }

        public void ResetPresentation()
        {
            _sequence = null;
            if (plate != null) plate.gameObject.SetActive(false);
            if (shadow != null) shadow.gameObject.SetActive(false);
            if (revealRoot != null) revealRoot.SetActive(false);
            if (ring != null) ring.alpha = 0;
            if (flash != null) flash.alpha = 0;
            if (releaseWave != null) releaseWave.alpha = 0;
            if (revealRim != null) revealRim.alpha = 0;
            if (revealGlow != null) revealGlow.alpha = 0;
            if (resultLabel != null) resultLabel.localScale = Vector3.zero;
            if (nextButton != null) nextButton.SetActive(false);
            if (shakeRoot != null && _hasShakeRest) shakeRoot.anchoredPosition = _shakeRest;
            Stop(steam); Stop(sparkles); Stop(decorationRings); Stop(confettiButtons); Stop(confettiThreads);
        }

        private static void Stop(ParticleSystem ps) { if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); }
        private void OnDisable() => ResetPresentation();
        private void OnDestroy()
        {
            if (_revealMaterial == null) return;
            if (Application.isPlaying) Destroy(_revealMaterial); else DestroyImmediate(_revealMaterial);
        }

        private static readonly int RevealCenter = Shader.PropertyToID("_RevealCenter"), RevealRadius = Shader.PropertyToID("_RevealRadius");
    }
}
