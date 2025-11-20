namespace WebApplication1.DTO
{
    // 建立聊天室用的資料傳輸物件 (已加入 UserId)
    public class CreateRoomRequest
    {
        // ⭐ 新增/確認 UserId 欄位，它在資料庫 TChatroom 表中是 int 型別
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;
    }
}