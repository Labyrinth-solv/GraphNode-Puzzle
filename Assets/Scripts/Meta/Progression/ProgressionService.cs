using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Contracts;
using GraphNode.Foundation.Messaging;
using GraphNode.Foundation.Services;

namespace GraphNode.Meta.Progression
{
    /// <summary>Mục save "progression": id các màn đã thắng. Mở khóa tính lại từ thứ tự catalog nên đổi thứ tự chương không làm hỏng save.</summary>
    [Serializable]
    public sealed class ProgressionData
    {
        public const string Key = "progression";
        public int version = 1;
        public List<string> completed = new List<string>();
    }

    /// <summary>
    /// Tiến trình bản 1.0: thắng một màn thì lưu; màn mở là mọi màn tới ngay sau màn đã xong xa nhất theo thứ tự chương.
    /// Nghe LevelResult trên message bus (Gameplay không ghi save).
    /// </summary>
    public sealed class ProgressionService : IProgression, IDisposable
    {
        private readonly LevelCatalog _catalog;
        private readonly ISaveService _save;
        private readonly CancellationToken _lifetime;
        private readonly ProgressionData _data;
        private readonly HashSet<string> _completed;
        private readonly IDisposable _subscription;

        public ProgressionService(LevelCatalog catalog, ISaveService save, IMessageBus bus, CancellationToken lifetime = default)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _save = save ?? throw new ArgumentNullException(nameof(save));
            _lifetime = lifetime;
            _data = save.TryGet<ProgressionData>(ProgressionData.Key, out var saved) && saved != null ? saved : new ProgressionData();
            if (_data.completed == null) _data.completed = new List<string>();
            _completed = new HashSet<string>(_data.completed);
            _subscription = bus?.Subscribe<LevelResult>(OnLevelResult);
        }

        public bool IsCompleted(string levelId) => levelId != null && _completed.Contains(levelId);

        public bool IsUnlocked(string levelId)
        {
            int index = IndexOf(levelId);
            return index >= 0 && index <= Frontier();
        }

        public string ResumeLevelId
        {
            get
            {
                var levels = _catalog.Levels;
                if (levels.Count == 0) return null;
                int frontier = Math.Min(Frontier(), levels.Count - 1);
                for (int i = 0; i <= frontier; i++)
                    if (!_completed.Contains(levels[i].id)) return levels[i].id;
                return levels[0].id;
            }
        }

        /// <summary>Ghi nhận thắng (message bus gọi; test gọi thẳng).</summary>
        public void MarkCompleted(string levelId)
        {
            if (IndexOf(levelId) < 0 || !_completed.Add(levelId)) return;
            _data.completed.Add(levelId);
            _save.Set(ProgressionData.Key, _data);
            _save.FlushAsync(_lifetime).Forget();
        }

        public void Dispose() => _subscription?.Dispose();

        private void OnLevelResult(LevelResult result)
        {
            if (result.Outcome == LevelOutcome.Won) MarkCompleted(result.LevelId);
        }

        // chỉ số màn mở xa nhất: ngay sau màn đã xong có chỉ số lớn nhất
        private int Frontier()
        {
            var levels = _catalog.Levels;
            int last = -1;
            for (int i = 0; i < levels.Count; i++)
                if (_completed.Contains(levels[i].id)) last = i;
            return last + 1;
        }

        private int IndexOf(string levelId)
        {
            if (levelId == null) return -1;
            var levels = _catalog.Levels;
            for (int i = 0; i < levels.Count; i++)
                if (levels[i].id == levelId) return i;
            return -1;
        }
    }
}
