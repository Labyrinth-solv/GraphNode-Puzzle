using GraphNode.Core.Levels;
using UnityEngine;

namespace GraphNode.Gameplay.Session
{
    /// <summary>Một mảnh cùng sản phẩm đã xong: dữ liệu level để dựng lại hình, ô của nó và ba tông màu vải cùng nét viền.</summary>
    public readonly struct DonePiece
    {
        public readonly LevelModel Level;
        public readonly int Slot;
        public readonly Color Light, Base, Dark, Line;

        public DonePiece(LevelModel level, int slot, Color light, Color baseColor, Color dark, Color line)
        {
            Level = level;
            Slot = slot;
            Light = light;
            Base = baseColor;
            Dark = dark;
            Line = line;
        }
    }
}
