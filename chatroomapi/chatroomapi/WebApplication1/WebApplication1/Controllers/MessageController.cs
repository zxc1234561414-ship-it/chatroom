using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.DTO;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // 基礎路由: api/Message
    public class MessageController : ControllerBase
    {
        private readonly AppdbContext _context;

        public MessageController(AppdbContext context)
        {
            _context = context;
        }

        // ✅ 儲存訊息（給客戶端和客服端使用）
        // 路由: api/Message/Send
        [HttpPost("Send")]
        public async Task<IActionResult> SendMessage([FromBody] MessageDto dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.Content))
                    return BadRequest("訊息內容不可為空");

                // 檢查 ChatroomId 是否有效，避免儲存到不存在的房間
                var roomExists = await _context.TChatrooms.AnyAsync(r => r.FId == dto.ChatroomId);
                if (!roomExists)
                    return NotFound($"找不到 ChatroomId: {dto.ChatroomId} 對應的房間");


                var message = new TMessage
                {
                    FUserId = dto.UserId, // 使用 DTO 傳來的 UserId
                    FUserName = dto.UserName,
                    FContent = dto.Content,
                    FChatroomId = dto.ChatroomId,
                    FDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), // 保持你原有的字串格式
                    FState = true
                };

                _context.TMessages.Add(message);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    messageId = message.FId,
                    message.FContent,
                    message.FDate
                });
            }
            catch (Exception ex)
            {
                // 建議記錄完整的 ex
                return StatusCode(500, $"系統發生錯誤：{ex.Message}");
            }
        }

        // ✅ 取得某聊天室歷史訊息（給客服端使用）
        // 路由: api/Message/History/{chatroomId}
        [HttpGet("History/{chatroomId}")]
        public async Task<IActionResult> GetMessages(int chatroomId)
        {
            var messages = await _context.TMessages
                .Where(m => m.FChatroomId == chatroomId)
                .OrderBy(m => m.FId)
                .Select(m => new
                {
                    // ❗ 確保這裡的欄位名稱和前端 JavaScript 處理的名稱一致 ❗
                    fUserName = m.FUserName,
                    fContent = m.FContent,
                    fDate = m.FDate // 假設你需要日期
                })
                .ToListAsync();

            return Ok(messages);
        }
    }
}