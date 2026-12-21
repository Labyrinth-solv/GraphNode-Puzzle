using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using GraphNode.Foundation.Logging;
using GraphNode.Foundation.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GraphNode.Services.Save
{
    /// <summary>
    /// Save một file JSON, chia theo mục (tài liệu kiến trúc mục 5.8). Ghi nguyên tử: viết file tạm rồi đổi tên, bản cũ
    /// thành bản sao lưu; file chính hỏng thì đọc bản sao lưu. Mỗi mục tự mang trường phiên bản của nó.
    /// </summary>
    public sealed class FileSaveService : ISaveService
    {
        public const int FileVersion = 1;

        private readonly string _path;
        private readonly string _backupPath;
        private readonly string _tempPath;
        private readonly Dictionary<string, JToken> _sections = new Dictionary<string, JToken>();
        private readonly object _gate = new object();
        private bool _loaded;

        /// <param name="path">Đường dẫn file chính (thường trong Application.persistentDataPath).</param>
        public FileSaveService(string path)
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentException("save path is empty", nameof(path));
            _path = path;
            _backupPath = path + ".bak";
            _tempPath = path + ".tmp";
        }

        /// <summary>File nhỏ (vài KB) nên đọc ngay trong lúc dựng phạm vi App, để cài đặt áp trước khung đầu.</summary>
        public UniTask LoadAsync(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            Load();
            return UniTask.CompletedTask;
        }

        /// <summary>Đọc file chính, hỏng hoặc thiếu thì đọc bản sao lưu; cả hai hỏng thì bắt đầu save trống.</summary>
        public void Load()
        {
            lock (_gate)
            {
                _sections.Clear();
                if (!TryRead(_path) && !TryRead(_backupPath) && (File.Exists(_path) || File.Exists(_backupPath)))
                    Log.Error("[Save] save file and backup are unreadable; starting a fresh save");
                _loaded = true;
            }
        }

        public bool TryGet<T>(string sectionKey, out T value)
        {
            lock (_gate)
            {
                if (!_loaded) Load();
                if (_sections.TryGetValue(sectionKey, out var token))
                {
                    try
                    {
                        value = token.ToObject<T>();
                        return value != null;
                    }
                    catch (JsonException e)
                    {
                        Log.Warn($"[Save] section '{sectionKey}' does not match {typeof(T).Name}: {e.Message}");
                    }
                }
                value = default;
                return false;
            }
        }

        public void Set<T>(string sectionKey, T value)
        {
            if (string.IsNullOrEmpty(sectionKey)) throw new ArgumentException("section key is empty", nameof(sectionKey));
            lock (_gate) _sections[sectionKey] = value == null ? JValue.CreateNull() : JToken.FromObject(value);
        }

        public UniTask FlushAsync(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            Flush();
            return UniTask.CompletedTask;
        }

        /// <summary>Ghi ngay (gọi khi ứng dụng vào nền: hệ điều hành có thể giết tiến trình mà không báo).</summary>
        public void Flush()
        {
            string json;
            lock (_gate)
            {
                var root = new JObject { ["version"] = FileVersion, ["sections"] = new JObject() };
                foreach (var pair in _sections) ((JObject)root["sections"]).Add(pair.Key, pair.Value.DeepClone());
                json = root.ToString(Formatting.None);
            }
            try
            {
                string folder = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
                File.WriteAllText(_tempPath, json, new UTF8Encoding(false));
                if (File.Exists(_path)) File.Replace(_tempPath, _path, _backupPath, true);
                else File.Move(_tempPath, _path);
            }
            catch (IOException e) { Log.Error($"[Save] cannot write save: {e.Message}"); }
            catch (UnauthorizedAccessException e) { Log.Error($"[Save] cannot write save: {e.Message}"); }
        }

        private bool TryRead(string path)
        {
            if (!File.Exists(path)) return false;
            try
            {
                var root = JObject.Parse(File.ReadAllText(path, Encoding.UTF8));
                if (!(root["sections"] is JObject sections)) return false;
                foreach (var pair in sections) _sections[pair.Key] = pair.Value;
                return true;
            }
            catch (JsonException e) { Log.Warn($"[Save] cannot parse {Path.GetFileName(path)}: {e.Message}"); }
            catch (IOException e) { Log.Warn($"[Save] cannot read {Path.GetFileName(path)}: {e.Message}"); }
            _sections.Clear();
            return false;
        }
    }
}
