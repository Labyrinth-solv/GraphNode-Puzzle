using System;

namespace GraphNode.Foundation.Services
{
    /// <summary>
    /// Cài đặt của người chơi (Nhạc, Âm thanh, Rung). Đổi giá trị là áp ngay vào dịch vụ âm thanh, rung và ghi save;
    /// màn nào hiện công tắc cũng đọc và ghi qua đây, không tự giữ bản sao.
    /// </summary>
    public interface IPlayerSettings
    {
        bool Music { get; set; }
        bool Sound { get; set; }
        bool Vibration { get; set; }

        /// <summary>Một trong ba giá trị vừa đổi (để header, panel cập nhật biểu tượng).</summary>
        event Action Changed;
    }

    /// <summary>
    /// Tiến trình màn đã xong và màn đã mở. Gameplay chỉ đọc (bảng chọn màn); Meta nghe LevelResult và ghi, theo luật
    /// "Gameplay không ghi save" (tài liệu kiến trúc mục 3.2).
    /// </summary>
    public interface IProgression
    {
        bool IsCompleted(string levelId);

        /// <summary>Màn chơi được: màn đầu, màn đã xong, hoặc màn ngay sau màn xong xa nhất theo thứ tự chương.</summary>
        bool IsUnlocked(string levelId);

        /// <summary>Màn để chơi tiếp khi mở game hay về Home: màn mở đầu tiên chưa xong; xong hết thì màn đầu.</summary>
        string ResumeLevelId { get; }
    }
}
