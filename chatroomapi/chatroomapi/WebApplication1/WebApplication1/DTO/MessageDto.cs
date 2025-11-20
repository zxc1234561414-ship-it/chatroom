namespace WebApplication1.DTO
{
    // 聊天訊息傳輸物件（前端傳送、後端儲存）
    public class MessageDto
    {
        public int? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int ChatroomId { get; set; }
    }
}
