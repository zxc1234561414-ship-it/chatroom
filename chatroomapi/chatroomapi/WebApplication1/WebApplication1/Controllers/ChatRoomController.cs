using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // 基礎路由: api/ChatRoom
    public class ChatRoomController : ControllerBase
    {
        private readonly AppdbContext _context;

        public ChatRoomController(AppdbContext context)
        {
            _context = context;
        }

        // ✅ 建立/尋找房間 (給客戶端使用)
        [HttpPost("CreateRoom")]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.UserName))
                    return BadRequest("使用者名稱不可為空");

                // 查詢是否已有房間
                var existingRoom = await _context.TChatrooms
                    .Where(r => r.FUserName == request.UserName)
                    .OrderByDescending(r => r.FCreatedAt)
                    .FirstOrDefaultAsync();

                if (existingRoom != null)
                {
                    return Ok(new
                    {
                        roomId = existingRoom.FId,
                        userId = existingRoom.FUserId,
                        name = existingRoom.FChatroomName,
                        createdAt = existingRoom.FCreatedAt
                    });
                }

                // 建立新房間
                var newRoom = new TChatroom
                {
                    FUserName = request.UserName,
                    FChatroomName = $"{request.UserName}與客服的對話",
                    FCreatedAt = DateTime.Now
                };

                _context.TChatrooms.Add(newRoom);
                await _context.SaveChangesAsync();

                // 設定 FUserId = FId（使用者 ID = 房間 ID）
                newRoom.FUserId = newRoom.FId;
                newRoom.FChatroomId = newRoom.FId;
                await _context.SaveChangesAsync();

                // ✅ 回傳給前端
                return Ok(new
                {
                    roomId = newRoom.FId,
                    userId = newRoom.FUserId,
                    name = newRoom.FChatroomName,
                    createdAt = newRoom.FCreatedAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"系統發生錯誤：{ex.Message}");
            }
        }


        // ✅ 讓客服端根據使用者暱稱查找活躍房間 ID
        // 路由: api/ChatRoom/FindRoomId
        [HttpGet("FindRoomId")]
        public async Task<IActionResult> FindRoomId([FromQuery] string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return BadRequest("使用者名稱不可為空");

            // 尋找該使用者最近建立的一個房間
            var room = await _context.TChatrooms
                .Where(r => r.FUserName == userName)
                .OrderByDescending(r => r.FCreatedAt)
                .FirstOrDefaultAsync();

            if (room == null)
            {
                return NotFound(new { message = "找不到活躍的聊天室" });
            }

            // 必須回傳 roomId，讓前端 JavaScript 能夠取得
            return Ok(new { roomId = room.FId });
        }
    }
}