using System.Collections.Generic;
using GraphNode.Core.Levels;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Services;

namespace GraphNode.Gameplay.Hud
{
    /// <summary>Một chip trong bảng chọn màn: một mảnh, hoặc "Ghép thành phẩm" của sản phẩm.</summary>
    public sealed class LevelMenuItem
    {
        public string Label;
        public string LevelId;
        public string ProductId;
        public bool IsSew;
        public bool Locked;
        public bool Current;
    }

    /// <summary>Một nhóm theo sản phẩm (một "Màn" trên pill): tiêu đề kèm độ khó, rồi các chip.</summary>
    public sealed class LevelMenuSection
    {
        public string Title;
        public Difficulty Tier;
        public readonly List<LevelMenuItem> Items = new List<LevelMenuItem>();
    }

    /// <summary>
    /// Dựng nội dung bảng chọn màn từ catalog và tiến trình (bản web: mỗi sản phẩm một nhóm, chip mảnh rồi chip ghép).
    /// Lớp thuần, không đụng scene, để test luật khóa màn.
    /// </summary>
    public static class LevelMenuModel
    {
        public const string SectionKey = "menu.section", SewKey = "menu.sew", LevelKey = "header.level";

        /// <param name="unlockAll">Công cụ thử trong Editor: mở mọi màn.</param>
        public static List<LevelMenuSection> Build(LevelCatalog catalog, IProgression progression, ILocalizer localizer,
            string currentLevelId, bool unlockAll)
        {
            var sections = new List<LevelMenuSection>();
            if (catalog == null) return sections;
            LevelMenuSection section = null;
            string product = null;
            bool allPiecesDone = true;
            foreach (var entry in catalog.Levels)
            {
                if (section == null || entry.productId != product)
                {
                    if (section != null) section.Items.Add(SewItem(product, allPiecesDone, unlockAll, localizer));
                    product = entry.productId;
                    allPiecesDone = true;
                    var tier = catalog.TryLoad(entry.id, out var first) ? first.Difficulty : Difficulty.Easy;
                    section = new LevelMenuSection { Tier = tier };
                    section.Title = Format(localizer, SectionKey, sections.Count + 1, TierName(localizer, tier));
                    sections.Add(section);
                }
                bool done = progression != null && progression.IsCompleted(entry.id);
                allPiecesDone &= done;
                section.Items.Add(new LevelMenuItem
                {
                    Label = string.IsNullOrEmpty(entry.displayName) ? entry.id : entry.displayName,
                    LevelId = entry.id,
                    ProductId = entry.productId,
                    Locked = !unlockAll && progression != null && !progression.IsUnlocked(entry.id),
                    Current = entry.id == currentLevelId,
                });
            }
            if (section != null) section.Items.Add(SewItem(product, allPiecesDone, unlockAll, localizer));
            return sections;
        }

        /// <summary>Số "Màn" (thứ tự sản phẩm, từ 1) của một mảnh; 0 nếu không có trong catalog.</summary>
        public static int ProductNumber(LevelCatalog catalog, string levelId)
        {
            if (catalog == null) return 0;
            int number = 0;
            string product = null;
            foreach (var entry in catalog.Levels)
            {
                if (number == 0 || entry.productId != product) { number++; product = entry.productId; }
                if (entry.id == levelId) return number;
            }
            return 0;
        }

        public static string TierName(ILocalizer localizer, Difficulty tier)
        {
            string key = tier switch
            {
                Difficulty.Easy => "tier.easy", Difficulty.Medium => "tier.medium", Difficulty.Hard => "tier.hard", _ => "tier.hell"
            };
            return localizer != null ? localizer.Get(key) : key;
        }

        public static string Format(ILocalizer localizer, string key, params object[] args)
        {
            string pattern = localizer != null ? localizer.Get(key) : key;
            try { return string.Format(pattern, args); }
            catch (System.FormatException) { return pattern; }
        }

        // ghép mở khi mọi mảnh của sản phẩm đã xong
        private static LevelMenuItem SewItem(string product, bool allPiecesDone, bool unlockAll, ILocalizer localizer) =>
            new LevelMenuItem
            {
                Label = localizer != null ? localizer.Get(SewKey) : SewKey,
                ProductId = product,
                IsSew = true,
                Locked = !unlockAll && !allPiecesDone,
            };
    }
}
