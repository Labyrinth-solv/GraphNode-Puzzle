using System;
using System.Collections.Generic;
using System.IO;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Contracts;
using GraphNode.Foundation.Messaging;
using GraphNode.Foundation.Services;
using GraphNode.Gameplay.Hud;
using GraphNode.Meta.Progression;
using GraphNode.Services;
using GraphNode.Services.Save;
using GraphNode.Services.Settings;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>Lưu file, cài đặt người chơi, tiến trình khóa màn và nội dung bảng chọn màn.</summary>
    public sealed class SaveAndSettingsTests
    {
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "GraphNodeSaveTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_folder);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_folder)) Directory.Delete(_folder, true);
        }

        private string SavePath => Path.Combine(_folder, "save.json");

        [Test]
        public void FileSave_RoundTripsSectionsAcrossInstances()
        {
            var save = new FileSaveService(SavePath);
            save.Load();
            save.Set("settings", new SettingsData { music = false, sound = true, vibration = false });
            save.Flush();

            var again = new FileSaveService(SavePath);
            again.Load();
            Assert.IsTrue(again.TryGet<SettingsData>("settings", out var data));
            Assert.IsFalse(data.music);
            Assert.IsTrue(data.sound);
            Assert.IsFalse(data.vibration);
            Assert.IsFalse(again.TryGet<SettingsData>("missing", out _));
        }

        [Test]
        public void FileSave_SecondWriteKeepsBackup_AndCorruptMainFallsBackToIt()
        {
            var save = new FileSaveService(SavePath);
            save.Load();
            save.Set("progression", new ProgressionData { completed = new List<string> { "scoop" } });
            save.Flush();
            save.Set("progression", new ProgressionData { completed = new List<string> { "scoop", "cone" } });
            save.Flush();
            Assert.IsTrue(File.Exists(SavePath + ".bak"), "atomic write keeps the previous file as backup");
            Assert.IsFalse(File.Exists(SavePath + ".tmp"), "temp file is renamed, not left behind");

            File.WriteAllText(SavePath, "{ this is not json");
            var again = new FileSaveService(SavePath);
            LogAssertNoError(() => again.Load());
            Assert.IsTrue(again.TryGet<ProgressionData>("progression", out var data), "falls back to the backup file");
            CollectionAssert.AreEqual(new[] { "scoop" }, data.completed);
        }

        [Test]
        public void PlayerSettings_DefaultsOn_AppliesToAudioAndHaptics_AndPersists()
        {
            var save = new FileSaveService(SavePath);
            save.Load();
            var audio = new NullAudioService();
            var haptics = new NullHaptics();
            var settings = new PlayerSettingsService(save, audio, haptics);
            Assert.IsTrue(settings.Music && settings.Sound && settings.Vibration);
            Assert.IsFalse(audio.Muted);

            int changes = 0;
            settings.Changed += () => changes++;
            settings.Sound = false;
            settings.Vibration = false;
            settings.Vibration = false;
            Assert.AreEqual(2, changes, "setting the same value again is not a change");
            Assert.IsTrue(audio.Muted);
            Assert.IsFalse(audio.MusicMuted);
            Assert.IsFalse(haptics.Enabled);

            var reloaded = new FileSaveService(SavePath);
            reloaded.Load();
            var audio2 = new NullAudioService();
            var haptics2 = new NullHaptics();
            var restored = new PlayerSettingsService(reloaded, audio2, haptics2);
            Assert.IsFalse(restored.Sound);
            Assert.IsFalse(restored.Vibration);
            Assert.IsTrue(restored.Music);
            Assert.IsTrue(audio2.Muted, "saved settings are applied on start");
            Assert.IsFalse(haptics2.Enabled);
        }

        [Test]
        public void Progression_UnlocksNextLevelOnWin_AndPersists()
        {
            var catalog = Catalog();
            var ids = Ids(catalog);
            var save = new FileSaveService(SavePath);
            save.Load();
            var bus = new MessageBus();
            var progress = new ProgressionService(catalog, save, bus);
            Assert.IsTrue(progress.IsUnlocked(ids[0]));
            Assert.IsFalse(progress.IsUnlocked(ids[1]));
            Assert.AreEqual(ids[0], progress.ResumeLevelId);

            bus.Publish(new LevelResult(ids[0], null, LevelOutcome.Abandoned, new Dictionary<string, int>(), default));
            Assert.IsFalse(progress.IsCompleted(ids[0]), "abandoning does not count");
            bus.Publish(new LevelResult(ids[0], null, LevelOutcome.Won, new Dictionary<string, int>(), default));
            Assert.IsTrue(progress.IsCompleted(ids[0]));
            Assert.IsTrue(progress.IsUnlocked(ids[1]));
            Assert.IsFalse(progress.IsUnlocked(ids[2]));
            Assert.AreEqual(ids[1], progress.ResumeLevelId);
            progress.Dispose();

            var reloaded = new FileSaveService(SavePath);
            reloaded.Load();
            var restored = new ProgressionService(catalog, reloaded, new MessageBus());
            Assert.IsTrue(restored.IsCompleted(ids[0]));
            Assert.AreEqual(ids[1], restored.ResumeLevelId);
        }

        [Test]
        public void Progression_UnknownLevelsAreIgnored_AndAllDoneResumesAtFirst()
        {
            var catalog = Catalog();
            var ids = Ids(catalog);
            var save = new MemorySaveService();
            var progress = new ProgressionService(catalog, save, null);
            progress.MarkCompleted("not_a_level");
            Assert.IsFalse(progress.IsUnlocked("not_a_level"));
            foreach (string id in ids) progress.MarkCompleted(id);
            Assert.AreEqual(ids[0], progress.ResumeLevelId);
            Assert.IsTrue(progress.IsUnlocked(ids[ids.Count - 1]));
        }

        [Test]
        public void LevelMenu_GroupsByProduct_LocksAhead_AndOpensSewOnlyWhenAllPiecesDone()
        {
            var catalog = Catalog();
            var ids = Ids(catalog);
            var progress = new ProgressionService(catalog, new MemorySaveService(), null);
            // xong cả sản phẩm đầu (Kem: 2 mảnh)
            progress.MarkCompleted(ids[0]);
            progress.MarkCompleted(ids[1]);
            var sections = LevelMenuModel.Build(catalog, progress, new KeyLocalizer(), ids[2], false);

            Assert.AreEqual(ProductCount(catalog), sections.Count);
            var first = sections[0];
            Assert.AreEqual(3, first.Items.Count, "two pieces then the sew chip");
            Assert.IsTrue(first.Items[2].IsSew);
            Assert.IsFalse(first.Items[2].Locked, "every piece of the first product is done");
            var second = sections[1];
            Assert.IsTrue(second.Items[0].Current);
            Assert.IsFalse(second.Items[0].Locked);
            Assert.IsTrue(second.Items[1].Locked, "levels after the frontier are locked");
            Assert.IsTrue(second.Items[second.Items.Count - 1].Locked, "sew stays locked until all pieces are done");

            var open = LevelMenuModel.Build(catalog, progress, new KeyLocalizer(), ids[2], true);
            foreach (var section in open)
            foreach (var item in section.Items) Assert.IsFalse(item.Locked, "Editor unlock-all opens everything");
        }

        [Test]
        public void LevelMenu_ProductNumberMatchesPill()
        {
            var catalog = Catalog();
            var ids = Ids(catalog);
            Assert.AreEqual(1, LevelMenuModel.ProductNumber(catalog, ids[0]));
            Assert.AreEqual(2, LevelMenuModel.ProductNumber(catalog, ids[2]));
            Assert.AreEqual(ProductCount(catalog), LevelMenuModel.ProductNumber(catalog, ids[ids.Count - 1]));
            Assert.AreEqual(0, LevelMenuModel.ProductNumber(catalog, "missing"));
            Assert.AreEqual("Màn 3", LevelMenuModel.Format(new FormatLocalizer(), LevelMenuModel.LevelKey, 3));
        }

        private static LevelCatalog Catalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/Content/Levels/LevelCatalog.asset");
            Assert.IsNotNull(catalog);
            Assert.GreaterOrEqual(catalog.Levels.Count, 4);
            Assert.AreEqual(catalog.Levels[0].productId, catalog.Levels[1].productId, "first product has two pieces");
            Assert.AreNotEqual(catalog.Levels[1].productId, catalog.Levels[2].productId);
            return catalog;
        }

        private static List<string> Ids(LevelCatalog catalog)
        {
            var ids = new List<string>();
            foreach (var entry in catalog.Levels) ids.Add(entry.id);
            return ids;
        }

        private static int ProductCount(LevelCatalog catalog)
        {
            var products = new HashSet<string>();
            foreach (var entry in catalog.Levels) products.Add(entry.productId);
            return products.Count;
        }

        private static void LogAssertNoError(Action action)
        {
            // đọc file chính hỏng chỉ cảnh báo rồi dùng bản sao lưu, không phải lỗi
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            try { action(); }
            finally { UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false; }
        }

        private sealed class FormatLocalizer : ILocalizer
        {
            public string Get(string key) => key == LevelMenuModel.LevelKey ? "Màn {0}" : key;
        }
    }
}
